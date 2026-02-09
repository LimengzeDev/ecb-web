using System;
using System.Web.Http;

namespace YunEdu.SSO
{
	// Token: 0x02000013 RID: 19
	public class CheckUserController : ApiController
	{
		// Token: 0x0600003A RID: 58 RVA: 0x0000271C File Offset: 0x0000091C
		public string GetHomePage()
		{
			return "通过HttpPost验证用户是否有效，需要参数：username(用户名),password(用户密码).";
		}

		// Token: 0x0600003B RID: 59 RVA: 0x00002734 File Offset: 0x00000934
		[HttpPost]
		public CheckResult Check(CheckModel c)
		{
			return LoginApp.CheckUser(c.UserName, c.PassWord);
		}
	}
}
