using System;
using System.Collections.ObjectModel;
using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;
using System.Web;

namespace YunEdu.Common
{
	// Token: 0x0200001E RID: 30
	public class DataSecurity
	{
		// Token: 0x060000D1 RID: 209 RVA: 0x0000A3DD File Offset: 0x000093DD
		protected DataSecurity()
		{
		}

		// Token: 0x060000D2 RID: 210 RVA: 0x0000A7BC File Offset: 0x000097BC
		public static string ConvertToJavaScript(string str)
		{
			str = str.Replace("\\", "\\\\");
			str = str.Replace("\n", "\\n");
			str = str.Replace("\r", "\\r");
			str = str.Replace("\"", "\\\"");
			str = str.Replace("'", "\\'");
			return str;
		}

		// Token: 0x060000D3 RID: 211 RVA: 0x0000A82C File Offset: 0x0000982C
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

		// Token: 0x060000D4 RID: 212 RVA: 0x0000A86C File Offset: 0x0000986C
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

		// Token: 0x060000D5 RID: 213 RVA: 0x0000A8EC File Offset: 0x000098EC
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

		// Token: 0x060000D6 RID: 214 RVA: 0x0000AA24 File Offset: 0x00009A24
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

		// Token: 0x060000D7 RID: 215 RVA: 0x0000AC28 File Offset: 0x00009C28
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

		// Token: 0x060000D8 RID: 216 RVA: 0x0000AD74 File Offset: 0x00009D74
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

		// Token: 0x060000D9 RID: 217 RVA: 0x0000AEFC File Offset: 0x00009EFC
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

		// Token: 0x060000DA RID: 218 RVA: 0x0000AF34 File Offset: 0x00009F34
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

		// Token: 0x060000DB RID: 219 RVA: 0x0000AF6C File Offset: 0x00009F6C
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

		// Token: 0x060000DC RID: 220 RVA: 0x0000AF98 File Offset: 0x00009F98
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

		// Token: 0x060000DD RID: 221 RVA: 0x0000B050 File Offset: 0x0000A050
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

		// Token: 0x060000DE RID: 222 RVA: 0x0000B07C File Offset: 0x0000A07C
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

		// Token: 0x060000DF RID: 223 RVA: 0x0000B120 File Offset: 0x0000A120
		public static string MakeFileRndName()
		{
			return DateTime.Now.ToString("yyyyMMddHHmmss", CultureInfo.CurrentCulture) + DataSecurity.MakeRandomString("0123456789", 4);
		}

		// Token: 0x060000E0 RID: 224 RVA: 0x0000B15C File Offset: 0x0000A15C
		public static string MakeFolderName()
		{
			return DateTime.Now.ToString("yyyyMM", CultureInfo.CurrentCulture);
		}

		// Token: 0x060000E1 RID: 225 RVA: 0x0000B188 File Offset: 0x0000A188
		public static string MakeRandomString(int pwdlen)
		{
			return DataSecurity.MakeRandomString("abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789_*", pwdlen);
		}

		// Token: 0x060000E2 RID: 226 RVA: 0x0000B1A8 File Offset: 0x0000A1A8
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

		// Token: 0x060000E3 RID: 227 RVA: 0x0000B200 File Offset: 0x0000A200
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

		// Token: 0x060000E4 RID: 228 RVA: 0x0000B248 File Offset: 0x0000A248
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

		// Token: 0x060000E5 RID: 229 RVA: 0x0000B2B4 File Offset: 0x0000A2B4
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

		// Token: 0x060000E6 RID: 230 RVA: 0x0000B300 File Offset: 0x0000A300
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

		// Token: 0x060000E7 RID: 231 RVA: 0x0000B32C File Offset: 0x0000A32C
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

		// Token: 0x060000E8 RID: 232 RVA: 0x0000B364 File Offset: 0x0000A364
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

		// Token: 0x060000E9 RID: 233 RVA: 0x0000B39C File Offset: 0x0000A39C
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

		// Token: 0x060000EA RID: 234 RVA: 0x0000B434 File Offset: 0x0000A434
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
