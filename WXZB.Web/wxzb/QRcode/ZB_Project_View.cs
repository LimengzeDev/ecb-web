using System;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using WXZB.BLL;
using WXZB.Common;
using WXZB.Model;
using YunEdu.Authority;
using YunEdu.Common;

namespace WXZB.Web.wxzb.QRcode
{
	// Token: 0x02000020 RID: 32
	public class ZB_Project_View : AdminCommonJC
	{
		// Token: 0x060000B6 RID: 182 RVA: 0x0000F0E4 File Offset: 0x0000D2E4
		protected void Page_Load(object sender, EventArgs e)
		{
			base.CheckIsHistory(false);
			if (!base.IsPostBack)
			{
				Guid projectId;
				Guid.TryParse(base.Request.QueryString["id"], out projectId);
				this.ShowInfo(projectId);
			}
		}

		// Token: 0x060000B7 RID: 183 RVA: 0x0000F12C File Offset: 0x0000D32C
		private void ShowInfo(Guid projectId)
		{
			if (projectId != Guid.Empty)
			{
				WXZB.BLL.ZB_Project zb_Project = new WXZB.BLL.ZB_Project();
				WXZB.Model.ZB_Project model = zb_Project.GetModel(new Guid(base.Request.QueryString["Id"]));
				if (model != null)
				{
					this.lblProjectNo.Text = model.ProjectNo;
					this.lblProjectName.Text = model.ProjectName;
					if (model.BidDate != null)
					{
						this.lblBidDate.Text = model.BidDate.Value.ToString("yyyy-MM-dd");
					}
					this.lblBidMoney.Text = model.BidMoney.ToString();
					this.lblTenderManner.Text = model.TenderManner;
					this.lblSupplier.Text = model.Supplier;
					this.lblDeliveryMethod.Text = EnumDescription.GetDescription((CommonEnum.DeliveryMethod)Enum.Parse(typeof(CommonEnum.DeliveryMethod), model.DeliveryMethod));
					WXZB.BLL.ZB_Funding_Sources zb_Funding_Sources = new WXZB.BLL.ZB_Funding_Sources();
					WXZB.Model.ZB_Funding_Sources modelByDictValue = zb_Funding_Sources.GetModelByDictValue(int.Parse(model.FundingSourceId), model.ColumnId);
					if (modelByDictValue != null)
					{
						this.lblFundingSource.Text = modelByDictValue.DictText;
					}
					this.lblGuaranteeMoney.Text = model.GuaranteeMoney.ToString();
					if (model.PledgePeriodBegin != null)
					{
						this.lblPledgePeriodBegin.Text = model.PledgePeriodBegin.Value.ToString("yyyy-MM-dd");
					}
					if (model.PledgePeriodEnd != null)
					{
						this.lblPledgePeriodEnd.Text = model.PledgePeriodEnd.Value.ToString("yyyy-MM-dd");
					}
					this.lblDownPayment.Text = model.DownPayment.ToString();
					if (model.DownPaymentDay != null)
					{
						this.lblDownPaymentDay.Text = model.DownPaymentDay.Value.ToString("yyyy-MM-dd");
					}
					this.txtDownPaymentDesc.Text = model.DownPaymentDesc;
					this.lblStagingRatio.Text = model.StagingRatio.ToString();
					this.txtStagingDesc.Text = model.StagingDesc;
				}
			}
		}

		// Token: 0x040001A3 RID: 419
		protected HtmlForm form1;

		// Token: 0x040001A4 RID: 420
		protected HtmlGenericControl container;

		// Token: 0x040001A5 RID: 421
		protected Label lblProjectNo;

		// Token: 0x040001A6 RID: 422
		protected Label lblProjectName;

		// Token: 0x040001A7 RID: 423
		protected Label lblBidDate;

		// Token: 0x040001A8 RID: 424
		protected Label lblBidMoney;

		// Token: 0x040001A9 RID: 425
		protected Label lblTenderManner;

		// Token: 0x040001AA RID: 426
		protected Label lblSupplier;

		// Token: 0x040001AB RID: 427
		protected Label lblDeliveryMethod;

		// Token: 0x040001AC RID: 428
		protected Label lblFundingSource;

		// Token: 0x040001AD RID: 429
		protected Label lblGuaranteeMoney;

		// Token: 0x040001AE RID: 430
		protected Label lblPledgePeriodBegin;

		// Token: 0x040001AF RID: 431
		protected Label lblPledgePeriodEnd;

		// Token: 0x040001B0 RID: 432
		protected Label lblDownPayment;

		// Token: 0x040001B1 RID: 433
		protected Label lblDownPaymentDay;

		// Token: 0x040001B2 RID: 434
		protected TextBox txtDownPaymentDesc;

		// Token: 0x040001B3 RID: 435
		protected Label lblStagingRatio;

		// Token: 0x040001B4 RID: 436
		protected TextBox txtStagingDesc;
	}
}
