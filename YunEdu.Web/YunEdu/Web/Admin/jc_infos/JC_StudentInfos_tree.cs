using System;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using YunEdu.Authority;

namespace YunEdu.Web.Admin.jc_infos
{
	// Token: 0x0200018F RID: 399
	public class JC_StudentInfos_tree : AdminCommonJC
	{
		// Token: 0x06000B78 RID: 2936 RVA: 0x000FC41D File Offset: 0x000FA61D
		protected void Page_Load(object sender, EventArgs e)
		{
			this._purl = base.Request.QueryString["purl"];
			this._module = base.Request.QueryString["module"];
		}

		// Token: 0x04001828 RID: 6184
		public string _purl = string.Empty;

		// Token: 0x04001829 RID: 6185
		public string _module = string.Empty;

		// Token: 0x0400182A RID: 6186
		protected HtmlForm form1;

		// Token: 0x0400182B RID: 6187
		protected TextBox txtAreaName;
	}
}
