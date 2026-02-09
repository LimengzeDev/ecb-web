using System;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using XYArea.Basic;
using YunEdu.Authority;

namespace YunEdu.Web.Admin.Analysis
{
	// Token: 0x02000045 RID: 69
	public class A_module_usage : AdminCommonJC
	{
		// Token: 0x06000195 RID: 405 RVA: 0x00019A9E File Offset: 0x00017C9E
		protected void Page_Load(object sender, EventArgs e)
		{
			if (!base.IsPostBack)
			{
				this.Area_Basic.DefaultColumnPath = base.modelAreaUser.ColumnPath;
				this.hidColumnPath.Value = base.modelAreaUser.ColumnPath;
			}
		}

		// Token: 0x040002C3 RID: 707
		protected HtmlForm form1;

		// Token: 0x040002C4 RID: 708
		protected Area_Basic Area_Basic;

		// Token: 0x040002C5 RID: 709
		protected TextBox txtBeginDate;

		// Token: 0x040002C6 RID: 710
		protected TextBox txtEndDate;

		// Token: 0x040002C7 RID: 711
		protected CheckBox chkIsSelf;

		// Token: 0x040002C8 RID: 712
		protected HiddenField hidColumnPath;

		// Token: 0x040002C9 RID: 713
		protected HiddenField hid_AppId;
	}
}
