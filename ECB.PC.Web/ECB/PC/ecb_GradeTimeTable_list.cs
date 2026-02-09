using System;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using XYArea.Class;
using YunEdu.Authority;

namespace ECB.PC.Web.ECB.PC
{
	// Token: 0x02000028 RID: 40
	public class ecb_GradeTimeTable_list : AdminCommonJC
	{
		// Token: 0x060000DC RID: 220 RVA: 0x000128EC File Offset: 0x00010AEC
		protected void Page_Load(object sender, EventArgs e)
		{
			bool flag = !base.IsPostBack;
			if (flag)
			{
				this.Area_Class1.DefaultColumnPath = base.modelAreaUser.ColumnPath;
				this.Area_Class1.RoleLevel = base.RoleLevel;
				this.Area_Class1.UserName = base.UserName;
				this.Area_Class1.UserId = base.UserId;
				this.Area_Class1.IsTermEnable = true;
				base.CheckIsHistory(this.Area_Class1.IsHistory);
			}
		}

		// Token: 0x04000227 RID: 551
		protected HtmlForm form1;

		// Token: 0x04000228 RID: 552
		protected Panel pnlSearch;

		// Token: 0x04000229 RID: 553
		protected Area_Class Area_Class1;

		// Token: 0x0400022A RID: 554
		protected Panel pnlTimeTable;

		// Token: 0x0400022B RID: 555
		protected Label lblTitle;

		// Token: 0x0400022C RID: 556
		protected Literal lalTimeTable;
	}
}
