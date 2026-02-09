using System;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using XYArea.Class;
using YunEdu.Authority;

namespace ECB.PC.Web.ECB.PC
{
	// Token: 0x0200005D RID: 93
	public class ecb_SchoolTimeTable_list : AdminCommonJC
	{
		// Token: 0x06000265 RID: 613 RVA: 0x0002DBB4 File Offset: 0x0002BDB4
		protected void Page_Load(object sender, EventArgs e)
		{
			this.Area_Class1.DefaultColumnPath = base.modelAreaUser.ColumnPath;
			this.Area_Class1.RoleLevel = base.RoleLevel;
			this.Area_Class1.UserName = base.UserName;
			this.Area_Class1.UserId = base.UserId;
			this.Area_Class1.IsTermEnable = true;
			base.CheckIsHistory(this.Area_Class1.IsHistory);
		}

		// Token: 0x04000516 RID: 1302
		protected HtmlForm form1;

		// Token: 0x04000517 RID: 1303
		protected Panel pnlSearch;

		// Token: 0x04000518 RID: 1304
		protected Area_Class Area_Class1;

		// Token: 0x04000519 RID: 1305
		protected Panel pnlTimeTable;

		// Token: 0x0400051A RID: 1306
		protected Label lblTitle;

		// Token: 0x0400051B RID: 1307
		protected Literal lalTimeTable;
	}
}
