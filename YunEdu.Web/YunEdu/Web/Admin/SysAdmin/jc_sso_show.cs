using System;
using System.Linq;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Model;

namespace YunEdu.Web.Admin.SysAdmin
{
	// Token: 0x020001D7 RID: 471
	public class jc_sso_show : AdminCommonJC
	{
		// Token: 0x06000DA5 RID: 3493 RVA: 0x00126BD4 File Offset: 0x00124DD4
		protected void Page_Load(object sender, EventArgs e)
		{
			if (!base.RoleLevel.Contains(1.ToString()))
			{
				throw new Exception("只有省级以上管理员才有此权限!");
			}
			if (!base.IsPostBack)
			{
				this.DefaultDataBound();
				return;
			}
		}

		// Token: 0x06000DA6 RID: 3494 RVA: 0x00126C14 File Offset: 0x00124E14
		private void DefaultDataBound()
		{
			if (base.Request.QueryString["act"].Equals("Show"))
			{
				string s = base.Request.QueryString["value"];
				this.modelwebsite = this.bllwebsite.GetModel(int.Parse(s));
				if (this.modelwebsite != null)
				{
					this.lblPinTai.Text = this.blloauth_config.GetJc_ConfigName(this.modelwebsite.ConfigID.ToString());
					this.hdWebSiteID.Value = this.modelwebsite.WebSiteID.ToString();
					this.lblAppName.Text = this.modelwebsite.SiteName;
					this.lblSummary.Text = this.modelwebsite.SiteSummary;
					this.lblAppKey.Text = this.modelwebsite.AppKey;
					this.lblAppSecret.Text = this.modelwebsite.AppSecret;
					this.lblWeburl.Text = this.modelwebsite.SiteDomain;
					this.lblLogout.Text = this.modelwebsite.LogOutUrl;
					this.lblIsUsed.Text = (this.modelwebsite.IsUsed ? "是" : "否");
					this.img_ModuleImg.ImageUrl = this.modelwebsite.SiteImg;
					this.lblCreateTime.Text = this.modelwebsite.CreateTime.Value.ToString("yyyy-MM-dd HH:mm");
					this.lblCreateuser.Text = new YunEdu.BLL.aspnet_Users().GetCName(this.modelwebsite.CreateUser);
					this.lblUpdateTime.Text = this.modelwebsite.UpdateTime.Value.ToString("yyyy-MM-dd HH:mm");
				}
			}
		}

		// Token: 0x04001D86 RID: 7558
		private YunEdu.BLL.OAuth_WebSites bllwebsite = new YunEdu.BLL.OAuth_WebSites();

		// Token: 0x04001D87 RID: 7559
		private YunEdu.Model.OAuth_WebSites modelwebsite = new YunEdu.Model.OAuth_WebSites();

		// Token: 0x04001D88 RID: 7560
		private YunEdu.BLL.aspnet_Applications bllapplication = new YunEdu.BLL.aspnet_Applications();

		// Token: 0x04001D89 RID: 7561
		private YunEdu.Model.aspnet_Applications modelapplication = new YunEdu.Model.aspnet_Applications();

		// Token: 0x04001D8A RID: 7562
		private YunEdu.BLL.OAuth_Config blloauth_config = new YunEdu.BLL.OAuth_Config();

		// Token: 0x04001D8B RID: 7563
		private YunEdu.Model.OAuth_Config modeloauth_config = new YunEdu.Model.OAuth_Config();

		// Token: 0x04001D8C RID: 7564
		protected HtmlForm form1;

		// Token: 0x04001D8D RID: 7565
		protected HiddenField hdWebSiteID;

		// Token: 0x04001D8E RID: 7566
		protected Label lblPinTai;

		// Token: 0x04001D8F RID: 7567
		protected Label lblAppName;

		// Token: 0x04001D90 RID: 7568
		protected Label lblSummary;

		// Token: 0x04001D91 RID: 7569
		protected Label lblAppKey;

		// Token: 0x04001D92 RID: 7570
		protected Label lblAppSecret;

		// Token: 0x04001D93 RID: 7571
		protected Label lblWeburl;

		// Token: 0x04001D94 RID: 7572
		protected Label lblLogout;

		// Token: 0x04001D95 RID: 7573
		protected Label lblIsUsed;

		// Token: 0x04001D96 RID: 7574
		protected Label lblCreateTime;

		// Token: 0x04001D97 RID: 7575
		protected Label lblCreateuser;

		// Token: 0x04001D98 RID: 7576
		protected Label lblUpdateTime;

		// Token: 0x04001D99 RID: 7577
		protected Image img_ModuleImg;
	}
}
