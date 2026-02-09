using System;
using System.Collections.Generic;

namespace YunEdu.SSO
{
	// Token: 0x02000027 RID: 39
	public class TeacherList : BisicMsg
	{
		// Token: 0x1700004C RID: 76
		// (get) Token: 0x060000DA RID: 218 RVA: 0x00003098 File Offset: 0x00001298
		// (set) Token: 0x060000DB RID: 219 RVA: 0x000030AF File Offset: 0x000012AF
		public List<TeacherInfo> data { get; set; }
	}
}
