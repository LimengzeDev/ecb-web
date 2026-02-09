using System;
using System.Web.UI.HtmlControls;
using YunEdu.Authority;

namespace XSDA.Web.xsda.view
{
	// Token: 0x02000045 RID: 69
	public class xsda_tree : AdminCommonJC
	{
		// Token: 0x0600018F RID: 399 RVA: 0x00018ABE File Offset: 0x00016CBE
		protected void Page_Load(object sender, EventArgs e)
		{
			this._purl = base.Request.QueryString["purl"];
		}

		// Token: 0x04000383 RID: 899
		public string _purl = string.Empty;

		// Token: 0x04000384 RID: 900
		protected HtmlForm form1;
	}
}
