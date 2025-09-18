using System.Globalization;
using System;
using SharpArch.Core;
using System.Linq;
using System.ComponentModel;
using SharpArch.Core.PersistenceSupport;
using System.Reflection;
using SharpArch.Core.DomainModel;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.Extensions.Primitives;


namespace SharpArch.Web.ModelBinder
{
    internal class EntityValueProviderResult
    {
        private readonly ValueProviderResult _valueProviderResult;
        private readonly Type _propertyType;

        public EntityValueProviderResult(ValueProviderResult result, Type propertyType)
        {
            Check.Require(propertyType != null, "propertyType may not be null");
            _valueProviderResult = result;
            _propertyType = propertyType;
        }

        public EntityValueProviderResult(object rawValue, string attemptedValue, CultureInfo culture, Type propertyType)
        {
            Check.Require(propertyType != null, "propertyType may not be null");

            // Convert the raw value to StringValues for ASP.NET Core
            StringValues stringValues;
            if (rawValue is string[] strArray)
            {
                stringValues = new StringValues(strArray);
            }
            else
            {
                stringValues = new StringValues(attemptedValue);
            }

            _valueProviderResult = new ValueProviderResult(stringValues, culture);
            _propertyType = propertyType;
        }

        public object RawValue
        {
            get
            {
                return _valueProviderResult.Values.ToArray();
            }
        }

        public string AttemptedValue => _valueProviderResult.FirstValue;
        public CultureInfo Culture => _valueProviderResult.Culture;

        public object ConvertTo(Type type, CultureInfo culture) {
            Check.Require(type != null, "type may not be null");
            string[] rawValueAsStringArray = RawValue as string[];
            Check.Require(rawValueAsStringArray != null && rawValueAsStringArray.Length == 1,
                "The EntityValueProviderResult can only work with a RawValue of type string[1]; the RawValue was " +
                (RawValue != null ? RawValue.ToString() : "null"));

            Type entityInterfaceType = _propertyType.GetInterfaces()
                .First(interfaceType => interfaceType.IsGenericType
                    && interfaceType.GetGenericTypeDefinition() == typeof(IEntityWithTypedId<>));

            Type idType = entityInterfaceType.GetGenericArguments().First();
            string rawId = (RawValue as string[]).First();

            if (string.IsNullOrEmpty(rawId))
                return null;


            try {
                object typedId =
                    (idType == typeof(Guid))
                        ? new Guid(rawId)
                        : Convert.ChangeType(rawId, idType);

                return GetEntityFor(typedId, idType);
            }
            // If the Id conversion failed for any reason, just return null
            catch (Exception) {
                return null;
            }
        }

        private object GetEntityFor(object typedId, Type idType) {
            object entityRepository = GenericRepositoryFactory.CreateEntityRepositoryFor(_propertyType, idType);

            return entityRepository.GetType()
                .InvokeMember("Get", BindingFlags.InvokeMethod, null, entityRepository, new[] { typedId });
        }


    }
}
