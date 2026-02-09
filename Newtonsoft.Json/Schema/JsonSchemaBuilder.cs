using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Newtonsoft.Json.Linq;
using Newtonsoft.Json.Utilities;

namespace Newtonsoft.Json.Schema
{
	// Token: 0x0200009B RID: 155
	internal class JsonSchemaBuilder
	{
		// Token: 0x060007CB RID: 1995 RVA: 0x000197EF File Offset: 0x000179EF
		private void Push(JsonSchema value)
		{
			this._currentSchema = value;
			this._stack.Add(value);
			this._resolver.LoadedSchemas.Add(value);
		}

		// Token: 0x060007CC RID: 1996 RVA: 0x00019818 File Offset: 0x00017A18
		private JsonSchema Pop()
		{
			JsonSchema currentSchema = this._currentSchema;
			this._stack.RemoveAt(this._stack.Count - 1);
			this._currentSchema = this._stack.LastOrDefault<JsonSchema>();
			return currentSchema;
		}

		// Token: 0x170001AA RID: 426
		// (get) Token: 0x060007CD RID: 1997 RVA: 0x00019856 File Offset: 0x00017A56
		private JsonSchema CurrentSchema
		{
			get
			{
				return this._currentSchema;
			}
		}

		// Token: 0x060007CE RID: 1998 RVA: 0x0001985E File Offset: 0x00017A5E
		public JsonSchemaBuilder(JsonSchemaResolver resolver)
		{
			this._stack = new List<JsonSchema>();
			this._resolver = resolver;
		}

		// Token: 0x060007CF RID: 1999 RVA: 0x00019878 File Offset: 0x00017A78
		internal JsonSchema Parse(JsonReader reader)
		{
			this._reader = reader;
			if (reader.TokenType == JsonToken.None)
			{
				this._reader.Read();
			}
			return this.BuildSchema();
		}

		// Token: 0x060007D0 RID: 2000 RVA: 0x0001989C File Offset: 0x00017A9C
		private JsonSchema BuildSchema()
		{
			if (this._reader.TokenType != JsonToken.StartObject)
			{
				throw JsonReaderException.Create(this._reader, "Expected StartObject while parsing schema object, got {0}.".FormatWith(CultureInfo.InvariantCulture, this._reader.TokenType));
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
			while (this._reader.Read() && this._reader.TokenType != JsonToken.EndObject)
			{
				if (this._reader.TokenType == JsonToken.StartObject)
				{
					throw JsonReaderException.Create(this._reader, "Found StartObject within the schema reference with the Id '{0}'".FormatWith(CultureInfo.InvariantCulture, text2));
				}
			}
			JsonSchema schema = this._resolver.GetSchema(text2);
			if (schema == null)
			{
				throw new JsonException("Could not resolve schema reference for Id '{0}'.".FormatWith(CultureInfo.InvariantCulture, text2));
			}
			return schema;
		}

		// Token: 0x060007D1 RID: 2001 RVA: 0x00019A24 File Offset: 0x00017C24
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
			case "patternProperties":
				this.ProcessPatternProperties();
				return;
			case "required":
				this.CurrentSchema.Required = new bool?((bool)this._reader.Value);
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
			case "exclusiveMinimum":
				this.CurrentSchema.ExclusiveMinimum = new bool?((bool)this._reader.Value);
				return;
			case "exclusiveMaximum":
				this.CurrentSchema.ExclusiveMaximum = new bool?((bool)this._reader.Value);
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
			case "divisibleBy":
				this.CurrentSchema.DivisibleBy = new double?(Convert.ToDouble(this._reader.Value, CultureInfo.InvariantCulture));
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

		// Token: 0x060007D2 RID: 2002 RVA: 0x00019F1B File Offset: 0x0001811B
		private void ProcessExtends()
		{
			this.CurrentSchema.Extends = this.BuildSchema();
		}

		// Token: 0x060007D3 RID: 2003 RVA: 0x00019F30 File Offset: 0x00018130
		private void ProcessEnum()
		{
			if (this._reader.TokenType != JsonToken.StartArray)
			{
				throw JsonReaderException.Create(this._reader, "Expected StartArray token while parsing enum values, got {0}.".FormatWith(CultureInfo.InvariantCulture, this._reader.TokenType));
			}
			this.CurrentSchema.Enum = new List<JToken>();
			while (this._reader.Read() && this._reader.TokenType != JsonToken.EndArray)
			{
				JToken item = JToken.ReadFrom(this._reader);
				this.CurrentSchema.Enum.Add(item);
			}
		}

		// Token: 0x060007D4 RID: 2004 RVA: 0x00019FC4 File Offset: 0x000181C4
		private void ProcessOptions()
		{
			this.CurrentSchema.Options = new Dictionary<JToken, string>(new JTokenEqualityComparer());
			JsonToken tokenType = this._reader.TokenType;
			if (tokenType != JsonToken.StartArray)
			{
				throw JsonReaderException.Create(this._reader, "Expected array token, got {0}.".FormatWith(CultureInfo.InvariantCulture, this._reader.TokenType));
			}
			while (this._reader.Read())
			{
				if (this._reader.TokenType == JsonToken.EndArray)
				{
					return;
				}
				if (this._reader.TokenType != JsonToken.StartObject)
				{
					throw JsonReaderException.Create(this._reader, "Expect object token, got {0}.".FormatWith(CultureInfo.InvariantCulture, this._reader.TokenType));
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
					throw JsonReaderException.Create(this._reader, "Unexpected property in JSON schema option: {0}.".FormatWith(CultureInfo.InvariantCulture, text));
				}
				if (jtoken == null)
				{
					throw new JsonException("No value specified for JSON schema option.");
				}
				if (this.CurrentSchema.Options.ContainsKey(jtoken))
				{
					throw new JsonException("Duplicate value in JSON schema option collection: {0}".FormatWith(CultureInfo.InvariantCulture, jtoken));
				}
				this.CurrentSchema.Options.Add(jtoken, value);
			}
		}

		// Token: 0x060007D5 RID: 2005 RVA: 0x0001A176 File Offset: 0x00018376
		private void ProcessDefault()
		{
			this.CurrentSchema.Default = JToken.ReadFrom(this._reader);
		}

		// Token: 0x060007D6 RID: 2006 RVA: 0x0001A190 File Offset: 0x00018390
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
						throw JsonReaderException.Create(this._reader, "Exception JSON property name string token, got {0}.".FormatWith(CultureInfo.InvariantCulture, this._reader.TokenType));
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
			throw JsonReaderException.Create(this._reader, "Expected array or JSON property name string token, got {0}.".FormatWith(CultureInfo.InvariantCulture, this._reader.TokenType));
		}

		// Token: 0x060007D7 RID: 2007 RVA: 0x0001A28B File Offset: 0x0001848B
		private void ProcessAdditionalProperties()
		{
			if (this._reader.TokenType == JsonToken.Boolean)
			{
				this.CurrentSchema.AllowAdditionalProperties = (bool)this._reader.Value;
				return;
			}
			this.CurrentSchema.AdditionalProperties = this.BuildSchema();
		}

		// Token: 0x060007D8 RID: 2008 RVA: 0x0001A2CC File Offset: 0x000184CC
		private void ProcessPatternProperties()
		{
			Dictionary<string, JsonSchema> dictionary = new Dictionary<string, JsonSchema>();
			if (this._reader.TokenType != JsonToken.StartObject)
			{
				throw JsonReaderException.Create(this._reader, "Expected StartObject token.");
			}
			while (this._reader.Read() && this._reader.TokenType != JsonToken.EndObject)
			{
				string text = Convert.ToString(this._reader.Value, CultureInfo.InvariantCulture);
				this._reader.Read();
				if (dictionary.ContainsKey(text))
				{
					throw new JsonException("Property {0} has already been defined in schema.".FormatWith(CultureInfo.InvariantCulture, text));
				}
				dictionary.Add(text, this.BuildSchema());
			}
			this.CurrentSchema.PatternProperties = dictionary;
		}

		// Token: 0x060007D9 RID: 2009 RVA: 0x0001A374 File Offset: 0x00018574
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
				throw JsonReaderException.Create(this._reader, "Expected array or JSON schema object token, got {0}.".FormatWith(CultureInfo.InvariantCulture, this._reader.TokenType));
			}
		}

		// Token: 0x060007DA RID: 2010 RVA: 0x0001A424 File Offset: 0x00018624
		private void ProcessProperties()
		{
			IDictionary<string, JsonSchema> dictionary = new Dictionary<string, JsonSchema>();
			if (this._reader.TokenType != JsonToken.StartObject)
			{
				throw JsonReaderException.Create(this._reader, "Expected StartObject token while parsing schema properties, got {0}.".FormatWith(CultureInfo.InvariantCulture, this._reader.TokenType));
			}
			while (this._reader.Read() && this._reader.TokenType != JsonToken.EndObject)
			{
				string text = Convert.ToString(this._reader.Value, CultureInfo.InvariantCulture);
				this._reader.Read();
				if (dictionary.ContainsKey(text))
				{
					throw new JsonException("Property {0} has already been defined in schema.".FormatWith(CultureInfo.InvariantCulture, text));
				}
				dictionary.Add(text, this.BuildSchema());
			}
			this.CurrentSchema.Properties = dictionary;
		}

		// Token: 0x060007DB RID: 2011 RVA: 0x0001A4E8 File Offset: 0x000186E8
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
						throw JsonReaderException.Create(this._reader, "Exception JSON schema type string token, got {0}.".FormatWith(CultureInfo.InvariantCulture, this._reader.TokenType));
					}
					jsonSchemaType |= JsonSchemaBuilder.MapType(this._reader.Value.ToString());
				}
				return jsonSchemaType;
			}
			if (tokenType == JsonToken.String)
			{
				return new JsonSchemaType?(JsonSchemaBuilder.MapType(this._reader.Value.ToString()));
			}
			throw JsonReaderException.Create(this._reader, "Expected array or JSON schema type string token, got {0}.".FormatWith(CultureInfo.InvariantCulture, this._reader.TokenType));
		}

		// Token: 0x060007DC RID: 2012 RVA: 0x0001A5F4 File Offset: 0x000187F4
		internal static JsonSchemaType MapType(string type)
		{
			JsonSchemaType result;
			if (!JsonSchemaConstants.JsonSchemaTypeMapping.TryGetValue(type, out result))
			{
				throw new JsonException("Invalid JSON schema type: {0}".FormatWith(CultureInfo.InvariantCulture, type));
			}
			return result;
		}

		// Token: 0x060007DD RID: 2013 RVA: 0x0001A640 File Offset: 0x00018840
		internal static string MapType(JsonSchemaType type)
		{
			return JsonSchemaConstants.JsonSchemaTypeMapping.Single((KeyValuePair<string, JsonSchemaType> kv) => kv.Value == type).Key;
		}

		// Token: 0x0400026C RID: 620
		private JsonReader _reader;

		// Token: 0x0400026D RID: 621
		private readonly IList<JsonSchema> _stack;

		// Token: 0x0400026E RID: 622
		private readonly JsonSchemaResolver _resolver;

		// Token: 0x0400026F RID: 623
		private JsonSchema _currentSchema;
	}
}
