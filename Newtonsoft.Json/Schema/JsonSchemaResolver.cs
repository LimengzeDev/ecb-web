using System;
using System.Collections.Generic;
using System.Linq;

namespace Newtonsoft.Json.Schema
{
	// Token: 0x02000086 RID: 134
	public class JsonSchemaResolver
	{
		// Token: 0x17000158 RID: 344
		// (get) Token: 0x060006CB RID: 1739 RVA: 0x00016AC2 File Offset: 0x00014CC2
		// (set) Token: 0x060006CC RID: 1740 RVA: 0x00016ACA File Offset: 0x00014CCA
		public IList<JsonSchema> LoadedSchemas { get; protected set; }

		// Token: 0x060006CD RID: 1741 RVA: 0x00016AD3 File Offset: 0x00014CD3
		public JsonSchemaResolver()
		{
			this.LoadedSchemas = new List<JsonSchema>();
		}

		// Token: 0x060006CE RID: 1742 RVA: 0x00016B04 File Offset: 0x00014D04
		public virtual JsonSchema GetSchema(string id)
		{
			return this.LoadedSchemas.SingleOrDefault((JsonSchema s) => s.Id == id);
		}
	}
}
