using System;
using System.Data;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using WPSL.BLL;
using WPSL.Common;
using WPSL.Model;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Model;

namespace WPSL.Web.wpsl
{
	// Token: 0x02000016 RID: 22
	public class wpsl_apply_check_show : AdminCommonJC
	{
		// Token: 0x060000A8 RID: 168 RVA: 0x000103B4 File Offset: 0x0000E5B4
		protected void Page_Load(object sender, EventArgs e)
		{
			if (!string.IsNullOrEmpty(base.Request.QueryString["ApplyNo"]))
			{
				this.ApplyNo = base.Request.QueryString["ApplyNo"].ToString();
			}
			if (!base.IsPostBack)
			{
				this.Bind();
			}
		}

		// Token: 0x060000A9 RID: 169 RVA: 0x00010414 File Offset: 0x0000E614
		private void Bind()
		{
			if (this.ApplyNo != "")
			{
				this.model_apply = this.bll_apply.GetModel(this.ApplyNo);
				if (this.model_apply != null)
				{
					YunEdu.Model.aspnet_Membership model = new YunEdu.BLL.aspnet_Membership().GetModel(this.model_apply.Applier);
					if (model != null)
					{
						this.lblname.Text = model.CName;
					}
					this.lbltitle.Text = this.model_apply.Title;
					this.lblapplyNo.Text = this.model_apply.ApplyNo;
					this.lblreason.Text = this.model_apply.Reason;
					YunEdu.Model.JC_Department model2 = new YunEdu.BLL.JC_Department().GetModel(Convert.ToInt32(this.model_apply.DeptId));
					if (model2 != null)
					{
						this.lbldept.Text = model2.DeptName;
					}
					WPSL.Model.wpsl_delivery modelbyDeliveryNo = new WPSL.BLL.wpsl_delivery().GetModelbyDeliveryNo(this.ApplyNo);
					if (modelbyDeliveryNo != null)
					{
						this.gvInfo2.DataSource = this.bll_delivery_detail.GetListbyDeliveryNo(modelbyDeliveryNo.DeliveryNo);
						this.gvInfo2.DataBind();
					}
				}
				this.gvInfo.DataSource = this.bll_applygoods.GetListbyapplyNo(this.ApplyNo);
				this.gvInfo.DataBind();
				this.gvInfo1.DataSource = this.bll_applyrecord.GetRecordinfo(this.ApplyNo);
				this.gvInfo1.DataBind();
			}
		}

		// Token: 0x060000AA RID: 170 RVA: 0x000105B0 File Offset: 0x0000E7B0
		protected void gvInfo_RowCommand(object sender, GridViewRowEventArgs e)
		{
			if (e.Row.RowType == DataControlRowType.DataRow)
			{
				DataRowView dataRowView = e.Row.DataItem as DataRowView;
				Label label = (Label)e.Row.FindControl("lblgoodName");
				this.model_applygoods = this.bll_applygoods.GetModel(new Guid(dataRowView["Id"].ToString()));
				if (this.model_applygoods != null)
				{
					this.model_goods = this.bll_goods.GetModel(this.model_applygoods.SerialNo);
					if (this.model_goods != null)
					{
						if (this.model_goods.Name.Length < 50)
						{
							label.Text = this.model_goods.Name.Replace(" ", "");
						}
						else
						{
							label.Text = this.model_goods.Name.Replace(" ", "").Substring(0, 50);
						}
					}
				}
			}
		}

		// Token: 0x060000AB RID: 171 RVA: 0x000106D0 File Offset: 0x0000E8D0
		protected void gvInfo1_RowDataBound(object sender, GridViewRowEventArgs e)
		{
			if (e.Row.RowType == DataControlRowType.DataRow)
			{
				DataRowView dataRowView = e.Row.DataItem as DataRowView;
				Label label = (Label)e.Row.FindControl("lblflowName");
				Label label2 = (Label)e.Row.FindControl("lblaudit");
				Label label3 = (Label)e.Row.FindControl("lblcaozuo");
				Label label4 = (Label)e.Row.FindControl("lbltime");
				Label label5 = (Label)e.Row.FindControl("lblsuggest");
				this.model_applyrecord = this.bll_applyrecord.GetModel(new Guid(dataRowView["Id"].ToString()));
				if (this.model_applyrecord != null)
				{
					YunEdu.Model.aspnet_Membership model = new YunEdu.BLL.aspnet_Membership().GetModel(this.model_applyrecord.Modifier);
					if (model != null)
					{
						if (this.model_applyrecord.StatusCode == Convert.ToString(2) || this.model_applyrecord.StatusCode == Convert.ToString(6))
						{
							label2.Text = "";
						}
						else
						{
							label2.Text = model.CName;
						}
					}
					WPSL.Model.wpsl_flow_detail modelByflowIdCode = new WPSL.BLL.wpsl_flow_detail().GetModelByflowIdCode(this.model_applyrecord.FlowId, this.model_applyrecord.FlowCode);
					if (modelByflowIdCode != null)
					{
						label.Text = modelByflowIdCode.FlowName;
						if (this.model_applyrecord.StatusCode == Convert.ToString(2))
						{
							label5.Text = "";
						}
						else if (dataRowView["CheckId"] != null && !string.IsNullOrEmpty(dataRowView["CheckId"].ToString()))
						{
							this.mdoel_checkrecord = this.bll_checkrecord.GetModel(new Guid(dataRowView["CheckId"].ToString()));
							if (this.mdoel_checkrecord != null)
							{
								label5.Text = this.mdoel_checkrecord.Reason;
							}
						}
					}
					else if (this.model_applyrecord.StatusCode == Convert.ToString(8) || (this.model_applyrecord.StatusCode == Convert.ToString(10) && this.model_apply.StatusCode != Convert.ToString(3)))
					{
						this.model_apply = this.bll_apply.GetModel(this.ApplyNo);
						if (this.model_apply != null)
						{
							model = new YunEdu.BLL.aspnet_Membership().GetModel(this.model_apply.Applier);
							if (model != null)
							{
								label.Text = model.CName;
							}
						}
					}
					else if (this.model_applyrecord.StatusCode == Convert.ToString(1))
					{
						if (e.Row.RowIndex == 0)
						{
							label.Text = "开始";
						}
						else
						{
							label.Text = "提交人";
						}
					}
					else if (this.model_applyrecord.StatusCode == Convert.ToString(9))
					{
						label.Text = "结束";
					}
					else
					{
						label.Text = "仓库";
					}
					label3.Text = CommonEnum.Getoperationstatu(this.model_applyrecord.StatusCode.ToString());
					label4.Text = string.Format("{0:yyyy-MM-dd HH:mm:ss}", this.model_applyrecord.ModifTime);
				}
			}
		}

		// Token: 0x04000090 RID: 144
		private WPSL.Model.wpsl_apply model_apply = new WPSL.Model.wpsl_apply();

		// Token: 0x04000091 RID: 145
		private WPSL.BLL.wpsl_apply bll_apply = new WPSL.BLL.wpsl_apply();

		// Token: 0x04000092 RID: 146
		private WPSL.Model.wpsl_apply_goods model_applygoods = new WPSL.Model.wpsl_apply_goods();

		// Token: 0x04000093 RID: 147
		private WPSL.BLL.wpsl_apply_goods bll_applygoods = new WPSL.BLL.wpsl_apply_goods();

		// Token: 0x04000094 RID: 148
		private WPSL.Model.wpsl_goods model_goods = new WPSL.Model.wpsl_goods();

		// Token: 0x04000095 RID: 149
		private WPSL.BLL.wpsl_goods bll_goods = new WPSL.BLL.wpsl_goods();

		// Token: 0x04000096 RID: 150
		private WPSL.Model.wpsl_apply_records model_applyrecord = new WPSL.Model.wpsl_apply_records();

		// Token: 0x04000097 RID: 151
		private WPSL.BLL.wpsl_apply_records bll_applyrecord = new WPSL.BLL.wpsl_apply_records();

		// Token: 0x04000098 RID: 152
		private WPSL.Model.wpsl_check_records mdoel_checkrecord = new WPSL.Model.wpsl_check_records();

		// Token: 0x04000099 RID: 153
		private WPSL.BLL.wpsl_check_records bll_checkrecord = new WPSL.BLL.wpsl_check_records();

		// Token: 0x0400009A RID: 154
		private WPSL.Model.wpsl_delivery_detail model_delivery_detail = new WPSL.Model.wpsl_delivery_detail();

		// Token: 0x0400009B RID: 155
		private WPSL.BLL.wpsl_delivery_detail bll_delivery_detail = new WPSL.BLL.wpsl_delivery_detail();

		// Token: 0x0400009C RID: 156
		public string ApplyNo = "";

		// Token: 0x0400009D RID: 157
		protected HtmlForm form1;

		// Token: 0x0400009E RID: 158
		protected Label lbltitle;

		// Token: 0x0400009F RID: 159
		protected Label lblname;

		// Token: 0x040000A0 RID: 160
		protected Label lblapplyNo;

		// Token: 0x040000A1 RID: 161
		protected Label lbldept;

		// Token: 0x040000A2 RID: 162
		protected Label lblreason;

		// Token: 0x040000A3 RID: 163
		protected GridView gvInfo;

		// Token: 0x040000A4 RID: 164
		protected GridView gvInfo2;

		// Token: 0x040000A5 RID: 165
		protected HtmlGenericControl flowlist;

		// Token: 0x040000A6 RID: 166
		protected Label Label1;

		// Token: 0x040000A7 RID: 167
		protected GridView gvInfo1;
	}
}
