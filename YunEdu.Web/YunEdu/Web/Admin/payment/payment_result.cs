using System;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Model;

namespace YunEdu.Web.Admin.payment
{
	// Token: 0x0200007B RID: 123
	public class payment_result : Page
	{
		// Token: 0x060002FC RID: 764 RVA: 0x000369DC File Offset: 0x00034BDC
		protected void Page_Load(object sender, EventArgs e)
		{
			if (!base.User.Identity.IsAuthenticated)
			{
				FormsAuthentication.SignOut();
				HttpContext.Current.Session["AuthorityStr"] = null;
				base.Response.Redirect("/login.aspx?ReturnUrl=" + base.Request.Url.PathAndQuery);
				return;
			}
			bool flag = false;
			this._order_no = base.Request.QueryString["orderno"];
			if (!string.IsNullOrEmpty(this._order_no))
			{
				this.model_order = this.bll_pay_order.GetModel(this._order_no);
				if (this.model_order != null && this.model_order.ColumnId.Value == this._ac.modelAreaUser.ColumnID)
				{
					flag = true;
					if (!base.IsPostBack)
					{
						YunEdu.BLL.Payment_Module payment_Module = new YunEdu.BLL.Payment_Module();
						YunEdu.BLL.Payment_GroupModule payment_GroupModule = new YunEdu.BLL.Payment_GroupModule();
						YunEdu.BLL.Payment_Price payment_Price = new YunEdu.BLL.Payment_Price();
						YunEdu.Model.Payment_GroupModule model = payment_GroupModule.GetModel(this.model_order.ModuleId);
						if (model != null && !string.IsNullOrEmpty(model.GroupName))
						{
							this.lblOrderName.Text = model.GroupName;
						}
						else
						{
							YunEdu.Model.Payment_Module model2 = payment_Module.GetModel(this.model_order.ModuleId);
							if (model2 != null && !string.IsNullOrEmpty(model2.ModuleName))
							{
								this.lblOrderName.Text = model.GroupName;
							}
							else
							{
								flag = false;
							}
						}
						YunEdu.Model.Payment_Price model3 = payment_Price.GetModel(this.model_order.PayPriceId);
						if (model3 != null)
						{
							this.lblOrderType.Text = model3.Name;
						}
						if (this.model_order.Total == 0m)
						{
							flag = false;
						}
					}
					if (this.model_order.Status == 1.ToString())
					{
						YunEdu.Model.Payment_Records model4 = this.bll_pay_record.GetModel(this.model_order.OrderNo);
						if (model4 != null && model4.IsCharge)
						{
							this.lblResult.Text = "恭喜您，支付完成";
							this.lbltips.Text = "支付成功";
						}
						else
						{
							this.lblResult.Text = "未完成支付";
							this.lbltips.Text = "支付失败";
						}
					}
					else if (this.model_order.Status == 0.ToString())
					{
						this.lblResult.Text = "未完成支付";
						this.lbltips.Text = "未支付，请点击返回支付按钮继续支付";
						this.btnRePay.Visible = true;
					}
					else if (this.model_order.Status == 2.ToString())
					{
						this.lblResult.Text = "订单已取消";
						this.lbltips.Text = "已取消订单";
						this.btnBack.Visible = true;
					}
					else
					{
						this.model_order.Status == 9.ToString();
					}
				}
			}
			if (flag)
			{
				this.pnlResult.Visible = true;
				return;
			}
			this.pnlResult.Visible = false;
		}

		// Token: 0x060002FD RID: 765 RVA: 0x00036CE3 File Offset: 0x00034EE3
		protected void btnRePay_Click(object sender, EventArgs e)
		{
			if (this.model_order != null)
			{
				base.Response.Redirect("payment_page.aspx?orderno=" + this._order_no);
			}
		}

		// Token: 0x060002FE RID: 766 RVA: 0x00036D08 File Offset: 0x00034F08
		protected void btnBack_Click(object sender, EventArgs e)
		{
			base.Response.Redirect("payment_show.aspx");
		}

		// Token: 0x040005D9 RID: 1497
		private string _order_no = string.Empty;

		// Token: 0x040005DA RID: 1498
		private AdminCommonJC _ac = new AdminCommonJC();

		// Token: 0x040005DB RID: 1499
		private YunEdu.BLL.Payment_Orders bll_pay_order = new YunEdu.BLL.Payment_Orders();

		// Token: 0x040005DC RID: 1500
		private YunEdu.BLL.Payment_Records bll_pay_record = new YunEdu.BLL.Payment_Records();

		// Token: 0x040005DD RID: 1501
		private YunEdu.Model.Payment_Orders model_order;

		// Token: 0x040005DE RID: 1502
		protected HtmlForm form1;

		// Token: 0x040005DF RID: 1503
		protected Label lblResult;

		// Token: 0x040005E0 RID: 1504
		protected Panel pnlResult;

		// Token: 0x040005E1 RID: 1505
		protected Label lblOrderName;

		// Token: 0x040005E2 RID: 1506
		protected Label lblOrderType;

		// Token: 0x040005E3 RID: 1507
		protected Label lbltips;

		// Token: 0x040005E4 RID: 1508
		protected Panel pnlButtons;

		// Token: 0x040005E5 RID: 1509
		protected Button btnRePay;

		// Token: 0x040005E6 RID: 1510
		protected Button btnBack;
	}
}
