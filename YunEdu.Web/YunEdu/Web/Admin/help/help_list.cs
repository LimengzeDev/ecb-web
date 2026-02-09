using System;
using System.Linq;
using System.Text;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using YunEdu.Authority;

namespace YunEdu.Web.Admin.help
{
	// Token: 0x0200012A RID: 298
	public class help_list : AdminCommonJC
	{
		// Token: 0x06000804 RID: 2052 RVA: 0x000B2C94 File Offset: 0x000B0E94
		protected void Page_Load(object sender, EventArgs e)
		{
			if (base.RoleLevel.Contains(1.ToString()))
			{
				this.hid_purl.Value = base.Request.QueryString["purl"];
				this.hid_menuId.Value = base.Request.QueryString["MenuId"];
				return;
			}
			throw new Exception("只有超级管理员才有此权限!");
		}

		// Token: 0x06000805 RID: 2053 RVA: 0x000B2D02 File Offset: 0x000B0F02
		protected override void OnLoadComplete(EventArgs e)
		{
			base.InitControlAuthority(this);
		}

		// Token: 0x06000806 RID: 2054 RVA: 0x000B2D0C File Offset: 0x000B0F0C
		public string GetPlaceChar(int num)
		{
			StringBuilder stringBuilder = new StringBuilder("");
			for (int i = 1; i < num; i++)
			{
				stringBuilder.Append("&nbsp;&nbsp;");
			}
			return stringBuilder.ToString();
		}

		// Token: 0x04000F32 RID: 3890
		protected HtmlForm form1;

		// Token: 0x04000F33 RID: 3891
		protected Panel pnlButtons;

		// Token: 0x04000F34 RID: 3892
		protected HiddenField hidIsUpdate;

		// Token: 0x04000F35 RID: 3893
		protected HiddenField hid_ModuleId;

		// Token: 0x04000F36 RID: 3894
		protected HiddenField hid_purl;

		// Token: 0x04000F37 RID: 3895
		protected HiddenField hid_menuId;

		// Token: 0x04000F38 RID: 3896
		protected HiddenField hid_AppId;

		// Token: 0x04000F39 RID: 3897
		protected HiddenField hid_AppName;

		// Token: 0x04000F3A RID: 3898
		protected HiddenField hid_ColumnId;
	}
}
