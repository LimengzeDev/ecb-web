using System;
using System.Web.UI;
using YunEdu.BLL;

namespace YunEdu.API.Payment.weixinpay
{
	// Token: 0x02000010 RID: 16
	public class WxResultNotify : WxNotify
	{
		// Token: 0x06000082 RID: 130 RVA: 0x00006084 File Offset: 0x00004284
		public WxResultNotify(Page page) : base(page)
		{
		}

		// Token: 0x06000083 RID: 131 RVA: 0x00006090 File Offset: 0x00004290
		public override void ProcessNotify()
		{
			WxPayData notifyData = base.GetNotifyData();
			if (!notifyData.IsSet("transaction_id"))
			{
				WxPayData wxPayData = new WxPayData();
				wxPayData.SetValue("return_code", "FAIL");
				wxPayData.SetValue("return_msg", "支付结果中微信订单号不存在");
				WxLog.Error(base.GetType().ToString(), "The Pay result is error : " + wxPayData.ToXml());
				base.page.Response.Write(wxPayData.ToXml());
				base.page.Response.End();
			}
			string transaction_id = notifyData.GetValue("transaction_id").ToString();
			if (!this.QueryOrder(transaction_id))
			{
				WxPayData wxPayData = new WxPayData();
				wxPayData.SetValue("return_code", "FAIL");
				wxPayData.SetValue("return_msg", "订单查询失败");
				WxLog.Error(base.GetType().ToString(), "Order query failure : " + wxPayData.ToXml());
				base.page.Response.Write(wxPayData.ToXml());
				base.page.Response.End();
			}
			else
			{
				Payment_Orders payment_Orders = new Payment_Orders();
				string text = notifyData.GetValue("openid").ToString();
				string text2 = notifyData.GetValue("out_trade_no").ToString();
				string text3 = notifyData.GetValue("transaction_id").ToString();
				string a = notifyData.GetValue("trade_state").ToString();
				if (a == "SUCCESS")
				{
				}
				WxPayData wxPayData = new WxPayData();
				wxPayData.SetValue("return_code", "SUCCESS");
				wxPayData.SetValue("return_msg", "OK");
				WxLog.Info(base.GetType().ToString(), "order query success : " + wxPayData.ToXml());
				base.page.Response.Write(wxPayData.ToXml());
				base.page.Response.End();
			}
		}

		// Token: 0x06000084 RID: 132 RVA: 0x00006298 File Offset: 0x00004498
		private bool QueryOrder(string transaction_id)
		{
			WxPayData wxPayData = new WxPayData();
			wxPayData.SetValue("transaction_id", transaction_id);
			WxPayData wxPayData2 = WxPayApi.OrderQuery(wxPayData, 6);
			return wxPayData2.GetValue("return_code").ToString() == "SUCCESS" && wxPayData2.GetValue("result_code").ToString() == "SUCCESS";
		}
	}
}
