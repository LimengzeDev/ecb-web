using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Newtonsoft.Json.Linq;
using Newtonsoft.Json.Utilities;

namespace Newtonsoft.Json.Schema
{
	// Token: 0x0200005E RID: 94
	internal class JsonSchemaBuilder
	{
		// Token: 0x060004CD RID: 1229 RVA: 0x00011B8C File Offset: 0x0000FD8C
		private void Push(JsonSchema value)
		{
			this._currentSchema = value;
			this._stack.Add(value);
			this._resolver.LoadedSchemas.Add(value);
		}

		// Token: 0x060004CE RID: 1230 RVA: 0x00011BB4 File Offset: 0x0000FDB4
		private JsonSchema Pop()
		{
			JsonSchema currentSchema = this._currentSchema;
			this._stack.RemoveAt(this._stack.Count - 1);
			this._currentSchema = this._stack.LastOrDefault<JsonSchema>();
			return currentSchema;
		}

		// Token: 0x170000EE RID: 238
		// (get) Token: 0x060004CF RID: 1231 RVA: 0x00011BF8 File Offset: 0x0000FDF8
		private JsonSchema CurrentSchema
		{
			get
			{
				return this._currentSchema;
			}
		}

		// Token: 0x060004D0 RID: 1232 RVA: 0x00011C00 File Offset: 0x0000FE00
		public JsonSchemaBuilder(JsonSchemaResolver resolver)
		{
			this._stack = new List<JsonSchema>();
			this._resolver = resolver;
		}

		// Token: 0x060004D1 RID: 1233 RVA: 0x00011C1C File Offset: 0x0000FE1C
		internal JsonSchema Parse(JsonReader reader)
		{
			this._reader = reader;
			if (reader.TokenType == JsonToken.None)
			{
				this._reader.Read();
			}
			return this.BuildSchema();
		}

		// Token: 0x060004D2 RID: 1234 RVA: 0x00011C44 File Offset: 0x0000FE44
		private JsonSchema BuildSchema()
		{
			if (this._reader.TokenType != JsonToken.StartObject)
			{
				throw new Exception("Expected StartObject while parsing schema object, got {0}.".FormatWith(CultureInfo.InvariantCulture, new object[]
				{
					this._reader.TokenType
				}));
			}
			this._reader.Read();
			if (this._reader.TokenType == JsonToken.EndObject)
			{
				this.Push(new JsonSchema());
				return this.Pop();
			}
			string text = Convert.ToString(this._reader.Value, CultureInfo.InvariantCulture);
			this._reader.Read();
			if (!(text == "$ref"))
			{
				this.Push(new JsonSchema());
				this.ProcessSchemaProperty(text);
				while (this._reader.Read() && this._reader.TokenType != JsonToken.EndObject)
				{
					text = Convert.ToString(this._reader.Value, CultureInfo.InvariantCulture);
					this._reader.Read();
					this.ProcessSchemaProperty(text);
				}
				return this.Pop();
			}
			string text2 = (string)this._reader.Value;
			this._reader.Read();
			JsonSchema schema = this._resolver.GetSchema(text2);
			if (schema == null)
			{
				throw new Exception("Could not resolve schema reference for Id '{0}'.".FormatWith(CultureInfo.InvariantCulture, new object[]
				{
					text2
				}));
			}
			return schema;
		}

		// Token: 0x060004D3 RID: 1235 RVA: 0x00011DBC File Offset: 0x0000FFBC
		private void ProcessSchemaProperty(string propertyName)
		{
			switch (propertyName)
			{
			case "type":
				this.CurrentSchema.Type = this.ProcessType();
				return;
			case "id":
				this.CurrentSchema.Id = (string)this._reader.Value;
				return;
			case "title":
				this.CurrentSchema.Title = (string)this._reader.Value;
				return;
			case "description":
				this.CurrentSchema.Description = (string)this._reader.Value;
				return;
			case "properties":
				this.ProcessProperties();
				return;
			case "items":
				this.ProcessItems();
				return;
			case "additionalProperties":
				this.ProcessAdditionalProperties();
				return;
			case "optional":
				this.CurrentSchema.Optional = new bool?((bool)this._reader.Value);
				return;
			case "requires":
				this.CurrentSchema.Requires = (string)this._reader.Value;
				return;
			case "identity":
				this.ProcessIdentity();
				return;
			case "minimum":
				this.CurrentSchema.Minimum = new double?(Convert.ToDouble(this._reader.Value, CultureInfo.InvariantCulture));
				return;
			case "maximum":
				this.CurrentSchema.Maximum = new double?(Convert.ToDouble(this._reader.Value, CultureInfo.InvariantCulture));
				return;
			case "maxLength":
				this.CurrentSchema.MaximumLength = new int?(Convert.ToInt32(this._reader.Value, CultureInfo.InvariantCulture));
				return;
			case "minLength":
				this.CurrentSchema.MinimumLength = new int?(Convert.ToInt32(this._reader.Value, CultureInfo.InvariantCulture));
				return;
			case "maxItems":
				this.CurrentSchema.MaximumItems = new int?(Convert.ToInt32(this._reader.Value, CultureInfo.InvariantCulture));
				return;
			case "minItems":
				this.CurrentSchema.MinimumItems = new int?(Convert.ToInt32(this._reader.Value, CultureInfo.InvariantCulture));
				return;
			case "maxDecimal":
				this.CurrentSchema.MaximumDecimals = new int?(Convert.ToInt32(this._reader.Value, CultureInfo.InvariantCulture));
				return;
			case "disallow":
				this.CurrentSchema.Disallow = this.ProcessType();
				return;
			case "default":
				this.ProcessDefault();
				return;
			case "hidden":
				this.CurrentSchema.Hidden = new bool?((bool)this._reader.Value);
				return;
			case "readonly":
				this.CurrentSchema.ReadOnly = new bool?((bool)this._reader.Value);
				return;
			case "format":
				this.CurrentSchema.Format = (string)this._reader.Value;
				return;
			case "pattern":
				this.CurrentSchema.Pattern = (string)this._reader.Value;
				return;
			case "options":
				this.ProcessOptions();
				return;
			case "enum":
				this.ProcessEnum();
				return;
			case "extends":
				this.ProcessExtends();
				return;
			}
			this._reader.Skip();
		}

		// Token: 0x060004D4 RID: 1236 RVA: 0x0001223C File Offset: 0x0001043C
		private void ProcessExtends()
		{
			this.CurrentSchema.Extends = this.BuildSchema();
		}

		// Token: 0x060004D5 RID: 1237 RVA: 0x00012250 File Offset: 0x00010450
		private void ProcessEnum()
		{
			if (this._reader.TokenType != JsonToken.StartArray)
			{
				throw new Exception("Expected StartArray token while parsing enum values, got {0}.".FormatWith(CultureInfo.InvariantCulture, new object[]
				{
					this._reader.TokenType
				}));
			}
			this.CurrentSchema.Enum = new List<JToken>();
			while (this._reader.Read() && this._reader.TokenType != JsonToken.EndArray)
			{
				JToken item = JToken.ReadFrom(this._reader);
				this.CurrentSchema.Enum.Add(item);
			}
		}

		// Token: 0x060004D6 RID: 1238 RVA: 0x000122F8 File Offset: 0x000104F8
		private void ProcessOptions()
		{
			this.CurrentSchema.Options = new Dictionary<JToken, string>(new JTokenEqualityComparer());
			JsonToken tokenType = this._reader.TokenType;
			if (tokenType != JsonToken.StartArray)
			{
				throw new Exception("Expected array token, got {0}.".FormatWith(CultureInfo.InvariantCulture, new object[]
				{
					this._reader.TokenType
				}));
			}
			while (this._reader.Read())
			{
				if (this._reader.TokenType == JsonToken.EndArray)
				{
					return;
				}
				if (this._reader.TokenType != JsonToken.StartObject)
				{
					throw new Exception("Expect object token, got {0}.".FormatWith(CultureInfo.InvariantCulture, new object[]
					{
						this._reader.TokenType
					}));
				}
				string value = null;
				JToken jtoken = null;
				while (this._reader.Read() && this._reader.TokenType != JsonToken.EndObject)
				{
					string text = Convert.ToString(this._reader.Value, CultureInfo.InvariantCulture);
					this._reader.Read();
					string a;
					if ((a = text) != null)
					{
						if (a == "value")
						{
							jtoken = JToken.ReadFrom(this._reader);
							continue;
						}
						if (a == "label")
						{
							value = (string)this._reader.Value;
							continue;
						}
					}
					throw new Exception("Unexpected property in JSON schema option: {0}.".FormatWith(CultureInfo.InvariantCulture, new object[]
					{
						text
					}));
				}
				if (jtoken == null)
				{
					throw new Exception("No value specified for JSON schema option.");
				}
				if (this.CurrentSchema.Options.ContainsKey(jtoken))
				{
					throw new Exception("Duplicate value in JSON schema option collection: {0}".FormatWith(CultureInfo.InvariantCulture, new object[]
					{
						jtoken
					}));
				}
				this.CurrentSchema.Options.Add(jtoken, value);
			}
		}

		// Token: 0x060004D7 RID: 1239 RVA: 0x00012508 File Offset: 0x00010708
		private void ProcessDefault()
		{
			this.CurrentSchema.Default = JToken.ReadFrom(this._reader);
		}

		// Token: 0x060004D8 RID: 1240 RVA: 0x00012520 File Offset: 0x00010720
		private void ProcessIdentity()
		{
			this.CurrentSchema.Identity = new List<string>();
			JsonToken tokenType = this._reader.TokenType;
			if (tokenType == JsonToken.StartArray)
			{
				while (this._reader.Read())
				{
					if (this._reader.TokenType == JsonToken.EndArray)
					{
						return;
					}
					if (this._reader.TokenType != JsonToken.String)
					{
						throw new Exception("Exception JSON property name string token, got {0}.".FormatWith(CultureInfo.InvariantCulture, new object[]
						{
							this._reader.TokenType
						}));
					}
					this.CurrentSchema.Identity.Add(this._reader.Value.ToString());
				}
				return;
			}
			if (tokenType == JsonToken.String)
			{
				this.CurrentSchema.Identity.Add(this._reader.Value.ToString());
				return;
			}
			throw new Exception("Expected array or JSON property name string token, got {0}.".FormatWith(CultureInfo.InvariantCulture, new object[]
			{
				this._reader.TokenType
			}));
		}

		// Token: 0x060004D9 RID: 1241 RVA: 0x0001263C File Offset: 0x0001083C
		private void ProcessAdditionalProperties()
		{
			if (this._reader.TokenType == JsonToken.Boolean)
			{
				this.CurrentSchema.AllowAdditionalProperties = (bool)this._reader.Value;
				return;
			}
			this.CurrentSchema.AdditionalProperties = this.BuildSchema();
		}

		// Token: 0x060004DA RID: 1242 RVA: 0x0001268C File Offset: 0x0001088C
		private void ProcessItems()
		{
			this.CurrentSchema.Items = new List<JsonSchema>();
			switch (this._reader.TokenType)
			{
			case JsonToken.StartObject:
				this.CurrentSchema.Items.Add(this.BuildSchema());
				return;
			case JsonToken.StartArray:
				while (this._reader.Read())
				{
					if (this._reader.TokenType == JsonToken.EndArray)
					{
						return;
					}
					this.CurrentSchema.Items.Add(this.BuildSchema());
				}
				return;
			default:
				throw new Exception("Expected array or JSON schema object token, got {0}.".FormatWith(CultureInfo.InvariantCulture, new object[]
				{
					this._reader.TokenType
				}));
			}
		}

		// Token: 0x060004DB RID: 1243 RVA: 0x00012750 File Offset: 0x00010950
		private void ProcessProperties()
		{
			IDictionary<string, JsonSchema> dictionary = new Dictionary<string, JsonSchema>();
			if (this._reader.TokenType != JsonToken.StartObject)
			{
				throw new Exception("Expected StartObject token while parsing schema properties, got {0}.".FormatWith(CultureInfo.InvariantCulture, new object[]
				{
					this._reader.TokenType
				}));
			}
			while (this._reader.Read() && this._reader.TokenType != JsonToken.EndObject)
			{
				string text = Convert.ToString(this._reader.Value, CultureInfo.InvariantCulture);
				this._reader.Read();
				if (dictionary.ContainsKey(text))
				{
					throw new Exception("Property {0} has already been defined in schema.".FormatWith(CultureInfo.InvariantCulture, new object[]
					{
						text
					}));
				}
				dictionary.Add(text, this.BuildSchema());
			}
			this.CurrentSchema.Properties = dictionary;
		}

		// Token: 0x060004DC RID: 1244 RVA: 0x00012838 File Offset: 0x00010A38
		private JsonSchemaType? ProcessType()
		{
			JsonToken tokenType = this._reader.TokenType;
			if (tokenType == JsonToken.StartArray)
			{
				JsonSchemaType? jsonSchemaType = new JsonSchemaType?(JsonSchemaType.None);
				while (this._reader.Read() && this._reader.TokenType != JsonToken.EndArray)
				{
					if (this._reader.TokenType != JsonToken.String)
					{
						throw new Exception("Exception JSON schema type string token, got {0}.".FormatWith(CultureInfo.InvariantCulture, new object[]
						{
							this._reader.TokenType
						}));
					}
					jsonSchemaType |= JsonSchemaBuilder.MapType(this._reader.Value.ToString());
				}
				return jsonSchemaType;
			}
			if (tokenType == JsonToken.String)
			{
				return new JsonSchemaType?(JsonSchemaBuilder.MapType(this._reader.Value.ToString()));
			}
			throw new Exception("Expected array or JSON schema type string token, got {0}.".FormatWith(CultureInfo.InvariantCulture, new object[]
			{
				this._reader.TokenType
			}));
		}

		// Token: 0x060004DD RID: 1245 RVA: 0x00012970 File Offset: 0x00010B70
		internal static JsonSchemaType MapType(string type)
		{
			JsonSchemaType result;
			if (!JsonSchemaConstants.JsonSchemaTypeMapping.TryGetValue(type, out result))
			{
				throw new Exception("Invalid JSON schema type: {0}".FormatWith(CultureInfo.InvariantCulture, new object[]
				{
					type
				}));
			}
			return result;
		}

		// Token: 0x060004DE RID: 1246 RVA: 0x000129BC File Offset: 0x00010BBC
		internal static string MapType(JsonSchemaType type)
		{
			return JsonSchemaConstants.JsonSchemaTypeMapping.Single((KeyValuePair<string, JsonSchemaType> kv) => kv.Value == type).Key;
		}

		// Token: 0x04000166 RID: 358
		private JsonReader _reader;

		// Token: 0x04000167 RID: 359
		private readonly IList<JsonSchema> _stack;

		// Token: 0x04000168 RID: 360
		private readonly JsonSchemaResolver _resolver;

		// Token: 0x04000169 RID: 361
		private JsonSchema _currentSchema;
	}
}
