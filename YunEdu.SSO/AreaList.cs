using System;
using System.Collections.Generic;

namespace YunEdu.SSO
{
	// Token: 0x02000026 RID: 38
	public class AreaList : BisicMsg
	{
		// Token: 0x1700004B RID: 75
		// (get) Token: 0x060000D7 RID: 215 RVA: 0x00003070 File Offset: 0x00001270
		// (set) Token: 0x060000D8 RID: 216 RVA: 0x00003087 File Offset: 0x00001287
		public List<AreaInfo> data { get; set; }
	}
}
