using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;

namespace Newtonsoft.Json.Schema
{
	// Token: 0x02000085 RID: 133
	internal class JsonSchemaNode
	{
		// Token: 0x17000152 RID: 338
		// (get) Token: 0x060006B9 RID: 1721 RVA: 0x000168FA File Offset: 0x00014AFA
		// (set) Token: 0x060006BA RID: 1722 RVA: 0x00016902 File Offset: 0x00014B02
		public string Id { get; private set; }

		// Token: 0x17000153 RID: 339
		// (get) Token: 0x060006BB RID: 1723 RVA: 0x0001690B File Offset: 0x00014B0B
		// (set) Token: 0x060006BC RID: 1724 RVA: 0x00016913 File Offset: 0x00014B13
		public ReadOnlyCollection<JsonSchema> Schemas { get; private set; }

		// Token: 0x17000154 RID: 340
		// (get) Token: 0x060006BD RID: 1725 RVA: 0x0001691C File Offset: 0x00014B1C
		// (set) Token: 0x060006BE RID: 1726 RVA: 0x00016924 File Offset: 0x00014B24
		public Dictionary<string, JsonSchemaNode> Properties { get; private set; }

		// Token: 0x17000155 RID: 341
		// (get) Token: 0x060006BF RID: 1727 RVA: 0x0001692D File Offset: 0x00014B2D
		// (set) Token: 0x060006C0 RID: 1728 RVA: 0x00016935 File Offset: 0x00014B35
		public Dictionary<string, JsonSchemaNode> PatternProperties { get; private set; }

		// Token: 0x17000156 RID: 342
		// (get) Token: 0x060006C1 RID: 1729 RVA: 0x0001693E File Offset: 0x00014B3E
		// (set) Token: 0x060006C2 RID: 1730 RVA: 0x00016946 File Offset: 0x00014B46
		public List<JsonSchemaNode> Items { get; private set; }

		// Token: 0x17000157 RID: 343
		// (get) Token: 0x060006C3 RID: 1731 RVA: 0x0001694F File Offset: 0x00014B4F
		// (set) Token: 0x060006C4 RID: 1732 RVA: 0x00016957 File Offset: 0x00014B57
		public JsonSchemaNode AdditionalProperties { get; set; }

		// Token: 0x060006C5 RID: 1733 RVA: 0x00016960 File Offset: 0x00014B60
		public JsonSchemaNode(JsonSchema schema)
		{
			this.Schemas = new ReadOnlyCollection<JsonSchema>(new JsonSchema[]
			{
				schema
			});
			this.Properties = new Dictionary<string, JsonSchemaNode>();
			this.PatternProperties = new Dictionary<string, JsonSchemaNode>();
			this.Items = new List<JsonSchemaNode>();
			this.Id = JsonSchemaNode.GetId(this.Schemas);
		}

		// Token: 0x060006C6 RID: 1734 RVA: 0x000169BC File Offset: 0x00014BBC
		private JsonSchemaNode(JsonSchemaNode source, JsonSchema schema)
		{
			this.Schemas = new ReadOnlyCollection<JsonSchema>(source.Schemas.Union(new JsonSchema[]
			{
				schema
			}).ToList<JsonSchema>());
			this.Properties = new Dictionary<string, JsonSchemaNode>(source.Properties);
			this.PatternProperties = new Dictionary<string, JsonSchemaNode>(source.PatternProperties);
			this.Items = new List<JsonSchemaNode>(source.Items);
			this.AdditionalProperties = source.AdditionalProperties;
			this.Id = JsonSchemaNode.GetId(this.Schemas);
		}

		// Token: 0x060006C7 RID: 1735 RVA: 0x00016A46 File Offset: 0x00014C46
		public JsonSchemaNode Combine(JsonSchema schema)
		{
			return new JsonSchemaNode(this, schema);
		}

		// Token: 0x060006C8 RID: 1736 RVA: 0x00016A5C File Offset: 0x00014C5C
		public static string GetId(IEnumerable<JsonSchema> schemata)
		{
			return string.Join("-", (from s in schemata
			select s.InternalId).OrderBy((string id) => id, StringComparer.Ordinal).ToArray<string>());
		}
	}
}
