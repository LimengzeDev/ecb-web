using System;

namespace OA.SSO
{
	// Token: 0x02000005 RID: 5
	public class AuthResult
	{
		// Token: 0x17000009 RID: 9
		// (get) Token: 0x06000019 RID: 25 RVA: 0x00002E6C File Offset: 0x0000106C
		// (set) Token: 0x0600001A RID: 26 RVA: 0x00002E74 File Offset: 0x00001074
		public string ErrorMsg { get; set; }

		// Token: 0x1700000A RID: 10
		// (get) Token: 0x0600001B RID: 27 RVA: 0x00002E7D File Offset: 0x0000107D
		// (set) Token: 0x0600001C RID: 28 RVA: 0x00002E85 File Offset: 0x00001085
		public WebLoginUser User { get; set; }
	}
}
