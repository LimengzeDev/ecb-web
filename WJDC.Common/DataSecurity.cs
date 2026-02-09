using System;
using System.Collections.ObjectModel;
using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;
using System.Web;

namespace WJDC.Common
{
	// Token: 0x02000007 RID: 7
	public class DataSecurity
	{
		// Token: 0x06000004 RID: 4 RVA: 0x000020B6 File Offset: 0x000002B6
		protected DataSecurity()
		{
		}

		// Token: 0x06000005 RID: 5 RVA: 0x000020C4 File Offset: 0x000002C4
		public static string ConvertToJavaScript(string str)
		{
			str = str.Replace("\\", "\\\\");
			str = str.Replace("\n", "\\n");
			str = str.Replace("\r", "\\r");
			str = str.Replace("\"", "\\\"");
			str = str.Replace("'", "\\'");
			return str;
		}

		// Token: 0x06000006 RID: 6 RVA: 0x00002134 File Offset: 0x00000334
		public static bool IsGuid(string strToValidate)
		{
			bool result = false;
			string pattern = "^(\\{){0,1}[0-9a-fA-F]{8}\\-[0-9a-fA-F]{4}\\-[0-9a-fA-F]{4}\\-[0-9a-fA-F]{4}\\-[0-9a-fA-F]{12}(\\}){0,1}$";
			if (strToValidate != null && !strToValidate.Equals(""))
			{
				result = Regex.IsMatch(strToValidate, pattern);
			}
			return result;
		}

		// Token: 0x06000007 RID: 7 RVA: 0x00002170 File Offset: 0x00000370
		public static string FilterBadChar(string strchar, string strchars)
		{
			string text = string.Empty;
			string result;
			if (string.IsNullOrEmpty(strchar))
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

		// Token: 0x06000008 RID: 8 RVA: 0x000021F8 File Offset: 0x000003F8
		public static string FilterBadChar(string strchar)
		{
			string input = string.Empty;
			string result;
			if (string.IsNullOrEmpty(strchar))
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

		// Token: 0x06000009 RID: 9 RVA: 0x0000234C File Offset: 0x0000054C
		public static string FilteSQLStrAll(string strchar)
		{
			if (strchar != null && strchar != "")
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

		// Token: 0x0600000A RID: 10 RVA: 0x00002554 File Offset: 0x00000754
		public static string FilteSQLStr(string strchar)
		{
			if (strchar != null && strchar != "")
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

		// Token: 0x0600000B RID: 11 RVA: 0x000026A4 File Offset: 0x000008A4
		public static string FilterSqlKeyword(string strchar)
		{
			bool flag = false;
			string result;
			if (string.IsNullOrEmpty(strchar))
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
					if (strchar.Contains(array[i] + " ") || strchar.Contains(" " + array[i] + " ") || strchar.Contains(" " + array[i]))
					{
						strchar = strchar.Replace(array[i], string.Empty);
						flag = true;
					}
				}
				if (flag)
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

		// Token: 0x0600000C RID: 12 RVA: 0x00002848 File Offset: 0x00000A48
		public static string GetArrayValue(int index, string[] field)
		{
			string result;
			if (field != null && index >= 0 && index < field.Length)
			{
				result = field[index];
			}
			else
			{
				result = string.Empty;
			}
			return result;
		}

		// Token: 0x0600000D RID: 13 RVA: 0x00002884 File Offset: 0x00000A84
		public static string GetArrayValue(int index, Collection<string> field)
		{
			string result;
			if (index >= 0 && index < field.Count)
			{
				result = field[index];
			}
			else
			{
				result = string.Empty;
			}
			return result;
		}

		// Token: 0x0600000E RID: 14 RVA: 0x000028C0 File Offset: 0x00000AC0
		public static string HtmlDecode(object value)
		{
			string result;
			if (value == null)
			{
				result = null;
			}
			else
			{
				result = DataSecurity.HtmlDecode(value.ToString());
			}
			return result;
		}

		// Token: 0x0600000F RID: 15 RVA: 0x000028F0 File Offset: 0x00000AF0
		public static string HtmlDecode(string value)
		{
			if (!string.IsNullOrEmpty(value))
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

		// Token: 0x06000010 RID: 16 RVA: 0x000029A4 File Offset: 0x00000BA4
		public static string HtmlEncode(object value)
		{
			string result;
			if (value == null)
			{
				result = null;
			}
			else
			{
				result = DataSecurity.HtmlEncode(value.ToString());
			}
			return result;
		}

		// Token: 0x06000011 RID: 17 RVA: 0x000029D4 File Offset: 0x00000BD4
		public static string HtmlEncode(string str)
		{
			if (!string.IsNullOrEmpty(str))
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

		// Token: 0x06000012 RID: 18 RVA: 0x00002A74 File Offset: 0x00000C74
		public static string MakeFileRndName()
		{
			return DateTime.Now.ToString("yyyyMMddHHmmss", CultureInfo.CurrentCulture) + DataSecurity.MakeRandomString("0123456789", 4);
		}

		// Token: 0x06000013 RID: 19 RVA: 0x00002AB0 File Offset: 0x00000CB0
		public static string MakeFolderName()
		{
			return DateTime.Now.ToString("yyyyMM", CultureInfo.CurrentCulture);
		}

		// Token: 0x06000014 RID: 20 RVA: 0x00002ADC File Offset: 0x00000CDC
		public static string MakeRandomString(int pwdlen)
		{
			return DataSecurity.MakeRandomString("abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789_*", pwdlen);
		}

		// Token: 0x06000015 RID: 21 RVA: 0x00002AFC File Offset: 0x00000CFC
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

		// Token: 0x06000016 RID: 22 RVA: 0x00002B54 File Offset: 0x00000D54
		public static string PELabelDecode(string value)
		{
			if (!string.IsNullOrEmpty(value))
			{
				value = value.Replace("ζ#123;", "{");
				value = value.Replace("ζ#125;", "}");
			}
			return value;
		}

		// Token: 0x06000017 RID: 23 RVA: 0x00002B98 File Offset: 0x00000D98
		public static string PELabelEncode(string value)
		{
			if (!string.IsNullOrEmpty(value))
			{
				value = value.Replace("{", "ζ#123;");
				value = value.Replace("}", "ζ#125;");
				value = value.Replace("ζ#123;PE.SiteConfig.uploaddir/ζ#125;", "{PE.SiteConfig.uploaddir/}");
				value = value.Replace("ζ#123;PE.SiteConfig.ApplicationPath/ζ#125;", "{PE.SiteConfig.ApplicationPath/}");
			}
			return value;
		}

		// Token: 0x06000018 RID: 24 RVA: 0x00002C00 File Offset: 0x00000E00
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

		// Token: 0x06000019 RID: 25 RVA: 0x00002C4C File Offset: 0x00000E4C
		public static string UrlEncode(object value)
		{
			string result;
			if (value == null)
			{
				result = null;
			}
			else
			{
				result = DataSecurity.UrlEncode(value.ToString());
			}
			return result;
		}

		// Token: 0x0600001A RID: 26 RVA: 0x00002C7C File Offset: 0x00000E7C
		public static string UrlEncode(string weburl)
		{
			string result;
			if (string.IsNullOrEmpty(weburl))
			{
				result = null;
			}
			else
			{
				result = Regex.Replace(weburl, "[^a-zA-Z0-9,-_\\.]+", new MatchEvaluator(DataSecurity.UrlEncodeMatch));
			}
			return result;
		}

		// Token: 0x0600001B RID: 27 RVA: 0x00002CB8 File Offset: 0x00000EB8
		public static string UrlEncode(string weburl, bool systemEncode)
		{
			string result;
			if (string.IsNullOrEmpty(weburl))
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

		// Token: 0x0600001C RID: 28 RVA: 0x00002CF4 File Offset: 0x00000EF4
		private static string UrlEncodeMatch(Match match)
		{
			string text = match.ToString();
			string result;
			if (text.Length < 1)
			{
				result = text;
			}
			else
			{
				StringBuilder stringBuilder = new StringBuilder();
				foreach (char c in text)
				{
					if (c > '\u007f')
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

		// Token: 0x0600001D RID: 29 RVA: 0x00002D94 File Offset: 0x00000F94
		public static string XmlEncode(string str)
		{
			if (!string.IsNullOrEmpty(str))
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
