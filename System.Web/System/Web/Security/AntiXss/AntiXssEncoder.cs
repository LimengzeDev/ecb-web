using System;
using System.IO;
using System.Text;
using System.Web.Hosting;
using System.Web.Util;

namespace System.Web.Security.AntiXss
{
	// Token: 0x0200061C RID: 1564
	public class AntiXssEncoder : HttpEncoder
	{
		// Token: 0x06004E18 RID: 19992 RVA: 0x00110C75 File Offset: 0x0010EE75
		protected internal override void HtmlAttributeEncode(string value, TextWriter output)
		{
			if (output == null)
			{
				throw new ArgumentNullException("output");
			}
			output.Write(UnicodeCharacterEncoder.HtmlAttributeEncode(value));
		}

		// Token: 0x06004E19 RID: 19993 RVA: 0x00110C91 File Offset: 0x0010EE91
		protected internal override void HtmlEncode(string value, TextWriter output)
		{
			if (output == null)
			{
				throw new ArgumentNullException("output");
			}
			output.Write(AntiXssEncoder.HtmlEncode(value, false));
		}

		// Token: 0x06004E1A RID: 19994 RVA: 0x00110CB0 File Offset: 0x0010EEB0
		protected internal override byte[] UrlEncode(byte[] bytes, int offset, int count)
		{
			if (!HttpEncoder.ValidateUrlEncodingParameters(bytes, offset, count))
			{
				return null;
			}
			string @string = Encoding.UTF8.GetString(bytes, offset, count);
			string s = AntiXssEncoder.UrlEncode(@string, Encoding.UTF8);
			return Encoding.UTF8.GetBytes(s);
		}

		// Token: 0x06004E1B RID: 19995 RVA: 0x00110CF0 File Offset: 0x0010EEF0
		protected internal override string UrlPathEncode(string value)
		{
			if (string.IsNullOrEmpty(value))
			{
				return value;
			}
			string str;
			string s;
			string str2;
			if (!UriUtil.TrySplitUriForPathEncode(value, out str, out s, out str2, false))
			{
				str = null;
				UriUtil.ExtractQueryAndFragment(value, out s, out str2);
			}
			return str + HtmlParameterEncoder.UrlPathEncode(s, Encoding.UTF8) + str2;
		}

		// Token: 0x06004E1C RID: 19996 RVA: 0x00110D36 File Offset: 0x0010EF36
		public static void MarkAsSafe(LowerCodeCharts lowerCodeCharts, LowerMidCodeCharts lowerMidCodeCharts, MidCodeCharts midCodeCharts, UpperMidCodeCharts upperMidCodeCharts, UpperCodeCharts upperCodeCharts)
		{
			if (HostingEnvironment.IsHosted)
			{
				HttpApplicationFactory.ThrowIfApplicationOnStartCalled();
			}
			UnicodeCharacterEncoder.MarkAsSafe(lowerCodeCharts, lowerMidCodeCharts, midCodeCharts, upperMidCodeCharts, upperCodeCharts);
		}

		// Token: 0x06004E1D RID: 19997 RVA: 0x00110D4F File Offset: 0x0010EF4F
		public static string CssEncode(string input)
		{
			return CssEncoder.Encode(input);
		}

		// Token: 0x06004E1E RID: 19998 RVA: 0x00110D57 File Offset: 0x0010EF57
		public static string HtmlEncode(string input, bool useNamedEntities)
		{
			return UnicodeCharacterEncoder.HtmlEncode(input, useNamedEntities);
		}

		// Token: 0x06004E1F RID: 19999 RVA: 0x00110D60 File Offset: 0x0010EF60
		public static string UrlEncode(string input)
		{
			return AntiXssEncoder.UrlEncode(input, Encoding.UTF8);
		}

		// Token: 0x06004E20 RID: 20000 RVA: 0x00110D6D File Offset: 0x0010EF6D
		public static string HtmlFormUrlEncode(string input)
		{
			return AntiXssEncoder.HtmlFormUrlEncode(input, Encoding.UTF8);
		}

		// Token: 0x06004E21 RID: 20001 RVA: 0x00110D7A File Offset: 0x0010EF7A
		public static string UrlEncode(string input, int codePage)
		{
			return AntiXssEncoder.UrlEncode(input, Encoding.GetEncoding(codePage));
		}

		// Token: 0x06004E22 RID: 20002 RVA: 0x00110D88 File Offset: 0x0010EF88
		public static string HtmlFormUrlEncode(string input, int codePage)
		{
			return AntiXssEncoder.HtmlFormUrlEncode(input, Encoding.GetEncoding(codePage));
		}

		// Token: 0x06004E23 RID: 20003 RVA: 0x00110D96 File Offset: 0x0010EF96
		public static string UrlEncode(string input, Encoding inputEncoding)
		{
			if (inputEncoding == null)
			{
				inputEncoding = Encoding.UTF8;
			}
			return HtmlParameterEncoder.QueryStringParameterEncode(input, inputEncoding);
		}

		// Token: 0x06004E24 RID: 20004 RVA: 0x00110DA9 File Offset: 0x0010EFA9
		public static string HtmlFormUrlEncode(string input, Encoding inputEncoding)
		{
			if (inputEncoding == null)
			{
				inputEncoding = Encoding.UTF8;
			}
			return HtmlParameterEncoder.FormStringParameterEncode(input, inputEncoding);
		}

		// Token: 0x06004E25 RID: 20005 RVA: 0x00110DBC File Offset: 0x0010EFBC
		public static string XmlEncode(string input)
		{
			return UnicodeCharacterEncoder.XmlEncode(input);
		}

		// Token: 0x06004E26 RID: 20006 RVA: 0x00110DC4 File Offset: 0x0010EFC4
		public static string XmlAttributeEncode(string input)
		{
			return UnicodeCharacterEncoder.XmlAttributeEncode(input);
		}
	}
}
