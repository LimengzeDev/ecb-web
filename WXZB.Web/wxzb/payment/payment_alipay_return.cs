using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using WXZB.BLL;
using YunEdu.API.Payment.alipay;

namespace WXZB.Web.wxzb.payment
{
	// Token: 0x0200000C RID: 12
	public class payment_alipay_return : Page
	{
		// Token: 0x06000030 RID: 48 RVA: 0x000057C0 File Offset: 0x000039C0
		protected void Page_Load(object sender, EventArgs e)
		{
			SortedDictionary<string, string> requestGet = this.GetRequestGet();
			ZB_Qrcode_Order zb_Qrcode_Order = new ZB_Qrcode_Order();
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
						zb_Qrcode_Order.ProcessOrder(text, 1.ToString(), payaccount, out_trade_no, text2, true);
						base.Response.Redirect("payment_result.aspx?orderno=" + text);
					}
				}
			}
		}

		// Token: 0x06000031 RID: 49 RVA: 0x000058F0 File Offset: 0x00003AF0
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

		// Token: 0x04000039 RID: 57
		protected HtmlForm form1;
	}
}
