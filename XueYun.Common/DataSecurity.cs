using System;
using System.Collections.ObjectModel;
using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;
using System.Web;

namespace XueYun.Common
{
	// Token: 0x02000016 RID: 22
	public class DataSecurity
	{
		// Token: 0x06000028 RID: 40 RVA: 0x0000281F File Offset: 0x00000A1F
		protected DataSecurity()
		{
		}

		// Token: 0x06000029 RID: 41 RVA: 0x0000282C File Offset: 0x00000A2C
		public static string ConvertToJavaScript(string str)
		{
			str = str.Replace("\\", "\\\\");
			str = str.Replace("\n", "\\n");
			str = str.Replace("\r", "\\r");
			str = str.Replace("\"", "\\\"");
			str = str.Replace("'", "\\'");
			return str;
		}

		// Token: 0x0600002A RID: 42 RVA: 0x0000289C File Offset: 0x00000A9C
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

		// Token: 0x0600002B RID: 43 RVA: 0x000028D8 File Offset: 0x00000AD8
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

		// Token: 0x0600002C RID: 44 RVA: 0x00002960 File Offset: 0x00000B60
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

		// Token: 0x0600002D RID: 45 RVA: 0x00002AB4 File Offset: 0x00000CB4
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

		// Token: 0x0600002E RID: 46 RVA: 0x00002CBC File Offset: 0x00000EBC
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

		// Token: 0x0600002F RID: 47 RVA: 0x00002E0C File Offset: 0x0000100C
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

		// Token: 0x06000030 RID: 48 RVA: 0x00002FB0 File Offset: 0x000011B0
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

		// Token: 0x06000031 RID: 49 RVA: 0x00002FEC File Offset: 0x000011EC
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

		// Token: 0x06000032 RID: 50 RVA: 0x00003028 File Offset: 0x00001228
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

		// Token: 0x06000033 RID: 51 RVA: 0x00003058 File Offset: 0x00001258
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

		// Token: 0x06000034 RID: 52 RVA: 0x0000310C File Offset: 0x0000130C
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

		// Token: 0x06000035 RID: 53 RVA: 0x0000313C File Offset: 0x0000133C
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

		// Token: 0x06000036 RID: 54 RVA: 0x000031DC File Offset: 0x000013DC
		public static string MakeFileRndName()
		{
			return DateTime.Now.ToString("yyyyMMddHHmmss", CultureInfo.CurrentCulture) + DataSecurity.MakeRandomString("0123456789", 4);
		}

		// Token: 0x06000037 RID: 55 RVA: 0x00003218 File Offset: 0x00001418
		public static string MakeFolderName()
		{
			return DateTime.Now.ToString("yyyyMM", CultureInfo.CurrentCulture);
		}

		// Token: 0x06000038 RID: 56 RVA: 0x00003244 File Offset: 0x00001444
		public static string MakeRandomString(int pwdlen)
		{
			return DataSecurity.MakeRandomString("abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789_*", pwdlen);
		}

		// Token: 0x06000039 RID: 57 RVA: 0x00003264 File Offset: 0x00001464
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

		// Token: 0x0600003A RID: 58 RVA: 0x000032BC File Offset: 0x000014BC
		public static string PELabelDecode(string value)
		{
			if (!string.IsNullOrEmpty(value))
			{
				value = value.Replace("ζ#123;", "{");
				value = value.Replace("ζ#125;", "}");
			}
			return value;
		}

		// Token: 0x0600003B RID: 59 RVA: 0x00003300 File Offset: 0x00001500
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

		// Token: 0x0600003C RID: 60 RVA: 0x00003368 File Offset: 0x00001568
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

		// Token: 0x0600003D RID: 61 RVA: 0x000033B4 File Offset: 0x000015B4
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

		// Token: 0x0600003E RID: 62 RVA: 0x000033E4 File Offset: 0x000015E4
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

		// Token: 0x0600003F RID: 63 RVA: 0x00003420 File Offset: 0x00001620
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

		// Token: 0x06000040 RID: 64 RVA: 0x0000345C File Offset: 0x0000165C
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

		// Token: 0x06000041 RID: 65 RVA: 0x000034FC File Offset: 0x000016FC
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
