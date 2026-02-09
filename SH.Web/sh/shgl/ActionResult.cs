using System;

namespace SH.Web.sh.shgl
{
	// Token: 0x02000007 RID: 7
	public class ActionResult
	{
		// Token: 0x17000002 RID: 2
		// (get) Token: 0x06000021 RID: 33 RVA: 0x000086D0 File Offset: 0x000068D0
		// (set) Token: 0x06000022 RID: 34 RVA: 0x000086E7 File Offset: 0x000068E7
		public string code { get; set; }

		// Token: 0x17000003 RID: 3
		// (get) Token: 0x06000023 RID: 35 RVA: 0x000086F0 File Offset: 0x000068F0
		// (set) Token: 0x06000024 RID: 36 RVA: 0x00008707 File Offset: 0x00006907
		public string msg { get; set; }

		// Token: 0x17000004 RID: 4
		// (get) Token: 0x06000025 RID: 37 RVA: 0x00008710 File Offset: 0x00006910
		// (set) Token: 0x06000026 RID: 38 RVA: 0x00008727 File Offset: 0x00006927
		public string detail_code { get; set; }

		// Token: 0x17000005 RID: 5
		// (get) Token: 0x06000027 RID: 39 RVA: 0x00008730 File Offset: 0x00006930
		// (set) Token: 0x06000028 RID: 40 RVA: 0x00008747 File Offset: 0x00006947
		public object data { get; set; }
	}
}
