using System;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using YunEdu.Authority;
using YunEdu.Common.DEncrypt;

namespace YunEdu.Web.Admin.jc_infos
{
	// Token: 0x0200018C RID: 396
	public class JC_StudentInfos_list : AdminCommonJC
	{
		// Token: 0x06000B4E RID: 2894 RVA: 0x000F4165 File Offset: 0x000F2365
		protected void Page_Load(object sender, EventArgs e)
		{
			this._purl = DESEncrypt.Encrypt(base.Request.Url.PathAndQuery);
		}

		// Token: 0x040017AB RID: 6059
		public string _purl = string.Empty;

		// Token: 0x040017AC RID: 6060
		protected HtmlForm form1;

		// Token: 0x040017AD RID: 6061
		protected HiddenField hidNodeName;

		// Token: 0x040017AE RID: 6062
		protected HiddenField hidNodeId;
	}
}
