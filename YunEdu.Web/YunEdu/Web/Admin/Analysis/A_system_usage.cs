using System;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using XYArea.Basic;
using YunEdu.Authority;

namespace YunEdu.Web.Admin.Analysis
{
	// Token: 0x02000048 RID: 72
	public class A_system_usage : AdminCommonJC
	{
		// Token: 0x0600019F RID: 415 RVA: 0x0001AFE9 File Offset: 0x000191E9
		protected void Page_Load(object sender, EventArgs e)
		{
			if (!base.IsPostBack)
			{
				this.Area_Basic.DefaultColumnPath = base.modelAreaUser.ColumnPath;
				this.hidColumnPath.Value = base.modelAreaUser.ColumnPath;
			}
		}

		// Token: 0x040002DC RID: 732
		protected HtmlForm form1;

		// Token: 0x040002DD RID: 733
		protected Area_Basic Area_Basic;

		// Token: 0x040002DE RID: 734
		protected TextBox txtBeginDate;

		// Token: 0x040002DF RID: 735
		protected TextBox txtEndDate;

		// Token: 0x040002E0 RID: 736
		protected CheckBox chkIsSelf;

		// Token: 0x040002E1 RID: 737
		protected HiddenField hidColumnPath;
	}
}
