using System;
using System.Linq;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using WeiXin.BLL;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Model;

namespace WeiXin.Web.weixin.account
{
	// Token: 0x02000002 RID: 2
	public class authority_config_m : AdminCommonJC
	{
		// Token: 0x06000001 RID: 1 RVA: 0x00002050 File Offset: 0x00000250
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
				return;
			}
			if (this._type == "user")
			{
				this._userId = new Guid(base.Request.QueryString["UserId"]);
				this.hid_roleId.Value = this._userId.ToString();
				this.ltlInfo.Text = "配置用户权限：" + this.bll_user.GetModel(this._userId).UserName;
				return;
			}
		}

		// Token: 0x04000001 RID: 1
		private string _type = "";

		// Token: 0x04000002 RID: 2
		private string _columnId = "";

		// Token: 0x04000003 RID: 3
		private string _columnPath;

		// Token: 0x04000004 RID: 4
		private Guid _roleId;

		// Token: 0x04000005 RID: 5
		private Guid _userId;

		// Token: 0x04000006 RID: 6
		private WeiXin.BLL.aspnet_Modules_m bll_module = new WeiXin.BLL.aspnet_Modules_m();

		// Token: 0x04000007 RID: 7
		private YunEdu.BLL.aspnet_Roles bll_role = new YunEdu.BLL.aspnet_Roles();

		// Token: 0x04000008 RID: 8
		private YunEdu.BLL.aspnet_Users bll_user = new YunEdu.BLL.aspnet_Users();

		// Token: 0x04000009 RID: 9
		private YunEdu.BLL.aspnet_Applications bll_apps = new YunEdu.BLL.aspnet_Applications();

		// Token: 0x0400000A RID: 10
		private YunEdu.BLL.BM_Areas bllArea = new YunEdu.BLL.BM_Areas();

		// Token: 0x0400000B RID: 11
		private YunEdu.Model.BM_Areas modelArea = new YunEdu.Model.BM_Areas();

		// Token: 0x0400000C RID: 12
		protected HtmlForm form1;

		// Token: 0x0400000D RID: 13
		protected Literal ltlInfo;

		// Token: 0x0400000E RID: 14
		protected HiddenField hid_type;

		// Token: 0x0400000F RID: 15
		protected HiddenField hid_roleId;

		// Token: 0x04000010 RID: 16
		protected HiddenField hid_columnId;

		// Token: 0x04000011 RID: 17
		protected HiddenField hid_columnPath;
	}
}
