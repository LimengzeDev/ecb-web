using System;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using YunEdu.Authority;

namespace XSDA.Web.xsda.view
{
	// Token: 0x02000046 RID: 70
	public class xsda_view : AdminCommonJC
	{
		// Token: 0x06000191 RID: 401 RVA: 0x00018AEE File Offset: 0x00016CEE
		protected void Page_Load(object sender, EventArgs e)
		{
			this._purl = base.Request.QueryString["purl"];
		}

		// Token: 0x04000385 RID: 901
		public string _purl = string.Empty;

		// Token: 0x04000386 RID: 902
		protected HtmlForm form1;

		// Token: 0x04000387 RID: 903
		protected HiddenField hidNodeName;

		// Token: 0x04000388 RID: 904
		protected HiddenField hidNodeId;
	}
}
