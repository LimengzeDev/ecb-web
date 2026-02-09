using System;
using System.Data;
using System.Web;
using OA.Common;
using OA.SSO;

namespace OA.Web.oa.Ajax
{
	// Token: 0x020000DD RID: 221
	public class getSSOInfos : IHttpHandler
	{
		// Token: 0x0600050D RID: 1293 RVA: 0x00063844 File Offset: 0x00061A44
		public void ProcessRequest(HttpContext context)
		{
			context.Response.ContentType = "text/plain";
			if (context.Request.QueryString["type"] != null)
			{
				string text = context.Request.QueryString["type"];
				string a;
				if ((a = text) != null)
				{
					if (!(a == "GetServiceUrl"))
					{
						return;
					}
					this.GetMainWebUrl(context);
				}
			}
		}

		// Token: 0x0600050E RID: 1294 RVA: 0x000638A8 File Offset: 0x00061AA8
		private void GetMainWebUrl(HttpContext context)
		{
			AppConnection.AppModel appModel = new AppConnection.AppModel();
			string str = context.Request.Url.Authority.ToLower();
			string strWhere = "SiteDomain like 'http://" + str + "%'";
			DataSet listByVWOfCommon = GetRecordByPageOrder.GetListByVWOfCommon("OAuth_WebSites", 0, "*", strWhere, "SiteDomain asc");
			if (listByVWOfCommon.Tables[0].Rows.Count > 0)
			{
				try
				{
					DataRow dataRow = listByVWOfCommon.Tables[0].Rows[0];
					DataSet listByVWOfCommon2 = GetRecordByPageOrder.GetListByVWOfCommon("OAuth_Config", 0, "*", "ConfigID='" + dataRow["ConfigID"].ToString() + "'", "ConfigID asc");
					appModel.AppKey = dataRow["AppKey"].ToString();
					appModel.AppSecret = dataRow["AppSecret"].ToString();
					appModel.SiteName = dataRow["SiteName"].ToString();
					appModel.ConfigID = dataRow["ConfigID"].ToString();
					appModel.IsOpenSSO = bool.Parse(listByVWOfCommon2.Tables[0].Rows[0]["IsOpenSSO"].ToString());
					appModel.SSOServicePath = listByVWOfCommon2.Tables[0].Rows[0]["SSOServicePath"].ToString();
					appModel.SSOLoginPath = listByVWOfCommon2.Tables[0].Rows[0]["SSOLoginPath"].ToString();
					appModel.SSOLogoutPath = listByVWOfCommon2.Tables[0].Rows[0]["SSOLogoutPath"].ToString();
				}
				catch (Exception)
				{
					appModel = new AppConnection.AppModel();
				}
			}
			string s = "";
			if (appModel != null)
			{
				s = appModel.SSOServicePath;
			}
			context.Response.Write(s);
		}

		// Token: 0x17000072 RID: 114
		// (get) Token: 0x0600050F RID: 1295 RVA: 0x00063AC0 File Offset: 0x00061CC0
		public bool IsReusable
		{
			get
			{
				return false;
			}
		}
	}
}
