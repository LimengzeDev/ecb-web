using System;

namespace OA.WebApi
{
	// Token: 0x02000011 RID: 17
	public class UserLogin
	{
		// Token: 0x1700003D RID: 61
		// (get) Token: 0x0600009D RID: 157 RVA: 0x00004125 File Offset: 0x00002325
		// (set) Token: 0x0600009E RID: 158 RVA: 0x0000412D File Offset: 0x0000232D
		public string logonId { get; set; }

		// Token: 0x1700003E RID: 62
		// (get) Token: 0x0600009F RID: 159 RVA: 0x00004136 File Offset: 0x00002336
		// (set) Token: 0x060000A0 RID: 160 RVA: 0x0000413E File Offset: 0x0000233E
		public string password_rsainput { get; set; }

		// Token: 0x1700003F RID: 63
		// (get) Token: 0x060000A1 RID: 161 RVA: 0x00004147 File Offset: 0x00002347
		// (set) Token: 0x060000A2 RID: 162 RVA: 0x0000414F File Offset: 0x0000234F
		public bool remember_password { get; set; }
	}
}
