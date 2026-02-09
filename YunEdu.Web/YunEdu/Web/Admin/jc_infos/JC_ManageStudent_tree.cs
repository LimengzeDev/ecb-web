using System;
using System.Web.UI.HtmlControls;
using YunEdu.Authority;

namespace YunEdu.Web.Admin.jc_infos
{
	// Token: 0x0200015E RID: 350
	public class JC_ManageStudent_tree : AdminCommonJC
	{
		// Token: 0x060009E5 RID: 2533 RVA: 0x000D9CD6 File Offset: 0x000D7ED6
		protected void Page_Load(object sender, EventArgs e)
		{
			this._purl = base.Request.QueryString["purl"];
		}

		// Token: 0x040013B0 RID: 5040
		public string _purl = string.Empty;

		// Token: 0x040013B1 RID: 5041
		protected HtmlForm form1;
	}
}
