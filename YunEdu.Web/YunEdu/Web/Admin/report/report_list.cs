using System;
using System.Linq;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using YunEdu.Authority;

namespace YunEdu.Web.Admin.report
{
	// Token: 0x02000083 RID: 131
	public class report_list : AdminCommonJC
	{
		// Token: 0x0600031E RID: 798 RVA: 0x000387C3 File Offset: 0x000369C3
		protected void Page_Load(object sender, EventArgs e)
		{
			if (int.Parse(base.RoleLevel.Max<string>()) < 5)
			{
				this.hid_ColumnPath.Value = base.modelAreaUser.ColumnPath;
				return;
			}
			throw new Exception("您没有此权限!");
		}

		// Token: 0x0600031F RID: 799 RVA: 0x000387F9 File Offset: 0x000369F9
		protected override void OnLoadComplete(EventArgs e)
		{
			base.InitControlAuthority(this);
		}

		// Token: 0x0400064C RID: 1612
		protected HtmlForm form1;

		// Token: 0x0400064D RID: 1613
		protected Panel pnlButtons;

		// Token: 0x0400064E RID: 1614
		protected HiddenField hidIsUpdate;

		// Token: 0x0400064F RID: 1615
		protected HiddenField hid_ModuleId;

		// Token: 0x04000650 RID: 1616
		protected HiddenField hid_AppId;

		// Token: 0x04000651 RID: 1617
		protected HiddenField hid_AppName;

		// Token: 0x04000652 RID: 1618
		protected HiddenField hid_ColumnId;

		// Token: 0x04000653 RID: 1619
		protected HiddenField hid_ColumnPath;
	}
}
