using System;
using System.Data;
using System.Text;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using YunEdu.BLL;
using YunEdu.Model;

namespace YunEdu.Web
{
	// Token: 0x02000211 RID: 529
	public class Jump : Page
	{
		// Token: 0x06000F78 RID: 3960 RVA: 0x00143DC4 File Offset: 0x00141FC4
		protected void Page_Load(object sender, EventArgs e)
		{
			if (!base.IsPostBack && !string.IsNullOrEmpty(base.Request.QueryString["app"]))
			{
				this.JumnToSite(base.Request.QueryString["app"]);
			}
		}

		// Token: 0x06000F79 RID: 3961 RVA: 0x00143E10 File Offset: 0x00142010
		private void JumnToSite(string app)
		{
			new Jump.AppModel();
			string str = base.Request.Url.Authority.ToLower();
			DataSet list = this.bllapplication.GetList("ApplicationName='" + app + "'");
			if (list.Tables[0].Rows.Count != 1)
			{
				throw new Exception("配置有误，不存在或存在多个相同" + app + "配置！");
			}
			string text = list.Tables[0].Rows[0]["ApplicationId"].ToString();
			string strWhere = "SSOServicePath like 'http://" + str + "%'";
			DataSet list2 = this.bllconfig.GetList(strWhere);
			if (list2.Tables[0].Rows.Count > 0)
			{
				try
				{
					DataRow dataRow = list2.Tables[0].Rows[0];
					DataSet list3 = this.bllsite.GetList(string.Concat(new string[]
					{
						"ConfigID='",
						dataRow["ConfigID"].ToString(),
						"' and ApplicationId='",
						text,
						"'"
					}));
					if (list3.Tables[0].Rows.Count > 0)
					{
						YunEdu.Model.OAuth_WebSites oauth_WebSites = this.bllsite.GetModelList("AppKey='" + list3.Tables[0].Rows[0]["AppKey"] + "'")[0];
						string siteDomain = oauth_WebSites.SiteDomain;
						if (siteDomain != "")
						{
							string text2 = base.Request.QueryString["u"];
							if (text2 != "")
							{
								this.sb.Append(text2);
								string text3 = this.sb.ToString();
								int num = text3.IndexOf('&');
								if (num != -1)
								{
									this.sb = this.sb.Replace('&', '?', 0, num + 1);
								}
							}
							text2 = text2.Replace("$", "&");
							this.uri = siteDomain + text2;
						}
						return;
					}
					throw new Exception("未找到 " + app + " 相关配置，请在系统管理中添加。");
				}
				catch (Exception ex)
				{
					this.Session["SiteError"] = ex.Message;
					base.Response.Redirect("~/error.aspx");
					return;
				}
			}
			this.Session["SiteError"] = "未找到主站配置，请在系统管理中添加。";
			base.Response.Redirect("~/error.aspx");
		}

		// Token: 0x04001F7D RID: 8061
		private YunEdu.BLL.OAuth_UserLogon blllogon = new YunEdu.BLL.OAuth_UserLogon();

		// Token: 0x04001F7E RID: 8062
		private YunEdu.BLL.OAuth_WebSites bllsite = new YunEdu.BLL.OAuth_WebSites();

		// Token: 0x04001F7F RID: 8063
		private YunEdu.BLL.OAuth_Config bllconfig = new YunEdu.BLL.OAuth_Config();

		// Token: 0x04001F80 RID: 8064
		private YunEdu.BLL.aspnet_Applications bllapplication = new YunEdu.BLL.aspnet_Applications();

		// Token: 0x04001F81 RID: 8065
		public string uri = "";

		// Token: 0x04001F82 RID: 8066
		private StringBuilder sb = new StringBuilder();

		// Token: 0x04001F83 RID: 8067
		protected HtmlForm form1;

		// Token: 0x02000212 RID: 530
		public class AppModel
		{
			// Token: 0x170000BB RID: 187
			// (get) Token: 0x06000F7B RID: 3963 RVA: 0x00144135 File Offset: 0x00142335
			// (set) Token: 0x06000F7C RID: 3964 RVA: 0x0014413D File Offset: 0x0014233D
			public string AppKey { get; set; }

			// Token: 0x170000BC RID: 188
			// (get) Token: 0x06000F7D RID: 3965 RVA: 0x00144146 File Offset: 0x00142346
			// (set) Token: 0x06000F7E RID: 3966 RVA: 0x0014414E File Offset: 0x0014234E
			public string AppSecret { get; set; }

			// Token: 0x170000BD RID: 189
			// (get) Token: 0x06000F7F RID: 3967 RVA: 0x00144157 File Offset: 0x00142357
			// (set) Token: 0x06000F80 RID: 3968 RVA: 0x0014415F File Offset: 0x0014235F
			public string SiteName { get; set; }

			// Token: 0x170000BE RID: 190
			// (get) Token: 0x06000F81 RID: 3969 RVA: 0x00144168 File Offset: 0x00142368
			// (set) Token: 0x06000F82 RID: 3970 RVA: 0x00144170 File Offset: 0x00142370
			public string ConfigID { get; set; }

			// Token: 0x170000BF RID: 191
			// (get) Token: 0x06000F83 RID: 3971 RVA: 0x00144179 File Offset: 0x00142379
			// (set) Token: 0x06000F84 RID: 3972 RVA: 0x00144181 File Offset: 0x00142381
			public bool IsOpenSSO { get; set; }

			// Token: 0x170000C0 RID: 192
			// (get) Token: 0x06000F85 RID: 3973 RVA: 0x0014418A File Offset: 0x0014238A
			// (set) Token: 0x06000F86 RID: 3974 RVA: 0x00144192 File Offset: 0x00142392
			public string SSOServicePath { get; set; }

			// Token: 0x170000C1 RID: 193
			// (get) Token: 0x06000F87 RID: 3975 RVA: 0x0014419B File Offset: 0x0014239B
			// (set) Token: 0x06000F88 RID: 3976 RVA: 0x001441A3 File Offset: 0x001423A3
			public string SSOLoginPath { get; set; }

			// Token: 0x170000C2 RID: 194
			// (get) Token: 0x06000F89 RID: 3977 RVA: 0x001441AC File Offset: 0x001423AC
			// (set) Token: 0x06000F8A RID: 3978 RVA: 0x001441B4 File Offset: 0x001423B4
			public string SSOLogoutPath { get; set; }
		}
	}
}
