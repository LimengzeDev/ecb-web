using System;
using Newtonsoft.Json.Utilities;

namespace Newtonsoft.Json.Schema
{
	// Token: 0x02000049 RID: 73
	public class ValidationEventArgs : EventArgs
	{
		// Token: 0x06000407 RID: 1031 RVA: 0x0001028C File Offset: 0x0000E48C
		internal ValidationEventArgs(JsonSchemaException ex)
		{
			ValidationUtils.ArgumentNotNull(ex, "ex");
			this._ex = ex;
		}

		// Token: 0x170000AB RID: 171
		// (get) Token: 0x06000408 RID: 1032 RVA: 0x000102A8 File Offset: 0x0000E4A8
		public JsonSchemaException Exception
		{
			get
			{
				return this._ex;
			}
		}

		// Token: 0x170000AC RID: 172
		// (get) Token: 0x06000409 RID: 1033 RVA: 0x000102B0 File Offset: 0x0000E4B0
		public string Message
		{
			get
			{
				return this._ex.Message;
			}
		}

		// Token: 0x04000109 RID: 265
		private readonly JsonSchemaException _ex;
	}
}
