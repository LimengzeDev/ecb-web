using System;
using System.Web.Http;

namespace YunEdu.SSO
{
	// Token: 0x02000007 RID: 7
	public class ValidateController : ApiController
	{
		// Token: 0x06000017 RID: 23 RVA: 0x00002374 File Offset: 0x00000574
		public string GetHomePage()
		{
			return "验证token是否有效";
		}

		// Token: 0x06000018 RID: 24 RVA: 0x0000238C File Offset: 0x0000058C
		[HttpPost]
		public AuthResult ValidateToken(ValidateModel v)
		{
			return LoginApp.GetUserByToken(v.appKey, v.appSecret, v.token);
		}
	}
}
