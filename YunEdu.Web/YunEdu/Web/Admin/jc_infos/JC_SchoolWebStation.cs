using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Reflection;
using System.Web.UI.HtmlControls;
using log4net;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Model;

namespace YunEdu.Web.Admin.jc_infos
{
	// Token: 0x02000177 RID: 375
	public class JC_SchoolWebStation : AdminCommonJC
	{
		// Token: 0x06000AA8 RID: 2728 RVA: 0x000E8353 File Offset: 0x000E6553
		protected void Page_Load(object sender, EventArgs e)
		{
			if (!base.IsPostBack)
			{
				this.GetWebUrl();
			}
		}

		// Token: 0x06000AA9 RID: 2729 RVA: 0x000E8364 File Offset: 0x000E6564
		private void GetWebUrl()
		{
			if (base.modelAreaUser.ColumnDepth < 4)
			{
				return;
			}
			string connectionString = ConfigurationManager.AppSettings["Cms_Site"].ToString();
			string text = "SELECT * FROM Cms_Sites cs WHERE cs.SiteAreaId=" + base.modelAreaUser.ColumnID;
			DataSet dataSet = new DataSet();
			using (SqlConnection sqlConnection = new SqlConnection(connectionString))
			{
				try
				{
					JC_SchoolWebStation.log.Info(text);
					sqlConnection.Open();
					SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(text, sqlConnection);
					sqlDataAdapter.Fill(dataSet, "ds");
				}
				catch (Exception ex)
				{
					JC_SchoolWebStation.log.Error(ex.Message);
					throw new Exception(ex.Message);
				}
			}
			if (dataSet == null || dataSet.Tables.Count <= 0 || dataSet.Tables[0].Rows.Count <= 0)
			{
				throw new Exception("未创建网站！");
			}
			DataRow dataRow = dataSet.Tables[0].Rows[0];
			if (dataRow["SiteStyle"] != null && dataRow["SiteStyle"].ToString() == "1")
			{
				throw new Exception("未创建网站！");
			}
			string str = this.JumnToSite("cms");
			base.Response.Write("<script>window.open('" + str + "','_blank')</script>");
		}

		// Token: 0x06000AAA RID: 2730 RVA: 0x000E84E8 File Offset: 0x000E66E8
		private string JumnToSite(string app)
		{
			new YunEdu.BLL.OAuth_UserLogon();
			YunEdu.BLL.OAuth_WebSites oauth_WebSites = new YunEdu.BLL.OAuth_WebSites();
			YunEdu.BLL.OAuth_Config oauth_Config = new YunEdu.BLL.OAuth_Config();
			YunEdu.BLL.aspnet_Applications aspnet_Applications = new YunEdu.BLL.aspnet_Applications();
			new Jump.AppModel();
			string str = base.Request.Url.Authority.ToLower();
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
						string text2 = oauth_WebSites2.SiteDomain;
						if (oauth_WebSites2.IsUsed)
						{
							text2 += "/AuthorizeLogin.aspx";
						}
						else
						{
							text2 += "/login.html";
						}
						return text2;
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

		// Token: 0x06000AAB RID: 2731 RVA: 0x000E86FC File Offset: 0x000E68FC
		protected override void OnLoadComplete(EventArgs e)
		{
			base.InitControlAuthority(this);
		}

		// Token: 0x040015E3 RID: 5603
		private static ILog log = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

		// Token: 0x040015E4 RID: 5604
		protected HtmlForm form1;
	}
}
