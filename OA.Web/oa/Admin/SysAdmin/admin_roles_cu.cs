using System;
using System.Web.Security;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using OA.Common;
using YunEdu.Authority;

namespace OA.Web.oa.Admin.SysAdmin
{
	// Token: 0x020000A4 RID: 164
	public class admin_roles_cu : AdminCommonJC
	{
		// Token: 0x0600035D RID: 861 RVA: 0x00040F21 File Offset: 0x0003F121
		protected void Page_Load(object sender, EventArgs e)
		{
			bool isPostBack = base.IsPostBack;
		}

		// Token: 0x0600035E RID: 862 RVA: 0x00040F2C File Offset: 0x0003F12C
		protected void btnSubmit_Click(object sender, EventArgs e)
		{
			string value = this.txtRoleName.Value;
			string value2 = this.txtRoleDesc.Value;
			if (string.IsNullOrWhiteSpace(value) || string.IsNullOrWhiteSpace(value2))
			{
				MessageBox.Show(this, "不能为空");
				return;
			}
			if (!Roles.RoleExists(value))
			{
				Roles.CreateRole(value);
				GetRecordByPageOrder.Update("aspnet_Roles", "Description='" + value2 + "'", "RoleName='" + value + "'");
				MessageBox.ShowAndRedirect(this, "添加成功", "admin_roles.aspx");
				return;
			}
			MessageBox.Show(this, "该角色名称已存在");
		}

		// Token: 0x040007FC RID: 2044
		protected HtmlForm form1;

		// Token: 0x040007FD RID: 2045
		protected HtmlInputText txtRoleName;

		// Token: 0x040007FE RID: 2046
		protected HtmlInputText txtRoleDesc;

		// Token: 0x040007FF RID: 2047
		protected Button btnSubmit;
	}
}
