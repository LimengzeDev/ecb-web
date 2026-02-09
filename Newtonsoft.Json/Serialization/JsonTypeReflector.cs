using System;
using System.ComponentModel;
using System.Linq;
using System.Reflection;
using System.Runtime.Serialization;
using System.Security;
using System.Security.Permissions;
using Newtonsoft.Json.Utilities;

namespace Newtonsoft.Json.Serialization
{
	// Token: 0x020000A9 RID: 169
	internal static class JsonTypeReflector
	{
		// Token: 0x0600089A RID: 2202 RVA: 0x0001F918 File Offset: 0x0001DB18
		public static JsonContainerAttribute GetJsonContainerAttribute(Type type)
		{
			return CachedAttributeGetter<JsonContainerAttribute>.GetAttribute(type.GetCustomAttributeProvider());
		}

		// Token: 0x0600089B RID: 2203 RVA: 0x0001F925 File Offset: 0x0001DB25
		public static JsonObjectAttribute GetJsonObjectAttribute(Type type)
		{
			return JsonTypeReflector.GetJsonContainerAttribute(type) as JsonObjectAttribute;
		}

		// Token: 0x0600089C RID: 2204 RVA: 0x0001F932 File Offset: 0x0001DB32
		public static JsonArrayAttribute GetJsonArrayAttribute(Type type)
		{
			return JsonTypeReflector.GetJsonContainerAttribute(type) as JsonArrayAttribute;
		}

		// Token: 0x0600089D RID: 2205 RVA: 0x0001F93F File Offset: 0x0001DB3F
		public static JsonDictionaryAttribute GetJsonDictionaryAttribute(Type type)
		{
			return JsonTypeReflector.GetJsonContainerAttribute(type) as JsonDictionaryAttribute;
		}

		// Token: 0x0600089E RID: 2206 RVA: 0x0001F94C File Offset: 0x0001DB4C
		public static SerializableAttribute GetSerializableAttribute(Type type)
		{
			return CachedAttributeGetter<SerializableAttribute>.GetAttribute(type.GetCustomAttributeProvider());
		}

		// Token: 0x0600089F RID: 2207 RVA: 0x0001F95C File Offset: 0x0001DB5C
		public static DataContractAttribute GetDataContractAttribute(Type type)
		{
			Type type2 = type;
			while (type2 != null)
			{
				DataContractAttribute attribute = CachedAttributeGetter<DataContractAttribute>.GetAttribute(type2.GetCustomAttributeProvider());
				if (attribute != null)
				{
					return attribute;
				}
				type2 = type2.BaseType();
			}
			return null;
		}

		// Token: 0x060008A0 RID: 2208 RVA: 0x0001F990 File Offset: 0x0001DB90
		public static DataMemberAttribute GetDataMemberAttribute(MemberInfo memberInfo)
		{
			if (memberInfo.MemberType() == MemberTypes.Field)
			{
				return CachedAttributeGetter<DataMemberAttribute>.GetAttribute(memberInfo.GetCustomAttributeProvider());
			}
			PropertyInfo propertyInfo = (PropertyInfo)memberInfo;
			DataMemberAttribute attribute = CachedAttributeGetter<DataMemberAttribute>.GetAttribute(propertyInfo.GetCustomAttributeProvider());
			if (attribute == null && propertyInfo.IsVirtual())
			{
				Type type = propertyInfo.DeclaringType;
				while (attribute == null && type != null)
				{
					PropertyInfo propertyInfo2 = (PropertyInfo)ReflectionUtils.GetMemberInfoFromType(type, propertyInfo);
					if (propertyInfo2 != null && propertyInfo2.IsVirtual())
					{
						attribute = CachedAttributeGetter<DataMemberAttribute>.GetAttribute(propertyInfo2.GetCustomAttributeProvider());
					}
					type = type.BaseType();
				}
			}
			return attribute;
		}

		// Token: 0x060008A1 RID: 2209 RVA: 0x0001FA18 File Offset: 0x0001DC18
		public static MemberSerialization GetObjectMemberSerialization(Type objectType, bool ignoreSerializableAttribute)
		{
			JsonObjectAttribute jsonObjectAttribute = JsonTypeReflector.GetJsonObjectAttribute(objectType);
			if (jsonObjectAttribute != null)
			{
				return jsonObjectAttribute.MemberSerialization;
			}
			DataContractAttribute dataContractAttribute = JsonTypeReflector.GetDataContractAttribute(objectType);
			if (dataContractAttribute != null)
			{
				return MemberSerialization.OptIn;
			}
			if (!ignoreSerializableAttribute)
			{
				SerializableAttribute serializableAttribute = JsonTypeReflector.GetSerializableAttribute(objectType);
				if (serializableAttribute != null)
				{
					return MemberSerialization.Fields;
				}
			}
			return MemberSerialization.OptOut;
		}

		// Token: 0x060008A2 RID: 2210 RVA: 0x0001FA52 File Offset: 0x0001DC52
		private static Type GetJsonConverterType(ICustomAttributeProvider attributeProvider)
		{
			return JsonTypeReflector.JsonConverterTypeCache.Get(attributeProvider);
		}

		// Token: 0x060008A3 RID: 2211 RVA: 0x0001FA60 File Offset: 0x0001DC60
		private static Type GetJsonConverterTypeFromAttribute(ICustomAttributeProvider attributeProvider)
		{
			JsonConverterAttribute attribute = JsonTypeReflector.GetAttribute<JsonConverterAttribute>(attributeProvider);
			if (attribute == null)
			{
				return null;
			}
			return attribute.ConverterType;
		}

		// Token: 0x060008A4 RID: 2212 RVA: 0x0001FA80 File Offset: 0x0001DC80
		public static JsonConverter GetJsonConverter(ICustomAttributeProvider attributeProvider, Type targetConvertedType)
		{
			Type jsonConverterType = JsonTypeReflector.GetJsonConverterType(attributeProvider);
			if (jsonConverterType != null)
			{
				return JsonConverterAttribute.CreateJsonConverterInstance(jsonConverterType);
			}
			return null;
		}

		// Token: 0x060008A5 RID: 2213 RVA: 0x0001FAA7 File Offset: 0x0001DCA7
		public static TypeConverter GetTypeConverter(Type type)
		{
			return TypeDescriptor.GetConverter(type);
		}

		// Token: 0x060008A6 RID: 2214 RVA: 0x0001FAAF File Offset: 0x0001DCAF
		private static Type GetAssociatedMetadataType(Type type)
		{
			return JsonTypeReflector.AssociatedMetadataTypesCache.Get(type);
		}

		// Token: 0x060008A7 RID: 2215 RVA: 0x0001FABC File Offset: 0x0001DCBC
		private static Type GetAssociateMetadataTypeFromAttribute(Type type)
		{
			Type metadataTypeAttributeType = JsonTypeReflector.GetMetadataTypeAttributeType();
			if (metadataTypeAttributeType == null)
			{
				return null;
			}
			object obj = type.GetCustomAttributes(metadataTypeAttributeType, true).SingleOrDefault<object>();
			if (obj == null)
			{
				return null;
			}
			IMetadataTypeAttribute metadataTypeAttribute = JsonTypeReflector.DynamicCodeGeneration ? DynamicWrapper.CreateWrapper<IMetadataTypeAttribute>(obj) : new LateBoundMetadataTypeAttribute(obj);
			return metadataTypeAttribute.MetadataClassType;
		}

		// Token: 0x060008A8 RID: 2216 RVA: 0x0001FB0C File Offset: 0x0001DD0C
		private static Type GetMetadataTypeAttributeType()
		{
			if (JsonTypeReflector._cachedMetadataTypeAttributeType == null)
			{
				Type type = Type.GetType("System.ComponentModel.DataAnnotations.MetadataTypeAttribute, System.ComponentModel.DataAnnotations, Version=3.5.0.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35");
				if (!(type != null))
				{
					return null;
				}
				JsonTypeReflector._cachedMetadataTypeAttributeType = type;
			}
			return JsonTypeReflector._cachedMetadataTypeAttributeType;
		}

		// Token: 0x060008A9 RID: 2217 RVA: 0x0001FB4C File Offset: 0x0001DD4C
		private static T GetAttribute<T>(Type type) where T : Attribute
		{
			Type associatedMetadataType = JsonTypeReflector.GetAssociatedMetadataType(type);
			T attribute;
			if (associatedMetadataType != null)
			{
				attribute = ReflectionUtils.GetAttribute<T>(associatedMetadataType, true);
				if (attribute != null)
				{
					return attribute;
				}
			}
			attribute = ReflectionUtils.GetAttribute<T>(type.GetCustomAttributeProvider(), true);
			if (attribute != null)
			{
				return attribute;
			}
			foreach (Type o in type.GetInterfaces())
			{
				attribute = ReflectionUtils.GetAttribute<T>(o.GetCustomAttributeProvider(), true);
				if (attribute != null)
				{
					return attribute;
				}
			}
			return default(T);
		}

		// Token: 0x060008AA RID: 2218 RVA: 0x0001FBD8 File Offset: 0x0001DDD8
		private static T GetAttribute<T>(MemberInfo memberInfo) where T : Attribute
		{
			Type associatedMetadataType = JsonTypeReflector.GetAssociatedMetadataType(memberInfo.DeclaringType);
			T attribute;
			if (associatedMetadataType != null)
			{
				MemberInfo memberInfoFromType = ReflectionUtils.GetMemberInfoFromType(associatedMetadataType, memberInfo);
				if (memberInfoFromType != null)
				{
					attribute = ReflectionUtils.GetAttribute<T>(memberInfoFromType, true);
					if (attribute != null)
					{
						return attribute;
					}
				}
			}
			attribute = ReflectionUtils.GetAttribute<T>(memberInfo.GetCustomAttributeProvider(), true);
			if (attribute != null)
			{
				return attribute;
			}
			if (memberInfo.DeclaringType != null)
			{
				foreach (Type targetType in memberInfo.DeclaringType.GetInterfaces())
				{
					MemberInfo memberInfoFromType2 = ReflectionUtils.GetMemberInfoFromType(targetType, memberInfo);
					if (memberInfoFromType2 != null)
					{
						attribute = ReflectionUtils.GetAttribute<T>(memberInfoFromType2.GetCustomAttributeProvider(), true);
						if (attribute != null)
						{
							return attribute;
						}
					}
				}
			}
			return default(T);
		}

		// Token: 0x060008AB RID: 2219 RVA: 0x0001FCA4 File Offset: 0x0001DEA4
		public static T GetAttribute<T>(ICustomAttributeProvider attributeProvider) where T : Attribute
		{
			Type type = attributeProvider as Type;
			if (type != null)
			{
				return JsonTypeReflector.GetAttribute<T>(type);
			}
			MemberInfo memberInfo = attributeProvider as MemberInfo;
			if (memberInfo != null)
			{
				return JsonTypeReflector.GetAttribute<T>(memberInfo);
			}
			return ReflectionUtils.GetAttribute<T>(attributeProvider, true);
		}

		// Token: 0x170001CF RID: 463
		// (get) Token: 0x060008AC RID: 2220 RVA: 0x0001FCEC File Offset: 0x0001DEEC
		public static bool DynamicCodeGeneration
		{
			[SecuritySafeCritical]
			get
			{
				if (JsonTypeReflector._dynamicCodeGeneration == null)
				{
					try
					{
						new ReflectionPermission(ReflectionPermissionFlag.MemberAccess).Demand();
						new ReflectionPermission(ReflectionPermissionFlag.RestrictedMemberAccess).Demand();
						new SecurityPermission(SecurityPermissionFlag.SkipVerification).Demand();
						new SecurityPermission(SecurityPermissionFlag.UnmanagedCode).Demand();
						new SecurityPermission(PermissionState.Unrestricted).Demand();
						JsonTypeReflector._dynamicCodeGeneration = new bool?(true);
					}
					catch (Exception)
					{
						JsonTypeReflector._dynamicCodeGeneration = new bool?(false);
					}
				}
				return JsonTypeReflector._dynamicCodeGeneration.Value;
			}
		}

		// Token: 0x170001D0 RID: 464
		// (get) Token: 0x060008AD RID: 2221 RVA: 0x0001FD74 File Offset: 0x0001DF74
		public static bool FullyTrusted
		{
			get
			{
				if (JsonTypeReflector._fullyTrusted == null)
				{
					AppDomain currentDomain = AppDomain.CurrentDomain;
					JsonTypeReflector._fullyTrusted = new bool?(currentDomain.IsHomogenous && currentDomain.IsFullyTrusted);
				}
				return JsonTypeReflector._fullyTrusted.Value;
			}
		}

		// Token: 0x170001D1 RID: 465
		// (get) Token: 0x060008AE RID: 2222 RVA: 0x0001FDB8 File Offset: 0x0001DFB8
		public static ReflectionDelegateFactory ReflectionDelegateFactory
		{
			get
			{
				if (JsonTypeReflector.DynamicCodeGeneration)
				{
					return DynamicReflectionDelegateFactory.Instance;
				}
				return LateBoundReflectionDelegateFactory.Instance;
			}
		}

		// Token: 0x040002BF RID: 703
		public const string IdPropertyName = "$id";

		// Token: 0x040002C0 RID: 704
		public const string RefPropertyName = "$ref";

		// Token: 0x040002C1 RID: 705
		public const string TypePropertyName = "$type";

		// Token: 0x040002C2 RID: 706
		public const string ValuePropertyName = "$value";

		// Token: 0x040002C3 RID: 707
		public const string ArrayValuesPropertyName = "$values";

		// Token: 0x040002C4 RID: 708
		public const string ShouldSerializePrefix = "ShouldSerialize";

		// Token: 0x040002C5 RID: 709
		public const string SpecifiedPostfix = "Specified";

		// Token: 0x040002C6 RID: 710
		private const string MetadataTypeAttributeTypeName = "System.ComponentModel.DataAnnotations.MetadataTypeAttribute, System.ComponentModel.DataAnnotations, Version=3.5.0.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35";

		// Token: 0x040002C7 RID: 711
		private static readonly ThreadSafeStore<ICustomAttributeProvider, Type> JsonConverterTypeCache = new ThreadSafeStore<ICustomAttributeProvider, Type>(new Func<ICustomAttributeProvider, Type>(JsonTypeReflector.GetJsonConverterTypeFromAttribute));

		// Token: 0x040002C8 RID: 712
		private static readonly ThreadSafeStore<Type, Type> AssociatedMetadataTypesCache = new ThreadSafeStore<Type, Type>(new Func<Type, Type>(JsonTypeReflector.GetAssociateMetadataTypeFromAttribute));

		// Token: 0x040002C9 RID: 713
		private static Type _cachedMetadataTypeAttributeType;

		// Token: 0x040002CA RID: 714
		private static bool? _dynamicCodeGeneration;

		// Token: 0x040002CB RID: 715
		private static bool? _fullyTrusted;
	}
}
