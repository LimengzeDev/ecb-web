using System;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using NXWRZ.BLL;
using NXWRZ.Model;

namespace NXWRZ.Web.nxwrz
{
	// Token: 0x0200001D RID: 29
	public class nxwrz_Sta : Page
	{
		// Token: 0x060000B8 RID: 184 RVA: 0x0001164C File Offset: 0x0000F84C
		protected void Page_Load(object sender, EventArgs e)
		{
			if (!string.IsNullOrEmpty(base.Request.QueryString["ID"]))
			{
				Guid.TryParse(base.Request.QueryString["ID"], out this.ID);
			}
			if (!base.IsPostBack)
			{
				this.model_reports = this.bll_reports.GetModel(this.ID);
				if (this.model_reports != null)
				{
					this.GradeId = this.model_reports.GradeId;
					this.DutyMonth = this.model_reports.DutyMonthId;
					this.Bracket = this.model_reports.BracketId;
				}
			}
		}

		// Token: 0x0400013E RID: 318
		public new Guid ID = Guid.Empty;

		// Token: 0x0400013F RID: 319
		private NXWRZ.Model.nxwrz_reports model_reports = new NXWRZ.Model.nxwrz_reports();

		// Token: 0x04000140 RID: 320
		private NXWRZ.BLL.nxwrz_reports bll_reports = new NXWRZ.BLL.nxwrz_reports();

		// Token: 0x04000141 RID: 321
		public Guid GradeId = Guid.Empty;

		// Token: 0x04000142 RID: 322
		public Guid DutyMonth = Guid.Empty;

		// Token: 0x04000143 RID: 323
		public Guid Bracket = Guid.Empty;

		// Token: 0x04000144 RID: 324
		protected HtmlForm form1;

		// Token: 0x04000145 RID: 325
		protected Panel pnlXExamine;
	}
}
