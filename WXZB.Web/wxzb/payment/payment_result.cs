using System;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using WXZB.BLL;
using WXZB.Model;
using YunEdu.Authority;

namespace WXZB.Web.wxzb.payment
{
	// Token: 0x0200000E RID: 14
	public class payment_result : Page
	{
		// Token: 0x06000039 RID: 57 RVA: 0x00005F64 File Offset: 0x00004164
		protected void Page_Load(object sender, EventArgs e)
		{
			if (base.User.Identity.IsAuthenticated)
			{
				bool flag = false;
				this._order_no = base.Request.QueryString["orderno"];
				if (!string.IsNullOrEmpty(this._order_no))
				{
					this.model_order = this.bll_pay_order.GetModel(this._order_no);
					if (this.model_order != null && this.model_order.ColumnId == this._ac.modelAreaUser.ColumnID)
					{
						flag = true;
						if (!base.IsPostBack)
						{
							this.lblOrderName.Text = "装备二维码贴纸";
							this.lblOrderType.Text = ((this.model_order.QrCodeType == "1") ? "已绑定装备" : "未绑定装备");
							this.lblOrderCount.Text = this.model_order.Count.ToString() + "个";
						}
						if (this.model_order.OrderStatus == 1.ToString())
						{
							WXZB.Model.ZB_Qrcode_Pay_Records model = this.bll_pay_record.GetModel(this.model_order.OrderNo);
							if (model != null && model.IsCharge)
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
						else if (this.model_order.OrderStatus == 0.ToString())
						{
							this.lblResult.Text = "未完成支付";
							this.lbltips.Text = "未支付，请点击返回支付按钮继续支付";
							this.btnRePay.Visible = true;
						}
						else if (this.model_order.OrderStatus == 5.ToString())
						{
							this.lblResult.Text = "订单已取消";
							this.lbltips.Text = "已取消订单";
						}
					}
				}
				if (flag)
				{
					this.pnlResult.Visible = true;
				}
				else
				{
					this.pnlResult.Visible = false;
				}
			}
			else
			{
				FormsAuthentication.SignOut();
				HttpContext.Current.Session["AuthorityStr"] = null;
				base.Response.Redirect("/login.aspx?ReturnUrl=" + base.Request.Url.PathAndQuery);
			}
		}

		// Token: 0x0600003A RID: 58 RVA: 0x00006230 File Offset: 0x00004430
		protected void btnRePay_Click(object sender, EventArgs e)
		{
			if (this.model_order != null)
			{
				base.Response.Redirect("payment_pay.aspx?orderno=" + this._order_no);
			}
		}

		// Token: 0x0400004A RID: 74
		private string _order_no = string.Empty;

		// Token: 0x0400004B RID: 75
		private AdminCommonJC _ac = new AdminCommonJC();

		// Token: 0x0400004C RID: 76
		private WXZB.BLL.ZB_Qrcode_Order bll_pay_order = new WXZB.BLL.ZB_Qrcode_Order();

		// Token: 0x0400004D RID: 77
		private WXZB.BLL.ZB_Qrcode_Pay_Records bll_pay_record = new WXZB.BLL.ZB_Qrcode_Pay_Records();

		// Token: 0x0400004E RID: 78
		private WXZB.Model.ZB_Qrcode_Order model_order = null;

		// Token: 0x0400004F RID: 79
		protected HtmlForm form1;

		// Token: 0x04000050 RID: 80
		protected Label lblResult;

		// Token: 0x04000051 RID: 81
		protected Panel pnlResult;

		// Token: 0x04000052 RID: 82
		protected Label lblOrderName;

		// Token: 0x04000053 RID: 83
		protected Label lblOrderType;

		// Token: 0x04000054 RID: 84
		protected Label lblOrderCount;

		// Token: 0x04000055 RID: 85
		protected Label lbltips;

		// Token: 0x04000056 RID: 86
		protected Panel pnlButtons;

		// Token: 0x04000057 RID: 87
		protected Button btnRePay;
	}
}
