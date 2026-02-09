using System;
using System.ComponentModel;
using System.Globalization;
using System.Reflection;
using Newtonsoft.Json.Utilities;

namespace Newtonsoft.Json.Serialization
{
	// Token: 0x02000067 RID: 103
	internal static class JsonTypeReflector
	{
		// Token: 0x06000558 RID: 1368 RVA: 0x000158F0 File Offset: 0x00013AF0
		public static JsonContainerAttribute GetJsonContainerAttribute(Type type)
		{
			return CachedAttributeGetter<JsonContainerAttribute>.GetAttribute(type);
		}

		// Token: 0x06000559 RID: 1369 RVA: 0x000158F8 File Offset: 0x00013AF8
		public static JsonObjectAttribute GetJsonObjectAttribute(Type type)
		{
			return JsonTypeReflector.GetJsonContainerAttribute(type) as JsonObjectAttribute;
		}

		// Token: 0x0600055A RID: 1370 RVA: 0x00015908 File Offset: 0x00013B08
		public static MemberSerialization GetObjectMemberSerialization(Type objectType)
		{
			JsonObjectAttribute jsonObjectAttribute = JsonTypeReflector.GetJsonObjectAttribute(objectType);
			if (jsonObjectAttribute == null)
			{
				return MemberSerialization.OptOut;
			}
			return jsonObjectAttribute.MemberSerialization;
		}

		// Token: 0x0600055B RID: 1371 RVA: 0x00015930 File Offset: 0x00013B30
		private static Type GetJsonConverterType(ICustomAttributeProvider attributeProvider)
		{
			return JsonTypeReflector.JsonConverterTypeCache.Get(attributeProvider);
		}

		// Token: 0x0600055C RID: 1372 RVA: 0x00015940 File Offset: 0x00013B40
		private static Type GetJsonConverterTypeFromAttribute(ICustomAttributeProvider attributeProvider)
		{
			JsonConverterAttribute attribute = JsonTypeReflector.GetAttribute<JsonConverterAttribute>(attributeProvider);
			if (attribute == null)
			{
				return null;
			}
			return attribute.ConverterType;
		}

		// Token: 0x0600055D RID: 1373 RVA: 0x00015968 File Offset: 0x00013B68
		public static JsonConverter GetJsonConverter(ICustomAttributeProvider attributeProvider, Type targetConvertedType)
		{
			Type jsonConverterType = JsonTypeReflector.GetJsonConverterType(attributeProvider);
			if (jsonConverterType == null)
			{
				return null;
			}
			JsonConverter jsonConverter = JsonConverterAttribute.CreateJsonConverterInstance(jsonConverterType);
			if (!jsonConverter.CanConvert(targetConvertedType))
			{
				throw new JsonSerializationException("JsonConverter {0} on {1} is not compatible with member type {2}.".FormatWith(CultureInfo.InvariantCulture, new object[]
				{
					jsonConverter.GetType().Name,
					attributeProvider,
					targetConvertedType.Name
				}));
			}
			return jsonConverter;
		}

		// Token: 0x0600055E RID: 1374 RVA: 0x000159E0 File Offset: 0x00013BE0
		public static TypeConverter GetTypeConverter(Type type)
		{
			return TypeDescriptor.GetConverter(type);
		}

		// Token: 0x0600055F RID: 1375 RVA: 0x000159E8 File Offset: 0x00013BE8
		public static T GetAttribute<T>(ICustomAttributeProvider attributeProvider) where T : Attribute
		{
			return ReflectionUtils.GetAttribute<T>(attributeProvider, true);
		}

		// Token: 0x040001AC RID: 428
		public const string IdPropertyName = "$id";

		// Token: 0x040001AD RID: 429
		public const string RefPropertyName = "$ref";

		// Token: 0x040001AE RID: 430
		public const string TypePropertyName = "$type";

		// Token: 0x040001AF RID: 431
		public const string ArrayValuesPropertyName = "$values";

		// Token: 0x040001B0 RID: 432
		private static readonly ThreadSafeStore<ICustomAttributeProvider, Type> JsonConverterTypeCache = new ThreadSafeStore<ICustomAttributeProvider, Type>(new System.Func<ICustomAttributeProvider, Type>(JsonTypeReflector.GetJsonConverterTypeFromAttribute));
	}
}
