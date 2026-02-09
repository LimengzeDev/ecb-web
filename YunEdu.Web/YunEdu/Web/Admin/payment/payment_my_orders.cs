using System;
using System.Data;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Wuqi.Webdiyer;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Model;

namespace YunEdu.Web.Admin.payment
{
	// Token: 0x02000077 RID: 119
	public class payment_my_orders : Page
	{
		// Token: 0x060002E1 RID: 737 RVA: 0x000351B8 File Offset: 0x000333B8
		protected void Page_Load(object sender, EventArgs e)
		{
			if (base.User.Identity.IsAuthenticated)
			{
				if (!base.IsPostBack)
				{
					this.GetMyOrders();
					return;
				}
			}
			else
			{
				FormsAuthentication.SignOut();
				HttpContext.Current.Session["AuthorityStr"] = null;
				base.Response.Redirect("/login.aspx?ReturnUrl=" + base.Request.Url.PathAndQuery);
			}
		}

		// Token: 0x060002E2 RID: 738 RVA: 0x00035228 File Offset: 0x00033428
		private void GetMyOrders()
		{
			new YunEdu.BLL.Payment_Orders();
			YunEdu.BLL.JC_FamilyInfos jc_FamilyInfos = new YunEdu.BLL.JC_FamilyInfos();
			YunEdu.BLL.JC_StudentInfos jc_StudentInfos = new YunEdu.BLL.JC_StudentInfos();
			YunEdu.Model.JC_FamilyInfos modelByUserId = jc_FamilyInfos.GetModelByUserId(this._ac.UserId);
			if (modelByUserId != null)
			{
				YunEdu.Model.JC_StudentInfos model = jc_StudentInfos.GetModel(this._ac.StudentId);
				if (model != null)
				{
					this._studentName = model.StudentName;
					this._studentCode = model.StudentCode;
				}
			}
			string showField = "a.*,case when isnull(b.GroupName,'')<>'' then b.GroupName else c.Description end as ModuleName,d.Name as BuyType";
			string text = "Payment_Orders a left join Payment_GroupModule b on a.ModuleId=b.Id left join Payment_Module c on a.ModuleId=c.Id left join Payment_Price d on a.PayPriceId=d.Id";
			string text2 = "UserId='" + this._ac.UserId + "'";
			if (!string.IsNullOrEmpty(this.txtKeywords.Text.Trim()))
			{
				text2 += string.Format(" and (b.GroupName like '{0}%' or c.Description like '{0}%') or a.OrderNo like '{0}%'", DataSecurity.FilteSQLStrAll(this.txtKeywords.Text.Trim()));
			}
			this.AspNetPager1.RecordCount = GetRecordByPageOrder.GetCount(text, text2, null);
			DataSet list = GetRecordByPageOrder.GetList(text, this.AspNetPager1.PageSize, this.AspNetPager1.CurrentPageIndex, showField, text2, "OrderTime desc", null);
			if (list != null && list.Tables.Count > 0 && list.Tables[0].Rows.Count > 0)
			{
				this.rptOrders.DataSource = list;
				this.rptOrders.DataBind();
				this.rptOrders.Visible = true;
				return;
			}
			this.rptOrders.Visible = false;
		}

		// Token: 0x060002E3 RID: 739 RVA: 0x00035390 File Offset: 0x00033590
		protected void rptOrders_ItemDataBound(object sender, RepeaterItemEventArgs e)
		{
			if (e.Item.DataItem != null)
			{
				Label label = e.Item.FindControl("lblPayStatus") as Label;
				Label label2 = e.Item.FindControl("lblStudent") as Label;
				Label label3 = e.Item.FindControl("lblStudentCode") as Label;
				Panel panel = e.Item.FindControl("pnlPayPrices") as Panel;
				Panel panel2 = e.Item.FindControl("pnlCancel") as Panel;
				Panel panel3 = e.Item.FindControl("pnlPay") as Panel;
				Panel panel4 = e.Item.FindControl("pnlOrderTime") as Panel;
				DataRowView dataRowView = e.Item.DataItem as DataRowView;
				new Guid(dataRowView["ModuleId"].ToString());
				label2.Text = this._studentName;
				label3.Text = this._studentCode;
				YunEdu.Model.Payment_Records model = this.bll_pay_records.GetModel(dataRowView["OrderNo"].ToString());
				if (model != null && model.IsCharge)
				{
					label.Text = "已付款";
					panel.Visible = true;
					panel2.Visible = false;
					return;
				}
				if (dataRowView["Status"].ToString() == 2.ToString() || dataRowView["Status"].ToString() == 1.ToString())
				{
					label.Text = "订单已取消";
					panel.Visible = false;
					panel2.Visible = false;
					return;
				}
				if (dataRowView["Status"].ToString() == 9.ToString())
				{
					label.Text = "订单超时";
					panel.Visible = false;
					panel2.Visible = false;
					return;
				}
				if (dataRowView["Status"].ToString() == 0.ToString())
				{
					label.Text = "未付款";
					panel.Visible = false;
					panel2.Visible = true;
					panel3.Visible = true;
					panel4.Visible = false;
					return;
				}
				e.Item.Visible = false;
			}
		}

		// Token: 0x060002E4 RID: 740 RVA: 0x000355C7 File Offset: 0x000337C7
		protected void AspNetPager1_PageChanged(object sender, EventArgs e)
		{
			this.GetMyOrders();
		}

		// Token: 0x060002E5 RID: 741 RVA: 0x000355CF File Offset: 0x000337CF
		protected void btnSearch_Click(object sender, EventArgs e)
		{
			this.GetMyOrders();
		}

		// Token: 0x0400059E RID: 1438
		private AdminCommonJC _ac = new AdminCommonJC();

		// Token: 0x0400059F RID: 1439
		private YunEdu.BLL.Payment_Records bll_pay_records = new YunEdu.BLL.Payment_Records();

		// Token: 0x040005A0 RID: 1440
		private YunEdu.BLL.Payment_Module bll_module = new YunEdu.BLL.Payment_Module();

		// Token: 0x040005A1 RID: 1441
		private YunEdu.BLL.Payment_GroupModule bll_group_module = new YunEdu.BLL.Payment_GroupModule();

		// Token: 0x040005A2 RID: 1442
		private YunEdu.BLL.Payment_Price bll_pay_price = new YunEdu.BLL.Payment_Price();

		// Token: 0x040005A3 RID: 1443
		private string _studentName = string.Empty;

		// Token: 0x040005A4 RID: 1444
		private string _studentCode = string.Empty;

		// Token: 0x040005A5 RID: 1445
		protected HtmlForm form1;

		// Token: 0x040005A6 RID: 1446
		protected TextBox txtKeywords;

		// Token: 0x040005A7 RID: 1447
		protected Button btnSearch;

		// Token: 0x040005A8 RID: 1448
		protected Repeater rptOrders;

		// Token: 0x040005A9 RID: 1449
		protected Panel pnlPage;

		// Token: 0x040005AA RID: 1450
		protected AspNetPager AspNetPager1;
	}
}
