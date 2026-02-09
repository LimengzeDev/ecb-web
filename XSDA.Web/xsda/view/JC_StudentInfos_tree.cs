using System;
using System.Linq;
using System.Web.UI.HtmlControls;
using YunEdu.Authority;

namespace XSDA.Web.xsda.view
{
	// Token: 0x0200003D RID: 61
	public class JC_StudentInfos_tree : AdminCommonJC
	{
		// Token: 0x0600017F RID: 383 RVA: 0x000182E0 File Offset: 0x000164E0
		protected void Page_Load(object sender, EventArgs e)
		{
			this._purl = base.Request.QueryString["purl"];
			if (base.RoleLevel.Contains(4.ToString()))
			{
				this._module = "school";
				return;
			}
			this._module = "teacher";
		}

		// Token: 0x04000354 RID: 852
		public string _purl = string.Empty;

		// Token: 0x04000355 RID: 853
		public string _module = string.Empty;

		// Token: 0x04000356 RID: 854
		protected HtmlForm form1;
	}
}
