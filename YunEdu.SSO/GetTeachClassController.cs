using System;
using System.Web.Http;

namespace YunEdu.SSO
{
	// Token: 0x0200000D RID: 13
	public class GetTeachClassController : ApiController
	{
		// Token: 0x06000028 RID: 40 RVA: 0x00002544 File Offset: 0x00000744
		public string GetHomePage()
		{
			return "获取教师任教信息";
		}

		// Token: 0x06000029 RID: 41 RVA: 0x0000255C File Offset: 0x0000075C
		[HttpPost]
		public TeachClassInfo GetTeachClassToken(UserIdParam r)
		{
			return LoginApp.GetTeachClass(r.appKey, r.appSecret, r.UserId);
		}
	}
}
