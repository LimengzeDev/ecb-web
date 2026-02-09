using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using YunEdu.API.Payment.alipay;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Common.DEncrypt;

namespace YunEdu.Web.Admin.payment
{
	// Token: 0x02000076 RID: 118
	public class payment_alipay_return : Page
	{
		// Token: 0x060002DE RID: 734 RVA: 0x00034FAC File Offset: 0x000331AC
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
						string text3 = string.Empty;
						HttpCookie httpCookie = base.Request.Cookies["PayBackUrl"];
						if (httpCookie != null && !string.IsNullOrEmpty(httpCookie.Value))
						{
							try
							{
								text3 = DESEncrypt.Decrypt(httpCookie.Value);
							}
							catch (Exception)
							{
								text3 = string.Empty;
							}
						}
						if (!string.IsNullOrEmpty(text3) && PageValidate.UrlCheck(text3))
						{
							base.Response.Redirect(text3 + ((text3.IndexOf("?") > 0) ? "&" : "?") + "orderno=" + text);
							return;
						}
						base.Response.Redirect("payment_result.aspx?orderno=" + text);
					}
				}
			}
		}

		// Token: 0x060002DF RID: 735 RVA: 0x0003515C File Offset: 0x0003335C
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

		// Token: 0x0400059D RID: 1437
		protected HtmlForm form1;
	}
}
