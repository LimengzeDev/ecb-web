using System;
using System.Collections.Generic;
using System.Net.Http.Headers;
using System.Text;

namespace System.Net.Http
{
	// Token: 0x0200000C RID: 12
	public class FormUrlEncodedContent : ByteArrayContent
	{
		// Token: 0x06000088 RID: 136 RVA: 0x000036CC File Offset: 0x000018CC
		public FormUrlEncodedContent(IEnumerable<KeyValuePair<string, string>> nameValueCollection) : base(FormUrlEncodedContent.GetContentByteArray(nameValueCollection))
		{
			base.Headers.ContentType = new MediaTypeHeaderValue("application/x-www-form-urlencoded");
		}

		// Token: 0x06000089 RID: 137 RVA: 0x000036F0 File Offset: 0x000018F0
		private static byte[] GetContentByteArray(IEnumerable<KeyValuePair<string, string>> nameValueCollection)
		{
			if (nameValueCollection == null)
			{
				throw new ArgumentNullException("nameValueCollection");
			}
			StringBuilder stringBuilder = new StringBuilder();
			foreach (KeyValuePair<string, string> keyValuePair in nameValueCollection)
			{
				if (stringBuilder.Length > 0)
				{
					stringBuilder.Append('&');
				}
				stringBuilder.Append(FormUrlEncodedContent.Encode(keyValuePair.Key));
				stringBuilder.Append('=');
				stringBuilder.Append(FormUrlEncodedContent.Encode(keyValuePair.Value));
			}
			return HttpRuleParser.DefaultHttpEncoding.GetBytes(stringBuilder.ToString());
		}

		// Token: 0x0600008A RID: 138 RVA: 0x00003798 File Offset: 0x00001998
		private static string Encode(string data)
		{
			if (string.IsNullOrEmpty(data))
			{
				return string.Empty;
			}
			return Uri.EscapeDataString(data).Replace("%20", "+");
		}
	}
}
