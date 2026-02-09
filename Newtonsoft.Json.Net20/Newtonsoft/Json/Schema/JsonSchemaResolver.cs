using System;
using System.Collections.Generic;
using System.Linq;

namespace Newtonsoft.Json.Schema
{
	// Token: 0x02000046 RID: 70
	public class JsonSchemaResolver
	{
		// Token: 0x170000AA RID: 170
		// (get) Token: 0x060003FC RID: 1020 RVA: 0x0000FAB0 File Offset: 0x0000DCB0
		// (set) Token: 0x060003FD RID: 1021 RVA: 0x0000FAB8 File Offset: 0x0000DCB8
		public IList<JsonSchema> LoadedSchemas { get; protected set; }

		// Token: 0x060003FE RID: 1022 RVA: 0x0000FAC4 File Offset: 0x0000DCC4
		public JsonSchemaResolver()
		{
			this.LoadedSchemas = new List<JsonSchema>();
		}

		// Token: 0x060003FF RID: 1023 RVA: 0x0000FAD8 File Offset: 0x0000DCD8
		public virtual JsonSchema GetSchema(string id)
		{
			return this.LoadedSchemas.SingleOrDefault((JsonSchema s) => s.Id == id);
		}
	}
}
