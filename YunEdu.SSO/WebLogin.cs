using System;

namespace YunEdu.SSO
{
	// Token: 0x0200002A RID: 42
	public class WebLogin
	{
		// Token: 0x17000059 RID: 89
		// (get) Token: 0x060000F7 RID: 247 RVA: 0x00003250 File Offset: 0x00001450
		// (set) Token: 0x060000F8 RID: 248 RVA: 0x00003267 File Offset: 0x00001467
		public bool IsValidate { get; set; }

		// Token: 0x1700005A RID: 90
		// (get) Token: 0x060000F9 RID: 249 RVA: 0x00003270 File Offset: 0x00001470
		// (set) Token: 0x060000FA RID: 250 RVA: 0x00003287 File Offset: 0x00001487
		public string resultStr { get; set; }

		// Token: 0x1700005B RID: 91
		// (get) Token: 0x060000FB RID: 251 RVA: 0x00003290 File Offset: 0x00001490
		// (set) Token: 0x060000FC RID: 252 RVA: 0x000032A7 File Offset: 0x000014A7
		public string Token { get; set; }
	}
}
