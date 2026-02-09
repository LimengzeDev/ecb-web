using System;
using System.Collections.ObjectModel;
using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;
using System.Web;

namespace ECB.API.Common
{
	// Token: 0x0200001A RID: 26
	public class DataSecurity
	{
		// Token: 0x060000EB RID: 235 RVA: 0x00006F49 File Offset: 0x00005149
		protected DataSecurity()
		{
		}

		// Token: 0x060000EC RID: 236 RVA: 0x00007328 File Offset: 0x00005528
		public static string ConvertToJavaScript(string str)
		{
			str = str.Replace("\\", "\\\\");
			str = str.Replace("\n", "\\n");
			str = str.Replace("\r", "\\r");
			str = str.Replace("\"", "\\\"");
			str = str.Replace("'", "\\'");
			return str;
		}

		// Token: 0x060000ED RID: 237 RVA: 0x00007398 File Offset: 0x00005598
		public static bool IsGuid(string strToValidate)
		{
			bool result = false;
			string pattern = "^(\\{){0,1}[0-9a-fA-F]{8}\\-[0-9a-fA-F]{4}\\-[0-9a-fA-F]{4}\\-[0-9a-fA-F]{4}\\-[0-9a-fA-F]{12}(\\}){0,1}$";
			bool flag = strToValidate != null && !strToValidate.Equals("");
			if (flag)
			{
				result = Regex.IsMatch(strToValidate, pattern);
			}
			return result;
		}

		// Token: 0x060000EE RID: 238 RVA: 0x000073D8 File Offset: 0x000055D8
		public static string FilterBadChar(string strchar, string strchars)
		{
			string text = string.Empty;
			bool flag = string.IsNullOrEmpty(strchar);
			string result;
			if (flag)
			{
				result = string.Empty;
			}
			else
			{
				string[] array = strchars.Split(new char[]
				{
					'§'
				});
				StringBuilder stringBuilder = new StringBuilder(strchar);
				for (int i = 0; i < array.Length; i++)
				{
					text = stringBuilder.Replace(array[i], string.Empty).ToString();
				}
				result = text;
			}
			return result;
		}

		// Token: 0x060000EF RID: 239 RVA: 0x00007458 File Offset: 0x00005658
		public static string FilterBadChar(string strchar)
		{
			string input = string.Empty;
			bool flag = string.IsNullOrEmpty(strchar);
			string result;
			if (flag)
			{
				result = string.Empty;
			}
			else
			{
				string[] array = new string[]
				{
					"+",
					"'",
					"%",
					"^",
					"&",
					"?",
					"(",
					")",
					"<",
					">",
					"[",
					"]",
					"{",
					"}",
					"/",
					"\"",
					";",
					":",
					"Chr(34)",
					"Chr(0)",
					"--"
				};
				StringBuilder stringBuilder = new StringBuilder(strchar);
				for (int i = 0; i < array.Length; i++)
				{
					input = stringBuilder.Replace(array[i], string.Empty).ToString();
				}
				result = Regex.Replace(input, "@+", "@");
			}
			return result;
		}

		// Token: 0x060000F0 RID: 240 RVA: 0x00007590 File Offset: 0x00005790
		public static string FilteSQLStrAll(string strchar)
		{
			bool flag = strchar != null && strchar != "";
			if (flag)
			{
				strchar = strchar.Replace("\r\n", "");
				strchar = strchar.Replace("'", "''");
				strchar = strchar.Replace("(", "（");
				strchar = strchar.Replace(")", "）");
				strchar = Regex.Replace(strchar, "<script[^>]*?>.*?</script>", "", RegexOptions.IgnoreCase);
				strchar = Regex.Replace(strchar, "select ", "", RegexOptions.IgnoreCase);
				strchar = Regex.Replace(strchar, "insert ", "", RegexOptions.IgnoreCase);
				strchar = Regex.Replace(strchar, "delete from ", "", RegexOptions.IgnoreCase);
				strchar = Regex.Replace(strchar, "count''", "", RegexOptions.IgnoreCase);
				strchar = Regex.Replace(strchar, "drop table ", "", RegexOptions.IgnoreCase);
				strchar = Regex.Replace(strchar, "truncate ", "", RegexOptions.IgnoreCase);
				strchar = Regex.Replace(strchar, " asc", "", RegexOptions.IgnoreCase);
				strchar = Regex.Replace(strchar, "mid ", "", RegexOptions.IgnoreCase);
				strchar = Regex.Replace(strchar, "char ", "", RegexOptions.IgnoreCase);
				strchar = Regex.Replace(strchar, "xp_cmdshell ", "", RegexOptions.IgnoreCase);
				strchar = Regex.Replace(strchar, "exec master ", "", RegexOptions.IgnoreCase);
				strchar = Regex.Replace(strchar, "net localgroup administrators", "", RegexOptions.IgnoreCase);
				strchar = Regex.Replace(strchar, " and ", "", RegexOptions.IgnoreCase);
				strchar = Regex.Replace(strchar, "net user ", "", RegexOptions.IgnoreCase);
				strchar = Regex.Replace(strchar, " or ", "", RegexOptions.IgnoreCase);
				strchar = Regex.Replace(strchar, " net ", "", RegexOptions.IgnoreCase);
				strchar = Regex.Replace(strchar, "--", "", RegexOptions.IgnoreCase);
				strchar = Regex.Replace(strchar, "delete ", "", RegexOptions.IgnoreCase);
				strchar = Regex.Replace(strchar, "drop ", "", RegexOptions.IgnoreCase);
				strchar = Regex.Replace(strchar, "script ", "", RegexOptions.IgnoreCase);
			}
			return strchar;
		}

		// Token: 0x060000F1 RID: 241 RVA: 0x00007794 File Offset: 0x00005994
		public static string FilteSQLStr(string strchar)
		{
			bool flag = strchar != null && strchar != "";
			if (flag)
			{
				strchar = Regex.Replace(strchar, "select ", "", RegexOptions.IgnoreCase);
				strchar = Regex.Replace(strchar, "insert ", "", RegexOptions.IgnoreCase);
				strchar = Regex.Replace(strchar, "delete from ", "", RegexOptions.IgnoreCase);
				strchar = Regex.Replace(strchar, "drop table ", "", RegexOptions.IgnoreCase);
				strchar = Regex.Replace(strchar, "truncate ", "", RegexOptions.IgnoreCase);
				strchar = Regex.Replace(strchar, "mid ", "", RegexOptions.IgnoreCase);
				strchar = Regex.Replace(strchar, "xp_cmdshell ", "", RegexOptions.IgnoreCase);
				strchar = Regex.Replace(strchar, "exec master ", "", RegexOptions.IgnoreCase);
				strchar = Regex.Replace(strchar, "net localgroup administrators", "", RegexOptions.IgnoreCase);
				strchar = Regex.Replace(strchar, "net user", "", RegexOptions.IgnoreCase);
				strchar = Regex.Replace(strchar, "net ", "", RegexOptions.IgnoreCase);
				strchar = Regex.Replace(strchar, "--", "", RegexOptions.IgnoreCase);
				strchar = Regex.Replace(strchar, "delete ", "", RegexOptions.IgnoreCase);
				strchar = Regex.Replace(strchar, "drop ", "", RegexOptions.IgnoreCase);
				strchar = Regex.Replace(strchar, "script ", "", RegexOptions.IgnoreCase);
			}
			return strchar;
		}

		// Token: 0x060000F2 RID: 242 RVA: 0x000078E0 File Offset: 0x00005AE0
		public static string FilterSqlKeyword(string strchar)
		{
			bool flag = false;
			bool flag2 = string.IsNullOrEmpty(strchar);
			string result;
			if (flag2)
			{
				result = string.Empty;
			}
			else
			{
				strchar = strchar.ToUpperInvariant();
				string[] array = new string[]
				{
					"UPDATE",
					"INSERT",
					"DELETE",
					"DECLARE",
					"@",
					"EXEC",
					"DBCC",
					"ALTER",
					"DROP",
					"CREATE",
					"BACKUP",
					"IF",
					"ELSE",
					"END",
					"ADD",
					"SET",
					"OPEN",
					"CLOSE",
					"BEGIN",
					"RETUN",
					"EXISTS",
					"KILL"
				};
				for (int i = 0; i < array.Length; i++)
				{
					bool flag3 = strchar.Contains(array[i] + " ") || strchar.Contains(" " + array[i] + " ") || strchar.Contains(" " + array[i]);
					if (flag3)
					{
						strchar = strchar.Replace(array[i], string.Empty);
						flag = true;
					}
				}
				bool flag4 = flag;
				if (flag4)
				{
					result = DataSecurity.FilterSqlKeyword(strchar);
				}
				else
				{
					result = strchar;
				}
			}
			return result;
		}

		// Token: 0x060000F3 RID: 243 RVA: 0x00007A68 File Offset: 0x00005C68
		public static string GetArrayValue(int index, string[] field)
		{
			bool flag = field != null && index >= 0 && index < field.Length;
			string result;
			if (flag)
			{
				result = field[index];
			}
			else
			{
				result = string.Empty;
			}
			return result;
		}

		// Token: 0x060000F4 RID: 244 RVA: 0x00007AA0 File Offset: 0x00005CA0
		public static string GetArrayValue(int index, Collection<string> field)
		{
			bool flag = index >= 0 && index < field.Count;
			string result;
			if (flag)
			{
				result = field[index];
			}
			else
			{
				result = string.Empty;
			}
			return result;
		}

		// Token: 0x060000F5 RID: 245 RVA: 0x00007AD8 File Offset: 0x00005CD8
		public static string HtmlDecode(object value)
		{
			bool flag = value == null;
			string result;
			if (flag)
			{
				result = null;
			}
			else
			{
				result = DataSecurity.HtmlDecode(value.ToString());
			}
			return result;
		}

		// Token: 0x060000F6 RID: 246 RVA: 0x00007B04 File Offset: 0x00005D04
		public static string HtmlDecode(string value)
		{
			bool flag = !string.IsNullOrEmpty(value);
			if (flag)
			{
				value = value.Replace("<br>", "\n");
				value = value.Replace("<br/>", "\n");
				value = value.Replace("<br />", "\n");
				value = value.Replace("&gt;", ">");
				value = value.Replace("&lt;", "<");
				value = value.Replace("&nbsp;", " ");
				value = value.Replace("&#39;", "'");
				value = value.Replace("&quot;", "\"");
			}
			return value;
		}

		// Token: 0x060000F7 RID: 247 RVA: 0x00007BBC File Offset: 0x00005DBC
		public static string HtmlEncode(object value)
		{
			bool flag = value == null;
			string result;
			if (flag)
			{
				result = null;
			}
			else
			{
				result = DataSecurity.HtmlEncode(value.ToString());
			}
			return result;
		}

		// Token: 0x060000F8 RID: 248 RVA: 0x00007BE8 File Offset: 0x00005DE8
		public static string HtmlEncode(string str)
		{
			bool flag = !string.IsNullOrEmpty(str);
			if (flag)
			{
				str = str.Replace("<", "&lt;");
				str = str.Replace(">", "&gt;");
				str = str.Replace(" ", "&nbsp;");
				str = str.Replace("'", "&#39;");
				str = str.Replace("\"", "&quot;");
				str = str.Replace("\r\n", "<br />");
				str = str.Replace("\n", "<br />");
			}
			return str;
		}

		// Token: 0x060000F9 RID: 249 RVA: 0x00007C8C File Offset: 0x00005E8C
		public static string MakeFileRndName()
		{
			return DateTime.Now.ToString("yyyyMMddHHmmss", CultureInfo.CurrentCulture) + DataSecurity.MakeRandomString("0123456789", 4);
		}

		// Token: 0x060000FA RID: 250 RVA: 0x00007CC8 File Offset: 0x00005EC8
		public static string MakeFolderName()
		{
			return DateTime.Now.ToString("yyyyMM", CultureInfo.CurrentCulture);
		}

		// Token: 0x060000FB RID: 251 RVA: 0x00007CF4 File Offset: 0x00005EF4
		public static string MakeRandomString(int pwdlen)
		{
			return DataSecurity.MakeRandomString("abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789_*", pwdlen);
		}

		// Token: 0x060000FC RID: 252 RVA: 0x00007D14 File Offset: 0x00005F14
		public static string MakeRandomString(string pwdchars, int pwdlen)
		{
			StringBuilder stringBuilder = new StringBuilder();
			Random random = new Random();
			for (int i = 0; i < pwdlen; i++)
			{
				int index = random.Next(pwdchars.Length);
				stringBuilder.Append(pwdchars[index]);
			}
			return stringBuilder.ToString();
		}

		// Token: 0x060000FD RID: 253 RVA: 0x00007D6C File Offset: 0x00005F6C
		public static string PELabelDecode(string value)
		{
			bool flag = !string.IsNullOrEmpty(value);
			if (flag)
			{
				value = value.Replace("ζ#123;", "{");
				value = value.Replace("ζ#125;", "}");
			}
			return value;
		}

		// Token: 0x060000FE RID: 254 RVA: 0x00007DB4 File Offset: 0x00005FB4
		public static string PELabelEncode(string value)
		{
			bool flag = !string.IsNullOrEmpty(value);
			if (flag)
			{
				value = value.Replace("{", "ζ#123;");
				value = value.Replace("}", "ζ#125;");
				value = value.Replace("ζ#123;PE.SiteConfig.uploaddir/ζ#125;", "{PE.SiteConfig.uploaddir/}");
				value = value.Replace("ζ#123;PE.SiteConfig.ApplicationPath/ζ#125;", "{PE.SiteConfig.ApplicationPath/}");
			}
			return value;
		}

		// Token: 0x060000FF RID: 255 RVA: 0x00007E20 File Offset: 0x00006020
		public static string RandomNum(int intlong)
		{
			Random random = new Random();
			StringBuilder stringBuilder = new StringBuilder(string.Empty);
			for (int i = 0; i < intlong; i++)
			{
				stringBuilder.Append(random.Next(10));
			}
			return stringBuilder.ToString();
		}

		// Token: 0x06000100 RID: 256 RVA: 0x00007E6C File Offset: 0x0000606C
		public static string UrlEncode(object value)
		{
			bool flag = value == null;
			string result;
			if (flag)
			{
				result = null;
			}
			else
			{
				result = DataSecurity.UrlEncode(value.ToString());
			}
			return result;
		}

		// Token: 0x06000101 RID: 257 RVA: 0x00007E98 File Offset: 0x00006098
		public static string UrlEncode(string weburl)
		{
			bool flag = string.IsNullOrEmpty(weburl);
			string result;
			if (flag)
			{
				result = null;
			}
			else
			{
				result = Regex.Replace(weburl, "[^a-zA-Z0-9,-_\\.]+", new MatchEvaluator(DataSecurity.UrlEncodeMatch));
			}
			return result;
		}

		// Token: 0x06000102 RID: 258 RVA: 0x00007ED0 File Offset: 0x000060D0
		public static string UrlEncode(string weburl, bool systemEncode)
		{
			bool flag = string.IsNullOrEmpty(weburl);
			string result;
			if (flag)
			{
				result = null;
			}
			else if (systemEncode)
			{
				result = HttpUtility.UrlEncode(weburl);
			}
			else
			{
				result = DataSecurity.UrlEncode(weburl);
			}
			return result;
		}

		// Token: 0x06000103 RID: 259 RVA: 0x00007F08 File Offset: 0x00006108
		private static string UrlEncodeMatch(Match match)
		{
			string text = match.ToString();
			bool flag = text.Length < 1;
			string result;
			if (flag)
			{
				result = text;
			}
			else
			{
				StringBuilder stringBuilder = new StringBuilder();
				foreach (char c in text)
				{
					bool flag2 = c > '\u007f';
					if (flag2)
					{
						stringBuilder.AppendFormat("%u{0:X4}", (int)c);
					}
					else
					{
						stringBuilder.AppendFormat("%{0:X2}", (int)c);
					}
				}
				result = stringBuilder.ToString();
			}
			return result;
		}

		// Token: 0x06000104 RID: 260 RVA: 0x00007FA0 File Offset: 0x000061A0
		public static string XmlEncode(string str)
		{
			bool flag = !string.IsNullOrEmpty(str);
			if (flag)
			{
				str = str.Replace("&", "&amp;");
				str = str.Replace("<", "&lt;");
				str = str.Replace(">", "&gt;");
				str = str.Replace("'", "&apos;");
				str = str.Replace("\"", "&quot;");
			}
			return str;
		}
	}
}
