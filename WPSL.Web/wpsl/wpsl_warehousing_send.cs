using System;
using System.Data;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using WPSL.BLL;
using WPSL.Model;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Model;

namespace WPSL.Web.wpsl
{
	// Token: 0x02000039 RID: 57
	public class wpsl_warehousing_send : AdminCommonJC
	{
		// Token: 0x06000194 RID: 404 RVA: 0x000215E4 File Offset: 0x0001F7E4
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

		// Token: 0x06000195 RID: 405 RVA: 0x00021644 File Offset: 0x0001F844
		private void Bind()
		{
			if (this.ApplyNo != "")
			{
				this.model_apply = this.bll_apply.GetModel(this.ApplyNo);
				this.gvInfochange.DataSource = this.bll_applygoods.Getstcokinfo(this.ApplyNo);
				this.gvInfochange.DataBind();
				if (this.model_apply != null)
				{
					YunEdu.Model.aspnet_Membership model = new YunEdu.BLL.aspnet_Membership().GetModel(this.model_apply.Applier);
					if (model != null)
					{
						((Label)this.gvInfochange.Controls[0].FindControl("lblname")).Text = model.CName;
						((Label)this.gvInfochange.Controls[0].FindControl("lblapplyno")).Text = this.ApplyNo;
					}
				}
			}
		}

		// Token: 0x06000196 RID: 406 RVA: 0x00021738 File Offset: 0x0001F938
		protected void gvInfo_RowCommand(object sender, GridViewRowEventArgs e)
		{
			if (e.Row.RowType == DataControlRowType.DataRow)
			{
				DataRowView dataRowView = e.Row.DataItem as DataRowView;
				Label label = (Label)e.Row.FindControl("lblgoodName");
				Label label2 = (Label)e.Row.FindControl("lblisfull");
				HyperLink hyperLink = (HyperLink)e.Row.FindControl("btnchange");
				Label label3 = (Label)e.Row.FindControl("lblStockNum");
				this.model_applygoods = this.bll_applygoods.GetModel(new Guid(dataRowView["Id"].ToString()));
				if (this.model_applygoods != null)
				{
					this.model_goods = this.bll_goods.GetModel(this.model_applygoods.SerialNo);
					if (this.model_goods != null)
					{
						label.Text = this.model_goods.Name;
					}
				}
				if (label2.Text != "缺货")
				{
					hyperLink.Visible = false;
				}
			}
		}

		// Token: 0x06000197 RID: 407 RVA: 0x00021868 File Offset: 0x0001FA68
		protected void btnsubmit_Click(object sender, EventArgs e)
		{
			DataTable dataTable = this.bll_applygoods.Getstcokinfo(this.ApplyNo).Tables[0];
			if (dataTable.Rows.Count <= 0)
			{
				this.PnlButtons.Visible = false;
			}
		}

		// Token: 0x06000198 RID: 408 RVA: 0x000218BC File Offset: 0x0001FABC
		protected void gvInfochange_ItemDataBound(object sender, RepeaterItemEventArgs e)
		{
			if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
			{
				DataRowView dataRowView = (DataRowView)e.Item.DataItem;
				HyperLink hyperLink = (HyperLink)e.Item.FindControl("btnchange");
				Label label = (Label)e.Item.FindControl("lblStockNum");
				if (Convert.ToInt32(label.Text) > 0)
				{
					hyperLink.Visible = false;
				}
			}
		}

		// Token: 0x04000283 RID: 643
		private WPSL.Model.wpsl_apply_goods model_applygoods = new WPSL.Model.wpsl_apply_goods();

		// Token: 0x04000284 RID: 644
		private WPSL.BLL.wpsl_apply_goods bll_applygoods = new WPSL.BLL.wpsl_apply_goods();

		// Token: 0x04000285 RID: 645
		private WPSL.Model.wpsl_goods model_goods = new WPSL.Model.wpsl_goods();

		// Token: 0x04000286 RID: 646
		private WPSL.BLL.wpsl_goods bll_goods = new WPSL.BLL.wpsl_goods();

		// Token: 0x04000287 RID: 647
		private WPSL.Model.wpsl_apply model_apply = new WPSL.Model.wpsl_apply();

		// Token: 0x04000288 RID: 648
		private WPSL.BLL.wpsl_apply bll_apply = new WPSL.BLL.wpsl_apply();

		// Token: 0x04000289 RID: 649
		private WPSL.Model.wpsl_delivery_detail model_delivery_detail = new WPSL.Model.wpsl_delivery_detail();

		// Token: 0x0400028A RID: 650
		private WPSL.BLL.wpsl_delivery_detail bll_delivery_detatil = new WPSL.BLL.wpsl_delivery_detail();

		// Token: 0x0400028B RID: 651
		private WPSL.Model.wpsl_delivery model_delivery = new WPSL.Model.wpsl_delivery();

		// Token: 0x0400028C RID: 652
		private WPSL.BLL.wpsl_delivery bll_delivery = new WPSL.BLL.wpsl_delivery();

		// Token: 0x0400028D RID: 653
		private WPSL.Model.wpsl_apply_records model_apply_recods = new WPSL.Model.wpsl_apply_records();

		// Token: 0x0400028E RID: 654
		private WPSL.BLL.wpsl_apply_records bll_apply_records = new WPSL.BLL.wpsl_apply_records();

		// Token: 0x0400028F RID: 655
		public string ApplyNo = "";

		// Token: 0x04000290 RID: 656
		protected HtmlForm form1;

		// Token: 0x04000291 RID: 657
		protected Repeater gvInfochange;

		// Token: 0x04000292 RID: 658
		protected Panel PnlButtons;

		// Token: 0x04000293 RID: 659
		protected Button btncancel;
	}
}
