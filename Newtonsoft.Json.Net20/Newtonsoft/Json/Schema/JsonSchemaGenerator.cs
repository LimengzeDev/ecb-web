using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.Linq;
using Newtonsoft.Json.Linq;
using Newtonsoft.Json.Serialization;
using Newtonsoft.Json.Utilities;

namespace Newtonsoft.Json.Schema
{
	// Token: 0x02000060 RID: 96
	public class JsonSchemaGenerator
	{
		// Token: 0x170000EF RID: 239
		// (get) Token: 0x060004E0 RID: 1248 RVA: 0x00012A7C File Offset: 0x00010C7C
		// (set) Token: 0x060004E1 RID: 1249 RVA: 0x00012A84 File Offset: 0x00010C84
		public UndefinedSchemaIdHandling UndefinedSchemaIdHandling { get; set; }

		// Token: 0x170000F0 RID: 240
		// (get) Token: 0x060004E2 RID: 1250 RVA: 0x00012A90 File Offset: 0x00010C90
		// (set) Token: 0x060004E3 RID: 1251 RVA: 0x00012AAC File Offset: 0x00010CAC
		public IContractResolver ContractResolver
		{
			get
			{
				if (this._contractResolver == null)
				{
					return DefaultContractResolver.Instance;
				}
				return this._contractResolver;
			}
			set
			{
				this._contractResolver = value;
			}
		}

		// Token: 0x170000F1 RID: 241
		// (get) Token: 0x060004E4 RID: 1252 RVA: 0x00012AB8 File Offset: 0x00010CB8
		private JsonSchema CurrentSchema
		{
			get
			{
				return this._currentSchema;
			}
		}

		// Token: 0x060004E5 RID: 1253 RVA: 0x00012AC0 File Offset: 0x00010CC0
		private void Push(JsonSchemaGenerator.TypeSchema typeSchema)
		{
			this._currentSchema = typeSchema.Schema;
			this._stack.Add(typeSchema);
			this._resolver.LoadedSchemas.Add(typeSchema.Schema);
		}

		// Token: 0x060004E6 RID: 1254 RVA: 0x00012B00 File Offset: 0x00010D00
		private JsonSchemaGenerator.TypeSchema Pop()
		{
			JsonSchemaGenerator.TypeSchema result = this._stack[this._stack.Count - 1];
			this._stack.RemoveAt(this._stack.Count - 1);
			JsonSchemaGenerator.TypeSchema typeSchema = this._stack.LastOrDefault<JsonSchemaGenerator.TypeSchema>();
			if (typeSchema != null)
			{
				this._currentSchema = typeSchema.Schema;
			}
			else
			{
				this._currentSchema = null;
			}
			return result;
		}

		// Token: 0x060004E7 RID: 1255 RVA: 0x00012B70 File Offset: 0x00010D70
		public JsonSchema Generate(Type type)
		{
			return this.Generate(type, new JsonSchemaResolver(), false);
		}

		// Token: 0x060004E8 RID: 1256 RVA: 0x00012B80 File Offset: 0x00010D80
		public JsonSchema Generate(Type type, JsonSchemaResolver resolver)
		{
			return this.Generate(type, resolver, false);
		}

		// Token: 0x060004E9 RID: 1257 RVA: 0x00012B8C File Offset: 0x00010D8C
		public JsonSchema Generate(Type type, bool rootSchemaNullable)
		{
			return this.Generate(type, new JsonSchemaResolver(), rootSchemaNullable);
		}

		// Token: 0x060004EA RID: 1258 RVA: 0x00012B9C File Offset: 0x00010D9C
		public JsonSchema Generate(Type type, JsonSchemaResolver resolver, bool rootSchemaNullable)
		{
			ValidationUtils.ArgumentNotNull(type, "type");
			ValidationUtils.ArgumentNotNull(resolver, "resolver");
			this._resolver = resolver;
			return this.GenerateInternal(type, (!rootSchemaNullable) ? Required.Always : Required.Default);
		}

		// Token: 0x060004EB RID: 1259 RVA: 0x00012BD0 File Offset: 0x00010DD0
		private string GetTitle(Type type)
		{
			JsonContainerAttribute jsonContainerAttribute = JsonTypeReflector.GetJsonContainerAttribute(type);
			if (jsonContainerAttribute != null && !string.IsNullOrEmpty(jsonContainerAttribute.Title))
			{
				return jsonContainerAttribute.Title;
			}
			return null;
		}

		// Token: 0x060004EC RID: 1260 RVA: 0x00012C08 File Offset: 0x00010E08
		private string GetDescription(Type type)
		{
			JsonContainerAttribute jsonContainerAttribute = JsonTypeReflector.GetJsonContainerAttribute(type);
			if (jsonContainerAttribute != null && !string.IsNullOrEmpty(jsonContainerAttribute.Description))
			{
				return jsonContainerAttribute.Description;
			}
			DescriptionAttribute attribute = ReflectionUtils.GetAttribute<DescriptionAttribute>(type);
			if (attribute != null)
			{
				return attribute.Description;
			}
			return null;
		}

		// Token: 0x060004ED RID: 1261 RVA: 0x00012C54 File Offset: 0x00010E54
		private string GetTypeId(Type type, bool explicitOnly)
		{
			JsonContainerAttribute jsonContainerAttribute = JsonTypeReflector.GetJsonContainerAttribute(type);
			if (jsonContainerAttribute != null && !string.IsNullOrEmpty(jsonContainerAttribute.Id))
			{
				return jsonContainerAttribute.Id;
			}
			if (explicitOnly)
			{
				return null;
			}
			switch (this.UndefinedSchemaIdHandling)
			{
			case UndefinedSchemaIdHandling.UseTypeName:
				return type.FullName;
			case UndefinedSchemaIdHandling.UseAssemblyQualifiedName:
				return type.AssemblyQualifiedName;
			default:
				return null;
			}
		}

		// Token: 0x060004EE RID: 1262 RVA: 0x00012CBC File Offset: 0x00010EBC
		private JsonSchema GenerateInternal(Type type, Required valueRequired)
		{
			ValidationUtils.ArgumentNotNull(type, "type");
			string typeId = this.GetTypeId(type, false);
			string typeId2 = this.GetTypeId(type, true);
			if (!string.IsNullOrEmpty(typeId))
			{
				JsonSchema schema = this._resolver.GetSchema(typeId);
				if (schema != null)
				{
					return schema;
				}
			}
			if (this._stack.Any((JsonSchemaGenerator.TypeSchema tc) => tc.Type == type))
			{
				throw new Exception("Unresolved circular reference for type '{0}'. Explicitly define an Id for the type using a JsonObject/JsonArray attribute or automatically generate a type Id using the UndefinedSchemaIdHandling property.".FormatWith(CultureInfo.InvariantCulture, new object[]
				{
					type
				}));
			}
			this.Push(new JsonSchemaGenerator.TypeSchema(type, new JsonSchema()));
			if (typeId2 != null)
			{
				this.CurrentSchema.Id = typeId2;
			}
			this.CurrentSchema.Title = this.GetTitle(type);
			this.CurrentSchema.Description = this.GetDescription(type);
			if (CollectionUtils.IsDictionaryType(type))
			{
				this.CurrentSchema.Type = new JsonSchemaType?(JsonSchemaType.Object);
				Type type2;
				Type type3;
				ReflectionUtils.GetDictionaryKeyValueTypes(type, out type2, out type3);
				if (type2 != null && typeof(IConvertible).IsAssignableFrom(type2))
				{
					this.CurrentSchema.AdditionalProperties = this.GenerateInternal(type3, Required.Default);
				}
			}
			else if (CollectionUtils.IsCollectionType(type))
			{
				this.CurrentSchema.Type = new JsonSchemaType?(JsonSchemaType.Array);
				this.CurrentSchema.Id = this.GetTypeId(type, false);
				JsonArrayAttribute jsonArrayAttribute = JsonTypeReflector.GetJsonContainerAttribute(type) as JsonArrayAttribute;
				bool flag = jsonArrayAttribute != null && jsonArrayAttribute.AllowNullItems;
				Type collectionItemType = ReflectionUtils.GetCollectionItemType(type);
				if (collectionItemType != null)
				{
					this.CurrentSchema.Items = new List<JsonSchema>();
					this.CurrentSchema.Items.Add(this.GenerateInternal(collectionItemType, (!flag) ? Required.Always : Required.Default));
				}
			}
			else
			{
				this.CurrentSchema.Type = new JsonSchemaType?(this.GetJsonSchemaType(type, valueRequired));
				if (JsonSchemaGenerator.HasFlag(this.CurrentSchema.Type, JsonSchemaType.Object))
				{
					this.CurrentSchema.Id = this.GetTypeId(type, false);
					JsonObjectContract jsonObjectContract = this.ContractResolver.ResolveContract(type) as JsonObjectContract;
					if (jsonObjectContract == null)
					{
						throw new Exception("Could not resolve contract for '{0}'.".FormatWith(CultureInfo.InvariantCulture, new object[]
						{
							type
						}));
					}
					this.CurrentSchema.Properties = new Dictionary<string, JsonSchema>();
					foreach (JsonProperty jsonProperty in jsonObjectContract.Properties)
					{
						if (!jsonProperty.Ignored)
						{
							JsonSchema jsonSchema = this.GenerateInternal(jsonProperty.PropertyType, jsonProperty.Required);
							if (jsonProperty.DefaultValue != null)
							{
								jsonSchema.Default = JToken.FromObject(jsonProperty.DefaultValue);
							}
							this.CurrentSchema.Properties.Add(jsonProperty.PropertyName, jsonSchema);
						}
					}
					if (type.IsSealed)
					{
						this.CurrentSchema.AllowAdditionalProperties = false;
					}
				}
				else if (this.CurrentSchema.Type == JsonSchemaType.Integer && type.IsEnum && !type.IsDefined(typeof(FlagsAttribute), true))
				{
					this.CurrentSchema.Enum = new List<JToken>();
					this.CurrentSchema.Options = new Dictionary<JToken, string>();
					EnumValues<long> namesAndValues = EnumUtils.GetNamesAndValues<long>(type);
					foreach (EnumValue<long> enumValue in namesAndValues)
					{
						JToken jtoken = JToken.FromObject(enumValue.Value);
						this.CurrentSchema.Enum.Add(jtoken);
						this.CurrentSchema.Options.Add(jtoken, enumValue.Name);
					}
				}
			}
			return this.Pop().Schema;
		}

		// Token: 0x060004EF RID: 1263 RVA: 0x00013154 File Offset: 0x00011354
		internal static bool HasFlag(JsonSchemaType? value, JsonSchemaType flag)
		{
			return value == null || (value & flag) == flag;
		}

		// Token: 0x060004F0 RID: 1264 RVA: 0x000131BC File Offset: 0x000113BC
		private JsonSchemaType GetJsonSchemaType(Type type, Required valueRequired)
		{
			JsonSchemaType jsonSchemaType = JsonSchemaType.None;
			if (valueRequired != Required.Always && ReflectionUtils.IsNullable(type))
			{
				jsonSchemaType = JsonSchemaType.Null;
				if (ReflectionUtils.IsNullableType(type))
				{
					type = Nullable.GetUnderlyingType(type);
				}
			}
			TypeCode typeCode = Type.GetTypeCode(type);
			switch (typeCode)
			{
			case TypeCode.Empty:
			case TypeCode.Object:
				if (ConvertUtils.CanConvertType(type, typeof(string), false))
				{
					return jsonSchemaType | JsonSchemaType.String;
				}
				return jsonSchemaType | JsonSchemaType.Object;
			case TypeCode.DBNull:
				return jsonSchemaType | JsonSchemaType.Null;
			case TypeCode.Boolean:
				return jsonSchemaType | JsonSchemaType.Boolean;
			case TypeCode.Char:
				return jsonSchemaType | JsonSchemaType.String;
			case TypeCode.SByte:
			case TypeCode.Byte:
			case TypeCode.Int16:
			case TypeCode.UInt16:
			case TypeCode.Int32:
			case TypeCode.UInt32:
			case TypeCode.Int64:
			case TypeCode.UInt64:
				return jsonSchemaType | JsonSchemaType.Integer;
			case TypeCode.Single:
			case TypeCode.Double:
			case TypeCode.Decimal:
				return jsonSchemaType | JsonSchemaType.Float;
			case TypeCode.DateTime:
				return jsonSchemaType | JsonSchemaType.String;
			case TypeCode.String:
				return jsonSchemaType | JsonSchemaType.String;
			}
			throw new Exception("Unexpected type code '{0}' for type '{1}'.".FormatWith(CultureInfo.InvariantCulture, new object[]
			{
				typeCode,
				type
			}));
		}

		// Token: 0x04000189 RID: 393
		private IContractResolver _contractResolver;

		// Token: 0x0400018A RID: 394
		private JsonSchemaResolver _resolver;

		// Token: 0x0400018B RID: 395
		private IList<JsonSchemaGenerator.TypeSchema> _stack = new List<JsonSchemaGenerator.TypeSchema>();

		// Token: 0x0400018C RID: 396
		private JsonSchema _currentSchema;

		// Token: 0x020000B4 RID: 180
		private class TypeSchema
		{
			// Token: 0x17000147 RID: 327
			// (get) Token: 0x06000802 RID: 2050 RVA: 0x0001F808 File Offset: 0x0001DA08
			// (set) Token: 0x06000803 RID: 2051 RVA: 0x0001F810 File Offset: 0x0001DA10
			public Type Type { get; private set; }

			// Token: 0x17000148 RID: 328
			// (get) Token: 0x06000804 RID: 2052 RVA: 0x0001F81C File Offset: 0x0001DA1C
			// (set) Token: 0x06000805 RID: 2053 RVA: 0x0001F824 File Offset: 0x0001DA24
			public JsonSchema Schema { get; private set; }

			// Token: 0x06000806 RID: 2054 RVA: 0x0001F830 File Offset: 0x0001DA30
			public TypeSchema(Type type, JsonSchema schema)
			{
				ValidationUtils.ArgumentNotNull(type, "type");
				ValidationUtils.ArgumentNotNull(schema, "schema");
				this.Type = type;
				this.Schema = schema;
			}
		}
	}
}
