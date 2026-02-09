using System;
using System.Web.UI.HtmlControls;
using YunEdu.Authority;
using YunEdu.Common.DEncrypt;

namespace OA.Web.oa.Admin.Mail
{
	// Token: 0x0200007F RID: 127
	public class mail_send_list : AdminCommonJC
	{
		// Token: 0x060002E1 RID: 737 RVA: 0x0003A462 File Offset: 0x00038662
		protected void Page_Load(object sender, EventArgs e)
		{
			if (!base.IsPostBack)
			{
				this.url = DESEncrypt.Encrypt(base.Request.Url.PathAndQuery);
			}
		}

		// Token: 0x0400065F RID: 1631
		protected string url = string.Empty;

		// Token: 0x04000660 RID: 1632
		protected HtmlForm form1;
	}
}
