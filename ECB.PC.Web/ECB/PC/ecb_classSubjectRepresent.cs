using System;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using XYArea.Class;
using YunEdu.Authority;

namespace ECB.PC.Web.ECB.PC
{
	// Token: 0x02000010 RID: 16
	public class ecb_classSubjectRepresent : AdminCommonJC
	{
		// Token: 0x0600004D RID: 77 RVA: 0x00007DF4 File Offset: 0x00005FF4
		protected void Page_Load(object sender, EventArgs e)
		{
			this.Area_Class.DefaultColumnPath = base.modelAreaUser.ColumnPath;
			this.Area_Class.UserId = base.UserId;
			this.Area_Class.RoleLevel = base.RoleLevel;
			this.Area_Class.IsTermEnable = false;
			base.CheckIsHistory(this.Area_Class.IsHistory);
		}

		// Token: 0x040000D4 RID: 212
		protected HtmlForm form1;

		// Token: 0x040000D5 RID: 213
		protected Panel pnlButtons;

		// Token: 0x040000D6 RID: 214
		protected Area_Class Area_Class;

		// Token: 0x040000D7 RID: 215
		protected Label lblmsg;

		// Token: 0x040000D8 RID: 216
		protected HiddenField hidClassId;

		// Token: 0x040000D9 RID: 217
		protected HiddenField hidUser;
	}
}
