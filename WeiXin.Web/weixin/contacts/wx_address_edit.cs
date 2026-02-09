using System;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using YunEdu.Authority;
using YunEdu.Weixin.Apis;
using YunEdu.Weixin.Entities.Call;

namespace WeiXin.Web.weixin.contacts
{
	// Token: 0x02000013 RID: 19
	public class wx_address_edit : AdminCommonJC
	{
		// Token: 0x0600006C RID: 108 RVA: 0x0000695C File Offset: 0x00004B5C
		protected void Page_Load(object sender, EventArgs e)
		{
			if (!base.IsPostBack)
			{
				if (base.Request.QueryString["configId"] != null)
				{
					this.hidConfig.Value = base.Request.QueryString["configId"];
				}
				if (base.Request.QueryString["deptId"] != null)
				{
					this.hidDeptId.Value = base.Request.QueryString["deptId"];
				}
				if (base.Request.QueryString["userId"] != null)
				{
					this.InitData(base.Request.QueryString["userId"]);
				}
			}
		}

		// Token: 0x0600006D RID: 109 RVA: 0x00006A14 File Offset: 0x00004C14
		private void InitData(string userId)
		{
			this.hidUserId.Value = userId;
			this.txtUserId.Text = userId;
			this.txtUserId.Enabled = false;
			if (!string.IsNullOrEmpty(this.hidConfig.Value))
			{
				QyUserApi qyUserApi = new QyUserApi(this.hidConfig.Value);
				QyGetUserResult user = qyUserApi.GetUser(userId);
				if (user != null)
				{
					this.txtName.Text = user.name;
					this.txtPosition.Text = user.position;
					this.txtMobile.Text = user.mobile;
					this.ddlGender.SelectedValue = user.gender;
					this.txtEmail.Text = user.email;
				}
			}
		}

		// Token: 0x04000096 RID: 150
		protected HtmlForm form1;

		// Token: 0x04000097 RID: 151
		protected TextBox txtUserId;

		// Token: 0x04000098 RID: 152
		protected HiddenField hidUserId;

		// Token: 0x04000099 RID: 153
		protected TextBox txtName;

		// Token: 0x0400009A RID: 154
		protected TextBox txtPosition;

		// Token: 0x0400009B RID: 155
		protected TextBox txtMobile;

		// Token: 0x0400009C RID: 156
		protected DropDownList ddlGender;

		// Token: 0x0400009D RID: 157
		protected TextBox txtEmail;

		// Token: 0x0400009E RID: 158
		protected HiddenField hidConfig;

		// Token: 0x0400009F RID: 159
		protected HiddenField hidDeptId;
	}
}
