using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Web.UI;
using WXZB.BLL;
using YunEdu.API.Payment.alipay;

namespace WXZB.Web.wxzb.payment
{
	// Token: 0x0200000B RID: 11
	public class payment_alipay_notify : Page
	{
		// Token: 0x0600002D RID: 45 RVA: 0x00005600 File Offset: 0x00003800
		protected void Page_Load(object sender, EventArgs e)
		{
			SortedDictionary<string, string> requestPost = this.GetRequestPost();
			ZB_Qrcode_Order zb_Qrcode_Order = new ZB_Qrcode_Order();
			if (requestPost.Count > 0)
			{
				AliPayNotify aliPayNotify = new AliPayNotify();
				bool flag = aliPayNotify.Verify(requestPost, base.Request.Form["notify_id"], base.Request.Form["sign"]);
				if (flag)
				{
					string order_no = base.Request.Form["out_trade_no"];
					string out_trade_no = base.Request.Form["trade_no"];
					string text = base.Request.Form["trade_status"];
					string payaccount = base.Request.QueryString["buyer_email"];
					if (text == "TRADE_FINISHED" || text == "TRADE_SUCCESS")
					{
						zb_Qrcode_Order.ProcessOrder(order_no, 1.ToString(), payaccount, out_trade_no, text, true);
					}
					base.Response.Write("success");
				}
				else
				{
					base.Response.Write("fail");
				}
			}
			else
			{
				base.Response.Write("无通知参数");
			}
		}

		// Token: 0x0600002E RID: 46 RVA: 0x00005754 File Offset: 0x00003954
		public SortedDictionary<string, string> GetRequestPost()
		{
			SortedDictionary<string, string> sortedDictionary = new SortedDictionary<string, string>();
			NameValueCollection form = base.Request.Form;
			string[] allKeys = form.AllKeys;
			for (int i = 0; i < allKeys.Length; i++)
			{
				sortedDictionary.Add(allKeys[i], base.Request.Form[allKeys[i]]);
			}
			return sortedDictionary;
		}
	}
}
