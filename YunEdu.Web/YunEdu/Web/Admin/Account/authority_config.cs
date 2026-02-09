using System;
using System.Linq;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Model;

namespace YunEdu.Web.Admin.Account
{
	// Token: 0x02000009 RID: 9
	public class authority_config : AdminCommonJC
	{
		// Token: 0x06000020 RID: 32 RVA: 0x000030B4 File Offset: 0x000012B4
		protected void Page_Load(object sender, EventArgs e)
		{
			if (!base.RoleLevel.Contains(1.ToString()) && !base.RoleLevel.Contains(2.ToString()) && !base.RoleLevel.Contains(3.ToString()) && !base.RoleLevel.Contains(4.ToString()))
			{
				throw new Exception("当前角色没有权限!");
			}
			base.InitControlAuthority(this);
			this._type = base.Request.QueryString["type"];
			this._columnId = base.Request.QueryString["ColumnId"];
			this.hid_columnId.Value = this._columnId;
			this._columnPath = base.Request.QueryString["ColumnPath"];
			this.hid_columnPath.Value = this._columnPath;
			this.hid_type.Value = this._type;
			if (this._type == "role")
			{
				this._roleId = new Guid(base.Request.QueryString["RoleId"]);
				this.hid_roleId.Value = this._roleId.ToString();
				this.ltlInfo.Text = "配置角色权限：" + this.bll_role.GetModel(this._roleId, int.Parse(this._columnId)).RoleName;
			}
			else if (this._type == "user")
			{
				this._userId = new Guid(base.Request.QueryString["UserId"]);
				this.hid_roleId.Value = this._userId.ToString();
				this.ltlInfo.Text = "配置用户权限：" + this.bll_user.GetModel(this._userId).UserName;
			}
			if (!base.IsPostBack)
			{
				return;
			}
		}

		// Token: 0x04000044 RID: 68
		private string _type = "";

		// Token: 0x04000045 RID: 69
		private string _columnId = "";

		// Token: 0x04000046 RID: 70
		private string _columnPath;

		// Token: 0x04000047 RID: 71
		private Guid _roleId;

		// Token: 0x04000048 RID: 72
		private Guid _userId;

		// Token: 0x04000049 RID: 73
		private YunEdu.BLL.aspnet_Modules bll_module = new YunEdu.BLL.aspnet_Modules();

		// Token: 0x0400004A RID: 74
		private YunEdu.BLL.aspnet_Roles bll_role = new YunEdu.BLL.aspnet_Roles();

		// Token: 0x0400004B RID: 75
		private YunEdu.BLL.aspnet_Users bll_user = new YunEdu.BLL.aspnet_Users();

		// Token: 0x0400004C RID: 76
		private YunEdu.BLL.aspnet_Applications bll_apps = new YunEdu.BLL.aspnet_Applications();

		// Token: 0x0400004D RID: 77
		private YunEdu.BLL.BM_Areas bllArea = new YunEdu.BLL.BM_Areas();

		// Token: 0x0400004E RID: 78
		private YunEdu.Model.BM_Areas modelArea = new YunEdu.Model.BM_Areas();

		// Token: 0x0400004F RID: 79
		protected HtmlForm form1;

		// Token: 0x04000050 RID: 80
		protected Literal ltlInfo;

		// Token: 0x04000051 RID: 81
		protected HiddenField hid_type;

		// Token: 0x04000052 RID: 82
		protected HiddenField hid_roleId;

		// Token: 0x04000053 RID: 83
		protected HiddenField hid_columnId;

		// Token: 0x04000054 RID: 84
		protected HiddenField hid_columnPath;
	}
}
