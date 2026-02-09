using System;
using System.Web.Http;

namespace YunEdu.SSO
{
	// Token: 0x0200000B RID: 11
	public class GetChildOrSelfController : ApiController
	{
		// Token: 0x06000022 RID: 34 RVA: 0x000024AC File Offset: 0x000006AC
		public string GetHomePage()
		{
			return "获取家长用户小孩或学生自己的信息列表";
		}

		// Token: 0x06000023 RID: 35 RVA: 0x000024C4 File Offset: 0x000006C4
		[HttpPost]
		public ReturnChild GetChildTokenTime(UserIdParam r)
		{
			return LoginApp.GetChildByUserID(r.appKey, r.appSecret, r.UserId);
		}
	}
}
