using System;
using System.Web.UI.HtmlControls;
using YunEdu.Authority;
using YunEdu.Common.DEncrypt;

namespace OA.Web.oa.Admin.Mail
{
	// Token: 0x02000078 RID: 120
	public class mail_draft : AdminCommonJC
	{
		// Token: 0x060002C8 RID: 712 RVA: 0x00037D99 File Offset: 0x00035F99
		protected void Page_Load(object sender, EventArgs e)
		{
			if (!base.IsPostBack)
			{
				this.url = DESEncrypt.Encrypt(base.Request.Url.PathAndQuery);
			}
		}

		// Token: 0x04000626 RID: 1574
		protected string url = string.Empty;

		// Token: 0x04000627 RID: 1575
		protected HtmlForm form1;
	}
}
