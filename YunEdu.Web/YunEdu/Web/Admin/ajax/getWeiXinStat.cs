using System;
using System.Data;
using System.Web;
using Newtonsoft.Json;
using YunEdu.BLL;

namespace YunEdu.Web.Admin.ajax
{
	// Token: 0x02000038 RID: 56
	public class getWeiXinStat : IHttpHandler
	{
		// Token: 0x06000135 RID: 309 RVA: 0x000128A4 File Offset: 0x00010AA4
		public void ProcessRequest(HttpContext context)
		{
			string text = context.Request.QueryString["type"];
			string a;
			if (!string.IsNullOrEmpty(text) && (a = text) != null)
			{
				if (a == "GetUserStatusStat")
				{
					this.GetUserStatusStat(context);
					return;
				}
				if (!(a == "GetSchoolsStat"))
				{
					return;
				}
				this.GetSchoolsStat(context);
			}
		}

		// Token: 0x06000136 RID: 310 RVA: 0x00012900 File Offset: 0x00010B00
		private void GetUserStatusStat(HttpContext context)
		{
			string s = string.Empty;
			int columnId;
			if (int.TryParse(context.Request.QueryString["columnId"], out columnId))
			{
				DataSet userConcernStat = this.bll_wx_users.GetUserConcernStat(columnId);
				if (userConcernStat != null && userConcernStat.Tables.Count > 0 && userConcernStat.Tables[0].Rows.Count > 0)
				{
					s = JsonConvert.SerializeObject(userConcernStat);
				}
			}
			context.Response.Write(s);
		}

		// Token: 0x06000137 RID: 311 RVA: 0x0001297C File Offset: 0x00010B7C
		private void GetSchoolsStat(HttpContext context)
		{
			string s = string.Empty;
			int columnId;
			if (int.TryParse(context.Request.QueryString["columnId"], out columnId))
			{
				DataSet schoolsStat = this.bll_wx_users.GetSchoolsStat(columnId);
				if (schoolsStat != null && schoolsStat.Tables.Count > 0 && schoolsStat.Tables[0].Rows.Count > 0)
				{
					s = JsonConvert.SerializeObject(schoolsStat);
				}
			}
			context.Response.Write(s);
		}

		// Token: 0x17000016 RID: 22
		// (get) Token: 0x06000138 RID: 312 RVA: 0x000129F7 File Offset: 0x00010BF7
		public bool IsReusable
		{
			get
			{
				return false;
			}
		}

		// Token: 0x0400029B RID: 667
		private WX_Users bll_wx_users = new WX_Users();
	}
}
