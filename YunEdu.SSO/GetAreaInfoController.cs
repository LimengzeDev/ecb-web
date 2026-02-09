using System;
using System.Web.Http;

namespace YunEdu.SSO
{
	// Token: 0x0200000E RID: 14
	public class GetAreaInfoController : ApiController
	{
		// Token: 0x0600002B RID: 43 RVA: 0x00002590 File Offset: 0x00000790
		public string GetHomePage()
		{
			return "获取地区信息";
		}

		// Token: 0x0600002C RID: 44 RVA: 0x000025A8 File Offset: 0x000007A8
		[HttpPost]
		public AreaInfo GetTeachClassToken(AreaInfoParam r)
		{
			return LoginApp.GetAreaInfo(r.appKey, r.appSecret, r.ColumnId);
		}
	}
}
