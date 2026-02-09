using System;
using System.Linq;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using YunEdu.Authority;
using YunEdu.BLL;

namespace YunEdu.Web.Admin.Account
{
	// Token: 0x0200000A RID: 10
	public class authority_config_default : AdminCommonJC
	{
		// Token: 0x06000022 RID: 34 RVA: 0x00003328 File Offset: 0x00001528
		protected void Page_Load(object sender, EventArgs e)
		{
			if (base.RoleLevel.Contains(1.ToString()))
			{
				base.InitControlAuthority(this);
				this._roleId = new Guid(base.Request.QueryString["RoleId"]);
				this._roleDescription = base.Request.QueryString["RoleDescription"];
				this.hid_roleId.Value = this._roleId.ToString();
				this.ltlInfo.Text = "配置默认角色权限：" + this._roleDescription;
				return;
			}
			throw new Exception("只有省级以上管理员才有此权限!");
		}

		// Token: 0x04000055 RID: 85
		private Guid _roleId;

		// Token: 0x04000056 RID: 86
		private string _roleDescription;

		// Token: 0x04000057 RID: 87
		private aspnet_RolesAuthorityDefault bll_role = new aspnet_RolesAuthorityDefault();

		// Token: 0x04000058 RID: 88
		protected HtmlForm form1;

		// Token: 0x04000059 RID: 89
		protected Literal ltlInfo;

		// Token: 0x0400005A RID: 90
		protected HiddenField hid_type;

		// Token: 0x0400005B RID: 91
		protected HiddenField hid_roleId;

		// Token: 0x0400005C RID: 92
		protected HiddenField hid_columnId;

		// Token: 0x0400005D RID: 93
		protected HiddenField hid_columnPath;
	}
}
