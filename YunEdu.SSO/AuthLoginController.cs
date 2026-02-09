using System;
using System.Web;
using System.Web.Http;

namespace YunEdu.SSO
{
	// Token: 0x02000006 RID: 6
	public class AuthLoginController : ApiController
	{
		// Token: 0x06000014 RID: 20 RVA: 0x00002334 File Offset: 0x00000534
		public string GetHomePage()
		{
			return "单点登录Api";
		}

		// Token: 0x06000015 RID: 21 RVA: 0x0000234C File Offset: 0x0000054C
		[HttpPost]
		public WebLogin Login(LoginModel l)
		{
			return LoginApp.Login(l, HttpContext.Current);
		}
	}
}
