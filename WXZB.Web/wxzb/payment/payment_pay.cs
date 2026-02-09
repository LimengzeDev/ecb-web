using System;
using System.Collections.Generic;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using WXZB.BLL;
using WXZB.Model;
using YunEdu.API.Payment.alipay;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;

namespace WXZB.Web.wxzb.payment
{
	// Token: 0x0200000D RID: 13
	public class payment_pay : Page
	{
		// Token: 0x06000033 RID: 51 RVA: 0x0000595C File Offset: 0x00003B5C
		protected void Page_Load(object sender, EventArgs e)
		{
			if (base.User.Identity.IsAuthenticated)
			{
				bool flag = false;
				this._order_no = base.Request.QueryString["orderno"];
				string text = string.Empty;
				string empty = string.Empty;
				string text2 = string.Empty;
				string text3 = string.Empty;
				string text4 = string.Empty;
				if (!string.IsNullOrEmpty(this._order_no))
				{
					this.model_order = this.bll_pay_order.GetModel(this._order_no);
					if (this.model_order != null && this.model_order.UserId == new Guid(this._ac.UserId) && this.model_order.OrderStatus == 0.ToString())
					{
						flag = true;
						if (!base.IsPostBack)
						{
							aspnet_Users aspnet_Users = new aspnet_Users();
							text = aspnet_Users.GetCName(new Guid(this._ac.UserId));
							text2 = ((this.model_order.QrCodeType == "1") ? "已绑定装备" : "未绑定装备");
							if (this.model_order.Total == 0m)
							{
								flag = false;
							}
							else
							{
								text4 = this.model_order.Total.ToString();
							}
							text3 = this.model_order.Count.ToString() + "个";
						}
					}
					else if (this.model_order.OrderStatus == 1.ToString())
					{
						WXZB.Model.ZB_Qrcode_Pay_Records model = this.bll_pay_record.GetModel(this.model_order.OrderNo);
						if (model != null && model.IsCharge)
						{
							base.Response.Redirect("payment_result.aspx?orderno=" + this._order_no);
						}
					}
				}
				if (!flag)
				{
					this.btnPay.Visible = false;
					this.lblTips.Visible = true;
					this.btnBack.Visible = true;
				}
				else
				{
					this.lblUserCName.Text = text;
					this.lblOrderName.Text = empty;
					this.lblOrderType.Text = text2;
					this.lblOrderCount.Text = text3;
					this.lblPrice.Text = text4;
				}
			}
			else
			{
				FormsAuthentication.SignOut();
				HttpContext.Current.Session["AuthorityStr"] = null;
				base.Response.Redirect("/login.aspx?ReturnUrl=" + base.Request.Url.PathAndQuery);
			}
		}

		// Token: 0x06000034 RID: 52 RVA: 0x00005C54 File Offset: 0x00003E54
		private void DoAlipay()
		{
			if (this.model_order != null)
			{
				string orderNo = this.model_order.OrderNo;
				string value = "共" + this.model_order.Count.ToString() + "个";
				string value2 = "装备二维码贴纸";
				value = "";
				string value3 = this.model_order.Total.ToString();
				string s = AliPaySubmit.BuildRequest(new SortedDictionary<string, string>
				{
					{
						"service",
						AliPayConfig.Service
					},
					{
						"partner",
						AliPayConfig.Partner
					},
					{
						"seller_id",
						AliPayConfig.Seller_id
					},
					{
						"_input_charset",
						AliPayConfig.Input_charset.ToLower()
					},
					{
						"payment_type",
						AliPayConfig.Payment_type
					},
					{
						"notify_url",
						"http://" + base.Request.Url.Authority + "/wxzb/payment/payment_alipay_notify.aspx"
					},
					{
						"return_url",
						"http://" + base.Request.Url.Authority + "/wxzb/payment/payment_alipay_return.aspx"
					},
					{
						"anti_phishing_key",
						AliPayConfig.Anti_phishing_key
					},
					{
						"exter_invoke_ip",
						AliPayConfig.Exter_invoke_ip
					},
					{
						"out_trade_no",
						orderNo
					},
					{
						"subject",
						value2
					},
					{
						"total_fee",
						value3
					},
					{
						"body",
						value
					}
				}, "post", "确认");
				base.Response.Write(s);
			}
			else
			{
				MessageBox.ResponseScript(this, "ShowMessage('支付失败，请确认订单是否存在！',0)");
			}
		}

		// Token: 0x06000035 RID: 53 RVA: 0x00005E24 File Offset: 0x00004024
		private void DoWxpay()
		{
			if (this.model_order != null)
			{
				base.Response.Redirect("/wxzb/payment/payment_wxpay_page.aspx?orderno=" + this._order_no);
			}
		}

		// Token: 0x06000036 RID: 54 RVA: 0x00005E60 File Offset: 0x00004060
		protected void btnPay_Click(object sender, EventArgs e)
		{
			if (!string.IsNullOrEmpty(this.hidMethod.Value) && (this.hidMethod.Value == "1" || this.hidMethod.Value == "2"))
			{
				string value = this.hidMethod.Value;
				if (value != null)
				{
					if (value == "1")
					{
						this.DoAlipay();
						goto IL_95;
					}
					if (value == "2")
					{
						this.DoWxpay();
						goto IL_95;
					}
				}
				this.DoAlipay();
				IL_95:;
			}
			else
			{
				MessageBox.ResponseScript(this, "ShowMessage('请选择支付方式！',0)");
			}
		}

		// Token: 0x06000037 RID: 55 RVA: 0x00005F13 File Offset: 0x00004113
		protected void btnBack_Click(object sender, EventArgs e)
		{
			base.Response.Redirect("payment_show.aspx");
		}

		// Token: 0x0400003A RID: 58
		private string _order_no = string.Empty;

		// Token: 0x0400003B RID: 59
		private AdminCommonJC _ac = new AdminCommonJC();

		// Token: 0x0400003C RID: 60
		private WXZB.BLL.ZB_Qrcode_Order bll_pay_order = new WXZB.BLL.ZB_Qrcode_Order();

		// Token: 0x0400003D RID: 61
		private WXZB.BLL.ZB_Qrcode_Pay_Records bll_pay_record = new WXZB.BLL.ZB_Qrcode_Pay_Records();

		// Token: 0x0400003E RID: 62
		private WXZB.Model.ZB_Qrcode_Order model_order = null;

		// Token: 0x0400003F RID: 63
		protected HtmlForm form1;

		// Token: 0x04000040 RID: 64
		protected Panel pnlPay;

		// Token: 0x04000041 RID: 65
		protected Label lblUserCName;

		// Token: 0x04000042 RID: 66
		protected Label lblOrderName;

		// Token: 0x04000043 RID: 67
		protected Label lblOrderType;

		// Token: 0x04000044 RID: 68
		protected Label lblOrderCount;

		// Token: 0x04000045 RID: 69
		protected Label lblPrice;

		// Token: 0x04000046 RID: 70
		protected Button btnPay;

		// Token: 0x04000047 RID: 71
		protected Button btnBack;

		// Token: 0x04000048 RID: 72
		protected Label lblTips;

		// Token: 0x04000049 RID: 73
		protected HiddenField hidMethod;
	}
}
