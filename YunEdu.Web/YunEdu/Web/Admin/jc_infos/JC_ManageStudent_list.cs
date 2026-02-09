using System;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using YunEdu.Authority;
using YunEdu.Common.DEncrypt;

namespace YunEdu.Web.Admin.jc_infos
{
	// Token: 0x0200015B RID: 347
	public class JC_ManageStudent_list : AdminCommonJC
	{
		// Token: 0x060009BF RID: 2495 RVA: 0x000D36F6 File Offset: 0x000D18F6
		protected void Page_Load(object sender, EventArgs e)
		{
			this._purl = DESEncrypt.Encrypt(base.Request.Url.AbsolutePath);
		}

		// Token: 0x04001334 RID: 4916
		public string _purl = string.Empty;

		// Token: 0x04001335 RID: 4917
		protected HtmlForm form1;

		// Token: 0x04001336 RID: 4918
		protected HiddenField hidNodeName;

		// Token: 0x04001337 RID: 4919
		protected HiddenField hidNodeId;
	}
}
