using System;

namespace YunEdu.Weixin.Entities
{
	// Token: 0x02000014 RID: 20
	[Serializable]
	public class QyJsonResult
	{
		// Token: 0x17000007 RID: 7
		// (get) Token: 0x06000065 RID: 101 RVA: 0x0000522E File Offset: 0x0000342E
		// (set) Token: 0x06000066 RID: 102 RVA: 0x00005236 File Offset: 0x00003436
		public ReturnCode_QY errcode { get; set; }

		// Token: 0x17000008 RID: 8
		// (get) Token: 0x06000067 RID: 103 RVA: 0x0000523F File Offset: 0x0000343F
		// (set) Token: 0x06000068 RID: 104 RVA: 0x00005247 File Offset: 0x00003447
		public string errmsg { get; set; }
	}
}
