using System;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using WPSL.BLL;
using WPSL.Common;
using WPSL.Model;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Model;

namespace WPSL.Web
{
	// Token: 0x02000014 RID: 20
	public class wpsl_apply_check_detail : AdminCommonJC
	{
		// Token: 0x0600009A RID: 154 RVA: 0x0000F6E8 File Offset: 0x0000D8E8
		protected void Page_Load(object sender, EventArgs e)
		{
			if (!string.IsNullOrEmpty(base.Request.QueryString["ApplyNo"]))
			{
				this.ApplyNo = base.Request.QueryString["ApplyNo"].ToString();
			}
			if (!base.IsPostBack)
			{
				this.bindrbl();
				this.show();
			}
		}

		// Token: 0x0600009B RID: 155 RVA: 0x0000F74E File Offset: 0x0000D94E
		private void bindrbl()
		{
			CommonEnum.RadioButtonList(this.rblcz, typeof(CommonEnum.CheckResult));
			this.rblcz.Items[0].Selected = true;
		}

		// Token: 0x0600009C RID: 156 RVA: 0x0000F780 File Offset: 0x0000D980
		private void show()
		{
			if (this.ApplyNo != "")
			{
				this.model_apply = this.bll_apply.GetModel(this.ApplyNo);
				if (this.model_apply != null)
				{
					YunEdu.Model.aspnet_Membership model = new YunEdu.BLL.aspnet_Membership().GetModel(new Guid(base.UserId));
					if (model != null)
					{
						this.lbluser.Text = model.CName;
					}
					if (!this.bll_flow_detail.ExistsbyFlowIdCode(this.model_apply.FlowId, (int.Parse(this.model_apply.FlowCode) + 1).ToString()))
					{
						this.xzsp.Visible = false;
					}
				}
			}
		}

		// Token: 0x0600009D RID: 157 RVA: 0x0000F848 File Offset: 0x0000DA48
		protected void btnsubmit_Click(object sender, EventArgs e)
		{
			if (this.ApplyNo != "")
			{
				this.model_apply = this.bll_apply.GetModel(this.ApplyNo);
				if (this.model_apply != null)
				{
					this.model_record.ColumnId = base.modelAreaUser.ColumnID;
					this.model_record.ColumnPath = base.modelAreaUser.ColumnPath;
					this.model_record.FlowId = this.model_apply.FlowId;
					this.model_record.FlowCode = this.model_apply.FlowCode;
					this.model_record.Checker = new Guid(base.UserId);
					this.model_record.CheckResult = new int?(Convert.ToInt32(this.rblcz.SelectedValue));
					this.model_record.CheckTime = new DateTime?(DateTime.Now);
					this.model_record.MapNo = this.model_apply.ApplyNo;
					if (this.textarea.Text.Trim() != "")
					{
						this.model_record.Reason = this.textarea.Text.Trim();
					}
					WPSL.Model.wpsl_flows model = new WPSL.BLL.wpsl_flows().GetModel(this.model_apply.FlowId);
					if (model != null)
					{
						if (model.IsEnable)
						{
							if (this.bll_record.Add(this.model_record))
							{
								this.model_apply_recods.ApplyNo = this.model_apply.ApplyNo;
								this.model_apply_recods.ColumnId = base.modelAreaUser.ColumnID;
								this.model_apply_recods.ColumnPath = base.modelAreaUser.ColumnPath;
								this.model_apply_recods.FlowCode = this.model_apply.FlowCode;
								this.model_apply_recods.FlowId = this.model_apply.FlowId;
								this.model_apply_recods.Modifier = new Guid(base.UserId);
								this.model_apply_recods.ModifTime = new DateTime?(DateTime.Now);
								switch (Convert.ToInt32(this.rblcz.SelectedValue))
								{
								case 0:
									this.model_apply_recods.StatusCode = Convert.ToString(4);
									this.model_apply_recods.CheckId = this.model_record.Id;
									this.bll_apply_records.Add(this.model_apply_recods);
									this.model_apply.StatusCode = Convert.ToString(2);
									break;
								case 1:
									if (this.bll_flow_detail.ExistsbyFlowIdCode(this.model_apply.FlowId, (int.Parse(this.model_apply.FlowCode) + 1).ToString()))
									{
										if (this.cblxz.Checked)
										{
											this.model_apply.FlowCode = (int.Parse(this.model_apply.FlowCode) + 1).ToString();
											this.model_apply_recods.StatusCode = Convert.ToString(3);
											this.model_apply_recods.CheckId = this.model_record.Id;
											this.bll_apply_records.Add(this.model_apply_recods);
										}
										else
										{
											this.model_apply_recods.StatusCode = Convert.ToString(3);
											this.model_apply_recods.CheckId = this.model_record.Id;
											this.bll_apply_records.Add(this.model_apply_recods);
											this.model_apply.StatusCode = Convert.ToString(3);
										}
									}
									else
									{
										this.model_apply_recods.StatusCode = Convert.ToString(3);
										this.model_apply_recods.CheckId = this.model_record.Id;
										this.bll_apply_records.Add(this.model_apply_recods);
										this.model_apply.StatusCode = Convert.ToString(3);
									}
									break;
								case 2:
									this.model_apply_recods.StatusCode = Convert.ToString(5);
									this.model_apply_recods.CheckId = this.model_record.Id;
									this.bll_apply_records.Add(this.model_apply_recods);
									this.model_apply.StatusCode = Convert.ToString(9);
									break;
								}
								this.bll_apply.UpdateApply(this.model_apply);
								MessageBox.ResponseScript(this, "showMessage('true','审核成功！',1)");
							}
							else
							{
								MessageBox.ResponseScript(this, "showMessage('false','审核失败！',2)");
							}
						}
						else
						{
							MessageBox.ResponseScript(this, "showMessage('false','审核失败,流程未启用！',0)");
						}
					}
				}
			}
		}

		// Token: 0x0400006F RID: 111
		private WPSL.Model.wpsl_apply model_apply = new WPSL.Model.wpsl_apply();

		// Token: 0x04000070 RID: 112
		private WPSL.BLL.wpsl_apply bll_apply = new WPSL.BLL.wpsl_apply();

		// Token: 0x04000071 RID: 113
		private WPSL.Model.wpsl_check_records model_record = new WPSL.Model.wpsl_check_records();

		// Token: 0x04000072 RID: 114
		private WPSL.BLL.wpsl_check_records bll_record = new WPSL.BLL.wpsl_check_records();

		// Token: 0x04000073 RID: 115
		private WPSL.Model.wpsl_flow_detail model_flow_detail = new WPSL.Model.wpsl_flow_detail();

		// Token: 0x04000074 RID: 116
		private WPSL.BLL.wpsl_flow_detail bll_flow_detail = new WPSL.BLL.wpsl_flow_detail();

		// Token: 0x04000075 RID: 117
		private WPSL.Model.wpsl_apply_records model_apply_recods = new WPSL.Model.wpsl_apply_records();

		// Token: 0x04000076 RID: 118
		private WPSL.BLL.wpsl_apply_records bll_apply_records = new WPSL.BLL.wpsl_apply_records();

		// Token: 0x04000077 RID: 119
		public string ApplyNo = "";

		// Token: 0x04000078 RID: 120
		protected HtmlForm form1;

		// Token: 0x04000079 RID: 121
		protected RadioButtonList rblcz;

		// Token: 0x0400007A RID: 122
		protected TextBox textarea;

		// Token: 0x0400007B RID: 123
		protected Label lbluser;

		// Token: 0x0400007C RID: 124
		protected HtmlTableRow xzsp;

		// Token: 0x0400007D RID: 125
		protected CheckBox cblxz;

		// Token: 0x0400007E RID: 126
		protected Button btnsubmit;

		// Token: 0x0400007F RID: 127
		protected Button btncancel;
	}
}
