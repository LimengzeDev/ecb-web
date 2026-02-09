using System;
using System.Data;
using System.Text;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using WPSL.Common;
using Wuqi.Webdiyer;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Common.DEncrypt;

namespace WPSL.Web.wpsl
{
	// Token: 0x02000032 RID: 50
	public class wpsl_procurement_list : AdminCommonJC
	{
		// Token: 0x06000164 RID: 356 RVA: 0x0001D598 File Offset: 0x0001B798
		protected void Page_Load(object sender, EventArgs e)
		{
			if (!base.IsPostBack)
			{
				this.ddlStatus.Items.Add(new ListItem("==请选择==", ""));
				string value = 3.ToString();
				this.ddlStatus.Items.Add(new ListItem(CommonEnum.GetPurchaseStatus(value), value));
				value = 7.ToString();
				this.ddlStatus.Items.Add(new ListItem(CommonEnum.GetPurchaseStatus(value), value));
				value = 8.ToString();
				this.ddlStatus.Items.Add(new ListItem(CommonEnum.GetPurchaseStatus(value), value));
				value = 6.ToString();
				this.ddlStatus.Items.Add(new ListItem(CommonEnum.GetPurchaseStatus(value), value));
				value = 4.ToString();
				this.ddlStatus.Items.Add(new ListItem(CommonEnum.GetPurchaseStatus(value), value));
				value = 0.ToString();
				this.ddlStatus.Items.Add(new ListItem(CommonEnum.GetPurchaseStatus(value), value));
				this.InitBind();
			}
		}

		// Token: 0x06000165 RID: 357 RVA: 0x0001D6C6 File Offset: 0x0001B8C6
		protected override void OnLoadComplete(EventArgs e)
		{
			base.InitControlAuthority(this);
		}

		// Token: 0x06000166 RID: 358 RVA: 0x0001D6D4 File Offset: 0x0001B8D4
		private void InitBind()
		{
			string text = "wpsl_purchase";
			string showField = "*";
			string orderField = "CreateTime DESC";
			string where = this.GetWhere();
			this.AspNetPager1.RecordCount = GetRecordByPageOrder.GetCount(text, where, null);
			this.gvInfo.DataSource = GetRecordByPageOrder.GetList(text, this.AspNetPager1.PageSize, this.AspNetPager1.CurrentPageIndex, showField, where, orderField, null);
			this.gvInfo.DataBind();
		}

		// Token: 0x06000167 RID: 359 RVA: 0x0001D748 File Offset: 0x0001B948
		private string GetWhere()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(string.Concat(new object[]
			{
				"ColumnId=",
				base.modelAreaUser.ColumnID,
				" and((StatusCode='",
				3.ToString(),
				"'AND (Purchaser IS NULL OR Purchaser='00000000-0000-0000-0000-000000000000'))OR Purchaser='",
				base.UserId,
				"')"
			}));
			if (!string.IsNullOrEmpty(this.txtStart.Text.Trim()))
			{
				DateTime minValue = DateTime.MinValue;
				if (DateTime.TryParse(this.txtStart.Text.Trim(), out minValue))
				{
					stringBuilder.Append(" and CreateTime>=cast('" + minValue + "' as DateTime)");
				}
			}
			if (!string.IsNullOrEmpty(this.txtEnd.Text.Trim()))
			{
				DateTime minValue2 = DateTime.MinValue;
				if (DateTime.TryParse(this.txtEnd.Text.Trim(), out minValue2))
				{
					stringBuilder.Append(" and CreateTime<=cast('" + minValue2.AddDays(1.0).AddMilliseconds(-1.0) + "' as DateTime)");
				}
			}
			if (!string.IsNullOrEmpty(this.ddlStatus.SelectedValue))
			{
				stringBuilder.Append(" and StatusCode='" + this.ddlStatus.SelectedValue + "'");
			}
			if (!string.IsNullOrEmpty(this.txtKeywords.Text.Trim()))
			{
				stringBuilder.AppendFormat(" AND(PurchaseNo like'%{0}%'OR Title like'%{0}%')", DataSecurity.FilteSQLStrAll(this.txtKeywords.Text.Trim()));
			}
			return stringBuilder.ToString();
		}

		// Token: 0x06000168 RID: 360 RVA: 0x0001D926 File Offset: 0x0001BB26
		protected void btnSearch_Click(object sender, EventArgs e)
		{
			this.InitBind();
		}

		// Token: 0x06000169 RID: 361 RVA: 0x0001D930 File Offset: 0x0001BB30
		protected void AspNetPager1_PageChanged(object sender, EventArgs e)
		{
			this.InitBind();
		}

		// Token: 0x0600016A RID: 362 RVA: 0x0001D93C File Offset: 0x0001BB3C
		protected void gvInfo_RowDataBound(object sender, GridViewRowEventArgs e)
		{
			if (e.Row.RowType == DataControlRowType.DataRow)
			{
				DataRowView dataRowView = (DataRowView)e.Row.DataItem;
				e.Row.Cells[3].Text = new aspnet_Users().GetCName(new Guid(dataRowView["Creator"].ToString()));
				e.Row.Cells[4].Text = CommonEnum.GetPurchaseStatus(dataRowView["StatusCode"].ToString());
				HyperLink hyperLink = e.Row.FindControl("btnPurchase") as HyperLink;
				string a = dataRowView["StatusCode"].ToString();
				if (a == 3.ToString() || a == 8.ToString())
				{
					hyperLink.Text = "采购";
					hyperLink.ID = "btnPurchase";
					hyperLink.Attributes.Add("onclick", "Purchase(\"" + DESEncrypt.Encrypt(dataRowView["PurchaseNo"].ToString()) + "\")");
				}
				else
				{
					hyperLink.Text = "查看";
					hyperLink.ID = "btnShow";
					hyperLink.Attributes.Add("onclick", "Show(\"" + dataRowView["PurchaseNo"] + "\")");
					if (a == 4.ToString() || a == 0.ToString())
					{
					}
				}
			}
		}

		// Token: 0x04000208 RID: 520
		protected HtmlForm form1;

		// Token: 0x04000209 RID: 521
		protected Panel PnlButtons;

		// Token: 0x0400020A RID: 522
		protected DropDownList ddlStatus;

		// Token: 0x0400020B RID: 523
		protected TextBox txtStart;

		// Token: 0x0400020C RID: 524
		protected TextBox txtEnd;

		// Token: 0x0400020D RID: 525
		protected TextBox txtKeywords;

		// Token: 0x0400020E RID: 526
		protected Button btnSearch;

		// Token: 0x0400020F RID: 527
		protected GridView gvInfo;

		// Token: 0x04000210 RID: 528
		protected AspNetPager AspNetPager1;
	}
}
