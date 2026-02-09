using System;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using XYArea.Class;
using YunEdu.Authority;

namespace ECB.PC.Web.ECB.PC
{
	// Token: 0x02000003 RID: 3
	public class api_kq_inout_Sta : AdminCommonJC
	{
		// Token: 0x06000009 RID: 9 RVA: 0x00002680 File Offset: 0x00000880
		protected void Page_Load(object sender, EventArgs e)
		{
			this.Area_Class.DefaultColumnPath = base.modelAreaUser.ColumnPath;
			this.Area_Class.UserId = base.UserId;
			this.Area_Class.RoleLevel = base.RoleLevel;
			this.txtBegin.Text = DateTime.Now.ToString("yyyy-MM-dd");
			this.txtEnd.Text = DateTime.Now.ToString("yyyy-MM-dd");
			this.Area_Class.IsTermEnable = false;
			base.CheckIsHistory(this.Area_Class.IsHistory);
		}

		// Token: 0x04000012 RID: 18
		protected HtmlForm form1;

		// Token: 0x04000013 RID: 19
		protected Panel pnlButtons;

		// Token: 0x04000014 RID: 20
		protected Area_Class Area_Class;

		// Token: 0x04000015 RID: 21
		protected HiddenField hidClassId;

		// Token: 0x04000016 RID: 22
		protected Label lblmsg;

		// Token: 0x04000017 RID: 23
		protected TextBox txtBegin;

		// Token: 0x04000018 RID: 24
		protected TextBox txtEnd;

		// Token: 0x04000019 RID: 25
		protected HiddenField hidNewsId;
	}
}
