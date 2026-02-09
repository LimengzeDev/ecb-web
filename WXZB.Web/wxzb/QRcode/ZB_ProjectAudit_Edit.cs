using System;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using WXZB.BLL;
using WXZB.Model;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Model;

namespace WXZB.Web.wxzb.QRcode
{
	// Token: 0x02000018 RID: 24
	public class ZB_ProjectAudit_Edit : AdminCommonJC
	{
		// Token: 0x0600006B RID: 107 RVA: 0x00008370 File Offset: 0x00006570
		protected void Page_Load(object sender, EventArgs e)
		{
			base.CheckIsHistory(false);
			if (!base.IsPostBack)
			{
				if (!string.IsNullOrEmpty(base.Request.QueryString["id"]))
				{
					this.Bind();
				}
			}
		}

		// Token: 0x0600006C RID: 108 RVA: 0x000083BC File Offset: 0x000065BC
		private void Bind()
		{
			this.model_Project = this.bll_Project.GetModel(new Guid(base.Request.QueryString["Id"]));
			if (this.model_Project != null)
			{
				this.txtProjectNo.Text = this.model_Project.ProjectNo;
				this.txtProjectName.Text = this.model_Project.ProjectName;
				if (this.model_Project.BidDate != null)
				{
					this.txtBidDate.Text = this.model_Project.BidDate.Value.ToString("yyyy-MM-dd");
				}
				this.txtBidMoney.Text = this.model_Project.BidMoney.ToString();
				this.txtTenderManner.Text = this.model_Project.TenderManner;
				this.txtSupplier.Text = this.model_Project.Supplier;
				this.txtMoneyComeFrom.Text = this.bllFunding.GetModelByDictValue(int.Parse(this.model_Project.FundingSourceId), this.model_Project.ColumnId).DictText;
				string text = this.model_Project.CheckStatus;
				if (text != null)
				{
					if (text == "2")
					{
						this.RadioButtonBack.Checked = true;
						this.RadioButtonAct.Checked = false;
					}
				}
				text = this.model_Project.DeliveryMethod;
				if (text != null)
				{
					if (!(text == "0"))
					{
						if (text == "1")
						{
							this.txtDistribution.Text = "县级";
						}
					}
					else
					{
						this.txtDistribution.Text = "学校";
					}
				}
				this.txtGuaranteeMoney.Text = this.model_Project.GuaranteeMoney.ToString();
				if (this.model_Project.PledgePeriodBegin != null)
				{
					this.txtPledgePeriodBegin.Text = this.model_Project.PledgePeriodBegin.Value.ToString("yyyy-MM-dd");
				}
				if (this.model_Project.PledgePeriodEnd != null)
				{
					this.txtPledgePeriodEnd.Text = this.model_Project.PledgePeriodEnd.Value.ToString("yyyy-MM-dd");
				}
				this.txtDownPayment.Text = this.model_Project.DownPayment.ToString();
				if (this.model_Project.DownPaymentDay != null)
				{
					this.txtDownPaymentDay.Text = this.model_Project.DownPaymentDay.Value.ToString("yyyy-MM-dd");
				}
				this.txtDownPaymentDesc.Text = this.model_Project.DownPaymentDesc;
				this.txtStagingRatio.Text = this.model_Project.StagingRatio.ToString();
				this.txtStagingDesc.Text = this.model_Project.StagingDesc;
				if (this.model_Project.CheckStatus == 1.ToString())
				{
					this.RadioButtonAct.Checked = true;
				}
				else if (this.model_Project.CheckStatus == 2.ToString())
				{
					this.RadioButtonBack.Checked = true;
				}
				this.txtComment.Text = (string.IsNullOrEmpty(this.model_Project.CheckComment) ? "" : this.model_Project.CheckComment);
			}
		}

		// Token: 0x0600006D RID: 109 RVA: 0x000087A4 File Offset: 0x000069A4
		protected void btnsubmit_Click(object sender, EventArgs e)
		{
			this.model_Project = this.bll_Project.GetModel(new Guid(base.Request.QueryString["id"]));
			if (this.model_Project != null)
			{
				this.model_Project.CheckUserId = new Guid(base.UserId);
				this.model_Project.CheckTime = new DateTime?(DateTime.Now);
				this.model_Project.CheckComment = (string.IsNullOrEmpty(this.txtComment.Text) ? "" : this.txtComment.Text);
				switch (this.RadioButtonAct.Checked)
				{
				case false:
					this.model_Project.CheckStatus = "2";
					break;
				case true:
					this.model_Project.CheckStatus = "1";
					break;
				}
				string wlstatus = string.Empty;
				if (this.model_Project.DeliveryMethod == 1.ToString())
				{
					wlstatus = 1.ToString();
				}
				else if (this.model_Project.DeliveryMethod == 0.ToString())
				{
					wlstatus = 2.ToString();
				}
				else
				{
					wlstatus = 1.ToString();
				}
				if (this.bll_Project.CheckProject(this.model_Project, wlstatus))
				{
					base.ClientScript.RegisterClientScriptBlock(base.GetType(), "close", "<script> alert('操作成功!'); CloseBox(); </script>");
				}
			}
		}

		// Token: 0x040000C9 RID: 201
		private YunEdu.Model.BM_Areas modelArea = new YunEdu.Model.BM_Areas();

		// Token: 0x040000CA RID: 202
		private YunEdu.BLL.BM_Areas bllArea = new YunEdu.BLL.BM_Areas();

		// Token: 0x040000CB RID: 203
		private WXZB.BLL.ZB_BrandInfo bllBrandInfo = new WXZB.BLL.ZB_BrandInfo();

		// Token: 0x040000CC RID: 204
		private WXZB.BLL.ZB_TypeInfo bllTypeInfo = new WXZB.BLL.ZB_TypeInfo();

		// Token: 0x040000CD RID: 205
		private WXZB.BLL.ZB_SiteInfo bllSiteInfo = new WXZB.BLL.ZB_SiteInfo();

		// Token: 0x040000CE RID: 206
		private WXZB.Model.ZB_SiteInfo modelSiteInfo = new WXZB.Model.ZB_SiteInfo();

		// Token: 0x040000CF RID: 207
		private WXZB.Model.ZB_Project model_Project = new WXZB.Model.ZB_Project();

		// Token: 0x040000D0 RID: 208
		private WXZB.BLL.ZB_Project bll_Project = new WXZB.BLL.ZB_Project();

		// Token: 0x040000D1 RID: 209
		private WXZB.Model.ZB_DeviceInfo modelDeviceInfo = new WXZB.Model.ZB_DeviceInfo();

		// Token: 0x040000D2 RID: 210
		private WXZB.BLL.ZB_DeviceInfo bllDeviceInfo = new WXZB.BLL.ZB_DeviceInfo();

		// Token: 0x040000D3 RID: 211
		private WXZB.BLL.ZB_Funding_Sources bllFunding = new WXZB.BLL.ZB_Funding_Sources();

		// Token: 0x040000D4 RID: 212
		protected HtmlForm form1;

		// Token: 0x040000D5 RID: 213
		protected HtmlGenericControl container;

		// Token: 0x040000D6 RID: 214
		protected Label txtProjectNo;

		// Token: 0x040000D7 RID: 215
		protected Label txtProjectName;

		// Token: 0x040000D8 RID: 216
		protected Label txtBidDate;

		// Token: 0x040000D9 RID: 217
		protected Label txtBidMoney;

		// Token: 0x040000DA RID: 218
		protected Label txtTenderManner;

		// Token: 0x040000DB RID: 219
		protected Label txtSupplier;

		// Token: 0x040000DC RID: 220
		protected Label txtDistribution;

		// Token: 0x040000DD RID: 221
		protected Label txtMoneyComeFrom;

		// Token: 0x040000DE RID: 222
		protected Label txtGuaranteeMoney;

		// Token: 0x040000DF RID: 223
		protected Label txtPledgePeriodBegin;

		// Token: 0x040000E0 RID: 224
		protected Label txtPledgePeriodEnd;

		// Token: 0x040000E1 RID: 225
		protected Label txtDownPayment;

		// Token: 0x040000E2 RID: 226
		protected Label txtDownPaymentDay;

		// Token: 0x040000E3 RID: 227
		protected Label txtDownPaymentDesc;

		// Token: 0x040000E4 RID: 228
		protected Label txtStagingRatio;

		// Token: 0x040000E5 RID: 229
		protected Label txtStagingDesc;

		// Token: 0x040000E6 RID: 230
		protected RadioButton RadioButtonAct;

		// Token: 0x040000E7 RID: 231
		protected RadioButton RadioButtonBack;

		// Token: 0x040000E8 RID: 232
		protected TextBox txtComment;

		// Token: 0x040000E9 RID: 233
		protected Panel Panel1;

		// Token: 0x040000EA RID: 234
		protected Button btnsubmit;

		// Token: 0x040000EB RID: 235
		protected Button Button1;
	}
}
