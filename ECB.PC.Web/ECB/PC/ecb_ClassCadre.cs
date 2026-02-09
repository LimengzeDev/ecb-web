using System;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using XYArea.Class;
using YunEdu.Authority;

namespace ECB.PC.Web.ECB.PC
{
	// Token: 0x0200000B RID: 11
	public class ecb_ClassCadre : AdminCommonJC
	{
		// Token: 0x06000038 RID: 56 RVA: 0x00005C40 File Offset: 0x00003E40
		protected void Page_Load(object sender, EventArgs e)
		{
			this.Area_Class.DefaultColumnPath = base.modelAreaUser.ColumnPath;
			this.Area_Class.UserId = base.UserId;
			this.Area_Class.RoleLevel = base.RoleLevel;
			this.Area_Class.IsTermEnable = false;
			base.CheckIsHistory(this.Area_Class.IsHistory);
		}

		// Token: 0x04000082 RID: 130
		public string IsClass = "0";

		// Token: 0x04000083 RID: 131
		protected HtmlForm form1;

		// Token: 0x04000084 RID: 132
		protected Panel pnlButtons;

		// Token: 0x04000085 RID: 133
		protected Area_Class Area_Class;

		// Token: 0x04000086 RID: 134
		protected Label lblmsg;

		// Token: 0x04000087 RID: 135
		protected HiddenField hidClassId;

		// Token: 0x04000088 RID: 136
		protected HiddenField hidUser;

		// Token: 0x04000089 RID: 137
		protected TextBox txtcadreName;

		// Token: 0x0400008A RID: 138
		protected TextBox txtcadreOrder;
	}
}
