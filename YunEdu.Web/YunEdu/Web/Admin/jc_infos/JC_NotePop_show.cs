using System;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Model;

namespace YunEdu.Web.Admin.jc_infos
{
	// Token: 0x0200005F RID: 95
	public class JC_NotePop_show : AdminCommonJC
	{
		// Token: 0x0600024B RID: 587 RVA: 0x0002C404 File Offset: 0x0002A604
		protected void Page_Load(object sender, EventArgs e)
		{
			Guid id;
			if (!base.IsPostBack && !string.IsNullOrEmpty(base.Request.QueryString["id"]) && Guid.TryParse(base.Request.QueryString["id"], out id))
			{
				base.CheckIsHistory(false);
				YunEdu.BLL.JC_NotePop jc_NotePop = new YunEdu.BLL.JC_NotePop();
				YunEdu.Model.JC_NotePop jc_NotePop2 = new YunEdu.Model.JC_NotePop();
				jc_NotePop2 = jc_NotePop.GetModel(id);
				if (jc_NotePop2 != null)
				{
					this.lblContent.Text = jc_NotePop2.NoteContent;
				}
			}
		}

		// Token: 0x040004C0 RID: 1216
		protected HtmlForm form1;

		// Token: 0x040004C1 RID: 1217
		protected Label lblContent;
	}
}
