using System;
using System.Collections.ObjectModel;
using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.UI.WebControls;

namespace OA.Common
{
	// Token: 0x0200001A RID: 26
	public class DataSecurity
	{
		// Token: 0x0600003B RID: 59 RVA: 0x00002D72 File Offset: 0x00000F72
		protected DataSecurity()
		{
		}

		// Token: 0x0600003C RID: 60 RVA: 0x00002D7C File Offset: 0x00000F7C
		public static string ConvertToJavaScript(string str)
		{
			str = str.Replace("\\", "\\\\");
			str = str.Replace("\n", "\\n");
			str = str.Replace("\r", "\\r");
			str = str.Replace("\"", "\\\"");
			str = str.Replace("'", "\\'");
			return str;
		}

		// Token: 0x0600003D RID: 61 RVA: 0x00002DE4 File Offset: 0x00000FE4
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

		// Token: 0x0600003E RID: 62 RVA: 0x00002E14 File Offset: 0x00001014
		public static string ParseToBanJiao(string str)
		{
			str = str.Replace("１", "1");
			str = str.Replace("２", "2");
			str = str.Replace("３", "3");
			str = str.Replace("４", "4");
			str = str.Replace("５", "5");
			str = str.Replace("６", "6");
			str = str.Replace("７", "7");
			str = str.Replace("８", "8");
			str = str.Replace("９", "9");
			str = str.Replace("０", "0");
			return str;
		}

		// Token: 0x0600003F RID: 63 RVA: 0x00002ED8 File Offset: 0x000010D8
		public static string FilterBadChar(string strchar, string strchars)
		{
			string result = string.Empty;
			if (string.IsNullOrEmpty(strchar))
			{
				return string.Empty;
			}
			string[] array = strchars.Split(new char[]
			{
				'§'
			});
			StringBuilder stringBuilder = new StringBuilder(strchar);
			for (int i = 0; i < array.Length; i++)
			{
				result = stringBuilder.Replace(array[i], string.Empty).ToString();
			}
			return result;
		}

		// Token: 0x06000040 RID: 64 RVA: 0x00002F44 File Offset: 0x00001144
		public static string FilterBadChar(string strchar)
		{
			string input = string.Empty;
			if (string.IsNullOrEmpty(strchar))
			{
				return string.Empty;
			}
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
			return Regex.Replace(input, "@+", "@");
		}

		// Token: 0x06000041 RID: 65 RVA: 0x0000307C File Offset: 0x0000127C
		public static string FilterSqlKeyword(string strchar)
		{
			bool flag = false;
			if (string.IsNullOrEmpty(strchar))
			{
				return string.Empty;
			}
			string result = strchar;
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
				return DataSecurity.FilterSqlKeyword(strchar);
			}
			return result;
		}

		// Token: 0x06000042 RID: 66 RVA: 0x000031F1 File Offset: 0x000013F1
		public static string GetArrayValue(int index, string[] field)
		{
			if (field != null && index >= 0 && index < field.Length)
			{
				return field[index];
			}
			return string.Empty;
		}

		// Token: 0x06000043 RID: 67 RVA: 0x00003209 File Offset: 0x00001409
		public static string GetArrayValue(int index, Collection<string> field)
		{
			if (index >= 0 && index < field.Count)
			{
				return field[index];
			}
			return string.Empty;
		}

		// Token: 0x06000044 RID: 68 RVA: 0x00003225 File Offset: 0x00001425
		public static string HtmlDecode(object value)
		{
			if (value == null)
			{
				return null;
			}
			return DataSecurity.HtmlDecode(value.ToString());
		}

		// Token: 0x06000045 RID: 69 RVA: 0x00003238 File Offset: 0x00001438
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

		// Token: 0x06000046 RID: 70 RVA: 0x000032E4 File Offset: 0x000014E4
		public static string MakeFileRndName()
		{
			return DateTime.Now.ToString("yyyyMMddHHmmss", CultureInfo.CurrentCulture) + DataSecurity.MakeRandomString("0123456789", 4);
		}

		// Token: 0x06000047 RID: 71 RVA: 0x00003318 File Offset: 0x00001518
		public static string MakeFolderName()
		{
			return DateTime.Now.ToString("yyyyMM", CultureInfo.CurrentCulture);
		}

		// Token: 0x06000048 RID: 72 RVA: 0x0000333C File Offset: 0x0000153C
		public static string MakeRandomString(int pwdlen)
		{
			return DataSecurity.MakeRandomString("abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789_*", pwdlen);
		}

		// Token: 0x06000049 RID: 73 RVA: 0x0000334C File Offset: 0x0000154C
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

		// Token: 0x0600004A RID: 74 RVA: 0x00003392 File Offset: 0x00001592
		public static string PELabelDecode(string value)
		{
			if (!string.IsNullOrEmpty(value))
			{
				value = value.Replace("ζ#123;", "{");
				value = value.Replace("ζ#125;", "}");
			}
			return value;
		}

		// Token: 0x0600004B RID: 75 RVA: 0x000033C4 File Offset: 0x000015C4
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

		// Token: 0x0600004C RID: 76 RVA: 0x00003424 File Offset: 0x00001624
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

		// Token: 0x0600004D RID: 77 RVA: 0x00003463 File Offset: 0x00001663
		public static string UrlEncode(object value)
		{
			if (value == null)
			{
				return null;
			}
			return DataSecurity.UrlEncode(value.ToString());
		}

		// Token: 0x0600004E RID: 78 RVA: 0x00003475 File Offset: 0x00001675
		public static string UrlEncode(string weburl)
		{
			if (string.IsNullOrEmpty(weburl))
			{
				return null;
			}
			return Regex.Replace(weburl, "[^a-zA-Z0-9,-_\\.]+", new MatchEvaluator(DataSecurity.UrlEncodeMatch));
		}

		// Token: 0x0600004F RID: 79 RVA: 0x00003498 File Offset: 0x00001698
		public static string UrlEncode(string weburl, bool systemEncode)
		{
			if (string.IsNullOrEmpty(weburl))
			{
				return null;
			}
			if (systemEncode)
			{
				return HttpUtility.UrlEncode(weburl);
			}
			return DataSecurity.UrlEncode(weburl);
		}

		// Token: 0x06000050 RID: 80 RVA: 0x000034B4 File Offset: 0x000016B4
		private static string UrlEncodeMatch(Match match)
		{
			string text = match.ToString();
			if (text.Length < 1)
			{
				return text;
			}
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
			return stringBuilder.ToString();
		}

		// Token: 0x06000051 RID: 81 RVA: 0x0000352C File Offset: 0x0000172C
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

		// Token: 0x06000052 RID: 82 RVA: 0x0000359C File Offset: 0x0000179C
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

		// Token: 0x06000053 RID: 83 RVA: 0x00003798 File Offset: 0x00001998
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

		// Token: 0x06000054 RID: 84 RVA: 0x000038DC File Offset: 0x00001ADC
		public static string FetchInputDigit(HttpRequest req, string inputKey, int maxLen)
		{
			string text = string.Empty;
			if (inputKey != null && inputKey != string.Empty)
			{
				text = req.QueryString[inputKey];
				if (text == null)
				{
					text = req.Form[inputKey];
				}
				if (text != null)
				{
					text = DataSecurity.SqlText(text, maxLen);
					if (!DataSecurity.IsNumber(text))
					{
						text = string.Empty;
					}
				}
			}
			if (text == null)
			{
				text = string.Empty;
			}
			return text;
		}

		// Token: 0x06000055 RID: 85 RVA: 0x00003940 File Offset: 0x00001B40
		public static bool IsNumber(string inputData)
		{
			Match match = DataSecurity.RegNumber.Match(inputData);
			return match.Success;
		}

		// Token: 0x06000056 RID: 86 RVA: 0x0000395F File Offset: 0x00001B5F
		public static bool IsDateTime(string inputData)
		{
			return DataSecurity.RegDateTime1.Match(inputData).Success || DataSecurity.RegDateTime2.Match(inputData).Success || DataSecurity.RegDateTime3.Match(inputData).Success;
		}

		// Token: 0x06000057 RID: 87 RVA: 0x000039A0 File Offset: 0x00001BA0
		public static bool IsNumberSign(string inputData)
		{
			Match match = DataSecurity.RegNumberSign.Match(inputData);
			return match.Success;
		}

		// Token: 0x06000058 RID: 88 RVA: 0x000039C0 File Offset: 0x00001BC0
		public static bool IsDecimal(string inputData)
		{
			Match match = DataSecurity.RegDecimal.Match(inputData);
			return match.Success;
		}

		// Token: 0x06000059 RID: 89 RVA: 0x000039E0 File Offset: 0x00001BE0
		public static bool IsDecimalSign(string inputData)
		{
			Match match = DataSecurity.RegDecimalSign.Match(inputData);
			return match.Success;
		}

		// Token: 0x0600005A RID: 90 RVA: 0x00003A00 File Offset: 0x00001C00
		public static bool IsHasCHZN(string inputData)
		{
			Match match = DataSecurity.RegCHZN.Match(inputData);
			return match.Success;
		}

		// Token: 0x0600005B RID: 91 RVA: 0x00003A20 File Offset: 0x00001C20
		public static bool IsEmail(string inputData)
		{
			Match match = DataSecurity.RegEmail.Match(inputData);
			return match.Success;
		}

		// Token: 0x0600005C RID: 92 RVA: 0x00003A3F File Offset: 0x00001C3F
		public static string SqlText(string sqlInput, int maxLength)
		{
			if (sqlInput != null && sqlInput != string.Empty)
			{
				sqlInput = sqlInput.Trim();
				if (sqlInput.Length > maxLength)
				{
					sqlInput = sqlInput.Substring(0, maxLength);
				}
			}
			return sqlInput;
		}

		// Token: 0x0600005D RID: 93 RVA: 0x00003A6D File Offset: 0x00001C6D
		public static string HtmlEncode(string inputData)
		{
			return HttpUtility.HtmlEncode(inputData);
		}

		// Token: 0x0600005E RID: 94 RVA: 0x00003A75 File Offset: 0x00001C75
		public static void SetLabel(Label lbl, string txtInput)
		{
			lbl.Text = DataSecurity.HtmlEncode(txtInput);
		}

		// Token: 0x0600005F RID: 95 RVA: 0x00003A83 File Offset: 0x00001C83
		public static void SetLabel(Label lbl, object inputObj)
		{
			DataSecurity.SetLabel(lbl, inputObj.ToString());
		}

		// Token: 0x06000060 RID: 96 RVA: 0x00003A94 File Offset: 0x00001C94
		public static string InputText(string inputString, int maxLength)
		{
			StringBuilder stringBuilder = new StringBuilder();
			if (inputString != null && inputString != string.Empty)
			{
				inputString = inputString.Trim();
				if (inputString.Length > maxLength)
				{
					inputString = inputString.Substring(0, maxLength);
				}
				for (int i = 0; i < inputString.Length; i++)
				{
					char c = inputString[i];
					if (c != '"')
					{
						switch (c)
						{
						case '<':
							stringBuilder.Append("&lt;");
							goto IL_97;
						case '>':
							stringBuilder.Append("&gt;");
							goto IL_97;
						}
						stringBuilder.Append(inputString[i]);
					}
					else
					{
						stringBuilder.Append("&quot;");
					}
					IL_97:;
				}
				stringBuilder.Replace("'", " ");
			}
			return stringBuilder.ToString();
		}

		// Token: 0x06000061 RID: 97 RVA: 0x00003B5C File Offset: 0x00001D5C
		public static string Encode(string str)
		{
			str = str.Replace("&", "&amp;");
			str = str.Replace("'", "''");
			str = str.Replace("\"", "&quot;");
			str = str.Replace(" ", "&nbsp;");
			str = str.Replace("<", "&lt;");
			str = str.Replace(">", "&gt;");
			str = str.Replace("\n", "<br>");
			return str;
		}

		// Token: 0x06000062 RID: 98 RVA: 0x00003BE8 File Offset: 0x00001DE8
		public static string Decode(string str)
		{
			str = str.Replace("<br>", "\n");
			str = str.Replace("&gt;", ">");
			str = str.Replace("&lt;", "<");
			str = str.Replace("&nbsp;", " ");
			str = str.Replace("&quot;", "\"");
			return str;
		}

		// Token: 0x06000063 RID: 99 RVA: 0x00003C50 File Offset: 0x00001E50
		public static string RemoveHtmlTag(string strHtml)
		{
			Regex regex = new Regex("<.+?>", RegexOptions.IgnoreCase);
			return regex.Replace(strHtml, "");
		}

		// Token: 0x06000064 RID: 100 RVA: 0x00003C78 File Offset: 0x00001E78
		public static bool IsGuidByError(string strSrc)
		{
			if (string.IsNullOrEmpty(strSrc))
			{
				return false;
			}
			bool result = false;
			try
			{
				new Guid(strSrc);
				result = true;
			}
			catch
			{
			}
			return result;
		}

		// Token: 0x04000074 RID: 116
		private static Regex RegNumber = new Regex("^[0-9]+$");

		// Token: 0x04000075 RID: 117
		private static Regex RegNumberSign = new Regex("^[+-]?[0-9]+$");

		// Token: 0x04000076 RID: 118
		private static Regex RegDecimal = new Regex("^[0-9]+[.]?[0-9]+$");

		// Token: 0x04000077 RID: 119
		private static Regex RegDecimalSign = new Regex("^[+-]?[0-9]+[.]?[0-9]+$");

		// Token: 0x04000078 RID: 120
		private static Regex RegEmail = new Regex("^[\\w-]+@[\\w-]+\\.(com|net|org|edu|mil|tv|biz|info)$");

		// Token: 0x04000079 RID: 121
		private static Regex RegCHZN = new Regex("[一-龥]");

		// Token: 0x0400007A RID: 122
		private static Regex RegDateTime1 = new Regex("[0-9]{4}\\-[0-9]{1,2}\\-[0-9]{1,2} [0-9]{1,2}\\:[0-9]{1,2}\\:[0-9]{1,2}");

		// Token: 0x0400007B RID: 123
		private static Regex RegDateTime2 = new Regex("^((((1[6-9]|[2-9]\\d)\\d{2})-(0?[13578]|1[02])-(0?[1-9]|[12]\\d|3[01]))|(((1[6-9]|[2-9]\\d)\\d{2})-(0?[13456789]|1[012])-(0?[1-9]|[12]\\d|30))|(((1[6-9]|[2-9]\\d)\\d{2})-0?2-(0?[1-9]|1\\d|2[0-8]))|(((1[6-9]|[2-9]\\d)(0[48]|[2468][048]|[13579][26])|((16|[2468][048]|[3579][26])00))-0?2-29-))$");

		// Token: 0x0400007C RID: 124
		private static Regex RegDateTime3 = new Regex("=/^((20|21|22|23|[0-1]\\d)\\:[0-5][0-9])(\\:[0-5][0-9])?$/");
	}
}
