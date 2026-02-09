using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.Linq;
using Newtonsoft.Json.Linq;
using Newtonsoft.Json.Utilities;

namespace Newtonsoft.Json.Serialization
{
	// Token: 0x02000065 RID: 101
	internal class JsonSerializerInternalWriter : JsonSerializerInternalBase
	{
		// Token: 0x170000F6 RID: 246
		// (get) Token: 0x06000523 RID: 1315 RVA: 0x00014A7C File Offset: 0x00012C7C
		private List<object> SerializeStack
		{
			get
			{
				if (this._serializeStack == null)
				{
					this._serializeStack = new List<object>();
				}
				return this._serializeStack;
			}
		}

		// Token: 0x06000524 RID: 1316 RVA: 0x00014A9C File Offset: 0x00012C9C
		public JsonSerializerInternalWriter(JsonSerializer serializer) : base(serializer)
		{
		}

		// Token: 0x06000525 RID: 1317 RVA: 0x00014AA8 File Offset: 0x00012CA8
		public void Serialize(JsonWriter jsonWriter, object value)
		{
			if (jsonWriter == null)
			{
				throw new ArgumentNullException("jsonWriter");
			}
			this.SerializeValue(jsonWriter, value, null, this.GetContractSafe(value));
		}

		// Token: 0x06000526 RID: 1318 RVA: 0x00014ACC File Offset: 0x00012CCC
		private JsonSerializerProxy GetInternalSerializer()
		{
			if (this._internalSerializer == null)
			{
				this._internalSerializer = new JsonSerializerProxy(this);
			}
			return this._internalSerializer;
		}

		// Token: 0x06000527 RID: 1319 RVA: 0x00014AEC File Offset: 0x00012CEC
		private JsonContract GetContractSafe(object value)
		{
			if (value == null)
			{
				return null;
			}
			return base.Serializer.ContractResolver.ResolveContract(value.GetType());
		}

		// Token: 0x06000528 RID: 1320 RVA: 0x00014B1C File Offset: 0x00012D1C
		private void SerializeValue(JsonWriter writer, object value, JsonConverter memberConverter, JsonContract contract)
		{
			JsonConverter jsonConverter = memberConverter;
			if (value == null)
			{
				writer.WriteNull();
				return;
			}
			if (jsonConverter != null || (jsonConverter = contract.Converter) != null || base.Serializer.HasMatchingConverter(contract.UnderlyingType, out jsonConverter))
			{
				this.SerializeConvertable(writer, jsonConverter, value, contract);
				return;
			}
			if (contract is JsonPrimitiveContract)
			{
				writer.WriteValue(value);
				return;
			}
			if (value is JToken)
			{
				((JToken)value).WriteTo(writer, (base.Serializer.Converters != null) ? base.Serializer.Converters.ToArray<JsonConverter>() : null);
				return;
			}
			if (contract is JsonObjectContract)
			{
				this.SerializeObject(writer, value, (JsonObjectContract)contract);
				return;
			}
			if (contract is JsonDictionaryContract)
			{
				this.SerializeDictionary(writer, (IDictionary)value, (JsonDictionaryContract)contract);
				return;
			}
			if (!(contract is JsonArrayContract))
			{
				return;
			}
			if (value is IList)
			{
				this.SerializeList(writer, (IList)value, (JsonArrayContract)contract);
				return;
			}
			if (value is IEnumerable)
			{
				this.SerializeEnumerable(writer, (IEnumerable)value, (JsonArrayContract)contract);
				return;
			}
			throw new Exception("Cannot serialize '{0}' into a JSON array. Type does not implement IEnumerable.".FormatWith(CultureInfo.InvariantCulture, new object[]
			{
				value.GetType()
			}));
		}

		// Token: 0x06000529 RID: 1321 RVA: 0x00014C7C File Offset: 0x00012E7C
		private bool ShouldWriteReference(object value, JsonProperty property, JsonContract contract)
		{
			if (value == null)
			{
				return false;
			}
			if (contract is JsonPrimitiveContract)
			{
				return false;
			}
			bool? flag = null;
			if (property != null)
			{
				flag = property.IsReference;
			}
			if (flag == null)
			{
				flag = contract.IsReference;
			}
			if (flag == null)
			{
				if (value is IList)
				{
					flag = new bool?(this.HasFlag(base.Serializer.PreserveReferencesHandling, PreserveReferencesHandling.Arrays));
				}
				else if (value is IDictionary)
				{
					flag = new bool?(this.HasFlag(base.Serializer.PreserveReferencesHandling, PreserveReferencesHandling.Objects));
				}
				else if (value is IEnumerable)
				{
					flag = new bool?(this.HasFlag(base.Serializer.PreserveReferencesHandling, PreserveReferencesHandling.Arrays));
				}
				else
				{
					flag = new bool?(this.HasFlag(base.Serializer.PreserveReferencesHandling, PreserveReferencesHandling.Objects));
				}
			}
			return flag.Value && base.Serializer.ReferenceResolver.IsReferenced(value);
		}

		// Token: 0x0600052A RID: 1322 RVA: 0x00014D8C File Offset: 0x00012F8C
		private void WriteMemberInfoProperty(JsonWriter writer, object memberValue, JsonProperty property, JsonContract contract)
		{
			string propertyName = property.PropertyName;
			JsonConverter memberConverter = property.MemberConverter;
			object defaultValue = property.DefaultValue;
			if (property.NullValueHandling.GetValueOrDefault(base.Serializer.NullValueHandling) == NullValueHandling.Ignore && memberValue == null)
			{
				return;
			}
			if (property.DefaultValueHandling.GetValueOrDefault(base.Serializer.DefaultValueHandling) == DefaultValueHandling.Ignore && object.Equals(memberValue, defaultValue))
			{
				return;
			}
			if (this.ShouldWriteReference(memberValue, property, contract))
			{
				writer.WritePropertyName(propertyName);
				this.WriteReference(writer, memberValue);
				return;
			}
			if (!this.CheckForCircularReference(memberValue, property.ReferenceLoopHandling))
			{
				return;
			}
			writer.WritePropertyName(propertyName);
			this.SerializeValue(writer, memberValue, memberConverter, contract);
		}

		// Token: 0x0600052B RID: 1323 RVA: 0x00014E4C File Offset: 0x0001304C
		private bool CheckForCircularReference(object value, ReferenceLoopHandling? referenceLoopHandling)
		{
			if (this.SerializeStack.IndexOf(value) == -1)
			{
				return true;
			}
			switch (referenceLoopHandling.GetValueOrDefault(base.Serializer.ReferenceLoopHandling))
			{
			case ReferenceLoopHandling.Error:
				throw new JsonSerializationException("Self referencing loop");
			case ReferenceLoopHandling.Ignore:
				return false;
			case ReferenceLoopHandling.Serialize:
				return true;
			default:
				throw new InvalidOperationException("Unexpected ReferenceLoopHandling value: '{0}'".FormatWith(CultureInfo.InvariantCulture, new object[]
				{
					base.Serializer.ReferenceLoopHandling
				}));
			}
		}

		// Token: 0x0600052C RID: 1324 RVA: 0x00014EE0 File Offset: 0x000130E0
		private void WriteReference(JsonWriter writer, object value)
		{
			writer.WriteStartObject();
			writer.WritePropertyName("$ref");
			writer.WriteValue(base.Serializer.ReferenceResolver.GetReference(value));
			writer.WriteEndObject();
		}

		// Token: 0x0600052D RID: 1325 RVA: 0x00014F20 File Offset: 0x00013120
		internal static bool TryConvertToString(object value, Type type, out string s)
		{
			TypeConverter converter = ConvertUtils.GetConverter(type);
			if (converter != null && !(converter is ComponentConverter) && (converter.GetType() != typeof(TypeConverter) || value is Type) && converter.CanConvertTo(typeof(string)))
			{
				s = converter.ConvertToInvariantString(value);
				return true;
			}
			s = null;
			return false;
		}

		// Token: 0x0600052E RID: 1326 RVA: 0x00014F90 File Offset: 0x00013190
		private void SerializeObject(JsonWriter writer, object value, JsonObjectContract contract)
		{
			contract.InvokeOnSerializing(value, base.Serializer.Context);
			string value2;
			if (JsonSerializerInternalWriter.TryConvertToString(value, contract.UnderlyingType, out value2))
			{
				writer.WriteValue(value2);
				contract.InvokeOnSerialized(value, base.Serializer.Context);
				return;
			}
			this.SerializeStack.Add(value);
			writer.WriteStartObject();
			bool flag = contract.IsReference ?? this.HasFlag(base.Serializer.PreserveReferencesHandling, PreserveReferencesHandling.Objects);
			if (flag)
			{
				writer.WritePropertyName("$id");
				writer.WriteValue(base.Serializer.ReferenceResolver.GetReference(value));
			}
			if (this.HasFlag(base.Serializer.TypeNameHandling, TypeNameHandling.Objects))
			{
				this.WriteTypeProperty(writer, contract.UnderlyingType);
			}
			int top = writer.Top;
			foreach (JsonProperty jsonProperty in contract.Properties)
			{
				try
				{
					if (!jsonProperty.Ignored && jsonProperty.Readable)
					{
						object value3 = jsonProperty.ValueProvider.GetValue(value);
						JsonContract contractSafe = this.GetContractSafe(value3);
						this.WriteMemberInfoProperty(writer, value3, jsonProperty, contractSafe);
					}
				}
				catch (Exception ex)
				{
					if (!base.IsErrorHandled(value, contract, jsonProperty.PropertyName, ex))
					{
						throw;
					}
					this.HandleError(writer, top);
				}
			}
			writer.WriteEndObject();
			this.SerializeStack.RemoveAt(this.SerializeStack.Count - 1);
			contract.InvokeOnSerialized(value, base.Serializer.Context);
		}

		// Token: 0x0600052F RID: 1327 RVA: 0x0001516C File Offset: 0x0001336C
		private void WriteTypeProperty(JsonWriter writer, Type type)
		{
			writer.WritePropertyName("$type");
			writer.WriteValue(type.AssemblyQualifiedName);
		}

		// Token: 0x06000530 RID: 1328 RVA: 0x00015188 File Offset: 0x00013388
		private bool HasFlag(PreserveReferencesHandling value, PreserveReferencesHandling flag)
		{
			return (value & flag) == flag;
		}

		// Token: 0x06000531 RID: 1329 RVA: 0x00015190 File Offset: 0x00013390
		private bool HasFlag(TypeNameHandling value, TypeNameHandling flag)
		{
			return (value & flag) == flag;
		}

		// Token: 0x06000532 RID: 1330 RVA: 0x00015198 File Offset: 0x00013398
		private void SerializeConvertable(JsonWriter writer, JsonConverter converter, object value, JsonContract contract)
		{
			if (this.ShouldWriteReference(value, null, contract))
			{
				this.WriteReference(writer, value);
				return;
			}
			if (!this.CheckForCircularReference(value, null))
			{
				return;
			}
			this.SerializeStack.Add(value);
			converter.WriteJson(writer, value, this.GetInternalSerializer());
			this.SerializeStack.RemoveAt(this.SerializeStack.Count - 1);
		}

		// Token: 0x06000533 RID: 1331 RVA: 0x0001520C File Offset: 0x0001340C
		private void SerializeEnumerable(JsonWriter writer, IEnumerable values, JsonArrayContract contract)
		{
			this.SerializeList(writer, values.Cast<object>().ToList<object>(), contract);
		}

		// Token: 0x06000534 RID: 1332 RVA: 0x00015224 File Offset: 0x00013424
		private void SerializeList(JsonWriter writer, IList values, JsonArrayContract contract)
		{
			contract.InvokeOnSerializing(values, base.Serializer.Context);
			this.SerializeStack.Add(values);
			bool flag = contract.IsReference ?? this.HasFlag(base.Serializer.PreserveReferencesHandling, PreserveReferencesHandling.Arrays);
			bool flag2 = this.HasFlag(base.Serializer.TypeNameHandling, TypeNameHandling.Arrays);
			if (flag || flag2)
			{
				writer.WriteStartObject();
				if (flag)
				{
					writer.WritePropertyName("$id");
					writer.WriteValue(base.Serializer.ReferenceResolver.GetReference(values));
				}
				if (flag2)
				{
					this.WriteTypeProperty(writer, values.GetType());
				}
				writer.WritePropertyName("$values");
			}
			writer.WriteStartArray();
			int top = writer.Top;
			for (int i = 0; i < values.Count; i++)
			{
				try
				{
					object value = values[i];
					JsonContract contractSafe = this.GetContractSafe(value);
					if (this.ShouldWriteReference(value, null, contractSafe))
					{
						this.WriteReference(writer, value);
					}
					else if (this.CheckForCircularReference(value, null))
					{
						this.SerializeValue(writer, value, null, contractSafe);
					}
				}
				catch (Exception ex)
				{
					if (!base.IsErrorHandled(values, contract, i, ex))
					{
						throw;
					}
					this.HandleError(writer, top);
				}
			}
			writer.WriteEndArray();
			if (flag || flag2)
			{
				writer.WriteEndObject();
			}
			this.SerializeStack.RemoveAt(this.SerializeStack.Count - 1);
			contract.InvokeOnSerialized(values, base.Serializer.Context);
		}

		// Token: 0x06000535 RID: 1333 RVA: 0x000153F4 File Offset: 0x000135F4
		private void SerializeDictionary(JsonWriter writer, IDictionary values, JsonDictionaryContract contract)
		{
			contract.InvokeOnSerializing(values, base.Serializer.Context);
			this.SerializeStack.Add(values);
			writer.WriteStartObject();
			bool flag = contract.IsReference ?? this.HasFlag(base.Serializer.PreserveReferencesHandling, PreserveReferencesHandling.Objects);
			if (flag)
			{
				writer.WritePropertyName("$id");
				writer.WriteValue(base.Serializer.ReferenceResolver.GetReference(values));
			}
			if (this.HasFlag(base.Serializer.TypeNameHandling, TypeNameHandling.Objects))
			{
				this.WriteTypeProperty(writer, values.GetType());
			}
			int top = writer.Top;
			foreach (object obj in values)
			{
				DictionaryEntry entry = (DictionaryEntry)obj;
				string propertyName = this.GetPropertyName(entry);
				try
				{
					object value = entry.Value;
					JsonContract contractSafe = this.GetContractSafe(value);
					if (this.ShouldWriteReference(value, null, contractSafe))
					{
						writer.WritePropertyName(propertyName);
						this.WriteReference(writer, value);
					}
					else if (this.CheckForCircularReference(value, null))
					{
						writer.WritePropertyName(propertyName);
						this.SerializeValue(writer, value, null, contractSafe);
					}
				}
				catch (Exception ex)
				{
					if (!base.IsErrorHandled(values, contract, propertyName, ex))
					{
						throw;
					}
					this.HandleError(writer, top);
				}
			}
			writer.WriteEndObject();
			this.SerializeStack.RemoveAt(this.SerializeStack.Count - 1);
			contract.InvokeOnSerialized(values, base.Serializer.Context);
		}

		// Token: 0x06000536 RID: 1334 RVA: 0x000155D8 File Offset: 0x000137D8
		private string GetPropertyName(DictionaryEntry entry)
		{
			if (entry.Key is IConvertible)
			{
				return Convert.ToString(entry.Key, CultureInfo.InvariantCulture);
			}
			string result;
			if (JsonSerializerInternalWriter.TryConvertToString(entry.Key, entry.Key.GetType(), out result))
			{
				return result;
			}
			throw new JsonSerializationException("Could not create string property name from type '{0}'.".FormatWith(CultureInfo.InvariantCulture, new object[]
			{
				entry.Key.GetType()
			}));
		}

		// Token: 0x06000537 RID: 1335 RVA: 0x0001565C File Offset: 0x0001385C
		private void HandleError(JsonWriter writer, int initialDepth)
		{
			base.ClearErrorContext();
			while (writer.Top > initialDepth)
			{
				writer.WriteEnd();
			}
		}

		// Token: 0x040001A7 RID: 423
		private JsonSerializerProxy _internalSerializer;

		// Token: 0x040001A8 RID: 424
		private List<object> _serializeStack;
	}
}
