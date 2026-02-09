using System;
using System.Collections.Generic;
using System.Web;
using Newtonsoft.Json;
using YunEdu.API.Payment.weixinpay;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Common.DEncrypt;

namespace YunEdu.Web.Admin.payment.ajax
{
	// Token: 0x02000073 RID: 115
	public class wxpayhandle : IHttpHandler
	{
		// Token: 0x060002D5 RID: 725 RVA: 0x00034AC0 File Offset: 0x00032CC0
		public void ProcessRequest(HttpContext context)
		{
			string text = context.Request.QueryString["type"];
			string a;
			if (!string.IsNullOrEmpty(text) && (a = text) != null)
			{
				if (!(a == "QueryOrder"))
				{
					return;
				}
				this.QueryOrder(context);
			}
		}

		// Token: 0x060002D6 RID: 726 RVA: 0x00034B08 File Offset: 0x00032D08
		private void QueryOrder(HttpContext context)
		{
			Dictionary<string, string> dictionary = new Dictionary<string, string>();
			dictionary.Add("code", "");
			dictionary.Add("msg", "");
			string text = context.Request.Form["orderno"];
			string text2 = context.Request.Form["out_trade_no"];
			if (!string.IsNullOrEmpty(text2) && !string.IsNullOrEmpty(text))
			{
				WxPayData wxPayData = new WxPayData();
				wxPayData.SetValue("out_trade_no", text2);
				WxPayData wxPayData2 = WxPayApi.OrderQuery(wxPayData, 6);
				if (wxPayData2.GetValue("return_code").ToString() == "SUCCESS" && wxPayData2.GetValue("result_code").ToString() == "SUCCESS")
				{
					Payment_Orders payment_Orders = new Payment_Orders();
					string payaccount = string.Empty;
					if (wxPayData2.IsSet("openid"))
					{
						payaccount = wxPayData2.GetValue("openid").ToString();
					}
					string text3 = wxPayData2.GetValue("trade_state").ToString();
					if (text3 == "SUCCESS")
					{
						dictionary["code"] = "success";
						payment_Orders.ProcessOrder(text, 2.ToString(), payaccount, text2, text3, true);
						string text4 = string.Empty;
						HttpCookie httpCookie = context.Request.Cookies["PayBackUrl"];
						if (httpCookie != null && !string.IsNullOrEmpty(httpCookie.Value))
						{
							try
							{
								text4 = DESEncrypt.Decrypt(httpCookie.Value);
							}
							catch (Exception)
							{
								text4 = string.Empty;
							}
						}
						if (!string.IsNullOrEmpty(text4) && PageValidate.UrlCheck(text4))
						{
							dictionary["msg"] = text4 + ((text4.IndexOf("?") > 0) ? "&" : "?") + "orderno=" + text;
						}
						else
						{
							dictionary["msg"] = "/admin/payment/payment_result.aspx?orderno=" + text;
						}
					}
				}
				else
				{
					dictionary["code"] = "fail";
					dictionary["msg"] = "查询订单失败！";
				}
			}
			else
			{
				dictionary["code"] = "fail";
				dictionary["msg"] = "查询订单失败！";
			}
			context.Response.Write(JsonConvert.SerializeObject(dictionary));
		}

		// Token: 0x17000028 RID: 40
		// (get) Token: 0x060002D7 RID: 727 RVA: 0x00034D60 File Offset: 0x00032F60
		public bool IsReusable
		{
			get
			{
				return false;
			}
		}
	}
}
