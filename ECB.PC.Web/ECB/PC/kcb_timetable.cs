using System;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using XYArea.Class;
using YunEdu.Authority;

namespace ECB.PC.Web.ECB.PC
{
	// Token: 0x02000099 RID: 153
	public class kcb_timetable : AdminCommonJC
	{
		// Token: 0x060003FF RID: 1023 RVA: 0x0005287C File Offset: 0x00050A7C
		protected void Page_Load(object sender, EventArgs e)
		{
			bool flag = !base.IsPostBack;
			if (flag)
			{
				this.Area_Class.DefaultColumnPath = base.modelAreaUser.ColumnPath;
				this.Area_Class.UserId = base.UserId;
				this.Area_Class.RoleLevel = base.RoleLevel;
				this.Area_Class.IsTermEnable = false;
			}
		}

		// Token: 0x040008D0 RID: 2256
		protected HtmlForm form2;

		// Token: 0x040008D1 RID: 2257
		protected Panel pnlButtons;

		// Token: 0x040008D2 RID: 2258
		protected Area_Class Area_Class;

		// Token: 0x040008D3 RID: 2259
		protected HtmlGenericControl lading;
	}
}
