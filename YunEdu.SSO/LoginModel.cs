using System;

namespace YunEdu.SSO
{
	// Token: 0x02000014 RID: 20
	public class LoginModel
	{
		// Token: 0x17000007 RID: 7
		// (get) Token: 0x0600003D RID: 61 RVA: 0x00002760 File Offset: 0x00000960
		// (set) Token: 0x0600003E RID: 62 RVA: 0x00002777 File Offset: 0x00000977
		public string AppKey { get; set; }

		// Token: 0x17000008 RID: 8
		// (get) Token: 0x0600003F RID: 63 RVA: 0x00002780 File Offset: 0x00000980
		// (set) Token: 0x06000040 RID: 64 RVA: 0x00002797 File Offset: 0x00000997
		public string AppSecret { get; set; }

		// Token: 0x17000009 RID: 9
		// (get) Token: 0x06000041 RID: 65 RVA: 0x000027A0 File Offset: 0x000009A0
		// (set) Token: 0x06000042 RID: 66 RVA: 0x000027B7 File Offset: 0x000009B7
		public string Account { get; set; }

		// Token: 0x1700000A RID: 10
		// (get) Token: 0x06000043 RID: 67 RVA: 0x000027C0 File Offset: 0x000009C0
		// (set) Token: 0x06000044 RID: 68 RVA: 0x000027D7 File Offset: 0x000009D7
		public string Password { get; set; }

		// Token: 0x1700000B RID: 11
		// (get) Token: 0x06000045 RID: 69 RVA: 0x000027E0 File Offset: 0x000009E0
		// (set) Token: 0x06000046 RID: 70 RVA: 0x000027F7 File Offset: 0x000009F7
		public bool IsRemeber { get; set; }
	}
}
