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
	// Token: 0x02000033 RID: 51
	public class wpsl_purchase_check_edit : AdminCommonJC
	{
		// Token: 0x0600016C RID: 364 RVA: 0x0001DAF8 File Offset: 0x0001BCF8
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

		// Token: 0x0600016D RID: 365 RVA: 0x0001DB64 File Offset: 0x0001BD64
		private void ShowInfo()
		{
			if (!string.IsNullOrEmpty(this._purchaseNo))
			{
				WPSL.Model.wpsl_purchase model = this.bll_purchase.GetModel(this._purchaseNo);
				if (model != null)
				{
					this.lbluser.Text = new aspnet_Users().GetCName(new Guid(base.UserId));
					WPSL.Model.wpsl_flow_detail modelByflowIdCode = this.bll_flow_detail.GetModelByflowIdCode(model.FlowId, (int.Parse(model.FlowCode) + 1).ToString());
					if (modelByflowIdCode == null)
					{
						this.flowNext.Visible = false;
						this.btnActions.Attributes["class"] = "left_title_2";
					}
				}
			}
		}

		// Token: 0x0600016E RID: 366 RVA: 0x0001DC20 File Offset: 0x0001BE20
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
					WPSL.Model.wpsl_flows model2 = this.bll_flow.GetModel(modelByflowIdCode.FlowId);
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
						model.StatusCode = 2.ToString();
						this.bll_purchase.UpdatePurchase(model);
						this.bll_check_records.Add(wpsl_check_records);
						wpsl_purchase_records.StatusCode = 4.ToString();
						wpsl_purchase_records.CheckId = wpsl_check_records.Id;
						this.bll_purchase_record.Add(wpsl_purchase_records);
						flag = true;
						break;
					case CommonEnum.CheckResult.pass:
						wpsl_purchase_records.StatusCode = 3.ToString();
						if (modelByflowIdCode == null || !model2.IsEnable)
						{
							text = "审核失败，没有可用的审核流程！";
						}
						else if (this.chkSubmitToNext.Checked)
						{
							WPSL.Model.wpsl_flow_detail modelByflowIdCode2 = this.bll_flow_detail.GetModelByflowIdCode(wpsl_check_records.FlowId, (int.Parse(wpsl_check_records.FlowCode) + 1).ToString());
							if (modelByflowIdCode2 != null)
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
								WPSL.Model.wpsl_flows model3 = this.bll_flow.GetModel(model.ColumnId.Value, CommonEnum.TypeCode.procurement);
								WPSL.Model.wpsl_flow_detail flow = this.bll_flow_detail.GetFlow(model.ColumnId.Value, 3.ToString());
								if (model3 != null && flow != null)
								{
									this.bll_check_records.Add(wpsl_check_records);
									wpsl_purchase_records.CheckId = wpsl_check_records.Id;
									this.bll_purchase_record.Add(wpsl_purchase_records);
									model.StatusCode = 3.ToString();
									model.FlowId = flow.FlowId;
									model.FlowCode = flow.FlowCode;
									this.bll_purchase.UpdatePurchase(model);
									flag = true;
								}
								else
								{
									text = "审核失败，没有可用的采购审核流程！";
								}
							}
						}
						else
						{
							WPSL.Model.wpsl_flows model3 = this.bll_flow.GetModel(model.ColumnId.Value, CommonEnum.TypeCode.procurement);
							WPSL.Model.wpsl_flow_detail flow = this.bll_flow_detail.GetFlow(model.ColumnId.Value, 3.ToString());
							if (model3 != null && flow != null)
							{
								this.bll_check_records.Add(wpsl_check_records);
								wpsl_purchase_records.CheckId = wpsl_check_records.Id;
								this.bll_purchase_record.Add(wpsl_purchase_records);
								model.StatusCode = 3.ToString();
								model.FlowId = flow.FlowId;
								model.FlowCode = flow.FlowCode;
								this.bll_purchase.UpdatePurchase(model);
								flag = true;
							}
							else
							{
								text = "审核失败，没有可用的采购审核流程！";
							}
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

		// Token: 0x04000211 RID: 529
		private string _purchaseNo = string.Empty;

		// Token: 0x04000212 RID: 530
		private WPSL.BLL.wpsl_purchase bll_purchase = new WPSL.BLL.wpsl_purchase();

		// Token: 0x04000213 RID: 531
		private WPSL.BLL.wpsl_purchase_records bll_purchase_record = new WPSL.BLL.wpsl_purchase_records();

		// Token: 0x04000214 RID: 532
		private WPSL.BLL.wpsl_flows bll_flow = new WPSL.BLL.wpsl_flows();

		// Token: 0x04000215 RID: 533
		private WPSL.BLL.wpsl_flow_detail bll_flow_detail = new WPSL.BLL.wpsl_flow_detail();

		// Token: 0x04000216 RID: 534
		private WPSL.BLL.wpsl_check_records bll_check_records = new WPSL.BLL.wpsl_check_records();

		// Token: 0x04000217 RID: 535
		protected HtmlForm form1;

		// Token: 0x04000218 RID: 536
		protected RadioButtonList rblActions;

		// Token: 0x04000219 RID: 537
		protected TextBox txtReason;

		// Token: 0x0400021A RID: 538
		protected Label lbluser;

		// Token: 0x0400021B RID: 539
		protected HtmlTableRow flowNext;

		// Token: 0x0400021C RID: 540
		protected CheckBox chkSubmitToNext;

		// Token: 0x0400021D RID: 541
		protected HtmlTableCell btnActions;

		// Token: 0x0400021E RID: 542
		protected HiddenField hidPurchaseNo;

		// Token: 0x0400021F RID: 543
		protected Button btnSubmit;

		// Token: 0x04000220 RID: 544
		protected Button btnClose;
	}
}
