using System;

namespace YunEdu.API.Payment.weixinpay
{
	// Token: 0x02000008 RID: 8
	public class WxJsApiPay
	{
		// Token: 0x1700000E RID: 14
		// (get) Token: 0x06000048 RID: 72 RVA: 0x00003EC0 File Offset: 0x000020C0
		// (set) Token: 0x06000049 RID: 73 RVA: 0x00003ED7 File Offset: 0x000020D7
		public string openid { get; set; }

		// Token: 0x1700000F RID: 15
		// (get) Token: 0x0600004A RID: 74 RVA: 0x00003EE0 File Offset: 0x000020E0
		// (set) Token: 0x0600004B RID: 75 RVA: 0x00003EF7 File Offset: 0x000020F7
		public string access_token { get; set; }

		// Token: 0x17000010 RID: 16
		// (get) Token: 0x0600004C RID: 76 RVA: 0x00003F00 File Offset: 0x00002100
		// (set) Token: 0x0600004D RID: 77 RVA: 0x00003F17 File Offset: 0x00002117
		public int total_fee { get; set; }

		// Token: 0x17000011 RID: 17
		// (get) Token: 0x0600004E RID: 78 RVA: 0x00003F20 File Offset: 0x00002120
		// (set) Token: 0x0600004F RID: 79 RVA: 0x00003F37 File Offset: 0x00002137
		public WxPayData unifiedOrderResult { get; set; }

		// Token: 0x06000050 RID: 80 RVA: 0x00003F40 File Offset: 0x00002140
		public WxPayData GetUnifiedOrderResult(string order_no, string out_trade_no, string description, string attach)
		{
			WxPayData wxPayData = new WxPayData();
			wxPayData.SetValue("body", description);
			wxPayData.SetValue("attach", attach);
			wxPayData.SetValue("out_trade_no", out_trade_no);
			wxPayData.SetValue("total_fee", this.total_fee);
			wxPayData.SetValue("time_start", DateTime.Now.ToString("yyyyMMddHHmmss"));
			wxPayData.SetValue("time_expire", DateTime.Now.AddMinutes(30.0).ToString("yyyyMMddHHmmss"));
			wxPayData.SetValue("goods_tag", "");
			wxPayData.SetValue("trade_type", "JSAPI");
			wxPayData.SetValue("openid", this.openid);
			WxPayData wxPayData2 = WxPayApi.UnifiedOrder(wxPayData, 6);
			if (!wxPayData2.IsSet("appid") || !wxPayData2.IsSet("prepay_id") || wxPayData2.GetValue("prepay_id").ToString() == "")
			{
				WxLog.Error(base.GetType().ToString(), "UnifiedOrder response error!");
				throw new WxPayException("UnifiedOrder response error!");
			}
			this.unifiedOrderResult = wxPayData2;
			return wxPayData2;
		}

		// Token: 0x06000051 RID: 81 RVA: 0x0000408C File Offset: 0x0000228C
		public string GetJsApiParameters()
		{
			WxLog.Debug(base.GetType().ToString(), "JsApiPay::GetJsApiParam is processing...");
			WxPayData wxPayData = new WxPayData();
			wxPayData.SetValue("appId", this.unifiedOrderResult.GetValue("appid"));
			wxPayData.SetValue("timeStamp", WxPayApi.GenerateTimeStamp());
			wxPayData.SetValue("nonceStr", WxPayApi.GenerateNonceStr());
			wxPayData.SetValue("package", "prepay_id=" + this.unifiedOrderResult.GetValue("prepay_id"));
			wxPayData.SetValue("signType", "MD5");
			wxPayData.SetValue("paySign", wxPayData.MakeSign());
			string text = wxPayData.ToJson();
			WxLog.Debug(base.GetType().ToString(), "Get jsApiParam : " + text);
			return text;
		}
	}
}
