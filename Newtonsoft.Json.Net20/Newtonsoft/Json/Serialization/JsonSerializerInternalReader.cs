using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Globalization;
using System.Linq;
using System.Reflection;
using Newtonsoft.Json.Linq;
using Newtonsoft.Json.Utilities;

namespace Newtonsoft.Json.Serialization
{
	// Token: 0x02000064 RID: 100
	internal class JsonSerializerInternalReader : JsonSerializerInternalBase
	{
		// Token: 0x060004FF RID: 1279 RVA: 0x00013414 File Offset: 0x00011614
		public JsonSerializerInternalReader(JsonSerializer serializer) : base(serializer)
		{
		}

		// Token: 0x06000500 RID: 1280 RVA: 0x00013420 File Offset: 0x00011620
		public void Populate(JsonReader reader, object target)
		{
			ValidationUtils.ArgumentNotNull(target, "target");
			Type type = target.GetType();
			JsonContract jsonContract = base.Serializer.ContractResolver.ResolveContract(type);
			if (reader.TokenType == JsonToken.None)
			{
				reader.Read();
			}
			if (reader.TokenType == JsonToken.StartArray)
			{
				if (jsonContract is JsonArrayContract)
				{
					this.PopulateList(CollectionUtils.CreateCollectionWrapper(target), reader, null, (JsonArrayContract)jsonContract);
					return;
				}
				throw new JsonSerializationException("Cannot populate JSON array onto type '{0}'.".FormatWith(CultureInfo.InvariantCulture, new object[]
				{
					type
				}));
			}
			else
			{
				if (reader.TokenType != JsonToken.StartObject)
				{
					throw new JsonSerializationException("Unexpected initial token '{0}' when populating object. Expected JSON object or array.".FormatWith(CultureInfo.InvariantCulture, new object[]
					{
						reader.TokenType
					}));
				}
				this.CheckedRead(reader);
				string id = null;
				if (reader.TokenType == JsonToken.PropertyName && string.Equals(reader.Value.ToString(), "$id", StringComparison.Ordinal))
				{
					this.CheckedRead(reader);
					id = reader.Value.ToString();
					this.CheckedRead(reader);
				}
				if (jsonContract is JsonDictionaryContract)
				{
					this.PopulateDictionary(CollectionUtils.CreateDictionaryWrapper(target), reader, (JsonDictionaryContract)jsonContract, id);
					return;
				}
				if (jsonContract is JsonObjectContract)
				{
					this.PopulateObject(target, reader, (JsonObjectContract)jsonContract, id);
					return;
				}
				throw new JsonSerializationException("Cannot populate JSON object onto type '{0}'.".FormatWith(CultureInfo.InvariantCulture, new object[]
				{
					type
				}));
			}
		}

		// Token: 0x06000501 RID: 1281 RVA: 0x000135A8 File Offset: 0x000117A8
		private JsonContract GetContractSafe(Type type)
		{
			if (type == null)
			{
				return null;
			}
			return base.Serializer.ContractResolver.ResolveContract(type);
		}

		// Token: 0x06000502 RID: 1282 RVA: 0x000135C4 File Offset: 0x000117C4
		private JsonContract GetContractSafe(Type type, object value)
		{
			if (value == null)
			{
				return this.GetContractSafe(type);
			}
			return base.Serializer.ContractResolver.ResolveContract(value.GetType());
		}

		// Token: 0x06000503 RID: 1283 RVA: 0x000135FC File Offset: 0x000117FC
		public object Deserialize(JsonReader reader, Type objectType)
		{
			if (reader == null)
			{
				throw new ArgumentNullException("reader");
			}
			if (reader.TokenType == JsonToken.None && !reader.Read())
			{
				return null;
			}
			return this.CreateValue(reader, objectType, this.GetContractSafe(objectType), null, null);
		}

		// Token: 0x06000504 RID: 1284 RVA: 0x00013648 File Offset: 0x00011848
		private JsonSerializerProxy GetInternalSerializer()
		{
			if (this._internalSerializer == null)
			{
				this._internalSerializer = new JsonSerializerProxy(this);
			}
			return this._internalSerializer;
		}

		// Token: 0x06000505 RID: 1285 RVA: 0x00013668 File Offset: 0x00011868
		private JToken CreateJToken(JsonReader reader, JsonContract contract)
		{
			ValidationUtils.ArgumentNotNull(reader, "reader");
			if (contract != null && contract.UnderlyingType == typeof(JRaw))
			{
				return JRaw.Create(reader);
			}
			JToken token;
			using (JTokenWriter jtokenWriter = new JTokenWriter())
			{
				jtokenWriter.WriteToken(reader);
				token = jtokenWriter.Token;
			}
			return token;
		}

		// Token: 0x06000506 RID: 1286 RVA: 0x000136DC File Offset: 0x000118DC
		private JToken CreateJObject(JsonReader reader)
		{
			ValidationUtils.ArgumentNotNull(reader, "reader");
			JToken token;
			using (JTokenWriter jtokenWriter = new JTokenWriter())
			{
				jtokenWriter.WriteStartObject();
				if (reader.TokenType == JsonToken.PropertyName)
				{
					jtokenWriter.WriteToken(reader, reader.Depth - 1);
				}
				else
				{
					jtokenWriter.WriteEndObject();
				}
				token = jtokenWriter.Token;
			}
			return token;
		}

		// Token: 0x06000507 RID: 1287 RVA: 0x00013750 File Offset: 0x00011950
		private object CreateValue(JsonReader reader, Type objectType, JsonContract contract, object existingValue, JsonConverter memberConverter)
		{
			if (memberConverter != null)
			{
				return memberConverter.ReadJson(reader, objectType, this.GetInternalSerializer());
			}
			if (contract != null && contract.Converter != null)
			{
				return contract.Converter.ReadJson(reader, objectType, this.GetInternalSerializer());
			}
			JsonConverter jsonConverter;
			if (objectType != null && base.Serializer.HasMatchingConverter(objectType, out jsonConverter))
			{
				return jsonConverter.ReadJson(reader, objectType, this.GetInternalSerializer());
			}
			if (contract is JsonLinqContract)
			{
				return this.CreateJToken(reader, contract);
			}
			for (;;)
			{
				switch (reader.TokenType)
				{
				case JsonToken.StartObject:
					goto IL_D0;
				case JsonToken.StartArray:
					goto IL_DC;
				case JsonToken.StartConstructor:
				case JsonToken.EndConstructor:
					goto IL_12D;
				case JsonToken.Comment:
					if (!reader.Read())
					{
						goto Block_12;
					}
					continue;
				case JsonToken.Raw:
					goto IL_15F;
				case JsonToken.Integer:
				case JsonToken.Float:
				case JsonToken.Boolean:
				case JsonToken.Date:
				case JsonToken.Bytes:
					goto IL_E9;
				case JsonToken.String:
					goto IL_F7;
				case JsonToken.Null:
				case JsonToken.Undefined:
					goto IL_13B;
				}
				break;
			}
			goto IL_170;
			IL_D0:
			return this.CreateObject(reader, objectType, contract, existingValue);
			IL_DC:
			return this.CreateList(reader, objectType, contract, existingValue, null);
			IL_E9:
			return this.EnsureType(reader.Value, objectType);
			IL_F7:
			if (string.IsNullOrEmpty((string)reader.Value) && objectType != null && ReflectionUtils.IsNullableType(objectType))
			{
				return null;
			}
			return this.EnsureType(reader.Value, objectType);
			IL_12D:
			return reader.Value.ToString();
			IL_13B:
			if (objectType == typeof(DBNull))
			{
				return DBNull.Value;
			}
			return this.EnsureType(reader.Value, objectType);
			IL_15F:
			return new JRaw((string)reader.Value);
			IL_170:
			throw new JsonSerializationException("Unexpected token while deserializing object: " + reader.TokenType);
			Block_12:
			throw new JsonSerializationException("Unexpected end when deserializing object.");
		}

		// Token: 0x06000508 RID: 1288 RVA: 0x00013904 File Offset: 0x00011B04
		private object CreateObject(JsonReader reader, Type objectType, JsonContract contract, object existingValue)
		{
			this.CheckedRead(reader);
			string text = null;
			if (reader.TokenType == JsonToken.PropertyName)
			{
				string text2;
				Type type;
				for (;;)
				{
					string a = reader.Value.ToString();
					if (string.Equals(a, "$ref", StringComparison.Ordinal))
					{
						break;
					}
					bool flag;
					if (string.Equals(a, "$type", StringComparison.Ordinal))
					{
						this.CheckedRead(reader);
						text2 = reader.Value.ToString();
						this.CheckedRead(reader);
						if (base.Serializer.TypeNameHandling != TypeNameHandling.None)
						{
							string typeName;
							string assemblyName;
							ReflectionUtils.SplitFullyQualifiedTypeName(text2, out typeName, out assemblyName);
							try
							{
								type = base.Serializer.Binder.BindToType(assemblyName, typeName);
							}
							catch (Exception innerException)
							{
								throw new JsonSerializationException("Error resolving type specified in JSON '{0}'.".FormatWith(CultureInfo.InvariantCulture, new object[]
								{
									text2
								}), innerException);
							}
							if (type == null)
							{
								goto Block_5;
							}
							if (objectType != null && !objectType.IsAssignableFrom(type))
							{
								goto Block_7;
							}
							objectType = type;
							contract = this.GetContractSafe(type);
						}
						flag = true;
					}
					else if (string.Equals(a, "$id", StringComparison.Ordinal))
					{
						this.CheckedRead(reader);
						text = reader.Value.ToString();
						this.CheckedRead(reader);
						flag = true;
					}
					else
					{
						if (string.Equals(a, "$values", StringComparison.Ordinal))
						{
							goto Block_9;
						}
						flag = false;
					}
					if (!flag || reader.TokenType != JsonToken.PropertyName)
					{
						goto IL_1F7;
					}
				}
				this.CheckedRead(reader);
				string reference = reader.Value.ToString();
				this.CheckedRead(reader);
				return base.Serializer.ReferenceResolver.ResolveReference(reference);
				Block_5:
				throw new JsonSerializationException("Type specified in JSON '{0}' was not resolved.".FormatWith(CultureInfo.InvariantCulture, new object[]
				{
					text2
				}));
				Block_7:
				throw new JsonSerializationException("Type specified in JSON '{0}' is not compatible with '{1}'.".FormatWith(CultureInfo.InvariantCulture, new object[]
				{
					type.AssemblyQualifiedName,
					objectType.AssemblyQualifiedName
				}));
				Block_9:
				this.CheckedRead(reader);
				object result = this.CreateList(reader, objectType, contract, existingValue, text);
				this.CheckedRead(reader);
				return result;
			}
			IL_1F7:
			if (!this.HasDefinedType(objectType))
			{
				return this.CreateJObject(reader);
			}
			if (contract == null)
			{
				throw new JsonSerializationException("Could not resolve type '{0}' to a JsonContract.".FormatWith(CultureInfo.InvariantCulture, new object[]
				{
					objectType
				}));
			}
			if (contract is JsonDictionaryContract)
			{
				if (existingValue == null)
				{
					return this.CreateAndPopulateDictionary(reader, (JsonDictionaryContract)contract, text);
				}
				return this.PopulateDictionary(CollectionUtils.CreateDictionaryWrapper(existingValue), reader, (JsonDictionaryContract)contract, text);
			}
			else
			{
				if (!(contract is JsonObjectContract))
				{
					throw new JsonSerializationException("Cannot deserialize JSON object into type '{0}'.".FormatWith(CultureInfo.InvariantCulture, new object[]
					{
						objectType
					}));
				}
				if (existingValue == null)
				{
					return this.CreateAndPopulateObject(reader, (JsonObjectContract)contract, text);
				}
				return this.PopulateObject(existingValue, reader, (JsonObjectContract)contract, text);
			}
		}

		// Token: 0x06000509 RID: 1289 RVA: 0x00013BEC File Offset: 0x00011DEC
		private JsonArrayContract EnsureArrayContract(Type objectType, JsonContract contract)
		{
			if (contract == null)
			{
				throw new JsonSerializationException("Could not resolve type '{0}' to a JsonContract.".FormatWith(CultureInfo.InvariantCulture, new object[]
				{
					objectType
				}));
			}
			JsonArrayContract jsonArrayContract = contract as JsonArrayContract;
			if (jsonArrayContract == null)
			{
				throw new JsonSerializationException("Cannot deserialize JSON array into type '{0}'.".FormatWith(CultureInfo.InvariantCulture, new object[]
				{
					objectType
				}));
			}
			return jsonArrayContract;
		}

		// Token: 0x0600050A RID: 1290 RVA: 0x00013C5C File Offset: 0x00011E5C
		private void CheckedRead(JsonReader reader)
		{
			if (!reader.Read())
			{
				throw new JsonSerializationException("Unexpected end when deserializing object.");
			}
		}

		// Token: 0x0600050B RID: 1291 RVA: 0x00013C74 File Offset: 0x00011E74
		private object CreateList(JsonReader reader, Type objectType, JsonContract contract, object existingValue, string reference)
		{
			object result;
			if (this.HasDefinedType(objectType))
			{
				JsonArrayContract contract2 = this.EnsureArrayContract(objectType, contract);
				if (existingValue == null)
				{
					result = this.CreateAndPopulateList(reader, reference, contract2);
				}
				else
				{
					result = this.PopulateList(CollectionUtils.CreateCollectionWrapper(existingValue), reader, reference, contract2);
				}
			}
			else
			{
				result = this.CreateJToken(reader, contract);
			}
			return result;
		}

		// Token: 0x0600050C RID: 1292 RVA: 0x00013CD4 File Offset: 0x00011ED4
		private bool HasDefinedType(Type type)
		{
			return type != null && type != typeof(object) && !type.IsSubclassOf(typeof(JToken));
		}

		// Token: 0x0600050D RID: 1293 RVA: 0x00013D04 File Offset: 0x00011F04
		private object EnsureType(object value, Type targetType)
		{
			if (targetType == null)
			{
				return value;
			}
			Type objectType = ReflectionUtils.GetObjectType(value);
			if (objectType != targetType)
			{
				try
				{
					return ConvertUtils.ConvertOrCast(value, CultureInfo.InvariantCulture, targetType);
				}
				catch (Exception innerException)
				{
					throw new JsonSerializationException("Error converting value {0} to type '{1}'.".FormatWith(CultureInfo.InvariantCulture, new object[]
					{
						this.FormatValueForPrint(value),
						targetType
					}), innerException);
				}
				return value;
			}
			return value;
		}

		// Token: 0x0600050E RID: 1294 RVA: 0x00013D84 File Offset: 0x00011F84
		private string FormatValueForPrint(object value)
		{
			if (value == null)
			{
				return "{null}";
			}
			if (value is string)
			{
				return "\"" + value + "\"";
			}
			return value.ToString();
		}

		// Token: 0x0600050F RID: 1295 RVA: 0x00013DB4 File Offset: 0x00011FB4
		private void SetPropertyValue(JsonProperty property, JsonReader reader, object target)
		{
			if (property.Ignored)
			{
				reader.Skip();
				return;
			}
			object obj = null;
			bool flag = false;
			ObjectCreationHandling valueOrDefault = property.ObjectCreationHandling.GetValueOrDefault(base.Serializer.ObjectCreationHandling);
			if ((valueOrDefault == ObjectCreationHandling.Auto || valueOrDefault == ObjectCreationHandling.Reuse) && (reader.TokenType == JsonToken.StartArray || reader.TokenType == JsonToken.StartObject) && property.Readable)
			{
				obj = property.ValueProvider.GetValue(target);
				flag = (obj != null && !property.PropertyType.IsArray && !ReflectionUtils.InheritsGenericDefinition(property.PropertyType, typeof(ReadOnlyCollection<>)));
			}
			if (!property.Writable && !flag)
			{
				reader.Skip();
				return;
			}
			object obj2 = flag ? obj : null;
			object obj3 = this.CreateValue(reader, property.PropertyType, this.GetContractSafe(property.PropertyType, obj2), obj2, property.Converter);
			if ((!flag || obj3 != obj) && this.ShouldSetPropertyValue(property, obj3))
			{
				property.ValueProvider.SetValue(target, obj3);
			}
		}

		// Token: 0x06000510 RID: 1296 RVA: 0x00013EE0 File Offset: 0x000120E0
		private bool ShouldSetPropertyValue(JsonProperty property, object value)
		{
			return (property.NullValueHandling.GetValueOrDefault(base.Serializer.NullValueHandling) != NullValueHandling.Ignore || value != null) && (property.DefaultValueHandling.GetValueOrDefault(base.Serializer.DefaultValueHandling) != DefaultValueHandling.Ignore || !object.Equals(value, property.DefaultValue)) && property.Writable;
		}

		// Token: 0x06000511 RID: 1297 RVA: 0x00013F58 File Offset: 0x00012158
		private object CreateAndPopulateDictionary(JsonReader reader, JsonDictionaryContract contract, string id)
		{
			if (contract.DefaultCreator != null && (!contract.DefaultCreatorNonPublic || base.Serializer.ConstructorHandling == ConstructorHandling.AllowNonPublicDefaultConstructor))
			{
				object dictionary = contract.DefaultCreator();
				IWrappedDictionary wrappedDictionary = contract.CreateWrapper(dictionary);
				this.PopulateDictionary(wrappedDictionary, reader, contract, id);
				return wrappedDictionary.UnderlyingDictionary;
			}
			throw new JsonSerializationException("Unable to find a default constructor to use for type {0}.".FormatWith(CultureInfo.InvariantCulture, new object[]
			{
				contract.UnderlyingType
			}));
		}

		// Token: 0x06000512 RID: 1298 RVA: 0x00013FE4 File Offset: 0x000121E4
		private object PopulateDictionary(IWrappedDictionary dictionary, JsonReader reader, JsonDictionaryContract contract, string id)
		{
			if (id != null)
			{
				base.Serializer.ReferenceResolver.AddReference(id, dictionary.UnderlyingDictionary);
			}
			contract.InvokeOnDeserializing(dictionary.UnderlyingDictionary, base.Serializer.Context);
			int depth = reader.Depth;
			JsonToken tokenType;
			for (;;)
			{
				tokenType = reader.TokenType;
				if (tokenType != JsonToken.PropertyName)
				{
					break;
				}
				object obj = this.EnsureType(reader.Value, contract.DictionaryKeyType);
				this.CheckedRead(reader);
				try
				{
					dictionary[obj] = this.CreateValue(reader, contract.DictionaryValueType, this.GetContractSafe(contract.DictionaryValueType), null, null);
					goto IL_F6;
				}
				catch (Exception ex)
				{
					if (base.IsErrorHandled(dictionary, contract, obj, ex))
					{
						this.HandleError(reader, depth);
						goto IL_F6;
					}
					throw;
				}
				goto IL_BD;
				IL_F6:
				if (!reader.Read())
				{
					goto Block_5;
				}
			}
			if (tokenType != JsonToken.EndObject)
			{
				throw new JsonSerializationException("Unexpected token when deserializing object: " + reader.TokenType);
			}
			IL_BD:
			contract.InvokeOnDeserialized(dictionary.UnderlyingDictionary, base.Serializer.Context);
			return dictionary.UnderlyingDictionary;
			Block_5:
			throw new JsonSerializationException("Unexpected end when deserializing object.");
		}

		// Token: 0x06000513 RID: 1299 RVA: 0x0001410C File Offset: 0x0001230C
		private object CreateAndPopulateList(JsonReader reader, string reference, JsonArrayContract contract)
		{
			return CollectionUtils.CreateAndPopulateList(contract.CreatedType, delegate(IList l, bool isTemporaryListReference)
			{
				if (reference != null && isTemporaryListReference)
				{
					throw new JsonSerializationException("Cannot preserve reference to array or readonly list: {0}".FormatWith(CultureInfo.InvariantCulture, new object[]
					{
						contract.UnderlyingType
					}));
				}
				if (contract.OnSerializing != null && isTemporaryListReference)
				{
					throw new JsonSerializationException("Cannot call OnSerializing on an array or readonly list: {0}".FormatWith(CultureInfo.InvariantCulture, new object[]
					{
						contract.UnderlyingType
					}));
				}
				if (contract.OnError != null && isTemporaryListReference)
				{
					throw new JsonSerializationException("Cannot call OnError on an array or readonly list: {0}".FormatWith(CultureInfo.InvariantCulture, new object[]
					{
						contract.UnderlyingType
					}));
				}
				this.PopulateList(contract.CreateWrapper(l), reader, reference, contract);
			});
		}

		// Token: 0x06000514 RID: 1300 RVA: 0x0001415C File Offset: 0x0001235C
		private object PopulateList(IWrappedCollection wrappedList, JsonReader reader, string reference, JsonArrayContract contract)
		{
			object underlyingCollection = wrappedList.UnderlyingCollection;
			if (reference != null)
			{
				base.Serializer.ReferenceResolver.AddReference(reference, underlyingCollection);
			}
			contract.InvokeOnDeserializing(underlyingCollection, base.Serializer.Context);
			int depth = reader.Depth;
			while (reader.Read())
			{
				JsonToken tokenType = reader.TokenType;
				if (tokenType != JsonToken.Comment)
				{
					if (tokenType == JsonToken.EndArray)
					{
						contract.InvokeOnDeserialized(underlyingCollection, base.Serializer.Context);
						return wrappedList.UnderlyingCollection;
					}
					try
					{
						object value = this.CreateValue(reader, contract.CollectionItemType, this.GetContractSafe(contract.CollectionItemType), null, null);
						wrappedList.Add(value);
					}
					catch (Exception ex)
					{
						if (!base.IsErrorHandled(underlyingCollection, contract, wrappedList.Count, ex))
						{
							throw;
						}
						this.HandleError(reader, depth);
					}
				}
			}
			throw new JsonSerializationException("Unexpected end when deserializing array.");
		}

		// Token: 0x06000515 RID: 1301 RVA: 0x00014258 File Offset: 0x00012458
		private object CreateAndPopulateObject(JsonReader reader, JsonObjectContract contract, string id)
		{
			object obj = null;
			if (contract.UnderlyingType.IsInterface || contract.UnderlyingType.IsAbstract)
			{
				throw new JsonSerializationException("Could not create an instance of type {0}. Type is an interface or abstract class and cannot be instantated.".FormatWith(CultureInfo.InvariantCulture, new object[]
				{
					contract.UnderlyingType
				}));
			}
			if (contract.DefaultCreator != null && (!contract.DefaultCreatorNonPublic || base.Serializer.ConstructorHandling == ConstructorHandling.AllowNonPublicDefaultConstructor))
			{
				obj = contract.DefaultCreator();
			}
			if (obj != null)
			{
				this.PopulateObject(obj, reader, contract, id);
				return obj;
			}
			return this.CreateObjectFromNonDefaultConstructor(reader, contract, id);
		}

		// Token: 0x06000516 RID: 1302 RVA: 0x00014304 File Offset: 0x00012504
		private object CreateObjectFromNonDefaultConstructor(JsonReader reader, JsonObjectContract contract, string id)
		{
			Type underlyingType = contract.UnderlyingType;
			if (contract.ParametrizedConstructor == null)
			{
				throw new JsonSerializationException("Unable to find a constructor to use for type {0}. A class should either have a default constructor or only one constructor with arguments.".FormatWith(CultureInfo.InvariantCulture, new object[]
				{
					underlyingType
				}));
			}
			IDictionary<JsonProperty, object> dictionary = (from p in contract.Properties
			where !p.Ignored
			select p).ToDictionary((JsonProperty kv) => kv, (JsonProperty kv) => null);
			bool flag = false;
			string text;
			for (;;)
			{
				JsonToken tokenType = reader.TokenType;
				if (tokenType != JsonToken.PropertyName)
				{
					if (tokenType != JsonToken.EndObject)
					{
						break;
					}
					flag = true;
				}
				else
				{
					text = reader.Value.ToString();
					if (!reader.Read())
					{
						goto Block_7;
					}
					JsonProperty closestMatchProperty = contract.Properties.GetClosestMatchProperty(text);
					if (closestMatchProperty != null)
					{
						if (!closestMatchProperty.Ignored)
						{
							dictionary[closestMatchProperty] = this.CreateValue(reader, closestMatchProperty.PropertyType, this.GetContractSafe(closestMatchProperty.PropertyType), null, closestMatchProperty.MemberConverter);
						}
					}
					else
					{
						if (base.Serializer.MissingMemberHandling == MissingMemberHandling.Error)
						{
							goto Block_10;
						}
						reader.Skip();
					}
				}
				if (flag || !reader.Read())
				{
					goto IL_1E1;
				}
			}
			throw new JsonSerializationException("Unexpected token when deserializing object: " + reader.TokenType);
			Block_7:
			throw new JsonSerializationException("Unexpected end when setting {0}'s value.".FormatWith(CultureInfo.InvariantCulture, new object[]
			{
				text
			}));
			Block_10:
			throw new JsonSerializationException("Could not find member '{0}' on object of type '{1}'".FormatWith(CultureInfo.InvariantCulture, new object[]
			{
				text,
				underlyingType.Name
			}));
			IL_1E1:
			IDictionary<ParameterInfo, object> dictionary2 = contract.ParametrizedConstructor.GetParameters().ToDictionary((ParameterInfo p) => p, (ParameterInfo p) => null);
			IDictionary<JsonProperty, object> dictionary3 = new Dictionary<JsonProperty, object>();
			foreach (KeyValuePair<JsonProperty, object> item in dictionary)
			{
				ParameterInfo key = dictionary2.ForgivingCaseSensitiveFind((KeyValuePair<ParameterInfo, object> kv) => kv.Key.Name, item.Key.PropertyName).Key;
				if (key != null)
				{
					dictionary2[key] = item.Value;
				}
				else
				{
					dictionary3.Add(item);
				}
			}
			object obj = contract.ParametrizedConstructor.Invoke(dictionary2.Values.ToArray<object>());
			if (id != null)
			{
				base.Serializer.ReferenceResolver.AddReference(id, obj);
			}
			contract.InvokeOnDeserializing(obj, base.Serializer.Context);
			foreach (KeyValuePair<JsonProperty, object> keyValuePair in dictionary3)
			{
				JsonProperty key2 = keyValuePair.Key;
				object value = keyValuePair.Value;
				if (this.ShouldSetPropertyValue(keyValuePair.Key, keyValuePair.Value))
				{
					key2.ValueProvider.SetValue(obj, value);
				}
			}
			contract.InvokeOnDeserialized(obj, base.Serializer.Context);
			return obj;
		}

		// Token: 0x06000517 RID: 1303 RVA: 0x000146C8 File Offset: 0x000128C8
		private object PopulateObject(object newObject, JsonReader reader, JsonObjectContract contract, string id)
		{
			contract.InvokeOnDeserializing(newObject, base.Serializer.Context);
			Dictionary<JsonProperty, JsonSerializerInternalReader.RequiredValue> dictionary = (from m in contract.Properties
			where m.Required != Required.Default
			select m).ToDictionary((JsonProperty m) => m, (JsonProperty m) => JsonSerializerInternalReader.RequiredValue.None);
			if (id != null)
			{
				base.Serializer.ReferenceResolver.AddReference(id, newObject);
			}
			int depth = reader.Depth;
			JsonToken tokenType;
			string text;
			for (;;)
			{
				tokenType = reader.TokenType;
				switch (tokenType)
				{
				case JsonToken.PropertyName:
				{
					text = reader.Value.ToString();
					JsonProperty closestMatchProperty = contract.Properties.GetClosestMatchProperty(text);
					if (closestMatchProperty != null)
					{
						if (closestMatchProperty.PropertyType == typeof(byte[]))
						{
							reader.ReadAsBytes();
						}
						else if (!reader.Read())
						{
							goto Block_10;
						}
						this.SetRequiredProperty(reader, closestMatchProperty, dictionary);
						try
						{
							this.SetPropertyValue(closestMatchProperty, reader, newObject);
							goto IL_2C9;
						}
						catch (Exception ex)
						{
							if (base.IsErrorHandled(newObject, contract, text, ex))
							{
								this.HandleError(reader, depth);
								goto IL_2C9;
							}
							throw;
						}
						goto IL_1D4;
					}
					if (base.Serializer.MissingMemberHandling == MissingMemberHandling.Error)
					{
						goto Block_8;
					}
					reader.Skip();
					goto IL_2C9;
				}
				case JsonToken.Comment:
					goto IL_2C9;
				}
				break;
				IL_2C9:
				if (!reader.Read())
				{
					goto Block_13;
				}
			}
			if (tokenType != JsonToken.EndObject)
			{
				throw new JsonSerializationException("Unexpected token when deserializing object: " + reader.TokenType);
			}
			goto IL_1D4;
			Block_8:
			throw new JsonSerializationException("Could not find member '{0}' on object of type '{1}'".FormatWith(CultureInfo.InvariantCulture, new object[]
			{
				text,
				contract.UnderlyingType.Name
			}));
			Block_10:
			throw new JsonSerializationException("Unexpected end when setting {0}'s value.".FormatWith(CultureInfo.InvariantCulture, new object[]
			{
				text
			}));
			IL_1D4:
			foreach (KeyValuePair<JsonProperty, JsonSerializerInternalReader.RequiredValue> keyValuePair in dictionary)
			{
				if (keyValuePair.Value == JsonSerializerInternalReader.RequiredValue.None)
				{
					throw new JsonSerializationException("Required property '{0}' not found in JSON.".FormatWith(CultureInfo.InvariantCulture, new object[]
					{
						keyValuePair.Key.PropertyName
					}));
				}
				if (keyValuePair.Key.Required == Required.Always && keyValuePair.Value == JsonSerializerInternalReader.RequiredValue.Null)
				{
					throw new JsonSerializationException("Required property '{0}' expects a value but got null.".FormatWith(CultureInfo.InvariantCulture, new object[]
					{
						keyValuePair.Key.PropertyName
					}));
				}
			}
			contract.InvokeOnDeserialized(newObject, base.Serializer.Context);
			return newObject;
			Block_13:
			throw new JsonSerializationException("Unexpected end when deserializing object.");
		}

		// Token: 0x06000518 RID: 1304 RVA: 0x000149D0 File Offset: 0x00012BD0
		private void SetRequiredProperty(JsonReader reader, JsonProperty property, Dictionary<JsonProperty, JsonSerializerInternalReader.RequiredValue> requiredProperties)
		{
			if (property != null)
			{
				requiredProperties[property] = ((reader.TokenType == JsonToken.Null || reader.TokenType == JsonToken.Undefined) ? JsonSerializerInternalReader.RequiredValue.Null : JsonSerializerInternalReader.RequiredValue.Value);
			}
		}

		// Token: 0x06000519 RID: 1305 RVA: 0x00014A10 File Offset: 0x00012C10
		private void HandleError(JsonReader reader, int initialDepth)
		{
			base.ClearErrorContext();
			reader.Skip();
			while (reader.Depth > initialDepth + 1)
			{
				reader.Read();
			}
		}

		// Token: 0x0400019D RID: 413
		private JsonSerializerProxy _internalSerializer;

		// Token: 0x020000B6 RID: 182
		internal enum RequiredValue
		{
			// Token: 0x04000287 RID: 647
			None,
			// Token: 0x04000288 RID: 648
			Null,
			// Token: 0x04000289 RID: 649
			Value
		}
	}
}
