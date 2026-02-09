using System;
using System.Collections.Generic;

namespace YunEdu.SSO
{
	// Token: 0x02000024 RID: 36
	public class TeachClassInfo : BisicMsg
	{
		// Token: 0x17000049 RID: 73
		// (get) Token: 0x060000D1 RID: 209 RVA: 0x00003020 File Offset: 0x00001220
		// (set) Token: 0x060000D2 RID: 210 RVA: 0x00003037 File Offset: 0x00001237
		public List<TeachInfo> data { get; set; }
	}
}
