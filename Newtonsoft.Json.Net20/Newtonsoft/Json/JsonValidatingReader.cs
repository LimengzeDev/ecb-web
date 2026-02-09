using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text.RegularExpressions;
using Newtonsoft.Json.Linq;
using Newtonsoft.Json.Schema;
using Newtonsoft.Json.Utilities;

namespace Newtonsoft.Json
{
	// Token: 0x02000024 RID: 36
	public class JsonValidatingReader : JsonReader, IJsonLineInfo
	{
		// Token: 0x14000001 RID: 1
		// (add) Token: 0x060001AF RID: 431 RVA: 0x0000759C File Offset: 0x0000579C
		// (remove) Token: 0x060001B0 RID: 432 RVA: 0x000075B8 File Offset: 0x000057B8
		public event ValidationEventHandler ValidationEventHandler;

		// Token: 0x1700003B RID: 59
		// (get) Token: 0x060001B1 RID: 433 RVA: 0x000075D4 File Offset: 0x000057D4
		public override object Value
		{
			get
			{
				return this._reader.Value;
			}
		}

		// Token: 0x1700003C RID: 60
		// (get) Token: 0x060001B2 RID: 434 RVA: 0x000075E4 File Offset: 0x000057E4
		public override int Depth
		{
			get
			{
				return this._reader.Depth;
			}
		}

		// Token: 0x1700003D RID: 61
		// (get) Token: 0x060001B3 RID: 435 RVA: 0x000075F4 File Offset: 0x000057F4
		// (set) Token: 0x060001B4 RID: 436 RVA: 0x00007604 File Offset: 0x00005804
		public override char QuoteChar
		{
			get
			{
				return this._reader.QuoteChar;
			}
			protected internal set
			{
			}
		}

		// Token: 0x1700003E RID: 62
		// (get) Token: 0x060001B5 RID: 437 RVA: 0x00007608 File Offset: 0x00005808
		public override JsonToken TokenType
		{
			get
			{
				return this._reader.TokenType;
			}
		}

		// Token: 0x1700003F RID: 63
		// (get) Token: 0x060001B6 RID: 438 RVA: 0x00007618 File Offset: 0x00005818
		public override Type ValueType
		{
			get
			{
				return this._reader.ValueType;
			}
		}

		// Token: 0x060001B7 RID: 439 RVA: 0x00007628 File Offset: 0x00005828
		private void Push(JsonValidatingReader.SchemaScope scope)
		{
			this._stack.Push(scope);
			this._currentScope = scope;
		}

		// Token: 0x060001B8 RID: 440 RVA: 0x00007640 File Offset: 0x00005840
		private JsonValidatingReader.SchemaScope Pop()
		{
			JsonValidatingReader.SchemaScope result = this._stack.Pop();
			this._currentScope = ((this._stack.Count != 0) ? this._stack.Peek() : null);
			return result;
		}

		// Token: 0x17000040 RID: 64
		// (get) Token: 0x060001B9 RID: 441 RVA: 0x00007688 File Offset: 0x00005888
		private JsonSchemaModel CurrentSchema
		{
			get
			{
				return this._currentScope.Schema;
			}
		}

		// Token: 0x17000041 RID: 65
		// (get) Token: 0x060001BA RID: 442 RVA: 0x00007698 File Offset: 0x00005898
		private JsonSchemaModel CurrentMemberSchema
		{
			get
			{
				if (this._currentScope == null)
				{
					return this._model;
				}
				if (this._currentScope.Schema == null)
				{
					return null;
				}
				switch (this._currentScope.TokenType)
				{
				case JTokenType.None:
					return this._currentScope.Schema;
				case JTokenType.Object:
				{
					if (this._currentScope.CurrentPropertyName == null)
					{
						throw new Exception("CurrentPropertyName has not been set on scope.");
					}
					JsonSchemaModel result;
					if (this.CurrentSchema.Properties.TryGetValue(this._currentScope.CurrentPropertyName, out result))
					{
						return result;
					}
					if (!this.CurrentSchema.AllowAdditionalProperties)
					{
						return null;
					}
					return this.CurrentSchema.AdditionalProperties;
				}
				case JTokenType.Array:
					if (!CollectionUtils.IsNullOrEmpty<JsonSchemaModel>(this.CurrentSchema.Items))
					{
						if (this.CurrentSchema.Items.Count == 1)
						{
							return this.CurrentSchema.Items[0];
						}
						if (this.CurrentSchema.Items.Count > this._currentScope.ArrayItemCount - 1)
						{
							return this.CurrentSchema.Items[this._currentScope.ArrayItemCount - 1];
						}
					}
					if (!this.CurrentSchema.AllowAdditionalProperties)
					{
						return null;
					}
					return this.CurrentSchema.AdditionalProperties;
				case JTokenType.Constructor:
					return null;
				default:
					throw new ArgumentOutOfRangeException("TokenType", "Unexpected token type: {0}".FormatWith(CultureInfo.InvariantCulture, new object[]
					{
						this._currentScope.TokenType
					}));
				}
			}
		}

		// Token: 0x060001BB RID: 443 RVA: 0x00007834 File Offset: 0x00005A34
		private void RaiseError(string message, JsonSchemaModel schema)
		{
			string message2 = ((IJsonLineInfo)this).HasLineInfo() ? (message + " Line {0}, position {1}.".FormatWith(CultureInfo.InvariantCulture, new object[]
			{
				((IJsonLineInfo)this).LineNumber,
				((IJsonLineInfo)this).LinePosition
			})) : message;
			this.OnValidationEvent(new JsonSchemaException(message2, null, ((IJsonLineInfo)this).LineNumber, ((IJsonLineInfo)this).LinePosition));
		}

		// Token: 0x060001BC RID: 444 RVA: 0x000078B4 File Offset: 0x00005AB4
		private void OnValidationEvent(JsonSchemaException exception)
		{
			ValidationEventHandler validationEventHandler = this.ValidationEventHandler;
			if (validationEventHandler != null)
			{
				validationEventHandler(this, new ValidationEventArgs(exception));
				return;
			}
			throw exception;
		}

		// Token: 0x060001BD RID: 445 RVA: 0x000078E4 File Offset: 0x00005AE4
		public JsonValidatingReader(JsonReader reader)
		{
			ValidationUtils.ArgumentNotNull(reader, "reader");
			this._reader = reader;
			this._stack = new Stack<JsonValidatingReader.SchemaScope>();
		}

		// Token: 0x17000042 RID: 66
		// (get) Token: 0x060001BE RID: 446 RVA: 0x0000790C File Offset: 0x00005B0C
		// (set) Token: 0x060001BF RID: 447 RVA: 0x00007914 File Offset: 0x00005B14
		public JsonSchema Schema
		{
			get
			{
				return this._schema;
			}
			set
			{
				if (this.TokenType != JsonToken.None)
				{
					throw new Exception("Cannot change schema while validating JSON.");
				}
				this._schema = value;
				this._model = null;
			}
		}

		// Token: 0x17000043 RID: 67
		// (get) Token: 0x060001C0 RID: 448 RVA: 0x0000793C File Offset: 0x00005B3C
		public JsonReader Reader
		{
			get
			{
				return this._reader;
			}
		}

		// Token: 0x060001C1 RID: 449 RVA: 0x00007944 File Offset: 0x00005B44
		private void ValidateInEnumAndNotDisallowed(JsonSchemaModel schema)
		{
			if (schema == null)
			{
				return;
			}
			JToken jtoken = new JValue(this._reader.Value);
			if (schema.Enum != null && !schema.Enum.ContainsValue(jtoken, new JTokenEqualityComparer()))
			{
				this.RaiseError("Value {0} is not defined in enum.".FormatWith(CultureInfo.InvariantCulture, new object[]
				{
					jtoken
				}), schema);
			}
			JsonSchemaType? currentNodeSchemaType = this.GetCurrentNodeSchemaType();
			if (currentNodeSchemaType != null && JsonSchemaGenerator.HasFlag(new JsonSchemaType?(schema.Disallow), currentNodeSchemaType.Value))
			{
				this.RaiseError("Type {0} is disallowed.".FormatWith(CultureInfo.InvariantCulture, new object[]
				{
					currentNodeSchemaType
				}), schema);
			}
		}

		// Token: 0x060001C2 RID: 450 RVA: 0x00007A10 File Offset: 0x00005C10
		private JsonSchemaType? GetCurrentNodeSchemaType()
		{
			switch (this._reader.TokenType)
			{
			case JsonToken.StartObject:
				return new JsonSchemaType?(JsonSchemaType.Object);
			case JsonToken.StartArray:
				return new JsonSchemaType?(JsonSchemaType.Array);
			case JsonToken.Integer:
				return new JsonSchemaType?(JsonSchemaType.Integer);
			case JsonToken.Float:
				return new JsonSchemaType?(JsonSchemaType.Float);
			case JsonToken.String:
				return new JsonSchemaType?(JsonSchemaType.String);
			case JsonToken.Boolean:
				return new JsonSchemaType?(JsonSchemaType.Boolean);
			case JsonToken.Null:
				return new JsonSchemaType?(JsonSchemaType.Null);
			}
			return null;
		}

		// Token: 0x060001C3 RID: 451 RVA: 0x00007AA4 File Offset: 0x00005CA4
		public override byte[] ReadAsBytes()
		{
			byte[] result = this._reader.ReadAsBytes();
			this.ValidateCurrentToken();
			return result;
		}

		// Token: 0x060001C4 RID: 452 RVA: 0x00007AC8 File Offset: 0x00005CC8
		public override bool Read()
		{
			if (!this._reader.Read())
			{
				return false;
			}
			if (this._reader.TokenType == JsonToken.Comment)
			{
				return true;
			}
			this.ValidateCurrentToken();
			return true;
		}

		// Token: 0x060001C5 RID: 453 RVA: 0x00007AF8 File Offset: 0x00005CF8
		private void ValidateCurrentToken()
		{
			if (this._model == null)
			{
				JsonSchemaModelBuilder jsonSchemaModelBuilder = new JsonSchemaModelBuilder();
				this._model = jsonSchemaModelBuilder.Build(this._schema);
			}
			switch (this._reader.TokenType)
			{
			case JsonToken.StartObject:
			{
				this.ProcessValue();
				JsonSchemaModel schema = this.ValidateObject(this.CurrentMemberSchema) ? this.CurrentMemberSchema : null;
				this.Push(new JsonValidatingReader.SchemaScope(JTokenType.Object, schema));
				return;
			}
			case JsonToken.StartArray:
			{
				this.ProcessValue();
				JsonSchemaModel schema2 = this.ValidateArray(this.CurrentMemberSchema) ? this.CurrentMemberSchema : null;
				this.Push(new JsonValidatingReader.SchemaScope(JTokenType.Array, schema2));
				return;
			}
			case JsonToken.StartConstructor:
				this.Push(new JsonValidatingReader.SchemaScope(JTokenType.Constructor, null));
				return;
			case JsonToken.PropertyName:
				this.ValidatePropertyName(this.CurrentSchema);
				return;
			case JsonToken.Raw:
			case JsonToken.Undefined:
			case JsonToken.Date:
				return;
			case JsonToken.Integer:
				this.ProcessValue();
				this.ValidateInteger(this.CurrentMemberSchema);
				return;
			case JsonToken.Float:
				this.ProcessValue();
				this.ValidateFloat(this.CurrentMemberSchema);
				return;
			case JsonToken.String:
				this.ProcessValue();
				this.ValidateString(this.CurrentMemberSchema);
				return;
			case JsonToken.Boolean:
				this.ProcessValue();
				this.ValidateBoolean(this.CurrentMemberSchema);
				return;
			case JsonToken.Null:
				this.ProcessValue();
				this.ValidateNull(this.CurrentMemberSchema);
				return;
			case JsonToken.EndObject:
				this.ValidateEndObject(this.CurrentSchema);
				this.Pop();
				return;
			case JsonToken.EndArray:
				this.ValidateEndArray(this.CurrentSchema);
				this.Pop();
				return;
			case JsonToken.EndConstructor:
				this.Pop();
				return;
			}
			throw new ArgumentOutOfRangeException();
		}

		// Token: 0x060001C6 RID: 454 RVA: 0x00007C9C File Offset: 0x00005E9C
		private void ValidateEndObject(JsonSchemaModel schema)
		{
			if (schema == null)
			{
				return;
			}
			Dictionary<string, bool> requiredProperties = this._currentScope.RequiredProperties;
			if (requiredProperties != null)
			{
				List<string> list = (from kv in requiredProperties
				where !kv.Value
				select kv.Key).ToList<string>();
				if (list.Count > 0)
				{
					this.RaiseError("Non-optional properties are missing from object: {0}.".FormatWith(CultureInfo.InvariantCulture, new object[]
					{
						string.Join(", ", list.ToArray())
					}), schema);
				}
			}
		}

		// Token: 0x060001C7 RID: 455 RVA: 0x00007D58 File Offset: 0x00005F58
		private void ValidateEndArray(JsonSchemaModel schema)
		{
			if (schema == null)
			{
				return;
			}
			int arrayItemCount = this._currentScope.ArrayItemCount;
			if (schema.MaximumItems != null && arrayItemCount > schema.MaximumItems)
			{
				this.RaiseError("Array item count {0} exceeds maximum count of {1}.".FormatWith(CultureInfo.InvariantCulture, new object[]
				{
					arrayItemCount,
					schema.MaximumItems
				}), schema);
			}
			if (schema.MinimumItems != null && arrayItemCount < schema.MinimumItems)
			{
				this.RaiseError("Array item count {0} is less than minimum count of {1}.".FormatWith(CultureInfo.InvariantCulture, new object[]
				{
					arrayItemCount,
					schema.MinimumItems
				}), schema);
			}
		}

		// Token: 0x060001C8 RID: 456 RVA: 0x00007E78 File Offset: 0x00006078
		private void ValidateNull(JsonSchemaModel schema)
		{
			if (schema == null)
			{
				return;
			}
			if (!this.TestType(schema, JsonSchemaType.Null))
			{
				return;
			}
			this.ValidateInEnumAndNotDisallowed(schema);
		}

		// Token: 0x060001C9 RID: 457 RVA: 0x00007E98 File Offset: 0x00006098
		private void ValidateBoolean(JsonSchemaModel schema)
		{
			if (schema == null)
			{
				return;
			}
			if (!this.TestType(schema, JsonSchemaType.Boolean))
			{
				return;
			}
			this.ValidateInEnumAndNotDisallowed(schema);
		}

		// Token: 0x060001CA RID: 458 RVA: 0x00007EB8 File Offset: 0x000060B8
		private void ValidateString(JsonSchemaModel schema)
		{
			if (schema == null)
			{
				return;
			}
			if (!this.TestType(schema, JsonSchemaType.String))
			{
				return;
			}
			this.ValidateInEnumAndNotDisallowed(schema);
			string text = this._reader.Value.ToString();
			if (schema.MaximumLength != null && text.Length > schema.MaximumLength)
			{
				this.RaiseError("String '{0}' exceeds maximum length of {1}.".FormatWith(CultureInfo.InvariantCulture, new object[]
				{
					text,
					schema.MaximumLength
				}), schema);
			}
			if (schema.MinimumLength != null && text.Length < schema.MinimumLength)
			{
				this.RaiseError("String '{0}' is less than minimum length of {1}.".FormatWith(CultureInfo.InvariantCulture, new object[]
				{
					text,
					schema.MinimumLength
				}), schema);
			}
			if (schema.Patterns != null)
			{
				foreach (string text2 in schema.Patterns)
				{
					if (!Regex.IsMatch(text, text2))
					{
						this.RaiseError("String '{0}' does not match regex pattern '{1}'.".FormatWith(CultureInfo.InvariantCulture, new object[]
						{
							text,
							text2
						}), schema);
					}
				}
			}
		}

		// Token: 0x060001CB RID: 459 RVA: 0x00008084 File Offset: 0x00006284
		private void ValidateInteger(JsonSchemaModel schema)
		{
			if (schema == null)
			{
				return;
			}
			if (!this.TestType(schema, JsonSchemaType.Integer))
			{
				return;
			}
			this.ValidateInEnumAndNotDisallowed(schema);
			long num = Convert.ToInt64(this._reader.Value, CultureInfo.InvariantCulture);
			if (schema.Maximum != null)
			{
				double num2 = (double)num;
				double? maximum = schema.Maximum;
				if (num2 > maximum.GetValueOrDefault() && maximum != null)
				{
					this.RaiseError("Integer {0} exceeds maximum value of {1}.".FormatWith(CultureInfo.InvariantCulture, new object[]
					{
						num,
						schema.Maximum
					}), schema);
				}
			}
			if (schema.Minimum != null)
			{
				double num3 = (double)num;
				double? minimum = schema.Minimum;
				if (num3 < minimum.GetValueOrDefault() && minimum != null)
				{
					this.RaiseError("Integer {0} is less than minimum value of {1}.".FormatWith(CultureInfo.InvariantCulture, new object[]
					{
						num,
						schema.Minimum
					}), schema);
				}
			}
		}

		// Token: 0x060001CC RID: 460 RVA: 0x000081C8 File Offset: 0x000063C8
		private void ProcessValue()
		{
			if (this._currentScope != null && this._currentScope.TokenType == JTokenType.Array)
			{
				this._currentScope.ArrayItemCount++;
				if (this.CurrentSchema != null && this.CurrentSchema.Items != null && this.CurrentSchema.Items.Count > 1 && this._currentScope.ArrayItemCount >= this.CurrentSchema.Items.Count)
				{
					this.RaiseError("Index {0} has not been defined and the schema does not allow additional items.".FormatWith(CultureInfo.InvariantCulture, new object[]
					{
						this._currentScope.ArrayItemCount
					}), this.CurrentSchema);
				}
			}
		}

		// Token: 0x060001CD RID: 461 RVA: 0x00008294 File Offset: 0x00006494
		private void ValidateFloat(JsonSchemaModel schema)
		{
			if (schema == null)
			{
				return;
			}
			if (!this.TestType(schema, JsonSchemaType.Float))
			{
				return;
			}
			this.ValidateInEnumAndNotDisallowed(schema);
			double num = Convert.ToDouble(this._reader.Value, CultureInfo.InvariantCulture);
			if (schema.Maximum != null)
			{
				double num2 = num;
				double? maximum = schema.Maximum;
				if (num2 > maximum.GetValueOrDefault() && maximum != null)
				{
					this.RaiseError("Float {0} exceeds maximum value of {1}.".FormatWith(CultureInfo.InvariantCulture, new object[]
					{
						JsonConvert.ToString(num),
						schema.Maximum
					}), schema);
				}
			}
			if (schema.Minimum != null)
			{
				double num3 = num;
				double? minimum = schema.Minimum;
				if (num3 < minimum.GetValueOrDefault() && minimum != null)
				{
					this.RaiseError("Float {0} is less than minimum value of {1}.".FormatWith(CultureInfo.InvariantCulture, new object[]
					{
						JsonConvert.ToString(num),
						schema.Minimum
					}), schema);
				}
			}
			if (schema.MaximumDecimals != null && MathUtils.GetDecimalPlaces(num) > schema.MaximumDecimals)
			{
				this.RaiseError("Float {0} exceeds the maximum allowed number decimal places of {1}.".FormatWith(CultureInfo.InvariantCulture, new object[]
				{
					JsonConvert.ToString(num),
					schema.MaximumDecimals
				}), schema);
			}
		}

		// Token: 0x060001CE RID: 462 RVA: 0x0000845C File Offset: 0x0000665C
		private void ValidatePropertyName(JsonSchemaModel schema)
		{
			if (schema == null)
			{
				return;
			}
			string text = Convert.ToString(this._reader.Value, CultureInfo.InvariantCulture);
			if (this._currentScope.RequiredProperties.ContainsKey(text))
			{
				this._currentScope.RequiredProperties[text] = true;
			}
			if (!schema.Properties.ContainsKey(text))
			{
				IList<string> list = (from p in schema.Properties
				select p.Key).ToList<string>();
				if (!schema.AllowAdditionalProperties && !list.Contains(text))
				{
					this.RaiseError("Property '{0}' has not been defined and the schema does not allow additional properties.".FormatWith(CultureInfo.InvariantCulture, new object[]
					{
						text
					}), schema);
				}
			}
			this._currentScope.CurrentPropertyName = text;
		}

		// Token: 0x060001CF RID: 463 RVA: 0x00008540 File Offset: 0x00006740
		private bool ValidateArray(JsonSchemaModel schema)
		{
			return schema == null || this.TestType(schema, JsonSchemaType.Array);
		}

		// Token: 0x060001D0 RID: 464 RVA: 0x00008554 File Offset: 0x00006754
		private bool ValidateObject(JsonSchemaModel schema)
		{
			return schema == null || this.TestType(schema, JsonSchemaType.Object);
		}

		// Token: 0x060001D1 RID: 465 RVA: 0x00008568 File Offset: 0x00006768
		private bool TestType(JsonSchemaModel currentSchema, JsonSchemaType currentType)
		{
			if (!JsonSchemaGenerator.HasFlag(new JsonSchemaType?(currentSchema.Type), currentType))
			{
				this.RaiseError("Invalid type. Expected {0} but got {1}.".FormatWith(CultureInfo.InvariantCulture, new object[]
				{
					currentSchema.Type,
					currentType
				}), currentSchema);
				return false;
			}
			return true;
		}

		// Token: 0x060001D2 RID: 466 RVA: 0x000085D0 File Offset: 0x000067D0
		bool IJsonLineInfo.HasLineInfo()
		{
			IJsonLineInfo jsonLineInfo = this._reader as IJsonLineInfo;
			return jsonLineInfo != null && jsonLineInfo.HasLineInfo();
		}

		// Token: 0x17000044 RID: 68
		// (get) Token: 0x060001D3 RID: 467 RVA: 0x000085FC File Offset: 0x000067FC
		int IJsonLineInfo.LineNumber
		{
			get
			{
				IJsonLineInfo jsonLineInfo = this._reader as IJsonLineInfo;
				if (jsonLineInfo == null)
				{
					return 0;
				}
				return jsonLineInfo.LineNumber;
			}
		}

		// Token: 0x17000045 RID: 69
		// (get) Token: 0x060001D4 RID: 468 RVA: 0x00008628 File Offset: 0x00006828
		int IJsonLineInfo.LinePosition
		{
			get
			{
				IJsonLineInfo jsonLineInfo = this._reader as IJsonLineInfo;
				if (jsonLineInfo == null)
				{
					return 0;
				}
				return jsonLineInfo.LinePosition;
			}
		}

		// Token: 0x04000075 RID: 117
		private readonly JsonReader _reader;

		// Token: 0x04000076 RID: 118
		private readonly Stack<JsonValidatingReader.SchemaScope> _stack;

		// Token: 0x04000077 RID: 119
		private JsonSchema _schema;

		// Token: 0x04000078 RID: 120
		private JsonSchemaModel _model;

		// Token: 0x04000079 RID: 121
		private JsonValidatingReader.SchemaScope _currentScope;

		// Token: 0x020000A9 RID: 169
		private class SchemaScope
		{
			// Token: 0x17000136 RID: 310
			// (get) Token: 0x060007B9 RID: 1977 RVA: 0x0001EAD4 File Offset: 0x0001CCD4
			// (set) Token: 0x060007BA RID: 1978 RVA: 0x0001EADC File Offset: 0x0001CCDC
			public string CurrentPropertyName { get; set; }

			// Token: 0x17000137 RID: 311
			// (get) Token: 0x060007BB RID: 1979 RVA: 0x0001EAE8 File Offset: 0x0001CCE8
			// (set) Token: 0x060007BC RID: 1980 RVA: 0x0001EAF0 File Offset: 0x0001CCF0
			public int ArrayItemCount { get; set; }

			// Token: 0x17000138 RID: 312
			// (get) Token: 0x060007BD RID: 1981 RVA: 0x0001EAFC File Offset: 0x0001CCFC
			public JsonSchemaModel Schema
			{
				get
				{
					return this._schema;
				}
			}

			// Token: 0x17000139 RID: 313
			// (get) Token: 0x060007BE RID: 1982 RVA: 0x0001EB04 File Offset: 0x0001CD04
			public Dictionary<string, bool> RequiredProperties
			{
				get
				{
					return this._requiredProperties;
				}
			}

			// Token: 0x1700013A RID: 314
			// (get) Token: 0x060007BF RID: 1983 RVA: 0x0001EB0C File Offset: 0x0001CD0C
			public JTokenType TokenType
			{
				get
				{
					return this._tokenType;
				}
			}

			// Token: 0x060007C0 RID: 1984 RVA: 0x0001EB14 File Offset: 0x0001CD14
			public SchemaScope(JTokenType tokenType, JsonSchemaModel schema)
			{
				this._tokenType = tokenType;
				this._schema = schema;
				if (this._schema != null && this._schema.Properties != null)
				{
					this._requiredProperties = this.GetRequiredProperties(this._schema).Distinct<string>().ToDictionary((string p) => p, (string p) => false);
				}
			}

			// Token: 0x060007C1 RID: 1985 RVA: 0x0001EBB0 File Offset: 0x0001CDB0
			private IEnumerable<string> GetRequiredProperties(JsonSchemaModel schema)
			{
				return from p in schema.Properties
				where !p.Value.Optional
				select p.Key;
			}

			// Token: 0x0400024A RID: 586
			private readonly JTokenType _tokenType;

			// Token: 0x0400024B RID: 587
			private readonly JsonSchemaModel _schema;

			// Token: 0x0400024C RID: 588
			private readonly Dictionary<string, bool> _requiredProperties;
		}
	}
}
