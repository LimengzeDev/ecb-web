using System;

namespace ECB.API.Web.api
{
	// Token: 0x0200008E RID: 142
	internal class ResultInfo
	{
		// Token: 0x17000106 RID: 262
		// (get) Token: 0x06000590 RID: 1424 RVA: 0x00089EA0 File Offset: 0x000880A0
		// (set) Token: 0x06000591 RID: 1425 RVA: 0x00089EB7 File Offset: 0x000880B7
		public string code { get; set; }

		// Token: 0x17000107 RID: 263
		// (get) Token: 0x06000592 RID: 1426 RVA: 0x00089EC0 File Offset: 0x000880C0
		// (set) Token: 0x06000593 RID: 1427 RVA: 0x00089ED7 File Offset: 0x000880D7
		public string msg { get; set; }

		// Token: 0x06000594 RID: 1428 RVA: 0x00089EE0 File Offset: 0x000880E0
		public ResultInfo(string _code, string _msg)
		{
			this.code = _code;
			this.msg = _msg;
		}
	}
}
