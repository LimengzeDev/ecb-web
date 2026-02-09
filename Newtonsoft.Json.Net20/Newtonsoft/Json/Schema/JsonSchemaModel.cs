using System;
using System.Collections.Generic;
using Newtonsoft.Json.Linq;
using Newtonsoft.Json.Utilities;

namespace Newtonsoft.Json.Schema
{
	// Token: 0x02000042 RID: 66
	internal class JsonSchemaModel
	{
		// Token: 0x17000095 RID: 149
		// (get) Token: 0x060003C0 RID: 960 RVA: 0x0000F184 File Offset: 0x0000D384
		// (set) Token: 0x060003C1 RID: 961 RVA: 0x0000F18C File Offset: 0x0000D38C
		public bool Optional { get; set; }

		// Token: 0x17000096 RID: 150
		// (get) Token: 0x060003C2 RID: 962 RVA: 0x0000F198 File Offset: 0x0000D398
		// (set) Token: 0x060003C3 RID: 963 RVA: 0x0000F1A0 File Offset: 0x0000D3A0
		public JsonSchemaType Type { get; set; }

		// Token: 0x17000097 RID: 151
		// (get) Token: 0x060003C4 RID: 964 RVA: 0x0000F1AC File Offset: 0x0000D3AC
		// (set) Token: 0x060003C5 RID: 965 RVA: 0x0000F1B4 File Offset: 0x0000D3B4
		public int? MinimumLength { get; set; }

		// Token: 0x17000098 RID: 152
		// (get) Token: 0x060003C6 RID: 966 RVA: 0x0000F1C0 File Offset: 0x0000D3C0
		// (set) Token: 0x060003C7 RID: 967 RVA: 0x0000F1C8 File Offset: 0x0000D3C8
		public int? MaximumLength { get; set; }

		// Token: 0x17000099 RID: 153
		// (get) Token: 0x060003C8 RID: 968 RVA: 0x0000F1D4 File Offset: 0x0000D3D4
		// (set) Token: 0x060003C9 RID: 969 RVA: 0x0000F1DC File Offset: 0x0000D3DC
		public int? MaximumDecimals { get; set; }

		// Token: 0x1700009A RID: 154
		// (get) Token: 0x060003CA RID: 970 RVA: 0x0000F1E8 File Offset: 0x0000D3E8
		// (set) Token: 0x060003CB RID: 971 RVA: 0x0000F1F0 File Offset: 0x0000D3F0
		public double? Minimum { get; set; }

		// Token: 0x1700009B RID: 155
		// (get) Token: 0x060003CC RID: 972 RVA: 0x0000F1FC File Offset: 0x0000D3FC
		// (set) Token: 0x060003CD RID: 973 RVA: 0x0000F204 File Offset: 0x0000D404
		public double? Maximum { get; set; }

		// Token: 0x1700009C RID: 156
		// (get) Token: 0x060003CE RID: 974 RVA: 0x0000F210 File Offset: 0x0000D410
		// (set) Token: 0x060003CF RID: 975 RVA: 0x0000F218 File Offset: 0x0000D418
		public int? MinimumItems { get; set; }

		// Token: 0x1700009D RID: 157
		// (get) Token: 0x060003D0 RID: 976 RVA: 0x0000F224 File Offset: 0x0000D424
		// (set) Token: 0x060003D1 RID: 977 RVA: 0x0000F22C File Offset: 0x0000D42C
		public int? MaximumItems { get; set; }

		// Token: 0x1700009E RID: 158
		// (get) Token: 0x060003D2 RID: 978 RVA: 0x0000F238 File Offset: 0x0000D438
		// (set) Token: 0x060003D3 RID: 979 RVA: 0x0000F240 File Offset: 0x0000D440
		public IList<string> Patterns { get; set; }

		// Token: 0x1700009F RID: 159
		// (get) Token: 0x060003D4 RID: 980 RVA: 0x0000F24C File Offset: 0x0000D44C
		// (set) Token: 0x060003D5 RID: 981 RVA: 0x0000F254 File Offset: 0x0000D454
		public IList<JsonSchemaModel> Items { get; set; }

		// Token: 0x170000A0 RID: 160
		// (get) Token: 0x060003D6 RID: 982 RVA: 0x0000F260 File Offset: 0x0000D460
		// (set) Token: 0x060003D7 RID: 983 RVA: 0x0000F268 File Offset: 0x0000D468
		public IDictionary<string, JsonSchemaModel> Properties { get; set; }

		// Token: 0x170000A1 RID: 161
		// (get) Token: 0x060003D8 RID: 984 RVA: 0x0000F274 File Offset: 0x0000D474
		// (set) Token: 0x060003D9 RID: 985 RVA: 0x0000F27C File Offset: 0x0000D47C
		public JsonSchemaModel AdditionalProperties { get; set; }

		// Token: 0x170000A2 RID: 162
		// (get) Token: 0x060003DA RID: 986 RVA: 0x0000F288 File Offset: 0x0000D488
		// (set) Token: 0x060003DB RID: 987 RVA: 0x0000F290 File Offset: 0x0000D490
		public bool AllowAdditionalProperties { get; set; }

		// Token: 0x170000A3 RID: 163
		// (get) Token: 0x060003DC RID: 988 RVA: 0x0000F29C File Offset: 0x0000D49C
		// (set) Token: 0x060003DD RID: 989 RVA: 0x0000F2A4 File Offset: 0x0000D4A4
		public IList<JToken> Enum { get; set; }

		// Token: 0x170000A4 RID: 164
		// (get) Token: 0x060003DE RID: 990 RVA: 0x0000F2B0 File Offset: 0x0000D4B0
		// (set) Token: 0x060003DF RID: 991 RVA: 0x0000F2B8 File Offset: 0x0000D4B8
		public JsonSchemaType Disallow { get; set; }

		// Token: 0x060003E0 RID: 992 RVA: 0x0000F2C4 File Offset: 0x0000D4C4
		public JsonSchemaModel()
		{
			this.Type = JsonSchemaType.Any;
			this.AllowAdditionalProperties = true;
			this.Optional = true;
		}

		// Token: 0x060003E1 RID: 993 RVA: 0x0000F2F4 File Offset: 0x0000D4F4
		public static JsonSchemaModel Create(IList<JsonSchema> schemata)
		{
			JsonSchemaModel jsonSchemaModel = new JsonSchemaModel();
			foreach (JsonSchema schema in schemata)
			{
				JsonSchemaModel.Combine(jsonSchemaModel, schema);
			}
			return jsonSchemaModel;
		}

		// Token: 0x060003E2 RID: 994 RVA: 0x0000F34C File Offset: 0x0000D54C
		private static void Combine(JsonSchemaModel model, JsonSchema schema)
		{
			model.Optional = (model.Optional && (schema.Optional ?? false));
			model.Type &= (schema.Type ?? JsonSchemaType.Any);
			model.MinimumLength = MathUtils.Max(model.MinimumLength, schema.MinimumLength);
			model.MaximumLength = MathUtils.Min(model.MaximumLength, schema.MaximumLength);
			model.MaximumDecimals = MathUtils.Min(model.MaximumDecimals, schema.MaximumDecimals);
			model.Minimum = MathUtils.Max(model.Minimum, schema.Minimum);
			model.Maximum = MathUtils.Max(model.Maximum, schema.Maximum);
			model.MinimumItems = MathUtils.Max(model.MinimumItems, schema.MinimumItems);
			model.MaximumItems = MathUtils.Min(model.MaximumItems, schema.MaximumItems);
			model.AllowAdditionalProperties = (model.AllowAdditionalProperties && schema.AllowAdditionalProperties);
			if (schema.Enum != null)
			{
				if (model.Enum == null)
				{
					model.Enum = new List<JToken>();
				}
				model.Enum.AddRangeDistinct(schema.Enum, new JTokenEqualityComparer());
			}
			model.Disallow |= (schema.Disallow ?? JsonSchemaType.None);
			if (schema.Pattern != null)
			{
				if (model.Patterns == null)
				{
					model.Patterns = new List<string>();
				}
				model.Patterns.AddDistinct(schema.Pattern);
			}
		}
	}
}
