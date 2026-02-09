using System;
using System.IO;
using System.Net;
using System.Web;
using ECB.API.Common;

namespace ECB.API.Web.api.ecb
{
	// Token: 0x0200007F RID: 127
	public class Weather
	{
		// Token: 0x060004F1 RID: 1265 RVA: 0x00077EAC File Offset: 0x000760AC
		public void ProcessRequest(HttpContext context)
		{
			string text = context.Request.QueryString["action"];
			string text2 = text;
			if (text2 != null)
			{
				if (text2 == "getWeather")
				{
					this.getWeather(context);
				}
			}
		}

		// Token: 0x060004F2 RID: 1266 RVA: 0x00077EF0 File Offset: 0x000760F0
		private void getWeather(HttpContext context)
		{
			string hostAddress = IPHelper.GetHostAddress();
			string requestUriString = "https://free-api.heweather.com/s6/weather?location=" + hostAddress + "&key=0b6df6ca09bd4d7db79a0bdafefc7eb4";
			HttpWebRequest httpWebRequest = (HttpWebRequest)WebRequest.Create(requestUriString);
			HttpWebResponse httpWebResponse = (HttpWebResponse)httpWebRequest.GetResponse();
			string str = new StreamReader(httpWebResponse.GetResponseStream()).ReadToEnd();
			context.Response.Write(HttpUtility.UrlDecode(str));
		}

		// Token: 0x04000289 RID: 649
		private const string key = "0b6df6ca09bd4d7db79a0bdafefc7eb4";
	}
}
