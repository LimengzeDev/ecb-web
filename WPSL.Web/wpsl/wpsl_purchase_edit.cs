using System;
using System.Data;
using System.Text;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using WPSL.BLL;
using WPSL.Model;
using YunEdu.Authority;
using YunEdu.BLL;

namespace WPSL.Web.wpsl
{
	// Token: 0x02000035 RID: 53
	public class wpsl_purchase_edit : AdminCommonJC
	{
		// Token: 0x06000177 RID: 375 RVA: 0x0001E804 File Offset: 0x0001CA04
		protected void Page_Load(object sender, EventArgs e)
		{
			if (!string.IsNullOrEmpty(base.Request.QueryString["purchaseNo"]))
			{
				this._purchaseNo = base.Request.QueryString["purchaseNo"];
			}
			if (!base.IsPostBack)
			{
				if (!string.IsNullOrEmpty(this._purchaseNo))
				{
					this.ShowEditInfo();
				}
				else
				{
					this.lblPuchaseNoTitle.Visible = false;
					this.ShowAddInfo();
				}
			}
		}

		// Token: 0x06000178 RID: 376 RVA: 0x0001E88C File Offset: 0x0001CA8C
		private void ShowAddInfo()
		{
			string cname = new aspnet_Users().GetCName(new Guid(base.UserId));
			this.lblName.Text = cname;
			this.txtTitle.Text = cname + DateTime.Now.ToString("yyyy年MM月dd日") + "的申购单";
		}

		// Token: 0x06000179 RID: 377 RVA: 0x0001E8E8 File Offset: 0x0001CAE8
		private void ShowEditInfo()
		{
			WPSL.Model.wpsl_purchase model = this.bll_purchase.GetModel(this._purchaseNo);
			if (model != null)
			{
				this.lblName.Text = new aspnet_Users().GetCName(model.Creator);
				this.lblPurchaseNo.Text = model.PurchaseNo;
				this.txtTitle.Text = model.Title;
				this.txtReason.Text = model.Reason;
				StringBuilder stringBuilder = new StringBuilder();
				DataSet list = this.bll_purchase_detail.GetList(model.ColumnId.Value, model.PurchaseNo);
				if (list != null && list.Tables.Count > 0 && list.Tables[0].Rows.Count > 0)
				{
					stringBuilder.Append("[");
					foreach (object obj in list.Tables[0].Rows)
					{
						DataRow dataRow = (DataRow)obj;
						stringBuilder.Append(string.Concat(new object[]
						{
							"{\"SerialNo\":\"",
							dataRow["SerialNo"],
							"\",\"GoodName\":\"",
							dataRow["Name"],
							"\",\"GoodPrice\":\"",
							dataRow["EstimatePrice"],
							"\",\"GoodUnit\":\"",
							dataRow["Unit"],
							"\",\"GoodNum\":",
							dataRow["Num"],
							"}"
						}));
						stringBuilder.Append(",");
					}
					stringBuilder.Remove(stringBuilder.Length - 1, 1);
					stringBuilder.Append("]");
					this.hidGoodList.Value = stringBuilder.ToString();
				}
			}
		}

		// Token: 0x0400022E RID: 558
		private WPSL.BLL.wpsl_purchase bll_purchase = new WPSL.BLL.wpsl_purchase();

		// Token: 0x0400022F RID: 559
		private WPSL.BLL.wpsl_purchase_detail bll_purchase_detail = new WPSL.BLL.wpsl_purchase_detail();

		// Token: 0x04000230 RID: 560
		protected string _purchaseNo = string.Empty;

		// Token: 0x04000231 RID: 561
		protected HtmlForm form1;

		// Token: 0x04000232 RID: 562
		protected Label lblName;

		// Token: 0x04000233 RID: 563
		protected Label lblPuchaseNoTitle;

		// Token: 0x04000234 RID: 564
		protected Label lblPurchaseNo;

		// Token: 0x04000235 RID: 565
		protected HiddenField hidGoodList;

		// Token: 0x04000236 RID: 566
		protected TextBox txtTitle;

		// Token: 0x04000237 RID: 567
		protected TextBox txtReason;

		// Token: 0x04000238 RID: 568
		protected TextBox txtGoodName;

		// Token: 0x04000239 RID: 569
		protected HiddenField hidIndex;

		// Token: 0x0400023A RID: 570
		protected HiddenField hidGoodId;

		// Token: 0x0400023B RID: 571
		protected HiddenField hidGoodUnit;

		// Token: 0x0400023C RID: 572
		protected TextBox txtPrice;

		// Token: 0x0400023D RID: 573
		protected TextBox txtNum;
	}
}
