using System;
using System.Web.Security;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using OA.BLL;
using OA.Common;
using OA.Model;
using YunEdu.Authority;

namespace OA.Web.oa.Admin.SysAdmin
{
	// Token: 0x020000A6 RID: 166
	public class admin_user : AdminCommonJC
	{
		// Token: 0x06000366 RID: 870 RVA: 0x000416B8 File Offset: 0x0003F8B8
		protected void Page_Load(object sender, EventArgs e)
		{
			if (!base.IsPostBack)
			{
				this.ltOnline.Text = string.Concat(new object[]
				{
					"用户Online时间为最近 ",
					Membership.UserIsOnlineTimeWindow,
					" 分钟内，当前共有 ",
					Membership.GetNumberOfUsersOnline().ToString(),
					" 名用户在线。"
				});
				this.BindRoles();
			}
		}

		// Token: 0x06000367 RID: 871 RVA: 0x00041720 File Offset: 0x0003F920
		private void BindRoles()
		{
			this.dropRoleView.DataSource = Roles.GetAllRoles();
			this.dropRoleView.DataBind();
			ListItem item = new ListItem("所有用户", "");
			this.dropRoleView.Items.Insert(0, item);
			if (!string.IsNullOrEmpty(base.Request.QueryString["roleid"]))
			{
				string modelField = GetRecordByPageOrder.GetModelField("aspnet_Roles", "RoleName", "RoleID='" + base.Request.QueryString["roleid"] + "'");
				this.dropRoleView.Value = modelField;
			}
			string columnPath = base.modelAreaUser.ColumnPath;
			MessageBox.ResponseScript(this, "var _columnPath='" + columnPath + "'");
		}

		// Token: 0x06000368 RID: 872 RVA: 0x000417E8 File Offset: 0x0003F9E8
		protected void btnImport_Click(object sender, EventArgs e)
		{
		}

		// Token: 0x06000369 RID: 873 RVA: 0x000417EA File Offset: 0x0003F9EA
		private void SaveExpert(string strfileName)
		{
		}

		// Token: 0x0600036A RID: 874 RVA: 0x000417EC File Offset: 0x0003F9EC
		protected void btnOutport_Click(object sender, EventArgs e)
		{
		}

		// Token: 0x04000809 RID: 2057
		private OA.BLL.OA_UserInfo blluser = new OA.BLL.OA_UserInfo();

		// Token: 0x0400080A RID: 2058
		private OA.Model.OA_UserInfo modeluser = new OA.Model.OA_UserInfo();

		// Token: 0x0400080B RID: 2059
		private OA.BLL.OA_Department blldept = new OA.BLL.OA_Department();

		// Token: 0x0400080C RID: 2060
		private OA.Model.OA_Department modeldept = new OA.Model.OA_Department();

		// Token: 0x0400080D RID: 2061
		protected HtmlForm form1;

		// Token: 0x0400080E RID: 2062
		protected Panel Panel1;

		// Token: 0x0400080F RID: 2063
		protected HtmlSelect dropRoleView;

		// Token: 0x04000810 RID: 2064
		protected HtmlInputText inputName;

		// Token: 0x04000811 RID: 2065
		protected Literal ltOnline;

		// Token: 0x04000812 RID: 2066
		protected Literal Literal1;
	}
}
