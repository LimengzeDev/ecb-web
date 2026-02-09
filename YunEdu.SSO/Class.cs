using System;

namespace YunEdu.SSO
{
	// Token: 0x02000017 RID: 23
	public class Class : ValidateModel
	{
		// Token: 0x17000011 RID: 17
		// (get) Token: 0x06000054 RID: 84 RVA: 0x000028B8 File Offset: 0x00000AB8
		// (set) Token: 0x06000055 RID: 85 RVA: 0x000028CF File Offset: 0x00000ACF
		public new string appKey { get; set; }

		// Token: 0x17000012 RID: 18
		// (get) Token: 0x06000056 RID: 86 RVA: 0x000028D8 File Offset: 0x00000AD8
		// (set) Token: 0x06000057 RID: 87 RVA: 0x000028EF File Offset: 0x00000AEF
		public new string appSecret { get; set; }

		// Token: 0x17000013 RID: 19
		// (get) Token: 0x06000058 RID: 88 RVA: 0x000028F8 File Offset: 0x00000AF8
		// (set) Token: 0x06000059 RID: 89 RVA: 0x0000290F File Offset: 0x00000B0F
		public string ClassID { get; set; }
	}
}
