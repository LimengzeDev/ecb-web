using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;

namespace Newtonsoft.Json.Schema
{
	// Token: 0x02000045 RID: 69
	internal class JsonSchemaNode
	{
		// Token: 0x170000A5 RID: 165
		// (get) Token: 0x060003EC RID: 1004 RVA: 0x0000F8E4 File Offset: 0x0000DAE4
		// (set) Token: 0x060003ED RID: 1005 RVA: 0x0000F8EC File Offset: 0x0000DAEC
		public string Id { get; private set; }

		// Token: 0x170000A6 RID: 166
		// (get) Token: 0x060003EE RID: 1006 RVA: 0x0000F8F8 File Offset: 0x0000DAF8
		// (set) Token: 0x060003EF RID: 1007 RVA: 0x0000F900 File Offset: 0x0000DB00
		public ReadOnlyCollection<JsonSchema> Schemas { get; private set; }

		// Token: 0x170000A7 RID: 167
		// (get) Token: 0x060003F0 RID: 1008 RVA: 0x0000F90C File Offset: 0x0000DB0C
		// (set) Token: 0x060003F1 RID: 1009 RVA: 0x0000F914 File Offset: 0x0000DB14
		public Dictionary<string, JsonSchemaNode> Properties { get; private set; }

		// Token: 0x170000A8 RID: 168
		// (get) Token: 0x060003F2 RID: 1010 RVA: 0x0000F920 File Offset: 0x0000DB20
		// (set) Token: 0x060003F3 RID: 1011 RVA: 0x0000F928 File Offset: 0x0000DB28
		public List<JsonSchemaNode> Items { get; private set; }

		// Token: 0x170000A9 RID: 169
		// (get) Token: 0x060003F4 RID: 1012 RVA: 0x0000F934 File Offset: 0x0000DB34
		// (set) Token: 0x060003F5 RID: 1013 RVA: 0x0000F93C File Offset: 0x0000DB3C
		public JsonSchemaNode AdditionalProperties { get; set; }

		// Token: 0x060003F6 RID: 1014 RVA: 0x0000F948 File Offset: 0x0000DB48
		public JsonSchemaNode(JsonSchema schema)
		{
			this.Schemas = new ReadOnlyCollection<JsonSchema>(new JsonSchema[]
			{
				schema
			});
			this.Properties = new Dictionary<string, JsonSchemaNode>();
			this.Items = new List<JsonSchemaNode>();
			this.Id = JsonSchemaNode.GetId(this.Schemas);
		}

		// Token: 0x060003F7 RID: 1015 RVA: 0x0000F9A4 File Offset: 0x0000DBA4
		private JsonSchemaNode(JsonSchemaNode source, JsonSchema schema)
		{
			this.Schemas = new ReadOnlyCollection<JsonSchema>(source.Schemas.Union(new JsonSchema[]
			{
				schema
			}).ToList<JsonSchema>());
			this.Properties = new Dictionary<string, JsonSchemaNode>(source.Properties);
			this.Items = new List<JsonSchemaNode>(source.Items);
			this.AdditionalProperties = source.AdditionalProperties;
			this.Id = JsonSchemaNode.GetId(this.Schemas);
		}

		// Token: 0x060003F8 RID: 1016 RVA: 0x0000FA28 File Offset: 0x0000DC28
		public JsonSchemaNode Combine(JsonSchema schema)
		{
			return new JsonSchemaNode(this, schema);
		}

		// Token: 0x060003F9 RID: 1017 RVA: 0x0000FA34 File Offset: 0x0000DC34
		public static string GetId(IEnumerable<JsonSchema> schemata)
		{
			return string.Join("-", (from s in schemata
			select s.InternalId).OrderBy((string id) => id, StringComparer.Ordinal).ToArray<string>());
		}
	}
}
