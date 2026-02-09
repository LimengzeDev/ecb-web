using System;
using System.Web.UI.HtmlControls;
using YunEdu.Authority;

namespace YunEdu.Web.Admin.jc_infos
{
	// Token: 0x02000162 RID: 354
	public class JC_OrgManage_tree : AdminCommonJC
	{
		// Token: 0x06000A0D RID: 2573 RVA: 0x000DD3AA File Offset: 0x000DB5AA
		protected void Page_Load(object sender, EventArgs e)
		{
			this._purl = base.Request.QueryString["purl"];
		}

		// Token: 0x04001416 RID: 5142
		public string _purl = string.Empty;

		// Token: 0x04001417 RID: 5143
		protected HtmlForm form1;
	}
}
