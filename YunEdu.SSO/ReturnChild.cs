using System;
using System.Collections.Generic;

namespace YunEdu.SSO
{
	// Token: 0x0200001B RID: 27
	public class ReturnChild : BisicMsg
	{
		// Token: 0x1700001A RID: 26
		// (get) Token: 0x0600006A RID: 106 RVA: 0x000029F8 File Offset: 0x00000BF8
		// (set) Token: 0x0600006B RID: 107 RVA: 0x00002A0F File Offset: 0x00000C0F
		public List<StudentInfo> data { get; set; }
	}
}
