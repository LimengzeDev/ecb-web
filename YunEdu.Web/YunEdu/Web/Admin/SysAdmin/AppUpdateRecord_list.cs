using System;
using System.Linq;
using System.Text;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using YunEdu.Authority;

namespace YunEdu.Web.Admin.SysAdmin
{
	// Token: 0x0200009E RID: 158
	public class AppUpdateRecord_list : AdminCommonJC
	{
		// Token: 0x060003CC RID: 972 RVA: 0x00043568 File Offset: 0x00041768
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

		// Token: 0x060003CD RID: 973 RVA: 0x000435D6 File Offset: 0x000417D6
		protected override void OnLoadComplete(EventArgs e)
		{
			base.InitControlAuthority(this);
		}

		// Token: 0x060003CE RID: 974 RVA: 0x000435E0 File Offset: 0x000417E0
		public string GetPlaceChar(int num)
		{
			StringBuilder stringBuilder = new StringBuilder("");
			for (int i = 1; i < num; i++)
			{
				stringBuilder.Append("&nbsp;&nbsp;");
			}
			return stringBuilder.ToString();
		}

		// Token: 0x040007B0 RID: 1968
		protected HtmlForm form1;

		// Token: 0x040007B1 RID: 1969
		protected Panel pnlButtons;

		// Token: 0x040007B2 RID: 1970
		protected HiddenField hidIsUpdate;

		// Token: 0x040007B3 RID: 1971
		protected HiddenField hid_ModuleId;

		// Token: 0x040007B4 RID: 1972
		protected HiddenField hid_purl;

		// Token: 0x040007B5 RID: 1973
		protected HiddenField hid_menuId;

		// Token: 0x040007B6 RID: 1974
		protected HiddenField hid_AppId;

		// Token: 0x040007B7 RID: 1975
		protected HiddenField hid_AppName;

		// Token: 0x040007B8 RID: 1976
		protected HiddenField hid_ColumnId;
	}
}
