using System;
using YunEdu.Weixin.Entities.Call;
using YunEdu.Weixin.Utilities;

namespace YunEdu.Weixin.Apis
{
	// Token: 0x02000002 RID: 2
	public class QyDeptApi
	{
		// Token: 0x17000001 RID: 1
		// (get) Token: 0x06000001 RID: 1 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x06000002 RID: 2 RVA: 0x00002058 File Offset: 0x00000258
		public string ConfigId { get; set; }

		// Token: 0x06000003 RID: 3 RVA: 0x00002061 File Offset: 0x00000261
		public QyDeptApi()
		{
		}

		// Token: 0x06000004 RID: 4 RVA: 0x00002069 File Offset: 0x00000269
		public QyDeptApi(string configId)
		{
			this.ConfigId = configId;
		}

		// Token: 0x06000005 RID: 5 RVA: 0x00002078 File Offset: 0x00000278
		public QyGetDeptResult GetDeptList(string deptId = "")
		{
			string accessToken = CommonApi.GetAccessToken(this.ConfigId);
			if (!string.IsNullOrEmpty(accessToken))
			{
				string text = "https://qyapi.weixin.qq.com/cgi-bin/department/list?access_token=" + accessToken;
				if (!string.IsNullOrEmpty(deptId))
				{
					text = text + "&id=" + deptId;
				}
				return CommonHttpUtility.HttpGet<QyGetDeptResult>(text, "");
			}
			return null;
		}
	}
}
