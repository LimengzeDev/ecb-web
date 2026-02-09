using System;
using System.Web.Http;

namespace YunEdu.SSO
{
	// Token: 0x02000012 RID: 18
	public class GetTeacherController : ApiController
	{
		// Token: 0x06000037 RID: 55 RVA: 0x000026C4 File Offset: 0x000008C4
		public string GetHomePage()
		{
			return "获取教师分页列表";
		}

		// Token: 0x06000038 RID: 56 RVA: 0x000026DC File Offset: 0x000008DC
		[HttpPost]
		public TeacherList GetClassInfoToken(TeacherInfoParam r)
		{
			return LoginApp.GetTeacher(r.appKey, r.appSecret, r.ColumnId, r.CurrentPage, r.PageSize);
		}
	}
}
