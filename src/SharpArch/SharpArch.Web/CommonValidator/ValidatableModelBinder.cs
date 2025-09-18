using System.ComponentModel;
using SharpArch.Core.CommonValidator;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Controllers;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace SharpArch.Web.CommonValidator
{
    /// <summary>
    /// With ASP.NET MVC RC, Microsoft introduced IDataErrorInfo which allows one to enforce
    /// validation with the raising of exceptions to communicate information about the invalid state.
    ///
    /// This model binder class provides an alternative to raising exceptions by tracking validation
    /// issues during the binding process itself.  More information about this approach is described
    /// by David Hayden at http://codebetter.com/blogs/david.hayden/archive/2009/02/03/an-aha-moment-on-mvc-validation-extensibility-in-defaultmodelbinder-bye-to-idataerrorinfo.aspx.
    /// </summary>
    [Obsolete("This binder is very limited in nature.  While it remains for backward compatibility, it " +
        "is highly recommended to instead use SharpArch.Web.ModelBinder.SharpModelBinder which is much " +
        "more seamlessly integrated with the SharpArch libraries and repository support.")]
    public class ValidatableModelBinder : IModelBinder
    {
        private readonly IModelBinder _innerBinder;

        public ValidatableModelBinder(IModelBinder innerBinder)
        {
            _innerBinder = innerBinder;
        }

        public async Task BindModelAsync(ModelBindingContext bindingContext)
        {
            if (bindingContext == null)
            {
                throw new ArgumentNullException(nameof(bindingContext));
            }

            // Use the inner binder first
            await _innerBinder.BindModelAsync(bindingContext);

            if (bindingContext.Result.IsModelSet)
            {
                // If binding was successful, validate the model
                var model = bindingContext.Result.Model as IValidatable;
                if (model != null && !model.IsValid())
                {
                    foreach (IValidationResult validationResult in model.ValidationResults())
                    {
                        bindingContext.ModelState
                            .AddModelError(validationResult.ClassContext.Name +
                            (!string.IsNullOrEmpty(validationResult.PropertyName)
                                ? "." + validationResult.PropertyName
                                : ""),
                            validationResult.Message);
                    }
                }
            }
        }
    }
}
