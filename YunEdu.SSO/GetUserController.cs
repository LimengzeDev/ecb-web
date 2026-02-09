using System;
using System.Web;
using System.Web.Http;

namespace YunEdu.SSO
{
	// Token: 0x02000010 RID: 16
	public class GetUserController : ApiController
	{
		// Token: 0x06000031 RID: 49 RVA: 0x00002628 File Offset: 0x00000828
		public string GetHomePage()
		{
			return "获取用户信息";
		}

		// Token: 0x06000032 RID: 50 RVA: 0x00002640 File Offset: 0x00000840
		[HttpPost]
		public UserInfo GetTeachClassToken(UserIdParam r)
		{
			return LoginApp.GetUserInfo(r.appKey, r.appSecret, r.UserId, HttpContext.Current);
		}
	}
}
