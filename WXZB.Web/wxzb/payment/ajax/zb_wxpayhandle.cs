using System;
using System.Collections.Generic;
using System.Web;
using Newtonsoft.Json;
using WXZB.BLL;
using YunEdu.API.Payment.weixinpay;

namespace WXZB.Web.wxzb.payment.ajax
{
	// Token: 0x0200000A RID: 10
	public class zb_wxpayhandle : IHttpHandler
	{
		// Token: 0x06000029 RID: 41 RVA: 0x000053AC File Offset: 0x000035AC
		public void ProcessRequest(HttpContext context)
		{
			string text = context.Request.QueryString["type"];
			if (!string.IsNullOrEmpty(text))
			{
				string text2 = text;
				if (text2 != null)
				{
					if (text2 == "QueryOrder")
					{
						this.QueryOrder(context);
					}
				}
			}
		}

		// Token: 0x0600002A RID: 42 RVA: 0x000053FC File Offset: 0x000035FC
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
					ZB_Qrcode_Order zb_Qrcode_Order = new ZB_Qrcode_Order();
					string payaccount = string.Empty;
					if (wxPayData2.IsSet("openid"))
					{
						payaccount = wxPayData2.GetValue("openid").ToString();
					}
					string text3 = wxPayData2.GetValue("trade_state").ToString();
					if (text3 == "SUCCESS")
					{
						dictionary["code"] = "success";
						dictionary["msg"] = "/admin/payment/payment_result.aspx?orderno=" + text;
						zb_Qrcode_Order.ProcessOrder(text, 2.ToString(), payaccount, text2, text3, true);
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

		// Token: 0x17000007 RID: 7
		// (get) Token: 0x0600002B RID: 43 RVA: 0x000055E4 File Offset: 0x000037E4
		public bool IsReusable
		{
			get
			{
				return false;
			}
		}
	}
}
