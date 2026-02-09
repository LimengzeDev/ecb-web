using System;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using XYArea.Class;
using YunEdu.Authority;

namespace ECB.PC.Web.ECB.PC
{
	// Token: 0x02000084 RID: 132
	public class JC_Homework_Config : AdminCommonJC
	{
		// Token: 0x0600035F RID: 863 RVA: 0x000414CC File Offset: 0x0003F6CC
		protected void Page_Load(object sender, EventArgs e)
		{
			this.Area_Class.DefaultColumnPath = base.modelAreaUser.ColumnPath;
			this.Area_Class.UserId = base.UserId;
			this.Area_Class.RoleLevel = base.RoleLevel;
			this.Area_Class.IsTermEnable = false;
			base.CheckIsHistory(this.Area_Class.IsHistory);
		}

		// Token: 0x0400073A RID: 1850
		protected HtmlForm form1;

		// Token: 0x0400073B RID: 1851
		protected Panel pnlButtons;

		// Token: 0x0400073C RID: 1852
		protected Area_Class Area_Class;

		// Token: 0x0400073D RID: 1853
		protected Label lblmsg;

		// Token: 0x0400073E RID: 1854
		protected HiddenField hidClassId;

		// Token: 0x0400073F RID: 1855
		protected HiddenField hidUser;
	}
}
