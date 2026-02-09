using System;

namespace YunEdu.Model
{
	// Token: 0x02000064 RID: 100
	public class RegisterCode
	{
		// Token: 0x1700057F RID: 1407
		// (get) Token: 0x06000B5F RID: 2911 RVA: 0x000080EE File Offset: 0x000070EE
		// (set) Token: 0x06000B60 RID: 2912 RVA: 0x000080F6 File Offset: 0x000070F6
		public string Domain { get; set; }

		// Token: 0x17000580 RID: 1408
		// (get) Token: 0x06000B61 RID: 2913 RVA: 0x000080FF File Offset: 0x000070FF
		// (set) Token: 0x06000B62 RID: 2914 RVA: 0x00008107 File Offset: 0x00007107
		public DateTime ExpireTime { get; set; }

		// Token: 0x17000581 RID: 1409
		// (get) Token: 0x06000B63 RID: 2915 RVA: 0x00008110 File Offset: 0x00007110
		// (set) Token: 0x06000B64 RID: 2916 RVA: 0x00008118 File Offset: 0x00007118
		public int PromptDays { get; set; }

		// Token: 0x17000582 RID: 1410
		// (get) Token: 0x06000B65 RID: 2917 RVA: 0x00008121 File Offset: 0x00007121
		// (set) Token: 0x06000B66 RID: 2918 RVA: 0x00008129 File Offset: 0x00007129
		public int ExpireDo { get; set; }

		// Token: 0x17000583 RID: 1411
		// (get) Token: 0x06000B67 RID: 2919 RVA: 0x00008132 File Offset: 0x00007132
		// (set) Token: 0x06000B68 RID: 2920 RVA: 0x0000813A File Offset: 0x0000713A
		public string ExpireContent { get; set; }

		// Token: 0x17000584 RID: 1412
		// (get) Token: 0x06000B69 RID: 2921 RVA: 0x00008143 File Offset: 0x00007143
		// (set) Token: 0x06000B6A RID: 2922 RVA: 0x0000814B File Offset: 0x0000714B
		public string PromptContent { get; set; }
	}
}
