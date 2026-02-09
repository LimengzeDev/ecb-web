using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Web.UI;
using YunEdu.API.Payment.alipay;
using YunEdu.BLL;

namespace YunEdu.Web.Admin.payment
{
	// Token: 0x02000075 RID: 117
	public class payment_alipay_notify : Page
	{
		// Token: 0x060002DB RID: 731 RVA: 0x00034E28 File Offset: 0x00033028
		protected void Page_Load(object sender, EventArgs e)
		{
			SortedDictionary<string, string> requestPost = this.GetRequestPost();
			Payment_Orders payment_Orders = new Payment_Orders();
			if (requestPost.Count <= 0)
			{
				base.Response.Write("无通知参数");
				return;
			}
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
					payment_Orders.ProcessOrder(order_no, 1.ToString(), payaccount, out_trade_no, text, true);
				}
				base.Response.Write("success");
				return;
			}
			base.Response.Write("fail");
		}

		// Token: 0x060002DC RID: 732 RVA: 0x00034F50 File Offset: 0x00033150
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
