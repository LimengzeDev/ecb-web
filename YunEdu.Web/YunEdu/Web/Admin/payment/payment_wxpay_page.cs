using System;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using YunEdu.API.Payment.weixinpay;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Model;

namespace YunEdu.Web.Admin.payment
{
	// Token: 0x0200007E RID: 126
	public class payment_wxpay_page : Page
	{
		// Token: 0x0600030E RID: 782 RVA: 0x000375F4 File Offset: 0x000357F4
		protected void Page_Load(object sender, EventArgs e)
		{
			this.imgWxQRCode.Visible = false;
			string text = base.Request.QueryString["orderno"];
			this._backurl = base.Request.QueryString["backurl"];
			string description = "";
			int totalfee = 0;
			if (base.User.Identity.IsAuthenticated)
			{
				bool flag = false;
				if (!string.IsNullOrEmpty(text))
				{
					this.model_order = this.bll_pay_order.GetModel(text);
					if (this.model_order != null && this.model_order.UserId == new Guid(this._ac.UserId) && this.model_order.Status == 0.ToString())
					{
						flag = true;
						YunEdu.BLL.Payment_Module payment_Module = new YunEdu.BLL.Payment_Module();
						YunEdu.BLL.Payment_GroupModule payment_GroupModule = new YunEdu.BLL.Payment_GroupModule();
						new YunEdu.BLL.Payment_Price();
						YunEdu.Model.Payment_GroupModule model = payment_GroupModule.GetModel(this.model_order.ModuleId);
						if (model != null && !string.IsNullOrEmpty(model.GroupName))
						{
							description = base.Title + "-" + model.GroupName;
						}
						else
						{
							YunEdu.Model.Payment_Module model2 = payment_Module.GetModel(this.model_order.ModuleId);
							if (model2 != null && !string.IsNullOrEmpty(model2.ModuleName))
							{
								description = base.Title + "-" + model2.ModuleName;
							}
							else
							{
								flag = false;
							}
						}
						if (this.model_order.Total == 0m)
						{
							flag = false;
						}
						else
						{
							totalfee = Convert.ToInt32(this.model_order.Total * 100m);
						}
					}
					else if (this.model_order.Status == 1.ToString())
					{
						YunEdu.Model.Payment_Records model3 = this.bll_pay_record.GetModel(this.model_order.OrderNo);
						if (model3 != null && model3.IsCharge)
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
						string payUrl = wxNativePay.GetPayUrl(text, text2, description, "", totalfee);
						if (payUrl == "OUT_TRADE_NO_USED")
						{
							MessageBox.ResponseScript(this, "ShowMessage('当前订单已经支付！',0,'payment_show.aspx');");
						}
						else
						{
							this.imgWxQRCode.ImageUrl = "MakeQRCode.aspx?data=" + HttpUtility.UrlEncode(payUrl);
							this.imgWxQRCode.Visible = true;
							this.hidorder_no.Value = text;
							this.hidout_trade_no.Value = text2;
							this.litOrderNo.Text = "请您即时付款，以便订单尽快处理！订单号：" + text;
							this.litTotalPrice.Text = this.model_order.Total.ToString();
							HttpCookie httpCookie = base.Request.Cookies["PayBackUrl"];
							if (httpCookie == null)
							{
								httpCookie = new HttpCookie("PayBackUrl");
							}
							httpCookie.Expires = DateTime.Now.AddHours(20.0);
							base.Response.Cookies.Add(httpCookie);
						}
						return;
					}
					catch (Exception)
					{
						MessageBox.ResponseScript(this, "ShowMessage('创建微信支付失败，你可以尝试刷新当前页面或者选择其他支付方式！',0)");
						return;
					}
				}
				MessageBox.ResponseScript(this, "ShowMessage('当前订单无效，请重新下单！',0)");
				return;
			}
			FormsAuthentication.SignOut();
			HttpContext.Current.Session["AuthorityStr"] = null;
			base.Response.Redirect("/login.aspx?ReturnUrl=" + base.Request.Url.PathAndQuery);
		}

		// Token: 0x04000606 RID: 1542
		private AdminCommonJC _ac = new AdminCommonJC();

		// Token: 0x04000607 RID: 1543
		private YunEdu.BLL.Payment_Orders bll_pay_order = new YunEdu.BLL.Payment_Orders();

		// Token: 0x04000608 RID: 1544
		private YunEdu.BLL.Payment_Records bll_pay_record = new YunEdu.BLL.Payment_Records();

		// Token: 0x04000609 RID: 1545
		private YunEdu.Model.Payment_Orders model_order;

		// Token: 0x0400060A RID: 1546
		private string _backurl = string.Empty;

		// Token: 0x0400060B RID: 1547
		protected HtmlForm form1;

		// Token: 0x0400060C RID: 1548
		protected Literal litOrderNo;

		// Token: 0x0400060D RID: 1549
		protected Literal litTotalPrice;

		// Token: 0x0400060E RID: 1550
		protected Image imgWxQRCode;

		// Token: 0x0400060F RID: 1551
		protected HiddenField hidorder_no;

		// Token: 0x04000610 RID: 1552
		protected HiddenField hidout_trade_no;
	}
}
