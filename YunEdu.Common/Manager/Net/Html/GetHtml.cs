using System;
using System.Collections.Specialized;
using System.Net;
using System.Text;

namespace Manager.Net.Html
{
	// Token: 0x02000005 RID: 5
	public class GetHtml
	{
		// Token: 0x0600003A RID: 58 RVA: 0x000039E0 File Offset: 0x000029E0
		public static string GetStrHtmlPost(string url, NameValueCollection PostVars)
		{
			bool flag = PostVars == null;
			string result;
			if (flag)
			{
				result = "";
			}
			else
			{
				WebClient webClient = new WebClient();
				try
				{
					byte[] bytes = webClient.UploadValues(url, "POST", PostVars);
					string @string = Encoding.Default.GetString(bytes);
					Encoding encoding = CHtml.GetEncoding(@string);
					bool flag2 = encoding == Encoding.UTF8;
					if (flag2)
					{
						return @string;
					}
					return encoding.GetString(bytes);
				}
				catch
				{
				}
				result = "";
			}
			return result;
		}

		// Token: 0x0600003B RID: 59 RVA: 0x00003A68 File Offset: 0x00002A68
		public static string GetStrHtml(string url)
		{
			return GetHtml.GetStrHtml(url, null);
		}

		// Token: 0x0600003C RID: 60 RVA: 0x00003A84 File Offset: 0x00002A84
		public static string GetStrHtml(string url, Encoding encoding)
		{
			byte[] bytes = new WebClient().DownloadData(url);
			bool flag = encoding != null;
			string result;
			if (flag)
			{
				result = encoding.GetString(bytes);
			}
			else
			{
				string @string = Encoding.UTF8.GetString(bytes);
				encoding = CHtml.GetEncoding(@string);
				bool flag2 = encoding == Encoding.UTF8;
				if (flag2)
				{
					result = @string;
				}
				else
				{
					result = encoding.GetString(bytes);
				}
			}
			return result;
		}
	}
}
