using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using YunEdu.API.Payment.alipay;
using YunEdu.BLL;

namespace Wechat.Web.m.payment
{
	// Token: 0x02000047 RID: 71
	public class m_payment_alipay_return : Page
	{
		// Token: 0x060001D0 RID: 464 RVA: 0x000284D0 File Offset: 0x000266D0
		protected void Page_Load(object sender, EventArgs e)
		{
			SortedDictionary<string, string> requestGet = this.GetRequestGet();
			Payment_Orders payment_Orders = new Payment_Orders();
			if (requestGet.Count > 0)
			{
				AliPayNotify aliPayNotify = new AliPayNotify();
				bool flag = aliPayNotify.Verify(requestGet, base.Request.QueryString["notify_id"], base.Request.QueryString["sign"]);
				if (flag)
				{
					string text = base.Request.QueryString["out_trade_no"];
					string out_trade_no = base.Request.QueryString["trade_no"];
					string text2 = base.Request.QueryString["trade_status"];
					string payaccount = base.Request.QueryString["buyer_email"];
					if (text2 == "TRADE_FINISHED" || text2 == "TRADE_SUCCESS")
					{
						payment_Orders.ProcessOrder(text, 1.ToString(), payaccount, out_trade_no, text2, true);
						base.Response.Redirect("m_payment_result.html?orderno=" + text);
					}
				}
			}
		}

		// Token: 0x060001D1 RID: 465 RVA: 0x00028600 File Offset: 0x00026800
		public SortedDictionary<string, string> GetRequestGet()
		{
			SortedDictionary<string, string> sortedDictionary = new SortedDictionary<string, string>();
			NameValueCollection queryString = base.Request.QueryString;
			string[] allKeys = queryString.AllKeys;
			for (int i = 0; i < allKeys.Length; i++)
			{
				sortedDictionary.Add(allKeys[i], base.Request.QueryString[allKeys[i]]);
			}
			return sortedDictionary;
		}

		// Token: 0x04000129 RID: 297
		protected HtmlForm form1;
	}
}
