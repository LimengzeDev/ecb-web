using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using YunEdu.API.Payment.alipay;
using YunEdu.BLL;

namespace YunEdu.Web.m.payment
{
	// Token: 0x0200021C RID: 540
	public class m_payment_alipay_return : Page
	{
		// Token: 0x06000FDC RID: 4060 RVA: 0x0014D3F4 File Offset: 0x0014B5F4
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

		// Token: 0x06000FDD RID: 4061 RVA: 0x0014D500 File Offset: 0x0014B700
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

		// Token: 0x04001FC1 RID: 8129
		protected HtmlForm form1;
	}
}
