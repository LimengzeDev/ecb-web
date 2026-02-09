using System;
using Newtonsoft.Json.Utilities;

namespace Newtonsoft.Json.Schema
{
	// Token: 0x02000089 RID: 137
	public class ValidationEventArgs : EventArgs
	{
		// Token: 0x060006D7 RID: 1751 RVA: 0x0001728F File Offset: 0x0001548F
		internal ValidationEventArgs(JsonSchemaException ex)
		{
			ValidationUtils.ArgumentNotNull(ex, "ex");
			this._ex = ex;
		}

		// Token: 0x17000159 RID: 345
		// (get) Token: 0x060006D8 RID: 1752 RVA: 0x000172A9 File Offset: 0x000154A9
		public JsonSchemaException Exception
		{
			get
			{
				return this._ex;
			}
		}

		// Token: 0x1700015A RID: 346
		// (get) Token: 0x060006D9 RID: 1753 RVA: 0x000172B1 File Offset: 0x000154B1
		public string Path
		{
			get
			{
				return this._ex.Path;
			}
		}

		// Token: 0x1700015B RID: 347
		// (get) Token: 0x060006DA RID: 1754 RVA: 0x000172BE File Offset: 0x000154BE
		public string Message
		{
			get
			{
				return this._ex.Message;
			}
		}

		// Token: 0x040001F1 RID: 497
		private readonly JsonSchemaException _ex;
	}
}
