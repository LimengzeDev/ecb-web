using System;
using System.Web.UI.HtmlControls;
using YunEdu.Authority;

namespace XSDA.Web.xsda.view
{
	// Token: 0x02000043 RID: 67
	public class xsda_student_eval : AdminCommonJC
	{
		// Token: 0x0600018B RID: 395 RVA: 0x000188AC File Offset: 0x00016AAC
		protected void Page_Load(object sender, EventArgs e)
		{
			if (!string.IsNullOrEmpty(base.Request.QueryString["studentId"]))
			{
				this._studentId = base.Request.QueryString["studentId"];
			}
			if (!string.IsNullOrEmpty(base.Request.QueryString["termId"]))
			{
				this._termId = base.Request.QueryString["termId"];
			}
		}

		// Token: 0x04000374 RID: 884
		public string _studentId;

		// Token: 0x04000375 RID: 885
		public string _termId;

		// Token: 0x04000376 RID: 886
		protected HtmlForm form1;
	}
}
