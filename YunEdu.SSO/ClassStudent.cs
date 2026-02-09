using System;
using System.Collections.Generic;

namespace YunEdu.SSO
{
	// Token: 0x0200001D RID: 29
	public class ClassStudent : BisicMsg
	{
		// Token: 0x17000027 RID: 39
		// (get) Token: 0x06000086 RID: 134 RVA: 0x00002BA8 File Offset: 0x00000DA8
		// (set) Token: 0x06000087 RID: 135 RVA: 0x00002BBF File Offset: 0x00000DBF
		public List<StudentInfo> data { get; set; }

		// Token: 0x17000028 RID: 40
		// (get) Token: 0x06000088 RID: 136 RVA: 0x00002BC8 File Offset: 0x00000DC8
		// (set) Token: 0x06000089 RID: 137 RVA: 0x00002BDF File Offset: 0x00000DDF
		public int totalRecord { get; set; }
	}
}
