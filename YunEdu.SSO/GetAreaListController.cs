using System;
using System.Web.Http;

namespace YunEdu.SSO
{
	// Token: 0x0200000F RID: 15
	public class GetAreaListController : ApiController
	{
		// Token: 0x0600002E RID: 46 RVA: 0x000025DC File Offset: 0x000007DC
		public string GetHomePage()
		{
			return "获取下属地区信息列表";
		}

		// Token: 0x0600002F RID: 47 RVA: 0x000025F4 File Offset: 0x000007F4
		[HttpPost]
		public AreaList GetAreaList(AreaInfoParam r)
		{
			return LoginApp.GetAreaList(r.appKey, r.appSecret, r.ColumnId);
		}
	}
}
