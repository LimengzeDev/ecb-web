using System;
using System.IO;
using System.Text;
using System.Web.UI;

namespace YunEdu.API.Payment.weixinpay
{
	// Token: 0x0200000B RID: 11
	public class WxNotify
	{
		// Token: 0x17000012 RID: 18
		// (get) Token: 0x0600005F RID: 95 RVA: 0x00004740 File Offset: 0x00002940
		// (set) Token: 0x06000060 RID: 96 RVA: 0x00004757 File Offset: 0x00002957
		public Page page { get; set; }

		// Token: 0x06000061 RID: 97 RVA: 0x00004760 File Offset: 0x00002960
		public WxNotify(Page page)
		{
			this.page = page;
		}

		// Token: 0x06000062 RID: 98 RVA: 0x00004774 File Offset: 0x00002974
		public WxPayData GetNotifyData()
		{
			Stream inputStream = this.page.Request.InputStream;
			byte[] array = new byte[1024];
			StringBuilder stringBuilder = new StringBuilder();
			int count;
			while ((count = inputStream.Read(array, 0, 1024)) > 0)
			{
				stringBuilder.Append(Encoding.UTF8.GetString(array, 0, count));
			}
			inputStream.Flush();
			inputStream.Close();
			inputStream.Dispose();
			WxLog.Info(base.GetType().ToString(), "Receive data from WeChat : " + stringBuilder.ToString());
			WxPayData wxPayData = new WxPayData();
			try
			{
				wxPayData.FromXml(stringBuilder.ToString());
			}
			catch (WxPayException ex)
			{
				WxPayData wxPayData2 = new WxPayData();
				wxPayData2.SetValue("return_code", "FAIL");
				wxPayData2.SetValue("return_msg", ex.Message);
				WxLog.Error(base.GetType().ToString(), "Sign check error : " + wxPayData2.ToXml());
				this.page.Response.Write(wxPayData2.ToXml());
				this.page.Response.End();
			}
			WxLog.Info(base.GetType().ToString(), "Check sign success");
			return wxPayData;
		}

		// Token: 0x06000063 RID: 99 RVA: 0x000048D4 File Offset: 0x00002AD4
		public virtual void ProcessNotify()
		{
		}
	}
}
