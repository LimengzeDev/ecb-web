using System;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using WXZB.BLL;
using WXZB.Model;
using YunEdu.API.Payment.weixinpay;
using YunEdu.Authority;
using YunEdu.Common;

namespace WXZB.Web.wxzb.payment
{
	// Token: 0x0200000F RID: 15
	public class payment_wxpay_page : Page
	{
		// Token: 0x0600003C RID: 60 RVA: 0x000062A8 File Offset: 0x000044A8
		protected void Page_Load(object sender, EventArgs e)
		{
			this.imgWxQRCode.Visible = false;
			string text = base.Request.QueryString["orderno"];
			string description = "";
			int totalfee = 0;
			if (base.User.Identity.IsAuthenticated)
			{
				bool flag = false;
				if (!string.IsNullOrEmpty(text))
				{
					this.model_order = this.bll_pay_order.GetModel(text);
					if (this.model_order != null && this.model_order.UserId == new Guid(this._ac.UserId) && this.model_order.OrderStatus == 0.ToString())
					{
						flag = true;
						description = base.Title + "-装备二维码 贴纸";
						if (this.model_order.Total == 0m)
						{
							flag = false;
						}
						else
						{
							totalfee = Convert.ToInt32(this.model_order.Total * 100m);
						}
					}
					else if (this.model_order.OrderStatus == 1.ToString())
					{
						WXZB.Model.ZB_Qrcode_Pay_Records model = this.bll_pay_record.GetModel(this.model_order.OrderNo);
						if (model != null && model.IsCharge)
						{
							base.Response.Redirect("payment_result.aspx?orderno=" + text);
						}
					}
				}
				if (flag)
				{
					try
					{
						WxNativePay wxNativePay = new WxNativePay();
						string text2 = WxPayApi.GenerateOutTradeNo();
						string payUrl = wxNativePay.GetPayUrl(text, text2, description, "共" + this.model_order.Count.ToString() + "个", totalfee);
						if (payUrl == "OUT_TRADE_NO_USED")
						{
							MessageBox.ResponseScript(this, "ShowMessage('当前订单已经支付！',0,'payment_show.aspx');");
						}
						else
						{
							this.imgWxQRCode.ImageUrl = "/Admin/payment/MakeQRCode.aspx?data=" + HttpUtility.UrlEncode(payUrl);
							this.imgWxQRCode.Visible = true;
							this.hidorder_no.Value = text;
							this.hidout_trade_no.Value = text2;
							this.litOrderNo.Text = "请您即时付款，以便订单尽快处理！订单号：" + text;
							this.litTotalPrice.Text = this.model_order.Total.ToString();
						}
					}
					catch (Exception)
					{
						MessageBox.ResponseScript(this, "ShowMessage('创建微信支付失败，你可以尝试刷新当前页面或者选择其他支付方式！',0)");
					}
				}
				else
				{
					MessageBox.ResponseScript(this, "ShowMessage('当前订单无效，请重新下单！',0)");
				}
			}
			else
			{
				FormsAuthentication.SignOut();
				HttpContext.Current.Session["AuthorityStr"] = null;
				base.Response.Redirect("/login.aspx?ReturnUrl=" + base.Request.Url.PathAndQuery);
			}
		}

		// Token: 0x04000058 RID: 88
		private AdminCommonJC _ac = new AdminCommonJC();

		// Token: 0x04000059 RID: 89
		private WXZB.BLL.ZB_Qrcode_Order bll_pay_order = new WXZB.BLL.ZB_Qrcode_Order();

		// Token: 0x0400005A RID: 90
		private WXZB.BLL.ZB_Qrcode_Pay_Records bll_pay_record = new WXZB.BLL.ZB_Qrcode_Pay_Records();

		// Token: 0x0400005B RID: 91
		private WXZB.Model.ZB_Qrcode_Order model_order = null;

		// Token: 0x0400005C RID: 92
		protected HtmlForm form1;

		// Token: 0x0400005D RID: 93
		protected Literal litOrderNo;

		// Token: 0x0400005E RID: 94
		protected Literal litTotalPrice;

		// Token: 0x0400005F RID: 95
		protected Image imgWxQRCode;

		// Token: 0x04000060 RID: 96
		protected HiddenField hidorder_no;

		// Token: 0x04000061 RID: 97
		protected HiddenField hidout_trade_no;
	}
}
