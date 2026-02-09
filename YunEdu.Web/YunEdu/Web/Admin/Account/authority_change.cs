using System;
using System.Linq;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Model;

namespace YunEdu.Web.Admin.Account
{
	// Token: 0x02000008 RID: 8
	public class authority_change : AdminCommonJC
	{
		// Token: 0x0600001E RID: 30 RVA: 0x00002F0C File Offset: 0x0000110C
		protected void Page_Load(object sender, EventArgs e)
		{
			if (!base.RoleLevel.Contains(1.ToString()) && !base.RoleLevel.Contains(2.ToString()) && !base.RoleLevel.Contains(3.ToString()) && !base.RoleLevel.Contains(4.ToString()))
			{
				throw new Exception("当前角色没有权限!");
			}
			base.InitControlAuthority(this);
			this._type = base.Request.QueryString["type"];
			this._action = base.Request.QueryString["action"];
			this.hid_type.Value = this._type;
			this.hid_action.Value = this._action;
			this.hid_columnId.Value = base.modelAreaUser.ColumnID.ToString();
			if (this._action == "add")
			{
				this.ltlInfo.Text = "增加角色权限";
			}
			else
			{
				this.ltlInfo.Text = "取消角色权限";
			}
			if (!base.IsPostBack)
			{
				return;
			}
		}

		// Token: 0x04000035 RID: 53
		private string _type = "";

		// Token: 0x04000036 RID: 54
		private string _columnId = "";

		// Token: 0x04000037 RID: 55
		private string _action = "";

		// Token: 0x04000038 RID: 56
		private YunEdu.BLL.aspnet_Modules bll_module = new YunEdu.BLL.aspnet_Modules();

		// Token: 0x04000039 RID: 57
		private YunEdu.BLL.aspnet_Roles bll_role = new YunEdu.BLL.aspnet_Roles();

		// Token: 0x0400003A RID: 58
		private YunEdu.BLL.aspnet_Users bll_user = new YunEdu.BLL.aspnet_Users();

		// Token: 0x0400003B RID: 59
		private YunEdu.BLL.aspnet_Applications bll_apps = new YunEdu.BLL.aspnet_Applications();

		// Token: 0x0400003C RID: 60
		private YunEdu.BLL.BM_Areas bllArea = new YunEdu.BLL.BM_Areas();

		// Token: 0x0400003D RID: 61
		private YunEdu.Model.BM_Areas modelArea = new YunEdu.Model.BM_Areas();

		// Token: 0x0400003E RID: 62
		protected HtmlForm form1;

		// Token: 0x0400003F RID: 63
		protected Literal ltlInfo;

		// Token: 0x04000040 RID: 64
		protected HiddenField hid_type;

		// Token: 0x04000041 RID: 65
		protected HiddenField hid_roleId;

		// Token: 0x04000042 RID: 66
		protected HiddenField hid_columnId;

		// Token: 0x04000043 RID: 67
		protected HiddenField hid_action;
	}
}
