using System;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using XYArea.Class;
using YunEdu.Authority;

namespace ECB.PC.Web.ECB.PC
{
	// Token: 0x0200000C RID: 12
	public class ecb_ClassGroup : AdminCommonJC
	{
		// Token: 0x0600003A RID: 58 RVA: 0x00005CBC File Offset: 0x00003EBC
		protected void Page_Load(object sender, EventArgs e)
		{
			this.Area_Class.DefaultColumnPath = base.modelAreaUser.ColumnPath;
			this.Area_Class.UserId = base.UserId;
			this.Area_Class.RoleLevel = base.RoleLevel;
			this.Area_Class.IsTermEnable = false;
			base.CheckIsHistory(this.Area_Class.IsHistory);
		}

		// Token: 0x0400008B RID: 139
		protected HtmlForm form1;

		// Token: 0x0400008C RID: 140
		protected Panel pnlButtons;

		// Token: 0x0400008D RID: 141
		protected Area_Class Area_Class;

		// Token: 0x0400008E RID: 142
		protected Label lblmsg;

		// Token: 0x0400008F RID: 143
		protected HiddenField hidClassId;

		// Token: 0x04000090 RID: 144
		protected HiddenField hidUser;

		// Token: 0x04000091 RID: 145
		protected TextBox txtGroupName;

		// Token: 0x04000092 RID: 146
		protected TextBox txtGroupOrder;
	}
}
