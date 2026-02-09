using System;
using System.Data;
using System.Data.SqlClient;
using System.Reflection;
using System.Web;
using log4net;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Common.DEncrypt;
using YunEdu.DBUtility;
using YunEdu.Model;
using YunEdu.Web;

namespace Wechat.Web.InterFace
{
	// Token: 0x02000024 RID: 36
	public class GetSchoolWebStation : IHttpHandler
	{
		// Token: 0x060000BE RID: 190 RVA: 0x00011204 File Offset: 0x0000F404
		public void ProcessRequest(HttpContext context)
		{
			context.Response.ContentType = "application/json";
			if (context.User.Identity.IsAuthenticated && context.Request.Cookies["UserId"] != null)
			{
				string text = context.Request.QueryString["type"];
				string text2 = text;
				if (text2 != null)
				{
					if (text2 == "station")
					{
						this.GetStation(context);
					}
				}
			}
		}

		// Token: 0x060000BF RID: 191 RVA: 0x00011290 File Offset: 0x0000F490
		private void GetStation(HttpContext context)
		{
			YunEdu.Model.BM_Areas bm_Areas = null;
			bool flag = false;
			string str = string.Empty;
			string g = DESEncrypt.Decrypt(context.Request.Cookies["UserId"].Value);
			YunEdu.BLL.BM_Areas bm_Areas2 = new YunEdu.BLL.BM_Areas();
			DataSet areaInfo = bm_Areas2.GetAreaInfo(new Guid(g));
			if (areaInfo != null && areaInfo.Tables.Count > 0 && areaInfo.Tables[0].Rows.Count > 0)
			{
				bm_Areas = bm_Areas2.DataTableToList(areaInfo.Tables[0])[0];
			}
			if (bm_Areas != null)
			{
				string configString = ConfigHelper.GetConfigString("Cms_Site");
				string sqlstring = "SELECT * FROM Cms_Sites cs WHERE cs.SiteAreaId=@ColumnId";
				SqlParameter[] array = new SqlParameter[]
				{
					new SqlParameter("@ColumnId", SqlDbType.Int, 8)
				};
				array[0].Value = bm_Areas.ColumnID;
				DataSet dataSet = DbHelperSQL.Query(sqlstring, array, new string[]
				{
					configString
				});
				if (dataSet != null && dataSet.Tables.Count > 0 && dataSet.Tables[0].Rows.Count > 0)
				{
					DataRow dataRow = dataSet.Tables[0].Rows[0];
					if (dataRow["SiteStyle"] == null || !(dataRow["SiteStyle"].ToString() == "1"))
					{
						flag = true;
						str = this.JumnToSite("cms") + "/sites/" + dataRow["SiteName"].ToString() + "/m/index.html";
					}
				}
			}
			string s = string.Empty;
			if (flag)
			{
				s = "{\"errcode\":\"0\",\"url\":\"" + str + "\"}";
			}
			else
			{
				s = "{\"errcode\":\"1\"}";
			}
			context.Response.Write(s);
		}

		// Token: 0x060000C0 RID: 192 RVA: 0x000114A4 File Offset: 0x0000F6A4
		private string JumnToSite(string app)
		{
			YunEdu.BLL.OAuth_UserLogon oauth_UserLogon = new YunEdu.BLL.OAuth_UserLogon();
			YunEdu.BLL.OAuth_WebSites oauth_WebSites = new YunEdu.BLL.OAuth_WebSites();
			YunEdu.BLL.OAuth_Config oauth_Config = new YunEdu.BLL.OAuth_Config();
			YunEdu.BLL.aspnet_Applications aspnet_Applications = new YunEdu.BLL.aspnet_Applications();
			Jump.AppModel appModel = new Jump.AppModel();
			string str = HttpContext.Current.Request.Url.Authority.ToLower();
			DataSet list = aspnet_Applications.GetList("ApplicationName='" + app + "'");
			if (list.Tables[0].Rows.Count != 1)
			{
				throw new Exception("配置有误，不存在或存在多个相同" + app + "配置！");
			}
			string text = list.Tables[0].Rows[0]["ApplicationId"].ToString();
			string strWhere = "SSOServicePath like 'http://" + str + "%'";
			DataSet list2 = oauth_Config.GetList(strWhere);
			if (list2.Tables[0].Rows.Count > 0)
			{
				try
				{
					DataRow dataRow = list2.Tables[0].Rows[0];
					DataSet list3 = oauth_WebSites.GetList(string.Concat(new string[]
					{
						"ConfigID='",
						dataRow["ConfigID"].ToString(),
						"' and ApplicationId='",
						text,
						"'"
					}));
					if (list3.Tables[0].Rows.Count > 0)
					{
						YunEdu.Model.OAuth_WebSites oauth_WebSites2 = oauth_WebSites.GetModelList("AppKey='" + list3.Tables[0].Rows[0]["AppKey"] + "'")[0];
						return oauth_WebSites2.SiteDomain;
					}
					return "";
				}
				catch (Exception ex)
				{
					throw new Exception(ex.Message);
				}
			}
			return "";
		}

		// Token: 0x17000023 RID: 35
		// (get) Token: 0x060000C1 RID: 193 RVA: 0x000116B8 File Offset: 0x0000F8B8
		public bool IsReusable
		{
			get
			{
				return false;
			}
		}

		// Token: 0x040000A0 RID: 160
		private static ILog _Log = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);
	}
}
