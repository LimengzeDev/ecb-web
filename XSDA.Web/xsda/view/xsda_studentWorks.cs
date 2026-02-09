using System;
using System.Web.UI.HtmlControls;
using YunEdu.Authority;

namespace XSDA.Web.xsda.view
{
	// Token: 0x02000042 RID: 66
	public class xsda_studentWorks : AdminCommonJC
	{
		// Token: 0x06000189 RID: 393 RVA: 0x00018810 File Offset: 0x00016A10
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

		// Token: 0x04000371 RID: 881
		public string _studentId = string.Empty;

		// Token: 0x04000372 RID: 882
		public string _termId = string.Empty;

		// Token: 0x04000373 RID: 883
		protected HtmlForm form1;
	}
}
