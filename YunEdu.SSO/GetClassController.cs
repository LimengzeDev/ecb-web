using System;
using System.Web.Http;

namespace YunEdu.SSO
{
	// Token: 0x02000011 RID: 17
	public class GetClassController : ApiController
	{
		// Token: 0x06000034 RID: 52 RVA: 0x00002678 File Offset: 0x00000878
		public string GetHomePage()
		{
			return "获取班级列表";
		}

		// Token: 0x06000035 RID: 53 RVA: 0x00002690 File Offset: 0x00000890
		[HttpPost]
		public ClassList GetClassInfoToken(AreaInfoParam r)
		{
			return LoginApp.GetClass(r.appKey, r.appSecret, r.ColumnId);
		}
	}
}
