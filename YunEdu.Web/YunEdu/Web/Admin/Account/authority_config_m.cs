using System;
using System.Linq;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Model;

namespace YunEdu.Web.Admin.Account
{
	// Token: 0x0200000B RID: 11
	public class authority_config_m : AdminCommonJC
	{
		// Token: 0x06000024 RID: 36 RVA: 0x000033E4 File Offset: 0x000015E4
		protected void Page_Load(object sender, EventArgs e)
		{
			if (base.RoleLevel.Contains(1.ToString()) || base.RoleLevel.Contains(2.ToString()) || base.RoleLevel.Contains(3.ToString()) || base.RoleLevel.Contains(4.ToString()))
			{
				base.InitControlAuthority(this);
				this._type = base.Request.QueryString["type"];
				this._appId = base.Request.QueryString["AppId"];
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
					this.ddl_apps.DataSource = this.bll_apps.GetAllList();
					this.ddl_apps.DataTextField = "Description";
					this.ddl_apps.DataValueField = "ApplicationId";
					this.ddl_apps.DataBind();
					if (!string.IsNullOrEmpty(this._appId))
					{
						this.ddl_apps.SelectedValue = this._appId;
						this.ddl_apps.Enabled = false;
						return;
					}
				}
				return;
			}
			throw new Exception("当前角色没有权限!");
		}

		// Token: 0x0400005E RID: 94
		private string _type = "";

		// Token: 0x0400005F RID: 95
		private string _appId = "";

		// Token: 0x04000060 RID: 96
		private string _columnId = "";

		// Token: 0x04000061 RID: 97
		private string _columnPath;

		// Token: 0x04000062 RID: 98
		private Guid _roleId;

		// Token: 0x04000063 RID: 99
		private Guid _userId;

		// Token: 0x04000064 RID: 100
		private YunEdu.BLL.aspnet_Modules_m bll_module = new YunEdu.BLL.aspnet_Modules_m();

		// Token: 0x04000065 RID: 101
		private YunEdu.BLL.aspnet_Roles bll_role = new YunEdu.BLL.aspnet_Roles();

		// Token: 0x04000066 RID: 102
		private YunEdu.BLL.aspnet_Users bll_user = new YunEdu.BLL.aspnet_Users();

		// Token: 0x04000067 RID: 103
		private YunEdu.BLL.aspnet_Applications bll_apps = new YunEdu.BLL.aspnet_Applications();

		// Token: 0x04000068 RID: 104
		private YunEdu.BLL.BM_Areas bllArea = new YunEdu.BLL.BM_Areas();

		// Token: 0x04000069 RID: 105
		private YunEdu.Model.BM_Areas modelArea = new YunEdu.Model.BM_Areas();

		// Token: 0x0400006A RID: 106
		protected HtmlForm form1;

		// Token: 0x0400006B RID: 107
		protected Literal ltlInfo;

		// Token: 0x0400006C RID: 108
		protected DropDownList ddl_apps;

		// Token: 0x0400006D RID: 109
		protected HiddenField hid_type;

		// Token: 0x0400006E RID: 110
		protected HiddenField hid_roleId;

		// Token: 0x0400006F RID: 111
		protected HiddenField hid_columnId;

		// Token: 0x04000070 RID: 112
		protected HiddenField hid_columnPath;
	}
}
