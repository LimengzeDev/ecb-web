using System;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using OA.BLL;
using OA.Model;
using YunEdu.Authority;

namespace OA.Web.oa.Admin.Mail
{
	// Token: 0x0200007A RID: 122
	public class mail_receipt_list : AdminCommonJC
	{
		// Token: 0x060002CC RID: 716 RVA: 0x00037E09 File Offset: 0x00036009
		protected void Page_Load(object sender, EventArgs e)
		{
			if (!base.IsPostBack)
			{
				this.DefaultDataBound();
			}
		}

		// Token: 0x060002CD RID: 717 RVA: 0x00037E1C File Offset: 0x0003601C
		private void DefaultDataBound()
		{
			string text = base.Request.QueryString["id"];
			this.modelmail = this.bllmail.GetModel(new Guid(text));
			if (this.modelmail != null)
			{
				int recordCount = this.bllreceive.GetRecordCount("MailID='" + text + "' and IsRead=1");
				this.Label1.Text = recordCount + " 人";
				if (this.modelmail.IsReceipt)
				{
					this.bllreceive.GetRecordCount("MailID='" + text + "' and IsReceipt=1");
					this.Label2.Text = recordCount + " 人";
					return;
				}
				this.Label2.Text = "无需回执";
			}
		}

		// Token: 0x0400062A RID: 1578
		private OA.BLL.OA_MailInfo bllmail = new OA.BLL.OA_MailInfo();

		// Token: 0x0400062B RID: 1579
		private OA.Model.OA_MailInfo modelmail = new OA.Model.OA_MailInfo();

		// Token: 0x0400062C RID: 1580
		private OA.BLL.OA_MailReceive bllreceive = new OA.BLL.OA_MailReceive();

		// Token: 0x0400062D RID: 1581
		protected HtmlForm form1;

		// Token: 0x0400062E RID: 1582
		protected Label Label1;

		// Token: 0x0400062F RID: 1583
		protected Label Label2;
	}
}
