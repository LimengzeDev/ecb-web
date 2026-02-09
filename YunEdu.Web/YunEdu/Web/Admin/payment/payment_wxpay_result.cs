using System;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using YunEdu.API.Payment.weixinpay;

namespace YunEdu.Web.Admin.payment
{
	// Token: 0x0200007F RID: 127
	public class payment_wxpay_result : Page
	{
		// Token: 0x06000310 RID: 784 RVA: 0x000379B0 File Offset: 0x00035BB0
		protected void Page_Load(object sender, EventArgs e)
		{
			WxResultNotify wxResultNotify = new WxResultNotify(this);
			wxResultNotify.ProcessNotify();
		}

		// Token: 0x04000611 RID: 1553
		protected HtmlForm form1;
	}
}
