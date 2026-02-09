using System;
using System.Collections.Generic;
using Newtonsoft.Json.Linq;
using Newtonsoft.Json.Utilities;

namespace Newtonsoft.Json.Schema
{
	// Token: 0x02000082 RID: 130
	internal class JsonSchemaModel
	{
		// Token: 0x1700013F RID: 319
		// (get) Token: 0x06000686 RID: 1670 RVA: 0x00016145 File Offset: 0x00014345
		// (set) Token: 0x06000687 RID: 1671 RVA: 0x0001614D File Offset: 0x0001434D
		public bool Required { get; set; }

		// Token: 0x17000140 RID: 320
		// (get) Token: 0x06000688 RID: 1672 RVA: 0x00016156 File Offset: 0x00014356
		// (set) Token: 0x06000689 RID: 1673 RVA: 0x0001615E File Offset: 0x0001435E
		public JsonSchemaType Type { get; set; }

		// Token: 0x17000141 RID: 321
		// (get) Token: 0x0600068A RID: 1674 RVA: 0x00016167 File Offset: 0x00014367
		// (set) Token: 0x0600068B RID: 1675 RVA: 0x0001616F File Offset: 0x0001436F
		public int? MinimumLength { get; set; }

		// Token: 0x17000142 RID: 322
		// (get) Token: 0x0600068C RID: 1676 RVA: 0x00016178 File Offset: 0x00014378
		// (set) Token: 0x0600068D RID: 1677 RVA: 0x00016180 File Offset: 0x00014380
		public int? MaximumLength { get; set; }

		// Token: 0x17000143 RID: 323
		// (get) Token: 0x0600068E RID: 1678 RVA: 0x00016189 File Offset: 0x00014389
		// (set) Token: 0x0600068F RID: 1679 RVA: 0x00016191 File Offset: 0x00014391
		public double? DivisibleBy { get; set; }

		// Token: 0x17000144 RID: 324
		// (get) Token: 0x06000690 RID: 1680 RVA: 0x0001619A File Offset: 0x0001439A
		// (set) Token: 0x06000691 RID: 1681 RVA: 0x000161A2 File Offset: 0x000143A2
		public double? Minimum { get; set; }

		// Token: 0x17000145 RID: 325
		// (get) Token: 0x06000692 RID: 1682 RVA: 0x000161AB File Offset: 0x000143AB
		// (set) Token: 0x06000693 RID: 1683 RVA: 0x000161B3 File Offset: 0x000143B3
		public double? Maximum { get; set; }

		// Token: 0x17000146 RID: 326
		// (get) Token: 0x06000694 RID: 1684 RVA: 0x000161BC File Offset: 0x000143BC
		// (set) Token: 0x06000695 RID: 1685 RVA: 0x000161C4 File Offset: 0x000143C4
		public bool ExclusiveMinimum { get; set; }

		// Token: 0x17000147 RID: 327
		// (get) Token: 0x06000696 RID: 1686 RVA: 0x000161CD File Offset: 0x000143CD
		// (set) Token: 0x06000697 RID: 1687 RVA: 0x000161D5 File Offset: 0x000143D5
		public bool ExclusiveMaximum { get; set; }

		// Token: 0x17000148 RID: 328
		// (get) Token: 0x06000698 RID: 1688 RVA: 0x000161DE File Offset: 0x000143DE
		// (set) Token: 0x06000699 RID: 1689 RVA: 0x000161E6 File Offset: 0x000143E6
		public int? MinimumItems { get; set; }

		// Token: 0x17000149 RID: 329
		// (get) Token: 0x0600069A RID: 1690 RVA: 0x000161EF File Offset: 0x000143EF
		// (set) Token: 0x0600069B RID: 1691 RVA: 0x000161F7 File Offset: 0x000143F7
		public int? MaximumItems { get; set; }

		// Token: 0x1700014A RID: 330
		// (get) Token: 0x0600069C RID: 1692 RVA: 0x00016200 File Offset: 0x00014400
		// (set) Token: 0x0600069D RID: 1693 RVA: 0x00016208 File Offset: 0x00014408
		public IList<string> Patterns { get; set; }

		// Token: 0x1700014B RID: 331
		// (get) Token: 0x0600069E RID: 1694 RVA: 0x00016211 File Offset: 0x00014411
		// (set) Token: 0x0600069F RID: 1695 RVA: 0x00016219 File Offset: 0x00014419
		public IList<JsonSchemaModel> Items { get; set; }

		// Token: 0x1700014C RID: 332
		// (get) Token: 0x060006A0 RID: 1696 RVA: 0x00016222 File Offset: 0x00014422
		// (set) Token: 0x060006A1 RID: 1697 RVA: 0x0001622A File Offset: 0x0001442A
		public IDictionary<string, JsonSchemaModel> Properties { get; set; }

		// Token: 0x1700014D RID: 333
		// (get) Token: 0x060006A2 RID: 1698 RVA: 0x00016233 File Offset: 0x00014433
		// (set) Token: 0x060006A3 RID: 1699 RVA: 0x0001623B File Offset: 0x0001443B
		public IDictionary<string, JsonSchemaModel> PatternProperties { get; set; }

		// Token: 0x1700014E RID: 334
		// (get) Token: 0x060006A4 RID: 1700 RVA: 0x00016244 File Offset: 0x00014444
		// (set) Token: 0x060006A5 RID: 1701 RVA: 0x0001624C File Offset: 0x0001444C
		public JsonSchemaModel AdditionalProperties { get; set; }

		// Token: 0x1700014F RID: 335
		// (get) Token: 0x060006A6 RID: 1702 RVA: 0x00016255 File Offset: 0x00014455
		// (set) Token: 0x060006A7 RID: 1703 RVA: 0x0001625D File Offset: 0x0001445D
		public bool AllowAdditionalProperties { get; set; }

		// Token: 0x17000150 RID: 336
		// (get) Token: 0x060006A8 RID: 1704 RVA: 0x00016266 File Offset: 0x00014466
		// (set) Token: 0x060006A9 RID: 1705 RVA: 0x0001626E File Offset: 0x0001446E
		public IList<JToken> Enum { get; set; }

		// Token: 0x17000151 RID: 337
		// (get) Token: 0x060006AA RID: 1706 RVA: 0x00016277 File Offset: 0x00014477
		// (set) Token: 0x060006AB RID: 1707 RVA: 0x0001627F File Offset: 0x0001447F
		public JsonSchemaType Disallow { get; set; }

		// Token: 0x060006AC RID: 1708 RVA: 0x00016288 File Offset: 0x00014488
		public JsonSchemaModel()
		{
			this.Type = JsonSchemaType.Any;
			this.AllowAdditionalProperties = true;
			this.Required = false;
		}

		// Token: 0x060006AD RID: 1709 RVA: 0x000162A8 File Offset: 0x000144A8
		public static JsonSchemaModel Create(IList<JsonSchema> schemata)
		{
			JsonSchemaModel jsonSchemaModel = new JsonSchemaModel();
			foreach (JsonSchema schema in schemata)
			{
				JsonSchemaModel.Combine(jsonSchemaModel, schema);
			}
			return jsonSchemaModel;
		}

		// Token: 0x060006AE RID: 1710 RVA: 0x000162F8 File Offset: 0x000144F8
		private static void Combine(JsonSchemaModel model, JsonSchema schema)
		{
			model.Required = (model.Required || (schema.Required ?? false));
			model.Type &= (schema.Type ?? JsonSchemaType.Any);
			model.MinimumLength = MathUtils.Max(model.MinimumLength, schema.MinimumLength);
			model.MaximumLength = MathUtils.Min(model.MaximumLength, schema.MaximumLength);
			model.DivisibleBy = MathUtils.Max(model.DivisibleBy, schema.DivisibleBy);
			model.Minimum = MathUtils.Max(model.Minimum, schema.Minimum);
			model.Maximum = MathUtils.Max(model.Maximum, schema.Maximum);
			model.ExclusiveMinimum = (model.ExclusiveMinimum || (schema.ExclusiveMinimum ?? false));
			model.ExclusiveMaximum = (model.ExclusiveMaximum || (schema.ExclusiveMaximum ?? false));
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
