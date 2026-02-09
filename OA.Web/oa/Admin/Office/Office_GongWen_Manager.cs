using System;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using YunEdu.Authority;

namespace OA.Web.oa.Admin.Office
{
	// Token: 0x02000087 RID: 135
	public class Office_GongWen_Manager : AdminCommonJC
	{
		// Token: 0x060002F9 RID: 761 RVA: 0x0003BF33 File Offset: 0x0003A133
		protected void Page_Load(object sender, EventArgs e)
		{
			bool isPostBack = base.IsPostBack;
		}

		// Token: 0x040006AD RID: 1709
		protected HtmlForm form1;

		// Token: 0x040006AE RID: 1710
		protected Literal Literal1;

		// Token: 0x040006AF RID: 1711
		protected Panel Panel1;

		// Token: 0x040006B0 RID: 1712
		protected HtmlSelect dropState;

		// Token: 0x040006B1 RID: 1713
		protected HtmlSelect dropType;

		// Token: 0x040006B2 RID: 1714
		protected HtmlInputText inputName;

		// Token: 0x040006B3 RID: 1715
		protected HtmlInputText txtBegin;

		// Token: 0x040006B4 RID: 1716
		protected HtmlInputText txtEnd;

		// Token: 0x040006B5 RID: 1717
		protected HiddenField hidXifaGongWenId;

		// Token: 0x040006B6 RID: 1718
		protected HtmlTextArea txtReceiveName;

		// Token: 0x040006B7 RID: 1719
		protected HiddenField hfReceiveIDs;

		// Token: 0x040006B8 RID: 1720
		protected HiddenField hidSchoolReceive;
	}
}
