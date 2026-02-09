using System;
using System.Web.UI.HtmlControls;
using YunEdu.Authority;

namespace YunEdu.Web.Admin.jc_infos
{
	// Token: 0x0200019F RID: 415
	public class JC_TeacherManageList_tree : AdminCommonJC
	{
		// Token: 0x06000BF6 RID: 3062 RVA: 0x00105193 File Offset: 0x00103393
		protected void Page_Load(object sender, EventArgs e)
		{
			this._purl = base.Request.QueryString["purl"];
		}

		// Token: 0x0400195D RID: 6493
		public string _purl = string.Empty;

		// Token: 0x0400195E RID: 6494
		protected HtmlForm form1;
	}
}
