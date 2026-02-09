using System;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using XYArea.Class;
using YunEdu.Authority;

namespace ECB.PC.Web.ECB.PC
{
	// Token: 0x02000061 RID: 97
	public class ecb_StudentTimeTable : AdminCommonJC
	{
		// Token: 0x06000276 RID: 630 RVA: 0x0002E74C File Offset: 0x0002C94C
		protected void Page_Load(object sender, EventArgs e)
		{
			this.Area_Class1.DefaultColumnPath = base.modelAreaUser.ColumnPath;
			this.Area_Class1.RoleLevel = base.RoleLevel;
			this.Area_Class1.UserName = base.UserName;
			this.Area_Class1.UserId = base.UserId;
			this.Area_Class1.IsTermEnable = true;
			base.CheckIsHistory(this.Area_Class1.IsHistory);
		}

		// Token: 0x04000536 RID: 1334
		protected HtmlForm form1;

		// Token: 0x04000537 RID: 1335
		protected Panel pnlSearch;

		// Token: 0x04000538 RID: 1336
		protected Area_Class Area_Class1;

		// Token: 0x04000539 RID: 1337
		protected DropDownList ddlStudent;

		// Token: 0x0400053A RID: 1338
		protected Panel pnlTimeTable;

		// Token: 0x0400053B RID: 1339
		protected Label lblTitle;
	}
}
