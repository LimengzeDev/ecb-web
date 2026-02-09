using System;
using System.Collections.Generic;

namespace YunEdu.API.Payment.weixinpay
{
	// Token: 0x0200000A RID: 10
	public class WxNativePay
	{
		// Token: 0x06000059 RID: 89 RVA: 0x000042D8 File Offset: 0x000024D8
		public string GetPrePayUrl(string productId)
		{
			WxLog.Info(base.GetType().ToString(), "Native pay mode 1 url is producing...");
			WxPayData wxPayData = new WxPayData();
			wxPayData.SetValue("appid", WxPayConfig.APPID);
			wxPayData.SetValue("mch_id", WxPayConfig.MCHID);
			wxPayData.SetValue("time_stamp", WxPayApi.GenerateTimeStamp());
			wxPayData.SetValue("nonce_str", WxPayApi.GenerateNonceStr());
			wxPayData.SetValue("product_id", productId);
			wxPayData.SetValue("sign", wxPayData.MakeSign());
			string str = this.ToUrlParams(wxPayData.GetValues());
			string text = "weixin://wxpay/bizpayurl?" + str;
			WxLog.Info(base.GetType().ToString(), "Get native pay mode 1 url : " + text);
			return text;
		}

		// Token: 0x0600005A RID: 90 RVA: 0x000043A0 File Offset: 0x000025A0
		private string GetPayUrl(string productId, string out_trade_no)
		{
			WxLog.Info(base.GetType().ToString(), "Native pay mode 2 url is producing...");
			WxPayData wxPayData = new WxPayData();
			wxPayData.SetValue("body", "test");
			wxPayData.SetValue("attach", "test");
			wxPayData.SetValue("out_trade_no", out_trade_no);
			wxPayData.SetValue("total_fee", 1);
			wxPayData.SetValue("time_start", DateTime.Now.ToString("yyyyMMddHHmmss"));
			wxPayData.SetValue("time_expire", DateTime.Now.AddMinutes(30.0).ToString("yyyyMMddHHmmss"));
			wxPayData.SetValue("goods_tag", "jjj");
			wxPayData.SetValue("trade_type", "NATIVE");
			wxPayData.SetValue("product_id", productId);
			WxPayData wxPayData2 = WxPayApi.UnifiedOrder(wxPayData, 6);
			string text = wxPayData2.GetValue("code_url").ToString();
			WxLog.Info(base.GetType().ToString(), "Get native pay mode 2 url : " + text);
			return text;
		}

		// Token: 0x0600005B RID: 91 RVA: 0x000044C4 File Offset: 0x000026C4
		public string GetPayUrl(string order_no, string out_trade_no, string description, string attach, int totalfee)
		{
			WxLog.Info(base.GetType().ToString(), "Native pay mode 2 url is producing...");
			WxPayData wxPayData = new WxPayData();
			wxPayData.SetValue("body", description);
			wxPayData.SetValue("attach", attach);
			wxPayData.SetValue("out_trade_no", out_trade_no);
			wxPayData.SetValue("total_fee", totalfee);
			wxPayData.SetValue("time_start", DateTime.Now.ToString("yyyyMMddHHmmss"));
			wxPayData.SetValue("time_expire", DateTime.Now.AddMinutes(30.0).ToString("yyyyMMddHHmmss"));
			wxPayData.SetValue("goods_tag", "");
			wxPayData.SetValue("trade_type", "NATIVE");
			wxPayData.SetValue("product_id", order_no);
			WxPayData wxPayData2 = WxPayApi.UnifiedOrder(wxPayData, 6);
			string text = string.Empty;
			if (wxPayData2.GetValue("result_code").ToString() == "SUCCESS")
			{
				text = wxPayData2.GetValue("code_url").ToString();
			}
			else
			{
				text = wxPayData2.GetValue("err_code").ToString();
			}
			WxLog.Info(base.GetType().ToString(), "Get native pay mode 2 url : " + text);
			return text;
		}

		// Token: 0x0600005C RID: 92 RVA: 0x00004624 File Offset: 0x00002824
		public string GetPayUrl(WxPayData data)
		{
			WxLog.Info(base.GetType().ToString(), "Native pay mode 2 url is producing...");
			WxPayData wxPayData = WxPayApi.UnifiedOrder(data, 6);
			string text = wxPayData.GetValue("code_url").ToString();
			WxLog.Info(base.GetType().ToString(), "Get native pay mode 2 url : " + text);
			return text;
		}

		// Token: 0x0600005D RID: 93 RVA: 0x00004684 File Offset: 0x00002884
		private string ToUrlParams(SortedDictionary<string, object> map)
		{
			string text = "";
			foreach (KeyValuePair<string, object> keyValuePair in map)
			{
				object obj = text;
				text = string.Concat(new object[]
				{
					obj,
					keyValuePair.Key,
					"=",
					keyValuePair.Value,
					"&"
				});
			}
			text = text.Trim(new char[]
			{
				'&'
			});
			return text;
		}
	}
}
