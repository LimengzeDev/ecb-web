using System;
using System.Web.Http;

namespace YunEdu.SSO
{
	// Token: 0x0200000A RID: 10
	public class RefreshController : ApiController
	{
		// Token: 0x0600001F RID: 31 RVA: 0x00002460 File Offset: 0x00000660
		public string GetHomePage()
		{
			return "刷新token时间";
		}

		// Token: 0x06000020 RID: 32 RVA: 0x00002478 File Offset: 0x00000678
		[HttpPost]
		public bool RefreshTokenTime(ValidateModel r)
		{
			return LoginApp.RefreshTokenTime(r.appKey, r.appSecret, r.token);
		}
	}
}
