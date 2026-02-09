using System;
using System.Web.Http;

namespace YunEdu.SSO
{
	// Token: 0x0200000C RID: 12
	public class GetClassStudentController : ApiController
	{
		// Token: 0x06000025 RID: 37 RVA: 0x000024F8 File Offset: 0x000006F8
		public string GetHomePage()
		{
			return "获取班级成员信息列表";
		}

		// Token: 0x06000026 RID: 38 RVA: 0x00002510 File Offset: 0x00000710
		[HttpPost]
		public ClassStudent GetClassInfoToken(Class r)
		{
			return LoginApp.GetClassStudent(r.appKey, r.appSecret, r.ClassID);
		}
	}
}
