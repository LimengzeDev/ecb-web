using System;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;

namespace YunEdu.Web.Admin.jc_infos
{
	// Token: 0x02000069 RID: 105
	public class JC_TeacherLeaves_edit : Page
	{
		// Token: 0x0600028A RID: 650 RVA: 0x0002F418 File Offset: 0x0002D618
		protected void Page_Load(object sender, EventArgs e)
		{
		}

		// Token: 0x04000520 RID: 1312
		protected HtmlForm form1;

		// Token: 0x04000521 RID: 1313
		protected Label lblName;

		// Token: 0x04000522 RID: 1314
		protected TextBox txtContents;

		// Token: 0x04000523 RID: 1315
		protected RequiredFieldValidator RequiredFieldValidator2;

		// Token: 0x04000524 RID: 1316
		protected TextBox txtBeginDate;

		// Token: 0x04000525 RID: 1317
		protected RequiredFieldValidator RequiredFieldValidator3;

		// Token: 0x04000526 RID: 1318
		protected TextBox txtEndDate;

		// Token: 0x04000527 RID: 1319
		protected RequiredFieldValidator RequiredFieldValidator4;

		// Token: 0x04000528 RID: 1320
		protected Button btnSubmit;

		// Token: 0x04000529 RID: 1321
		protected Button btnCancel;
	}
}
