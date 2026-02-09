using System;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using DBSX.BLL;
using DBSX.Common;
using DBSX.Model;
using YunEdu.Authority;
using YunEdu.Common;

namespace DBSX.Web.dbsx
{
	// Token: 0x02000008 RID: 8
	public class DBSX_Show : AdminCommonJC
	{
		// Token: 0x0600002A RID: 42 RVA: 0x000046F8 File Offset: 0x000028F8
		protected void Page_Load(object sender, EventArgs e)
		{
			if (!string.IsNullOrEmpty(base.Request.QueryString["Id"]))
			{
				Guid.TryParse(base.Request.QueryString["Id"], out this.ID);
			}
			if (!base.IsPostBack)
			{
				this.Show();
			}
		}

		// Token: 0x0600002B RID: 43 RVA: 0x00004750 File Offset: 0x00002950
		public void Show()
		{
			base.CheckIsHistory(false);
			this.model_Records = this.bll_Records.GetModel(this.ID);
			if (this.model_Records != null)
			{
				this.lblCategory.Text = EnumDescription.GetDescription((CommonEnum.Category)Enum.Parse(typeof(CommonEnum.Category), this.model_Records.Category));
				this.lblLevel.Text = EnumDescription.GetDescription((CommonEnum.Level)Enum.Parse(typeof(CommonEnum.Level), this.model_Records.Level));
				this.lblStartIndate.Text = string.Format("{0:yyyy-MM-dd HH:mm}", this.model_Records.StartTime);
				this.lblEndIndate.Text = string.Format("{0:yyyy-MM-dd HH:mm}", this.model_Records.EndTime);
				this.txtContent.Text = this.model_Records.Content;
			}
		}

		// Token: 0x04000056 RID: 86
		private new Guid ID = Guid.Empty;

		// Token: 0x04000057 RID: 87
		private DBSX.BLL.DBSX_Records bll_Records = new DBSX.BLL.DBSX_Records();

		// Token: 0x04000058 RID: 88
		private DBSX.Model.DBSX_Records model_Records = new DBSX.Model.DBSX_Records();

		// Token: 0x04000059 RID: 89
		protected HtmlForm form1;

		// Token: 0x0400005A RID: 90
		protected HtmlInputHidden inrwid;

		// Token: 0x0400005B RID: 91
		protected Label lblCategory;

		// Token: 0x0400005C RID: 92
		protected Label lblLevel;

		// Token: 0x0400005D RID: 93
		protected Label lblStartIndate;

		// Token: 0x0400005E RID: 94
		protected Label Label2;

		// Token: 0x0400005F RID: 95
		protected Label lblEndIndate;

		// Token: 0x04000060 RID: 96
		protected Label lblTime;

		// Token: 0x04000061 RID: 97
		protected TextBox txtContent;
	}
}
