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
	// Token: 0x02000018 RID: 24
	public class wpsl_apply_show : AdminCommonJC
	{
		// Token: 0x060000B9 RID: 185 RVA: 0x000121A8 File Offset: 0x000103A8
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

		// Token: 0x060000BA RID: 186 RVA: 0x00012208 File Offset: 0x00010408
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
						this.lbltitle.Text = model.CName + "的申领单";
						this.lblname.Text = model.CName;
					}
					this.lblApplyNo.Text = this.model_apply.ApplyNo;
					this.lblreason.Text = this.model_apply.Reason.Trim().Replace(" ", "");
					YunEdu.Model.JC_Department model2 = new YunEdu.BLL.JC_Department().GetModel(Convert.ToInt32(this.model_apply.DeptId));
					if (model2 != null)
					{
						this.lbldept.Text = model2.DeptName;
					}
				}
				this.gvInfo.DataSource = this.bll_apply_goods.GetList(base.modelAreaUser.ColumnID, this.ApplyNo);
				this.gvInfo.DataBind();
				this.gvInfo1.DataSource = this.bll_apply_records.GetRecordinfo(this.ApplyNo);
				this.gvInfo1.DataBind();
				this.model_apply = this.bll_apply.GetModel(this.ApplyNo);
			}
		}

		// Token: 0x060000BB RID: 187 RVA: 0x0001239C File Offset: 0x0001059C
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
				this.model_apply_records = this.bll_apply_records.GetModel(new Guid(dataRowView["Id"].ToString()));
				if (this.model_apply_records != null)
				{
					YunEdu.Model.aspnet_Membership model = new YunEdu.BLL.aspnet_Membership().GetModel(this.model_apply_records.Modifier);
					if (model != null)
					{
						if (this.model_apply_records.StatusCode == Convert.ToString(2) || this.model_apply_records.StatusCode == Convert.ToString(6))
						{
							label2.Text = "";
						}
						else
						{
							label2.Text = model.CName;
						}
					}
					WPSL.Model.wpsl_flow_detail modelByflowIdCode = new WPSL.BLL.wpsl_flow_detail().GetModelByflowIdCode(this.model_apply_records.FlowId, this.model_apply_records.FlowCode);
					if (modelByflowIdCode != null)
					{
						label.Text = modelByflowIdCode.FlowName;
						if (this.model_apply_records.StatusCode == Convert.ToString(2))
						{
							label5.Text = "";
						}
						else
						{
							this.mdoel_checkrecord = this.bll_checkrecord.GetModelBmfc(this.ApplyNo, new Guid(dataRowView["FlowId"].ToString()), dataRowView["FlowCode"].ToString());
							if (this.mdoel_checkrecord != null)
							{
								label5.Text = this.mdoel_checkrecord.Reason;
							}
						}
					}
					else if (this.model_apply_records.StatusCode == Convert.ToString(8) || (this.model_apply_records.StatusCode == Convert.ToString(10) && this.model_apply.StatusCode != Convert.ToString(3)))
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
					else if (this.model_apply_records.StatusCode == Convert.ToString(1))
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
					else if (this.model_apply_records.StatusCode == Convert.ToString(9))
					{
						label.Text = "结束";
					}
					else
					{
						label.Text = "仓库";
					}
					label3.Text = CommonEnum.Getoperationstatu(this.model_apply_records.StatusCode.ToString());
					label4.Text = string.Format("{0:yyyy-MM-dd HH:mm:ss}", this.model_apply_records.ModifTime);
				}
			}
		}

		// Token: 0x040000C4 RID: 196
		private WPSL.Model.wpsl_apply model_apply = new WPSL.Model.wpsl_apply();

		// Token: 0x040000C5 RID: 197
		private WPSL.BLL.wpsl_apply bll_apply = new WPSL.BLL.wpsl_apply();

		// Token: 0x040000C6 RID: 198
		private WPSL.Model.wpsl_apply_goods model_apply_goods = new WPSL.Model.wpsl_apply_goods();

		// Token: 0x040000C7 RID: 199
		private WPSL.BLL.wpsl_apply_goods bll_apply_goods = new WPSL.BLL.wpsl_apply_goods();

		// Token: 0x040000C8 RID: 200
		private WPSL.Model.wpsl_goods model_goods = new WPSL.Model.wpsl_goods();

		// Token: 0x040000C9 RID: 201
		private WPSL.BLL.wpsl_goods bll_goods = new WPSL.BLL.wpsl_goods();

		// Token: 0x040000CA RID: 202
		private WPSL.Model.wpsl_apply_records model_apply_records = new WPSL.Model.wpsl_apply_records();

		// Token: 0x040000CB RID: 203
		private WPSL.BLL.wpsl_apply_records bll_apply_records = new WPSL.BLL.wpsl_apply_records();

		// Token: 0x040000CC RID: 204
		private WPSL.Model.wpsl_check_records mdoel_checkrecord = new WPSL.Model.wpsl_check_records();

		// Token: 0x040000CD RID: 205
		private WPSL.BLL.wpsl_check_records bll_checkrecord = new WPSL.BLL.wpsl_check_records();

		// Token: 0x040000CE RID: 206
		private WPSL.Model.wpsl_delivery model_delivery = new WPSL.Model.wpsl_delivery();

		// Token: 0x040000CF RID: 207
		private WPSL.BLL.wpsl_delivery bll_delivery = new WPSL.BLL.wpsl_delivery();

		// Token: 0x040000D0 RID: 208
		private WPSL.Model.wpsl_delivery_detail model_delivery_detail = new WPSL.Model.wpsl_delivery_detail();

		// Token: 0x040000D1 RID: 209
		private WPSL.BLL.wpsl_delivery_detail bll_delivery_detail = new WPSL.BLL.wpsl_delivery_detail();

		// Token: 0x040000D2 RID: 210
		public string ApplyNo = "";

		// Token: 0x040000D3 RID: 211
		public decimal _dd = 0m;

		// Token: 0x040000D4 RID: 212
		protected HtmlForm form1;

		// Token: 0x040000D5 RID: 213
		protected Label lbltitle;

		// Token: 0x040000D6 RID: 214
		protected Label lblname;

		// Token: 0x040000D7 RID: 215
		protected Label lblApplyNo;

		// Token: 0x040000D8 RID: 216
		protected Label lbldept;

		// Token: 0x040000D9 RID: 217
		protected Label lblreason;

		// Token: 0x040000DA RID: 218
		protected GridView gvInfo;

		// Token: 0x040000DB RID: 219
		protected HtmlGenericControl flowlist;

		// Token: 0x040000DC RID: 220
		protected Label Label1;

		// Token: 0x040000DD RID: 221
		protected GridView gvInfo1;
	}
}
