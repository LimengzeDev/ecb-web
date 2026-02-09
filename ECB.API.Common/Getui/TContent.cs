using System;

namespace Getui
{
	// Token: 0x0200000C RID: 12
	public class TContent
	{
		// Token: 0x17000001 RID: 1
		// (get) Token: 0x06000097 RID: 151 RVA: 0x0000638D File Offset: 0x0000458D
		// (set) Token: 0x06000098 RID: 152 RVA: 0x00006395 File Offset: 0x00004595
		public string title { get; set; }

		// Token: 0x17000002 RID: 2
		// (get) Token: 0x06000099 RID: 153 RVA: 0x0000639E File Offset: 0x0000459E
		// (set) Token: 0x0600009A RID: 154 RVA: 0x000063A6 File Offset: 0x000045A6
		public string content { get; set; }

		// Token: 0x17000003 RID: 3
		// (get) Token: 0x0600009B RID: 155 RVA: 0x000063AF File Offset: 0x000045AF
		// (set) Token: 0x0600009C RID: 156 RVA: 0x000063B7 File Offset: 0x000045B7
		public TPayload payload { get; set; }
	}
}
