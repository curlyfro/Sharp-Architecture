using System.ComponentModel;
using SharpArch.Core.CommonValidator;
using SharpArch.Web.CommonValidator;
using System;
using SharpArch.Core.DomainModel;
using System.Linq;
using SharpArch.Core;
using System.Reflection;
using System.Collections.Generic;
using Iesi.Collections.Generic;
using System.Collections;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using System.Threading.Tasks;


namespace SharpArch.Web.ModelBinder
{
    public class SharpModelBinder : IModelBinder
    {
        /// <summary>
        /// After the model is updated, there may be a number of ModelState errors added by ASP.NET Core for
        /// and data casting problems that it runs into while binding the object.  This gets rid of those
        /// casting errors and uses the registered IValidator to populate the ModelState with any validation
        /// errors.
        /// </summary>
        protected void OnModelUpdated(ActionContext controllerContext, ModelBindingContext bindingContext) {
            foreach (string key in bindingContext.ModelState.Keys) {
                for (int i = 0; i < bindingContext.ModelState[key].Errors.Count; i++) {
                    ModelError modelError = bindingContext.ModelState[key].Errors[i];

                    // Get rid of all the MVC errors except those associated with parsing info; e.g., parsing DateTime fields
                    if (IsModelErrorAddedByMvc(modelError) && !IsMvcModelBinderFormatException(modelError)) {
                        bindingContext.ModelState[key].Errors.RemoveAt(i);
                        // Decrement the counter since we've shortened the list
                        i--;
                    }
                }
            }

            // Transfer any errors exposed by IValidator to the ModelState
            if (bindingContext.Model is IValidatable) {
                MvcValidationAdapter.TransferValidationMessagesTo(
                    bindingContext.ModelName, bindingContext.ModelState,
                    ((IValidatable)bindingContext.Model).ValidationResults());
            }
        }

        protected void BindProperty(ActionContext controllerContext,
            ModelBindingContext bindingContext, PropertyDescriptor propertyDescriptor) {

            Type propertyType = propertyDescriptor.PropertyType;

            if (IsEntityType(propertyType)) {
                ReplaceValueProviderWithCustomValueProvider(bindingContext, propertyDescriptor,
                    propertyType, typeof(EntityValueProviderResult));
            }
            else if (IsSimpleGenericBindableEntityCollection(propertyType)) {
                ReplaceValueProviderWithCustomValueProvider(bindingContext, propertyDescriptor,
                    propertyType, typeof(EntityCollectionValueProviderResult));
            }

            // Remove call to base.BindProperty as IModelBinder is an interface in ASP.NET Core
        }

        /// <summary>
/// Validation now happens in ASP.NET Core using validators.
        /// </summary>
        protected void OnPropertyValidated(ActionContext controllerContext,
            ModelBindingContext bindingContext, PropertyDescriptor propertyDescriptor, object value) {
        }

        /// <summary>
        /// Gets the model properties to be updated and adds in the "Id" property if available
        /// </summary>
        protected PropertyDescriptorCollection GetModelProperties(
            ActionContext controllerContext, ModelBindingContext bindingContext) {

            PropertyDescriptorCollection modelProperties = TypeDescriptor.GetProperties(bindingContext.ModelType);

            AddIdPropertyIfAvailableTo(modelProperties, bindingContext);

            return modelProperties;
        }

        protected void SetProperty(ActionContext controllerContext,
            ModelBindingContext bindingContext, PropertyDescriptor propertyDescriptor, object value) {

            SetIdProperty(bindingContext, propertyDescriptor, value);
            SetEntityCollectionProperty(bindingContext, propertyDescriptor, value);

            propertyDescriptor.SetValue(bindingContext.Model, value);
        }

        /// <summary>
        /// This method is used to determine if a property value provided via a form is
        /// bindable to the property. In ASP.NET Core, validation happens separately.
        /// </summary>
        protected bool OnPropertyValidating(ActionContext controllerContext,
            ModelBindingContext bindingContext, PropertyDescriptor propertyDescriptor, object value) {

            return true;
        }

        private bool IsModelErrorAddedByMvc(ModelError modelError) {
            return modelError.Exception != null &&
                modelError.Exception.GetType().Equals(typeof(InvalidOperationException));
        }

        private bool IsMvcModelBinderFormatException(ModelError modelError) {
            return modelError.Exception != null &&
                modelError.Exception.InnerException != null &&
                modelError.Exception.InnerException.GetType().Equals(typeof(FormatException));
        }

        private bool IsEntityType(Type propertyType) {
            bool isEntityType = propertyType.GetInterfaces()
                .Any(type => type.IsGenericType &&
                    type.GetGenericTypeDefinition() == typeof(IEntityWithTypedId<>));

            return isEntityType;
        }

        private bool IsSimpleGenericBindableEntityCollection(Type propertyType) {
            bool isSimpleGenericBindableCollection =
                propertyType.IsGenericType &&
                (propertyType.GetGenericTypeDefinition() == typeof(IList<>) ||
                 propertyType.GetGenericTypeDefinition() == typeof(ICollection<>) ||
                 propertyType.GetGenericTypeDefinition() == typeof(ISet<>));

            bool isSimpleGenericBindableEntityCollection =
                isSimpleGenericBindableCollection && IsEntityType(propertyType.GetGenericArguments().First());

            return isSimpleGenericBindableEntityCollection;
        }

        private void ReplaceValueProviderWithCustomValueProvider(ModelBindingContext bindingContext,
            PropertyDescriptor propertyDescriptor, Type propertyType, Type typeOfReplacementValueProvider) {

            string valueProviderKey =
                string.IsNullOrEmpty(bindingContext.ModelName) ?
                    propertyDescriptor.Name :
                    bindingContext.ModelName + "." + propertyDescriptor.Name;

            ValueProviderResult defaultResult = bindingContext.ValueProvider.GetValue(valueProviderKey);

            bool couldGetDefaultResult = defaultResult != ValueProviderResult.None;

            if (couldGetDefaultResult) {
                object replacementValueProvider =
                    CreateReplacementValueProviderOf(typeOfReplacementValueProvider, propertyType, defaultResult);

                // In ASP.NET Core, we can't directly modify the value provider collection
                // Instead we use a custom dictionary to store our replacements
                if (bindingContext.HttpContext.Items["CustomValueProviders"] == null)
                {
                    bindingContext.HttpContext.Items["CustomValueProviders"] = new Dictionary<string, object>();
                }

                var customProviders = (Dictionary<string, object>)bindingContext.HttpContext.Items["CustomValueProviders"];
                customProviders[valueProviderKey] = replacementValueProvider;
            }
        }

        private object CreateReplacementValueProviderOf(Type typeOfReplacementValueProvider,
            Type propertyType, ValueProviderResult defaultResult) {

            object replacementValueProvider = null;

            if (typeOfReplacementValueProvider == typeof(EntityValueProviderResult)) {
                replacementValueProvider = new EntityValueProviderResult(defaultResult, propertyType);
            }
            else if (typeOfReplacementValueProvider == typeof(EntityCollectionValueProviderResult)) {
                replacementValueProvider = new EntityCollectionValueProviderResult(defaultResult, propertyType);
            }

            Check.Ensure(replacementValueProvider != null, "The desired value provider, " +
                    typeOfReplacementValueProvider.ToString() + ", does not match any custom value provider.");

            return replacementValueProvider;
        }

        private void AddIdPropertyIfAvailableTo(PropertyDescriptorCollection modelProperties, ModelBindingContext bindingContext) {
            PropertyDescriptor idProperty =
                (from PropertyDescriptor property in TypeDescriptor.GetProperties(bindingContext.ModelType)
                 where property.Name == ID_PROPERTY_NAME
                 select property).SingleOrDefault();

            if (idProperty != null && !modelProperties.Contains(idProperty)) {
                modelProperties.Add(idProperty);
            }
        }

        /// <summary>
        /// If the property being bound is an Id property, then use reflection to get past the
        /// protected visibility of the Id property, accordingly.
        /// </summary>
        private void SetIdProperty(ModelBindingContext bindingContext,
            PropertyDescriptor propertyDescriptor, object value) {

            if (propertyDescriptor.Name == ID_PROPERTY_NAME) {
                Type idType = propertyDescriptor.PropertyType;
                object typedId = Convert.ChangeType(value, idType);

                // First, look to see if there's an Id property declared on the entity itself;
                // e.g., using the new keyword
                PropertyInfo idProperty = bindingContext.ModelType
                    .GetProperty(propertyDescriptor.Name,
                        BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly);

                // If an Id property wasn't found on the entity, then grab the Id property from
                // the entity base class
                if (idProperty == null) {
                    idProperty = bindingContext.ModelType
                        .GetProperty(propertyDescriptor.Name,
                            BindingFlags.Public | BindingFlags.Instance);
                }

                // Set the value of the protected Id property
                idProperty.SetValue(bindingContext.Model, typedId, null);
            }
        }

        /// <summary>
        /// If the property being bound is a simple, generic collection of entiy objects, then use
        /// reflection to get past the protected visibility of the collection property, if necessary.
        /// </summary>
        private void SetEntityCollectionProperty(ModelBindingContext bindingContext,
            PropertyDescriptor propertyDescriptor, object value) {

            if (value as IEnumerable != null &&
                IsSimpleGenericBindableEntityCollection(propertyDescriptor.PropertyType)) {

                object entityCollection = propertyDescriptor.GetValue(bindingContext.Model);
                Type entityCollectionType = entityCollection.GetType();

                foreach (object entity in (value as IEnumerable)) {
                    entityCollectionType.InvokeMember("Add",
                        BindingFlags.Public | BindingFlags.Instance | BindingFlags.InvokeMethod, null, entityCollection,
                        new object[] { entity });
                }
            }
        }

        #region Overridable (but not yet overridden) Methods

        public Task BindModelAsync(ModelBindingContext bindingContext)
        {
            if (bindingContext == null)
            {
                throw new ArgumentNullException(nameof(bindingContext));
            }

            // Implementation needed
            return Task.CompletedTask;
        }

        #endregion

        private const string ID_PROPERTY_NAME = "Id";
    }
}
