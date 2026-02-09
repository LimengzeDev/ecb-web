using System;
using System.Web.UI.HtmlControls;
using YunEdu.Authority;
using YunEdu.Common.DEncrypt;

namespace OA.Web.oa.Admin.Mail
{
	// Token: 0x02000079 RID: 121
	public class mail_dustbin : AdminCommonJC
	{
		// Token: 0x060002CA RID: 714 RVA: 0x00037DD1 File Offset: 0x00035FD1
		protected void Page_Load(object sender, EventArgs e)
		{
			if (!base.IsPostBack)
			{
				this.url = DESEncrypt.Encrypt(base.Request.Url.PathAndQuery);
			}
		}

		// Token: 0x04000628 RID: 1576
		protected string url = string.Empty;

		// Token: 0x04000629 RID: 1577
		protected HtmlForm form1;
	}
}
