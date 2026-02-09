using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.Linq;
using System.Reflection;
using System.Runtime.Serialization;
using Newtonsoft.Json.Converters;
using Newtonsoft.Json.Linq;
using Newtonsoft.Json.Utilities;

namespace Newtonsoft.Json.Serialization
{
	// Token: 0x0200004C RID: 76
	public class DefaultContractResolver : IContractResolver
	{
		// Token: 0x170000AD RID: 173
		// (get) Token: 0x0600040F RID: 1039 RVA: 0x000102C0 File Offset: 0x0000E4C0
		// (set) Token: 0x06000410 RID: 1040 RVA: 0x000102C8 File Offset: 0x0000E4C8
		public BindingFlags DefaultMembersSearchFlags { get; set; }

		// Token: 0x06000411 RID: 1041 RVA: 0x000102D4 File Offset: 0x0000E4D4
		public DefaultContractResolver()
		{
			this.DefaultMembersSearchFlags = (BindingFlags.Instance | BindingFlags.Public);
			this._typeContractCache = new ThreadSafeStore<Type, JsonContract>(new System.Func<Type, JsonContract>(this.CreateContract));
		}

		// Token: 0x06000412 RID: 1042 RVA: 0x000102FC File Offset: 0x0000E4FC
		public virtual JsonContract ResolveContract(Type type)
		{
			if (type == null)
			{
				throw new ArgumentNullException("type");
			}
			return this._typeContractCache.Get(type);
		}

		// Token: 0x06000413 RID: 1043 RVA: 0x0001031C File Offset: 0x0000E51C
		protected virtual List<MemberInfo> GetSerializableMembers(Type objectType)
		{
			List<MemberInfo> list = (from m in ReflectionUtils.GetFieldsAndProperties(objectType, this.DefaultMembersSearchFlags)
			where !ReflectionUtils.IsIndexedProperty(m)
			select m).ToList<MemberInfo>();
			List<MemberInfo> list2 = (from m in ReflectionUtils.GetFieldsAndProperties(objectType, BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic)
			where !ReflectionUtils.IsIndexedProperty(m)
			select m).ToList<MemberInfo>();
			List<MemberInfo> list3 = new List<MemberInfo>();
			foreach (MemberInfo memberInfo in list2)
			{
				if (list.Contains(memberInfo))
				{
					list3.Add(memberInfo);
				}
				else if (JsonTypeReflector.GetAttribute<JsonPropertyAttribute>(memberInfo) != null)
				{
					list3.Add(memberInfo);
				}
			}
			return list3;
		}

		// Token: 0x06000414 RID: 1044 RVA: 0x0001040C File Offset: 0x0000E60C
		protected virtual JsonObjectContract CreateObjectContract(Type objectType)
		{
			JsonObjectContract jsonObjectContract = new JsonObjectContract(objectType);
			this.InitializeContract(jsonObjectContract);
			jsonObjectContract.MemberSerialization = JsonTypeReflector.GetObjectMemberSerialization(objectType);
			jsonObjectContract.Properties.AddRange(this.CreateProperties(jsonObjectContract));
			if (jsonObjectContract.DefaultCreator == null || jsonObjectContract.DefaultCreatorNonPublic)
			{
				jsonObjectContract.ParametrizedConstructor = this.GetParametrizedConstructor(objectType);
			}
			return jsonObjectContract;
		}

		// Token: 0x06000415 RID: 1045 RVA: 0x00010470 File Offset: 0x0000E670
		private ConstructorInfo GetParametrizedConstructor(Type objectType)
		{
			ConstructorInfo[] constructors = objectType.GetConstructors(BindingFlags.Instance | BindingFlags.Public);
			if (constructors.Length == 1)
			{
				return constructors[0];
			}
			return null;
		}

		// Token: 0x06000416 RID: 1046 RVA: 0x0001049C File Offset: 0x0000E69C
		protected virtual JsonConverter ResolveContractConverter(Type objectType)
		{
			JsonConverter jsonConverter = JsonTypeReflector.GetJsonConverter(objectType, objectType);
			if (jsonConverter != null)
			{
				return jsonConverter;
			}
			JsonSerializer.HasMatchingConverter(DefaultContractResolver.BuiltInConverters, objectType, out jsonConverter);
			return jsonConverter;
		}

		// Token: 0x06000417 RID: 1047 RVA: 0x000104CC File Offset: 0x0000E6CC
		private void InitializeContract(JsonContract contract)
		{
			JsonContainerAttribute jsonContainerAttribute = JsonTypeReflector.GetJsonContainerAttribute(contract.UnderlyingType);
			if (jsonContainerAttribute != null)
			{
				contract.IsReference = jsonContainerAttribute._isReference;
			}
			contract.Converter = this.ResolveContractConverter(contract.UnderlyingType);
			if (ReflectionUtils.HasDefaultConstructor(contract.CreatedType, true) || contract.CreatedType.IsValueType)
			{
				contract.DefaultCreator = LateBoundDelegateFactory.CreateDefaultConstructor(contract.CreatedType);
				contract.DefaultCreatorNonPublic = (!contract.CreatedType.IsValueType && ReflectionUtils.GetDefaultConstructor(contract.CreatedType) == null);
			}
			foreach (MethodInfo methodInfo in contract.UnderlyingType.GetMethods(BindingFlags.DeclaredOnly | BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic))
			{
				if (!methodInfo.ContainsGenericParameters)
				{
					Type type = null;
					ParameterInfo[] parameters = methodInfo.GetParameters();
					if (DefaultContractResolver.IsValidCallback(methodInfo, parameters, typeof(OnErrorAttribute), contract.OnError, ref type))
					{
						contract.OnError = methodInfo;
					}
				}
			}
		}

		// Token: 0x06000418 RID: 1048 RVA: 0x000105CC File Offset: 0x0000E7CC
		protected virtual JsonDictionaryContract CreateDictionaryContract(Type objectType)
		{
			JsonDictionaryContract jsonDictionaryContract = new JsonDictionaryContract(objectType);
			this.InitializeContract(jsonDictionaryContract);
			return jsonDictionaryContract;
		}

		// Token: 0x06000419 RID: 1049 RVA: 0x000105EC File Offset: 0x0000E7EC
		protected virtual JsonArrayContract CreateArrayContract(Type objectType)
		{
			JsonArrayContract jsonArrayContract = new JsonArrayContract(objectType);
			this.InitializeContract(jsonArrayContract);
			return jsonArrayContract;
		}

		// Token: 0x0600041A RID: 1050 RVA: 0x0001060C File Offset: 0x0000E80C
		protected virtual JsonPrimitiveContract CreatePrimitiveContract(Type objectType)
		{
			JsonPrimitiveContract jsonPrimitiveContract = new JsonPrimitiveContract(objectType);
			this.InitializeContract(jsonPrimitiveContract);
			return jsonPrimitiveContract;
		}

		// Token: 0x0600041B RID: 1051 RVA: 0x0001062C File Offset: 0x0000E82C
		protected virtual JsonLinqContract CreateLinqContract(Type objectType)
		{
			JsonLinqContract jsonLinqContract = new JsonLinqContract(objectType);
			this.InitializeContract(jsonLinqContract);
			return jsonLinqContract;
		}

		// Token: 0x0600041C RID: 1052 RVA: 0x0001064C File Offset: 0x0000E84C
		private JsonContract CreateContract(Type objectType)
		{
			if (JsonConvert.IsJsonPrimitiveType(objectType))
			{
				return this.CreatePrimitiveContract(objectType);
			}
			if (JsonTypeReflector.GetJsonObjectAttribute(objectType) != null)
			{
				return this.CreateObjectContract(objectType);
			}
			if (objectType.IsSubclassOf(typeof(JToken)))
			{
				return this.CreateLinqContract(objectType);
			}
			if (CollectionUtils.IsDictionaryType(objectType))
			{
				return this.CreateDictionaryContract(objectType);
			}
			if (typeof(IEnumerable).IsAssignableFrom(objectType))
			{
				return this.CreateArrayContract(objectType);
			}
			return this.CreateObjectContract(objectType);
		}

		// Token: 0x0600041D RID: 1053 RVA: 0x000106D8 File Offset: 0x0000E8D8
		private static bool IsValidCallback(MethodInfo method, ParameterInfo[] parameters, Type attributeType, MethodInfo currentCallback, ref Type prevAttributeType)
		{
			if (!method.IsDefined(attributeType, false))
			{
				return false;
			}
			if (currentCallback != null)
			{
				throw new Exception("Invalid attribute. Both '{0}' and '{1}' in type '{2}' have '{3}'.".FormatWith(CultureInfo.InvariantCulture, new object[]
				{
					method,
					currentCallback,
					DefaultContractResolver.GetClrTypeFullName(method.DeclaringType),
					attributeType
				}));
			}
			if (prevAttributeType != null)
			{
				throw new Exception("Invalid Callback. Method '{3}' in type '{2}' has both '{0}' and '{1}'.".FormatWith(CultureInfo.InvariantCulture, new object[]
				{
					prevAttributeType,
					attributeType,
					DefaultContractResolver.GetClrTypeFullName(method.DeclaringType),
					method
				}));
			}
			if (method.IsVirtual)
			{
				throw new Exception("Virtual Method '{0}' of type '{1}' cannot be marked with '{2}' attribute.".FormatWith(CultureInfo.InvariantCulture, new object[]
				{
					method,
					DefaultContractResolver.GetClrTypeFullName(method.DeclaringType),
					attributeType
				}));
			}
			if (method.ReturnType != typeof(void))
			{
				throw new Exception("Serialization Callback '{1}' in type '{0}' must return void.".FormatWith(CultureInfo.InvariantCulture, new object[]
				{
					DefaultContractResolver.GetClrTypeFullName(method.DeclaringType),
					method
				}));
			}
			if (attributeType == typeof(OnErrorAttribute))
			{
				if (parameters == null || parameters.Length != 2 || parameters[0].ParameterType != typeof(StreamingContext) || parameters[1].ParameterType != typeof(ErrorContext))
				{
					throw new Exception("Serialization Error Callback '{1}' in type '{0}' must have two parameters of type '{2}' and '{3}'.".FormatWith(CultureInfo.InvariantCulture, new object[]
					{
						DefaultContractResolver.GetClrTypeFullName(method.DeclaringType),
						method,
						typeof(StreamingContext),
						typeof(ErrorContext)
					}));
				}
			}
			else if (parameters == null || parameters.Length != 1 || parameters[0].ParameterType != typeof(StreamingContext))
			{
				throw new Exception("Serialization Callback '{1}' in type '{0}' must have a single parameter of type '{2}'.".FormatWith(CultureInfo.InvariantCulture, new object[]
				{
					DefaultContractResolver.GetClrTypeFullName(method.DeclaringType),
					method,
					typeof(StreamingContext)
				}));
			}
			prevAttributeType = attributeType;
			return true;
		}

		// Token: 0x0600041E RID: 1054 RVA: 0x0001095C File Offset: 0x0000EB5C
		internal static string GetClrTypeFullName(Type type)
		{
			if (type.IsGenericTypeDefinition || !type.ContainsGenericParameters)
			{
				return type.FullName;
			}
			return string.Format(CultureInfo.InvariantCulture, "{0}.{1}", new object[]
			{
				type.Namespace,
				type.Name
			});
		}

		// Token: 0x0600041F RID: 1055 RVA: 0x000109BC File Offset: 0x0000EBBC
		protected virtual IList<JsonProperty> CreateProperties(JsonObjectContract contract)
		{
			List<MemberInfo> serializableMembers = this.GetSerializableMembers(contract.UnderlyingType);
			if (serializableMembers == null)
			{
				throw new JsonSerializationException("Null collection of seralizable members returned.");
			}
			JsonPropertyCollection jsonPropertyCollection = new JsonPropertyCollection(contract);
			foreach (MemberInfo member in serializableMembers)
			{
				JsonProperty jsonProperty = this.CreateProperty(contract, member);
				if (jsonProperty != null)
				{
					jsonPropertyCollection.AddProperty(jsonProperty);
				}
			}
			return jsonPropertyCollection;
		}

		// Token: 0x06000420 RID: 1056 RVA: 0x00010A48 File Offset: 0x0000EC48
		protected virtual IValueProvider CreateMemberValueProvider(MemberInfo member)
		{
			return new DynamicValueProvider(member);
		}

		// Token: 0x06000421 RID: 1057 RVA: 0x00010A50 File Offset: 0x0000EC50
		protected virtual JsonProperty CreateProperty(JsonObjectContract contract, MemberInfo member)
		{
			JsonProperty jsonProperty = new JsonProperty();
			jsonProperty.PropertyType = ReflectionUtils.GetMemberUnderlyingType(member);
			jsonProperty.ValueProvider = this.CreateMemberValueProvider(member);
			jsonProperty.Converter = JsonTypeReflector.GetJsonConverter(member, jsonProperty.PropertyType);
			JsonPropertyAttribute attribute = JsonTypeReflector.GetAttribute<JsonPropertyAttribute>(member);
			bool flag = JsonTypeReflector.GetAttribute<JsonIgnoreAttribute>(member) != null;
			string propertyName;
			if (attribute != null && attribute.PropertyName != null)
			{
				propertyName = attribute.PropertyName;
			}
			else
			{
				propertyName = member.Name;
			}
			jsonProperty.PropertyName = this.ResolvePropertyName(propertyName);
			if (attribute != null)
			{
				jsonProperty.Required = attribute.Required;
			}
			else
			{
				jsonProperty.Required = Required.Default;
			}
			jsonProperty.Ignored = (flag || (contract.MemberSerialization == MemberSerialization.OptIn && attribute == null));
			jsonProperty.Readable = ReflectionUtils.CanReadMemberValue(member);
			jsonProperty.Writable = ReflectionUtils.CanSetMemberValue(member);
			jsonProperty.MemberConverter = JsonTypeReflector.GetJsonConverter(member, ReflectionUtils.GetMemberUnderlyingType(member));
			DefaultValueAttribute attribute2 = JsonTypeReflector.GetAttribute<DefaultValueAttribute>(member);
			jsonProperty.DefaultValue = ((attribute2 != null) ? attribute2.Value : null);
			jsonProperty.NullValueHandling = ((attribute != null) ? attribute._nullValueHandling : null);
			jsonProperty.DefaultValueHandling = ((attribute != null) ? attribute._defaultValueHandling : null);
			jsonProperty.ReferenceLoopHandling = ((attribute != null) ? attribute._referenceLoopHandling : null);
			jsonProperty.ObjectCreationHandling = ((attribute != null) ? attribute._objectCreationHandling : null);
			jsonProperty.IsReference = ((attribute != null) ? attribute._isReference : null);
			return jsonProperty;
		}

		// Token: 0x06000422 RID: 1058 RVA: 0x00010C10 File Offset: 0x0000EE10
		protected virtual string ResolvePropertyName(string propertyName)
		{
			return propertyName;
		}

		// Token: 0x0400010A RID: 266
		internal static readonly IContractResolver Instance = new DefaultContractResolver();

		// Token: 0x0400010B RID: 267
		private static readonly IList<JsonConverter> BuiltInConverters = new List<JsonConverter>
		{
			new BinaryConverter(),
			new DataSetConverter(),
			new DataTableConverter()
		};

		// Token: 0x0400010C RID: 268
		private readonly ThreadSafeStore<Type, JsonContract> _typeContractCache;
	}
}
