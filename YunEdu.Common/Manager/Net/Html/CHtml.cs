using System;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;
using Microsoft.Win32;

namespace Manager.Net.Html
{
	// Token: 0x02000003 RID: 3
	public class CHtml
	{
		// Token: 0x0600000F RID: 15 RVA: 0x000028FC File Offset: 0x000018FC
		public static string FilterSql(string source)
		{
			source = source.Replace("'", "''");
			source = source.Replace("\"", "“");
			source = source.Replace("|", "｜");
			source = source.Replace(";", "；");
			source = source.Replace("(", "（");
			source = source.Replace(")", "）");
			source = source.Replace("Exec", "");
			source = source.Replace("Execute", "");
			source = source.Replace("xp_", "x p_");
			source = source.Replace("sp_", "s p_");
			source = source.Replace("0x", "0 x");
			return source;
		}

		// Token: 0x06000010 RID: 16 RVA: 0x000029D8 File Offset: 0x000019D8
		public static string HtmlStr(Stream Stream, Encoding Encod)
		{
			bool flag = Encod != null;
			string result;
			if (flag)
			{
				StreamReader streamReader = new StreamReader(Stream, Encod);
				result = streamReader.ReadToEnd();
			}
			else
			{
				StreamReader streamReader = new StreamReader(Stream, Encoding.Default);
				result = streamReader.ReadToEnd();
			}
			return result;
		}

		// Token: 0x06000011 RID: 17 RVA: 0x00002A18 File Offset: 0x00001A18
		public static bool VerifyString(string str)
		{
			string text = str.ToUpper();
			bool flag = text.IndexOf("SELECT ") >= 0 || text.IndexOf(" AND ") >= 0 || text.IndexOf(" OR ") >= 0 || text.IndexOf("EXEC ") >= 0 || text.IndexOf("CHAR(") >= 0;
			bool result;
			if (flag)
			{
				result = true;
			}
			else
			{
				text.Replace("'", "＇").Replace(";", "；");
				result = false;
			}
			return result;
		}

		// Token: 0x06000012 RID: 18 RVA: 0x00002AA8 File Offset: 0x00001AA8
		public static string GetImgSrc(string HtmlCode, string imgHttp)
		{
			string text = "";
			string pattern = "<img.+?>";
			foreach (object obj in Regex.Matches(HtmlCode.ToLower(), pattern))
			{
				Match match = (Match)obj;
				text = text + CHtml.GetImg(match.Value.ToLower().Trim(), imgHttp) + "|";
			}
			return text;
		}

		// Token: 0x06000013 RID: 19 RVA: 0x00002B40 File Offset: 0x00001B40
		public static string GetImg(string ImgString, string imgHttp)
		{
			string text = "";
			string pattern = "src=.+\\.(bmp|jpg|gif|png|)";
			foreach (object obj in Regex.Matches(ImgString.ToLower(), pattern))
			{
				Match match = (Match)obj;
				text += match.Value.ToLower().Trim().Replace("src=", "");
			}
			bool flag = text.IndexOf(".net") != -1 || text.IndexOf(".com") != -1 || text.IndexOf(".org") != -1 || text.IndexOf(".cn") != -1 || text.IndexOf(".cc") != -1 || text.IndexOf(".info") != -1 || text.IndexOf(".biz") != -1 || text.IndexOf(".tv") != -1;
			string result;
			if (flag)
			{
				result = text;
			}
			else
			{
				result = imgHttp + text;
			}
			return result;
		}

		// Token: 0x06000014 RID: 20 RVA: 0x00002C60 File Offset: 0x00001C60
		public static string GetHref(string HtmlCode)
		{
			string text = "";
			string pattern = "(h|H)(r|R)(e|E)(f|F) *= *('|\")?((\\w|\\\\|\\/|\\.|:|-|_)+)[\\S]*";
			foreach (object obj in Regex.Matches(HtmlCode, pattern))
			{
				Match match = (Match)obj;
				text = text + match.Value.ToLower().Replace("href=", "").Trim() + "|";
			}
			return text;
		}

		// Token: 0x06000015 RID: 21 RVA: 0x00002CFC File Offset: 0x00001CFC
		public static string RemoveHTML(string strhtml)
		{
			Regex regex = new Regex("<[^>]+>|</[^>]+>");
			string text = regex.Replace(strhtml, "");
			return text.Trim();
		}

		// Token: 0x06000016 RID: 22 RVA: 0x00002D30 File Offset: 0x00001D30
		public static string RemoveChinese(string strhtml)
		{
			Regex regex = new Regex("[\\u4e00-\\u9fa5]");
			string text = regex.Replace(strhtml, "");
			return text.Trim();
		}

		// Token: 0x06000017 RID: 23 RVA: 0x00002D64 File Offset: 0x00001D64
		public static string RemoveUBB(string strhtml)
		{
			Regex regex = new Regex("\\[[^[\\[\\]]*]");
			string text = regex.Replace(strhtml, "");
			return text.Trim();
		}

		// Token: 0x06000018 RID: 24 RVA: 0x00002D98 File Offset: 0x00001D98
		public static string RemoveUBBHTML(string strhtml)
		{
			return CHtml.RemoveUBB(CHtml.RemoveHTML(strhtml));
		}

		// Token: 0x06000019 RID: 25 RVA: 0x00002DB8 File Offset: 0x00001DB8
		public static Encoding GetEncoding(string strHtml)
		{
			string pattern = "(?i)\\bcharset=(?<charset>[-a-zA-Z_0-9]+)";
			string text = Regex.Match(strHtml, pattern).Groups["charset"].Value;
			bool flag = text.Length <= 0;
			if (flag)
			{
			}
			bool flag2 = text.Length <= 0;
			if (flag2)
			{
			}
			bool flag3 = text.Length <= 0;
			if (flag3)
			{
				text = Encoding.UTF8.BodyName;
			}
			Encoding result;
			try
			{
				result = Encoding.GetEncoding(text);
			}
			catch (Exception)
			{
				result = Encoding.Default;
			}
			return result;
		}

		// Token: 0x0600001A RID: 26 RVA: 0x00002E54 File Offset: 0x00001E54
		public static string GetIEVersion()
		{
			string result;
			using (RegistryKey registryKey = Registry.LocalMachine.OpenSubKey("Software\\Microsoft\\Internet Explorer"))
			{
				string text = registryKey.GetValue("Version").ToString();
				result = text;
			}
			return result;
		}
	}
}
