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
    internal class EntityCollectionValueProviderResult
    {
        private readonly object rawValue;
        private readonly string attemptedValue;
        private readonly CultureInfo culture;
        private readonly Type collectionType;
        private readonly Type collectionEntityType;

        public EntityCollectionValueProviderResult(ValueProviderResult result, Type collectionType)
        {
            string[] values = result.Values.ToArray();
            this.rawValue = values;
            this.attemptedValue = result.Values.ToString();
            this.culture = result.Culture;
            this.collectionType = collectionType;
            this.collectionEntityType = collectionType.GetGenericArguments().First();
        }

        /// <param name="collectionType">Is assumed to be a simple, generic colleciton of entity objects</param>
        public EntityCollectionValueProviderResult(object rawValue, string attemptedValue, CultureInfo culture, Type collectionType)
        {
            Check.Require(collectionType != null, "propertyType may not be null");

            this.rawValue = rawValue;
            this.attemptedValue = attemptedValue;
            this.culture = culture;
            this.collectionType = collectionType;
            this.collectionEntityType = collectionType.GetGenericArguments().First();
        }

        public object ConvertTo(Type type, CultureInfo culture) {
            Check.Require(type != null, "type may not be null");
            Check.Require(rawValue as string[] != null,
                "The EntityCollectionValueProviderResult can only work with a RawValue of type string[]; the RawValue was " +
                (rawValue != null ? rawValue.ToString() : "null"));

            int countOfEntityIds = (rawValue as string[]).Length;
            Array entities = Array.CreateInstance(collectionEntityType, countOfEntityIds);

            Type entityInterfaceType = collectionEntityType.GetInterfaces()
                .First(interfaceType => interfaceType.IsGenericType
                    && interfaceType.GetGenericTypeDefinition() == typeof(IEntityWithTypedId<>));

            Type idType = entityInterfaceType.GetGenericArguments().First();

            for (int i = 0; i < countOfEntityIds; i++) {
                string rawId = (rawValue as string[])[i];

                if (string.IsNullOrEmpty(rawId))
                    return null;

                object typedId = Convert.ChangeType(rawId, idType);

                object entity = GetEntityFor(typedId, idType);
                entities.SetValue(entity, i);
            }

            return entities;
        }

        private object GetEntityFor(object typedId, Type idType) {
            object entityRepository = GenericRepositoryFactory.CreateEntityRepositoryFor(collectionEntityType, idType);

            return entityRepository.GetType()
                .InvokeMember("Get", BindingFlags.InvokeMethod, null, entityRepository, new[] { typedId });
        }
    }
}
