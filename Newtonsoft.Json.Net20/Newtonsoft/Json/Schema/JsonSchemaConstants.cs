using System;
using System.Collections.Generic;

namespace Newtonsoft.Json.Schema
{
	// Token: 0x0200005F RID: 95
	internal static class JsonSchemaConstants
	{
		// Token: 0x0400016A RID: 362
		public const string TypePropertyName = "type";

		// Token: 0x0400016B RID: 363
		public const string PropertiesPropertyName = "properties";

		// Token: 0x0400016C RID: 364
		public const string ItemsPropertyName = "items";

		// Token: 0x0400016D RID: 365
		public const string OptionalPropertyName = "optional";

		// Token: 0x0400016E RID: 366
		public const string AdditionalPropertiesPropertyName = "additionalProperties";

		// Token: 0x0400016F RID: 367
		public const string RequiresPropertyName = "requires";

		// Token: 0x04000170 RID: 368
		public const string IdentityPropertyName = "identity";

		// Token: 0x04000171 RID: 369
		public const string MinimumPropertyName = "minimum";

		// Token: 0x04000172 RID: 370
		public const string MaximumPropertyName = "maximum";

		// Token: 0x04000173 RID: 371
		public const string MinimumItemsPropertyName = "minItems";

		// Token: 0x04000174 RID: 372
		public const string MaximumItemsPropertyName = "maxItems";

		// Token: 0x04000175 RID: 373
		public const string PatternPropertyName = "pattern";

		// Token: 0x04000176 RID: 374
		public const string MaximumLengthPropertyName = "maxLength";

		// Token: 0x04000177 RID: 375
		public const string MinimumLengthPropertyName = "minLength";

		// Token: 0x04000178 RID: 376
		public const string EnumPropertyName = "enum";

		// Token: 0x04000179 RID: 377
		public const string OptionsPropertyName = "options";

		// Token: 0x0400017A RID: 378
		public const string ReadOnlyPropertyName = "readonly";

		// Token: 0x0400017B RID: 379
		public const string TitlePropertyName = "title";

		// Token: 0x0400017C RID: 380
		public const string DescriptionPropertyName = "description";

		// Token: 0x0400017D RID: 381
		public const string FormatPropertyName = "format";

		// Token: 0x0400017E RID: 382
		public const string DefaultPropertyName = "default";

		// Token: 0x0400017F RID: 383
		public const string TransientPropertyName = "transient";

		// Token: 0x04000180 RID: 384
		public const string MaximumDecimalsPropertyName = "maxDecimal";

		// Token: 0x04000181 RID: 385
		public const string HiddenPropertyName = "hidden";

		// Token: 0x04000182 RID: 386
		public const string DisallowPropertyName = "disallow";

		// Token: 0x04000183 RID: 387
		public const string ExtendsPropertyName = "extends";

		// Token: 0x04000184 RID: 388
		public const string IdPropertyName = "id";

		// Token: 0x04000185 RID: 389
		public const string OptionValuePropertyName = "value";

		// Token: 0x04000186 RID: 390
		public const string OptionLabelPropertyName = "label";

		// Token: 0x04000187 RID: 391
		public const string ReferencePropertyName = "$ref";

		// Token: 0x04000188 RID: 392
		public static readonly IDictionary<string, JsonSchemaType> JsonSchemaTypeMapping = new Dictionary<string, JsonSchemaType>
		{
			{
				"string",
				JsonSchemaType.String
			},
			{
				"object",
				JsonSchemaType.Object
			},
			{
				"integer",
				JsonSchemaType.Integer
			},
			{
				"number",
				JsonSchemaType.Float
			},
			{
				"null",
				JsonSchemaType.Null
			},
			{
				"boolean",
				JsonSchemaType.Boolean
			},
			{
				"array",
				JsonSchemaType.Array
			},
			{
				"any",
				JsonSchemaType.Any
			}
		};
	}
}
