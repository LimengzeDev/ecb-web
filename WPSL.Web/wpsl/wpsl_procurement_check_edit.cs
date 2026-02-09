using System;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using WPSL.BLL;
using WPSL.Common;
using WPSL.Model;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;

namespace WPSL.Web.wpsl
{
	// Token: 0x0200002C RID: 44
	public class wpsl_procurement_check_edit : AdminCommonJC
	{
		// Token: 0x06000145 RID: 325 RVA: 0x0001B848 File Offset: 0x00019A48
		protected void Page_Load(object sender, EventArgs e)
		{
			this._purchaseNo = base.Request.QueryString["purchaseNo"];
			if (!base.IsPostBack)
			{
				CommonEnum.RadioButtonList(this.rblActions, typeof(CommonEnum.CheckResult));
				this.rblActions.Items[0].Selected = true;
				this.ShowInfo();
			}
		}

		// Token: 0x06000146 RID: 326 RVA: 0x0001B8B4 File Offset: 0x00019AB4
		private void ShowInfo()
		{
			if (!string.IsNullOrEmpty(this._purchaseNo))
			{
				WPSL.Model.wpsl_purchase model = this.bll_purchase.GetModel(this._purchaseNo);
				if (model != null)
				{
					this.lbluser.Text = new aspnet_Users().GetCName(new Guid(base.UserId));
				}
			}
		}

		// Token: 0x06000147 RID: 327 RVA: 0x0001B910 File Offset: 0x00019B10
		protected void btnSubmit_Click(object sender, EventArgs e)
		{
			bool flag = false;
			string text = "审核失败！";
			if (!string.IsNullOrEmpty(this._purchaseNo))
			{
				WPSL.Model.wpsl_purchase model = this.bll_purchase.GetModel(this._purchaseNo);
				if (model != null)
				{
					WPSL.Model.wpsl_check_records wpsl_check_records = new WPSL.Model.wpsl_check_records();
					wpsl_check_records.ColumnId = base.modelAreaUser.ColumnID;
					wpsl_check_records.ColumnPath = base.modelAreaUser.ColumnPath;
					wpsl_check_records.FlowId = model.FlowId;
					wpsl_check_records.FlowCode = model.FlowCode;
					wpsl_check_records.Checker = new Guid(base.UserId);
					wpsl_check_records.CheckResult = new int?(int.Parse(this.rblActions.SelectedValue));
					wpsl_check_records.CheckTime = new DateTime?(DateTime.Now);
					wpsl_check_records.MapNo = model.PurchaseNo;
					wpsl_check_records.Reason = this.txtReason.Text.Trim();
					WPSL.Model.wpsl_flow_detail modelByflowIdCode = this.bll_flow_detail.GetModelByflowIdCode(wpsl_check_records.FlowId, wpsl_check_records.FlowCode);
					CommonEnum.CheckResult checkResult = (CommonEnum.CheckResult)Enum.Parse(typeof(CommonEnum.CheckResult), this.rblActions.SelectedValue);
					WPSL.Model.wpsl_purchase_records wpsl_purchase_records = new WPSL.Model.wpsl_purchase_records();
					wpsl_purchase_records.ColumnId = wpsl_check_records.ColumnId;
					wpsl_purchase_records.ColumnPath = wpsl_check_records.ColumnPath;
					wpsl_purchase_records.PurchaseNo = model.PurchaseNo;
					wpsl_purchase_records.Modifier = wpsl_check_records.Checker;
					wpsl_purchase_records.ModifTime = wpsl_check_records.CheckTime;
					wpsl_purchase_records.FlowCode = wpsl_check_records.FlowCode;
					wpsl_purchase_records.FlowId = wpsl_check_records.FlowId;
					switch (checkResult)
					{
					case CommonEnum.CheckResult.reject:
						model.StatusCode = 8.ToString();
						this.bll_purchase.UpdatePurchase(model);
						this.bll_check_records.Add(wpsl_check_records);
						wpsl_purchase_records.StatusCode = 12.ToString();
						wpsl_purchase_records.CheckId = wpsl_check_records.Id;
						this.bll_purchase_record.Add(wpsl_purchase_records);
						flag = true;
						break;
					case CommonEnum.CheckResult.pass:
						wpsl_purchase_records.StatusCode = 9.ToString();
						if (model.TotalPrice != null)
						{
							if (modelByflowIdCode.PriceLine == null)
							{
								text = "审核失败，未设置审批金额上限！";
							}
							else if (model.TotalPrice.Value > modelByflowIdCode.PriceLine.Value)
							{
								WPSL.Model.wpsl_flow_detail modelByflowIdCode2 = this.bll_flow_detail.GetModelByflowIdCode(wpsl_check_records.FlowId, (int.Parse(wpsl_check_records.FlowCode) + 1).ToString());
								if (modelByflowIdCode2 != null)
								{
									WPSL.Model.wpsl_flows model2 = this.bll_flow.GetModel(modelByflowIdCode2.FlowId);
									if (model2 != null && model2.IsEnable)
									{
										model.FlowId = modelByflowIdCode2.FlowId;
										model.FlowCode = modelByflowIdCode2.FlowCode;
										this.bll_purchase.UpdatePurchase(model);
										this.bll_check_records.Add(wpsl_check_records);
										wpsl_purchase_records.CheckId = wpsl_check_records.Id;
										this.bll_purchase_record.Add(wpsl_purchase_records);
										flag = true;
									}
									else
									{
										text = "审核失败，没有可用的审核流程！";
									}
								}
								else
								{
									text = "审核失败，超出审核金额上限，但无法提交至上级审核！";
								}
							}
							else
							{
								this.bll_check_records.Add(wpsl_check_records);
								wpsl_purchase_records.CheckId = wpsl_check_records.Id;
								this.bll_purchase_record.Add(wpsl_purchase_records);
								model.StatusCode = 6.ToString();
								this.bll_purchase.UpdatePurchase(model);
								flag = true;
							}
						}
						else
						{
							this.bll_check_records.Add(wpsl_check_records);
							wpsl_purchase_records.CheckId = wpsl_check_records.Id;
							this.bll_purchase_record.Add(wpsl_purchase_records);
							model.StatusCode = 6.ToString();
							this.bll_purchase.UpdatePurchase(model);
							flag = true;
						}
						break;
					case CommonEnum.CheckResult.Abandon:
						model.StatusCode = 0.ToString();
						this.bll_purchase.UpdatePurchase(model);
						this.bll_check_records.Add(wpsl_check_records);
						wpsl_purchase_records.StatusCode = 5.ToString();
						wpsl_purchase_records.CheckId = wpsl_check_records.Id;
						this.bll_purchase_record.Add(wpsl_purchase_records);
						flag = true;
						break;
					}
				}
			}
			if (flag)
			{
				text = "审核成功！";
			}
			MessageBox.ResponseScript(this, string.Concat(new string[]
			{
				"showMessage('",
				flag.ToString().ToLower(),
				"','",
				text,
				"',",
				flag ? "1" : "2",
				")"
			}));
		}

		// Token: 0x040001D4 RID: 468
		private string _purchaseNo = string.Empty;

		// Token: 0x040001D5 RID: 469
		private WPSL.BLL.wpsl_purchase bll_purchase = new WPSL.BLL.wpsl_purchase();

		// Token: 0x040001D6 RID: 470
		private WPSL.BLL.wpsl_purchase_records bll_purchase_record = new WPSL.BLL.wpsl_purchase_records();

		// Token: 0x040001D7 RID: 471
		private WPSL.BLL.wpsl_flows bll_flow = new WPSL.BLL.wpsl_flows();

		// Token: 0x040001D8 RID: 472
		private WPSL.BLL.wpsl_flow_detail bll_flow_detail = new WPSL.BLL.wpsl_flow_detail();

		// Token: 0x040001D9 RID: 473
		private WPSL.BLL.wpsl_check_records bll_check_records = new WPSL.BLL.wpsl_check_records();

		// Token: 0x040001DA RID: 474
		protected HtmlForm form1;

		// Token: 0x040001DB RID: 475
		protected RadioButtonList rblActions;

		// Token: 0x040001DC RID: 476
		protected TextBox txtReason;

		// Token: 0x040001DD RID: 477
		protected Label lbluser;

		// Token: 0x040001DE RID: 478
		protected HiddenField hidPurchaseNo;

		// Token: 0x040001DF RID: 479
		protected Button btnSubmit;

		// Token: 0x040001E0 RID: 480
		protected Button btnClose;
	}
}
