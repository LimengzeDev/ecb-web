using System;
using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using System.Web;
using Microsoft.VisualBasic;

namespace XueYun.Common
{
	// Token: 0x0200002F RID: 47
	public class StringHelper
	{
		// Token: 0x0600012A RID: 298 RVA: 0x0000CBAF File Offset: 0x0000ADAF
		public static void AppendString(StringBuilder sb, string append)
		{
			StringHelper.AppendString(sb, append, ",");
		}

		// Token: 0x0600012B RID: 299 RVA: 0x0000CBC0 File Offset: 0x0000ADC0
		public static void AppendString(StringBuilder sb, string append, string split)
		{
			if (sb.Length == 0)
			{
				sb.Append(append);
			}
			else
			{
				sb.Append(split);
				sb.Append(append);
			}
		}

		// Token: 0x0600012C RID: 300 RVA: 0x0000CBFC File Offset: 0x0000ADFC
		public static string Base64StringDecode(string input)
		{
			byte[] bytes = Convert.FromBase64String(input);
			return Encoding.UTF8.GetString(bytes);
		}

		// Token: 0x0600012D RID: 301 RVA: 0x0000CC20 File Offset: 0x0000AE20
		public static string Base64StringEncode(string input)
		{
			return Convert.ToBase64String(Encoding.UTF8.GetBytes(input));
		}

		// Token: 0x0600012E RID: 302 RVA: 0x0000CC44 File Offset: 0x0000AE44
		public static string CollectionFilter(string conStr, string tagName, int filterType)
		{
			string result;
			switch (filterType)
			{
			case 1:
				result = Regex.Replace(conStr, "<" + tagName + "([^>])*>", string.Empty, RegexOptions.IgnoreCase);
				break;
			case 2:
				result = Regex.Replace(conStr, string.Concat(new string[]
				{
					"<",
					tagName,
					"([^>])*>.*?</",
					tagName,
					"([^>])*>"
				}), string.Empty, RegexOptions.IgnoreCase);
				break;
			case 3:
				result = Regex.Replace(Regex.Replace(conStr, "<" + tagName + "([^>])*>", string.Empty, RegexOptions.IgnoreCase), "</" + tagName + "([^>])*>", string.Empty, RegexOptions.IgnoreCase);
				break;
			default:
				result = conStr;
				break;
			}
			return result;
		}

		// Token: 0x0600012F RID: 303 RVA: 0x0000CD0C File Offset: 0x0000AF0C
		public static string CopyString(string returnStr)
		{
			string result;
			if (returnStr.Contains("－复制"))
			{
				if (returnStr.Contains("－复制("))
				{
					Regex regex = new Regex("^.*[/－]复制[/(](\\d)+[/)]$");
					if (regex.IsMatch(returnStr))
					{
						result = StringHelper.CopyStringNum(returnStr.Remove(returnStr.Length - 1)) + ")";
					}
					else
					{
						result = returnStr + "－复制";
					}
				}
				else
				{
					result = returnStr + "(2)";
				}
			}
			else
			{
				result = returnStr + "－复制";
			}
			return result;
		}

		// Token: 0x06000130 RID: 304 RVA: 0x0000CDA8 File Offset: 0x0000AFA8
		public static string CopyStringNum(string returnStr)
		{
			int num = 0;
			foreach (char c in returnStr)
			{
				if (char.IsDigit(c))
				{
					num++;
				}
				else
				{
					num = 0;
				}
			}
			string result;
			if (num == 0)
			{
				result = returnStr + "1";
			}
			else
			{
				int num2 = DataConverter.CLng(returnStr.Substring(returnStr.Length - num, num)) + 1;
				result = returnStr.Remove(returnStr.Length - num, num) + num2.ToString(CultureInfo.CurrentCulture);
			}
			return result;
		}

		// Token: 0x06000131 RID: 305 RVA: 0x0000CE58 File Offset: 0x0000B058
		public static string DecodeIP(long ip)
		{
			string[] values = new string[]
			{
				(ip >> 24 & 255L).ToString(CultureInfo.CurrentCulture),
				".",
				(ip >> 16 & 255L).ToString(CultureInfo.CurrentCulture),
				".",
				(ip >> 8 & 255L).ToString(CultureInfo.CurrentCulture),
				".",
				(ip & 255L).ToString(CultureInfo.CurrentCulture)
			};
			return string.Concat(values);
		}

		// Token: 0x06000132 RID: 306 RVA: 0x0000CEFC File Offset: 0x0000B0FC
		public static string DecodeLockIP(string lockIP)
		{
			StringBuilder stringBuilder = new StringBuilder(256);
			if (!string.IsNullOrEmpty(lockIP))
			{
				try
				{
					string[] array = lockIP.Split(new string[]
					{
						"$$$"
					}, StringSplitOptions.RemoveEmptyEntries);
					for (int i = 0; i < array.Length; i++)
					{
						string[] array2 = array[i].Split(new string[]
						{
							"----"
						}, StringSplitOptions.RemoveEmptyEntries);
						stringBuilder.Append(StringHelper.DecodeIP(Convert.ToInt64(array2[0], CultureInfo.CurrentCulture)) + "----" + StringHelper.DecodeIP(Convert.ToInt64(array2[1], CultureInfo.CurrentCulture)) + "\n");
					}
					return stringBuilder.ToString().TrimEnd(new char[]
					{
						'\n'
					});
				}
				catch (IndexOutOfRangeException)
				{
					return stringBuilder.ToString();
				}
			}
			return stringBuilder.ToString();
		}

		// Token: 0x06000133 RID: 307 RVA: 0x0000CFF8 File Offset: 0x0000B1F8
		public static double EncodeIP(string sip)
		{
			double result;
			if (string.IsNullOrEmpty(sip))
			{
				result = 0.0;
			}
			else
			{
				string[] array = sip.Split(new char[]
				{
					'.'
				});
				long num = 0L;
				foreach (string s in array)
				{
					byte b;
					if (!byte.TryParse(s, out b))
					{
						return 0.0;
					}
					num = (num << 8 | (long)((ulong)b));
				}
				result = (double)num;
			}
			return result;
		}

		// Token: 0x06000134 RID: 308 RVA: 0x0000D098 File Offset: 0x0000B298
		public static string EncodeLockIP(string iplist)
		{
			StringBuilder stringBuilder = new StringBuilder(256);
			if (!string.IsNullOrEmpty(iplist.Trim()))
			{
				string[] array = iplist.Split(new char[]
				{
					'\n'
				});
				for (int i = 0; i < array.Length; i++)
				{
					if (!string.IsNullOrEmpty(array[i]) && array[i].Contains("----"))
					{
						string[] array2 = array[i].Split(new string[]
						{
							"----"
						}, StringSplitOptions.RemoveEmptyEntries);
						if (array2.Length < 2)
						{
							throw new ArgumentException("请填写正确网站黑白名单中的IP地址！");
						}
						if (!DataValidator.IsIP(array2[0]) || !DataValidator.IsIP(array2[1]))
						{
							throw new ArgumentException("请填写正确网站黑白名单中的IP地址！");
						}
						if (i == 0)
						{
							stringBuilder.Append(StringHelper.EncodeIP(array2[0]) + "----" + StringHelper.EncodeIP(array2[1]));
						}
						else
						{
							stringBuilder.Append(string.Concat(new object[]
							{
								"$$$",
								StringHelper.EncodeIP(array2[0]),
								"----",
								StringHelper.EncodeIP(array2[1])
							}));
						}
					}
				}
			}
			return stringBuilder.ToString();
		}

		// Token: 0x06000135 RID: 309 RVA: 0x0000D218 File Offset: 0x0000B418
		public static string FilterInvalidChar(string str, FilterOptions options)
		{
			string result;
			if (string.IsNullOrEmpty(str))
			{
				result = string.Empty;
			}
			else
			{
				StringBuilder stringBuilder = new StringBuilder(str.Length);
				for (int i = 0; i < str.Length; i++)
				{
					int num = (int)str[i];
					if (num >= 48 && num <= 57 && (FilterOptions.HoldNumber & options) == FilterOptions.HoldNumber)
					{
						stringBuilder.Append(str[i]);
					}
					else if (((num >= 65 && num <= 90) || (num >= 97 && num <= 122)) && (FilterOptions.HoldLetter & options) == FilterOptions.HoldLetter)
					{
						stringBuilder.Append(str[i]);
					}
					else if (num >= 19968 && num <= 40869 && (FilterOptions.HoldChinese & options) == FilterOptions.HoldChinese)
					{
						stringBuilder.Append(str[i]);
					}
					else if (((num >= 65296 && num <= 65305) || (num >= 65313 && num <= 65338) || (num >= 65345 && num <= 65370)) && (FilterOptions.SBCToDBC & options) == FilterOptions.SBCToDBC)
					{
						stringBuilder.Append((char)(num - 65248));
					}
				}
				result = stringBuilder.ToString();
			}
			return result;
		}

		// Token: 0x06000136 RID: 310 RVA: 0x0000D378 File Offset: 0x0000B578
		public static string FilterScript(string conStr, string filterItem)
		{
			string text = conStr.Replace("\r", "{$Chr13}").Replace("\n", "{$Chr10}");
			foreach (string text2 in filterItem.Split(new char[]
			{
				','
			}, StringSplitOptions.RemoveEmptyEntries))
			{
				string text3 = text2;
				switch (text3)
				{
				case "Iframe":
					text = StringHelper.CollectionFilter(text, text2, 2);
					break;
				case "Object":
					text = StringHelper.CollectionFilter(text, text2, 2);
					break;
				case "Script":
					text = StringHelper.CollectionFilter(text, text2, 2);
					break;
				case "Style":
					text = StringHelper.CollectionFilter(text, text2, 2);
					break;
				case "Div":
					text = StringHelper.CollectionFilter(text, text2, 3);
					break;
				case "Span":
					text = StringHelper.CollectionFilter(text, text2, 3);
					break;
				case "Table":
					text = StringHelper.CollectionFilter(StringHelper.CollectionFilter(StringHelper.CollectionFilter(StringHelper.CollectionFilter(StringHelper.CollectionFilter(text, text2, 3), "Tbody", 3), "Tr", 3), "Td", 3), "Th", 3);
					break;
				case "Img":
					text = StringHelper.CollectionFilter(text, text2, 1);
					break;
				case "Font":
					text = StringHelper.CollectionFilter(text, text2, 3);
					break;
				case "A":
					text = StringHelper.CollectionFilter(text, text2, 3);
					break;
				case "Html":
					text = StringHelper.StripTags(text);
					if (!string.IsNullOrEmpty(text))
					{
						text = text.Replace("{$Chr13}", string.Empty).Replace("{$Chr10}", string.Empty).Trim();
					}
					goto IL_23E;
				}
			}
			IL_23E:
			return text.Replace("{$Chr13}", "\r").Replace("{$Chr10}", "\n");
		}

		// Token: 0x06000137 RID: 311 RVA: 0x0000D5E8 File Offset: 0x0000B7E8
		public static bool FoundCharInArr(string checkStr, string findStr)
		{
			return StringHelper.FoundCharInArr(checkStr, findStr, ",");
		}

		// Token: 0x06000138 RID: 312 RVA: 0x0000D608 File Offset: 0x0000B808
		public static bool FoundCharInArr(string checkStr, string findStr, string split)
		{
			bool result = false;
			if (string.IsNullOrEmpty(split))
			{
				split = ",";
			}
			if (!string.IsNullOrEmpty(checkStr))
			{
				if (string.IsNullOrEmpty(checkStr))
				{
					return result;
				}
				checkStr = split + checkStr + split;
				if (findStr.IndexOf(split, StringComparison.Ordinal) != -1)
				{
					string[] array = findStr.Split(new char[]
					{
						Convert.ToChar(split, CultureInfo.CurrentCulture)
					});
					for (int i = 0; i < array.Length; i++)
					{
						if (checkStr.Contains(split + array[i] + split))
						{
							return true;
						}
					}
					return result;
				}
				if (checkStr.Contains(split + findStr + split))
				{
					result = true;
				}
			}
			return result;
		}

		// Token: 0x06000139 RID: 313 RVA: 0x0000D6EC File Offset: 0x0000B8EC
		private static string GetGbkX(char ch)
		{
			string text = ch.ToString();
			string result;
			if (string.Compare(text, "吖", StringComparison.CurrentCulture) < 0)
			{
				result = text;
			}
			else if (string.Compare(text, "八", StringComparison.CurrentCulture) < 0)
			{
				result = "A";
			}
			else if (string.Compare(text, "嚓", StringComparison.CurrentCulture) < 0)
			{
				result = "B";
			}
			else if (string.Compare(text, "咑", StringComparison.CurrentCulture) < 0)
			{
				result = "C";
			}
			else if (string.Compare(text, "妸", StringComparison.CurrentCulture) < 0)
			{
				result = "D";
			}
			else if (string.Compare(text, "发", StringComparison.CurrentCulture) < 0)
			{
				result = "E";
			}
			else if (string.Compare(text, "旮", StringComparison.CurrentCulture) < 0)
			{
				result = "F";
			}
			else if (string.Compare(text, "铪", StringComparison.CurrentCulture) < 0)
			{
				result = "G";
			}
			else if (string.Compare(text, "讥", StringComparison.CurrentCulture) < 0)
			{
				result = "H";
			}
			else if (string.Compare(text, "咔", StringComparison.CurrentCulture) < 0)
			{
				result = "J";
			}
			else if (string.Compare(text, "垃", StringComparison.CurrentCulture) < 0)
			{
				result = "K";
			}
			else if (string.Compare(text, "嘸", StringComparison.CurrentCulture) < 0)
			{
				result = "L";
			}
			else if (string.Compare(text, "拏", StringComparison.CurrentCulture) < 0)
			{
				result = "M";
			}
			else if (string.Compare(text, "噢", StringComparison.CurrentCulture) < 0)
			{
				result = "N";
			}
			else if (string.Compare(text, "妑", StringComparison.CurrentCulture) < 0)
			{
				result = "O";
			}
			else if (string.Compare(text, "七", StringComparison.CurrentCulture) < 0)
			{
				result = "P";
			}
			else if (string.Compare(text, "亽", StringComparison.CurrentCulture) < 0)
			{
				result = "Q";
			}
			else if (string.Compare(text, "仨", StringComparison.CurrentCulture) < 0)
			{
				result = "R";
			}
			else if (string.Compare(text, "他", StringComparison.CurrentCulture) < 0)
			{
				result = "S";
			}
			else if (string.Compare(text, "哇", StringComparison.CurrentCulture) < 0)
			{
				result = "T";
			}
			else if (string.Compare(text, "夕", StringComparison.CurrentCulture) < 0)
			{
				result = "W";
			}
			else if (string.Compare(text, "丫", StringComparison.CurrentCulture) < 0)
			{
				result = "X";
			}
			else if (string.Compare(text, "帀", StringComparison.CurrentCulture) < 0)
			{
				result = "Y";
			}
			else if (string.Compare(text, "咗", StringComparison.CurrentCulture) < 0)
			{
				result = "Z";
			}
			else
			{
				result = text.ToString();
			}
			return result;
		}

		// Token: 0x0600013A RID: 314 RVA: 0x0000DA2C File Offset: 0x0000BC2C
		public static decimal GetHashKey(string input, FilterOptions options)
		{
			decimal result;
			if (string.IsNullOrEmpty(input))
			{
				result = 0m;
			}
			else
			{
				input = StringHelper.FilterInvalidChar(input, options);
				char[] array = StringHelper.MD5(input).Substring(8, 16).ToCharArray();
				byte[] array2 = new byte[array.Length];
				StringBuilder stringBuilder = new StringBuilder();
				for (int i = 0; i < array.Length; i++)
				{
					array2[i] = Convert.ToByte(array[i].ToString(), 16);
					stringBuilder.Append(array2[i].ToString());
				}
				result = DataConverter.CDecimal(stringBuilder);
			}
			return result;
		}

		// Token: 0x0600013B RID: 315 RVA: 0x0000DACC File Offset: 0x0000BCCC
		public static string GetInitial(string str)
		{
			str = StringHelper.FilterInvalidChar(str, (FilterOptions)15);
			StringBuilder stringBuilder = new StringBuilder();
			for (int i = 0; i < str.Length; i++)
			{
				int num = (int)str[i];
				if (num < 123)
				{
					stringBuilder.Append(str[i]);
				}
				else
				{
					stringBuilder.Append(StringHelper.GetGbkX(str[i]));
				}
			}
			return stringBuilder.ToString();
		}

		// Token: 0x0600013C RID: 316 RVA: 0x0000DB4C File Offset: 0x0000BD4C
		public static double GetStringHashKey(string input)
		{
			double result;
			if (string.IsNullOrEmpty(input))
			{
				result = 0.0;
			}
			else
			{
				input = StringHelper.FilterInvalidChar(input, (FilterOptions)14);
				string s = StringHelper.MD5(input).Substring(8, 16);
				result = BitConverter.ToDouble(Encoding.UTF8.GetBytes(s), 0);
			}
			return result;
		}

		// Token: 0x0600013D RID: 317 RVA: 0x0000DBA4 File Offset: 0x0000BDA4
		public static bool IsIncludeChinese(string inputData)
		{
			Regex regex = new Regex("[一-龥]");
			return regex.Match(inputData).Success;
		}

		// Token: 0x0600013E RID: 318 RVA: 0x0000DBD0 File Offset: 0x0000BDD0
		public static string MD5(string input)
		{
			string result;
			using (MD5CryptoServiceProvider md5CryptoServiceProvider = new MD5CryptoServiceProvider())
			{
				result = BitConverter.ToString(md5CryptoServiceProvider.ComputeHash(Encoding.UTF8.GetBytes(input))).Replace("-", string.Empty).ToLower(CultureInfo.CurrentCulture);
			}
			return result;
		}

		// Token: 0x0600013F RID: 319 RVA: 0x0000DC3C File Offset: 0x0000BE3C
		public static int MD5D(string strText)
		{
			int result;
			using (MD5CryptoServiceProvider md5CryptoServiceProvider = new MD5CryptoServiceProvider())
			{
				byte[] array = Encoding.Default.GetBytes(strText);
				array = md5CryptoServiceProvider.ComputeHash(array);
				StringBuilder stringBuilder = new StringBuilder();
				foreach (byte b in array)
				{
					stringBuilder.Append(b.ToString("D", CultureInfo.CurrentCulture).ToLower(CultureInfo.CurrentCulture));
				}
				string text = stringBuilder.ToString();
				if (text.Length >= 9)
				{
					text = "9" + text.Substring(1, 8);
				}
				else
				{
					text = "9" + text;
				}
				md5CryptoServiceProvider.Clear();
				result = DataConverter.CLng(text);
			}
			return result;
		}

		// Token: 0x06000140 RID: 320 RVA: 0x0000DD2C File Offset: 0x0000BF2C
		public static string MD5GB2312(string input)
		{
			string result;
			using (MD5CryptoServiceProvider md5CryptoServiceProvider = new MD5CryptoServiceProvider())
			{
				result = BitConverter.ToString(md5CryptoServiceProvider.ComputeHash(Encoding.GetEncoding("gb2312").GetBytes(input))).Replace("-", string.Empty).ToLower(CultureInfo.CurrentCulture);
			}
			return result;
		}

		// Token: 0x06000141 RID: 321 RVA: 0x0000DD9C File Offset: 0x0000BF9C
		public static string RemoveXss(string input)
		{
			string a;
			do
			{
				a = input;
				input = Regex.Replace(input, "(&#*\\w+)[\\x00-\\x20]+;", "$1;");
				input = Regex.Replace(input, "(&#x*[0-9A-F]+);*", "$1;", RegexOptions.IgnoreCase);
				input = Regex.Replace(input, "&(amp|lt|gt|nbsp|quot);", "&amp;$1;");
				input = HttpUtility.HtmlDecode(input);
			}
			while (a != input);
			input = Regex.Replace(input, "(?<=(<[\\s\\S]*=\\s*\"[^\"]*))>(?=([^\"]*\"[\\s\\S]*>))", "&gt;", RegexOptions.IgnoreCase);
			input = Regex.Replace(input, "(?<=(<[\\s\\S]*=\\s*'[^']*))>(?=([^']*'[\\s\\S]*>))", "&gt;", RegexOptions.IgnoreCase);
			input = Regex.Replace(input, "(?<=(<[\\s\\S]*=\\s*`[^`]*))>(?=([^`]*`[\\s\\S]*>))", "&gt;", RegexOptions.IgnoreCase);
			do
			{
				a = input;
				input = Regex.Replace(input, "(<[^>]+?style[\\x00-\\x20]*=[\\x00-\\x20]*[^>]*?)\\\\([^>]*>)", "$1/$2", RegexOptions.IgnoreCase);
			}
			while (a != input);
			input = Regex.Replace(input, "[\\x00-\\x08\\x0b-\\x0c\\x0e-\\x19]", string.Empty);
			input = Regex.Replace(input, "(<[^>]+?[\\x00-\\x20\"'/])(on|xmlns)[^>]*>", "$1>", RegexOptions.IgnoreCase);
			input = Regex.Replace(input, "([a-z]*)[\\x00-\\x20]*=[\\x00-\\x20]*([`'\"]*)[\\x00-\\x20]*j[\\x00-\\x20]*a[\\x00-\\x20]*v[\\x00-\\x20]*a[\\x00-\\x20]*s[\\x00-\\x20]*c[\\x00-\\x20]*r[\\x00-\\x20]*i[\\x00-\\x20]*p[\\x00-\\x20]*t[\\x00-\\x20]*:", "$1=$2nojavascript...", RegexOptions.IgnoreCase);
			input = Regex.Replace(input, "([a-z]*)[\\x00-\\x20]*=[\\x00-\\x20]*([`'\"]*)[\\x00-\\x20]*v[\\x00-\\x20]*b[\\x00-\\x20]*s[\\x00-\\x20]*c[\\x00-\\x20]*r[\\x00-\\x20]*i[\\x00-\\x20]*p[\\x00-\\x20]*t[\\x00-\\x20]*:", "$1=$2novbscript...", RegexOptions.IgnoreCase);
			input = Regex.Replace(input, "(<[^>]+style[\\x00-\\x20]*=[\\x00-\\x20]*[^>]*?)/\\*[^>]*\\*/([^>]*>)", "$1$2", RegexOptions.IgnoreCase);
			input = Regex.Replace(input, "(<[^>]+?)style[\\x00-\\x20]*=[\\x00-\\x20]*([`'\"]*).*?[eｅＥ][xｘＸ][pｐＰ][rｒＲ][eｅＥ][sｓＳ][sｓＳ][iｉＩ][oｏＯ][nｎＮ][\\x00-\\x20]*[\\(\\（][^>]*>", "$1>", RegexOptions.IgnoreCase);
			input = Regex.Replace(input, "(<[^>]+?)style[\\x00-\\x20]*=[\\x00-\\x20]*([`'\"]*).*?behaviour[^>]*>", "$1>", RegexOptions.IgnoreCase);
			input = Regex.Replace(input, "(<[^>]+?)style[\\x00-\\x20]*=[\\x00-\\x20]*([`'\"]*).*?behavior[^>]*>", "$1>", RegexOptions.IgnoreCase);
			input = Regex.Replace(input, "(<[^>]+?)style[\\x00-\\x20]*=[\\x00-\\x20]*([`'\"]*).*?s[\\x00-\\x20]*c[\\x00-\\x20]*r[\\x00-\\x20]*i[\\x00-\\x20]*p[\\x00-\\x20]*t[\\x00-\\x20]*:*[^>]*>", "$1>", RegexOptions.IgnoreCase);
			input = Regex.Replace(input, "</*\\w+:\\w[^>]*>", "\u3000");
			string a2;
			do
			{
				a2 = input;
				input = Regex.Replace(input, "</*(applet|meta|xml|blink|link|style|script|embed|object|iframe|frame|frameset|ilayer|layer|bgsound|title|base)[^>]*>?", "\u3000", RegexOptions.IgnoreCase);
			}
			while (a2 != input);
			return input;
		}

		// Token: 0x06000142 RID: 322 RVA: 0x0000DF38 File Offset: 0x0000C138
		public static string ReplaceChar(string source, char replace, char newchar)
		{
			StringBuilder stringBuilder = new StringBuilder();
			string result;
			if (string.IsNullOrEmpty(source))
			{
				result = stringBuilder.ToString();
			}
			else
			{
				source = source.Trim();
				if (source.Contains(replace.ToString()))
				{
					for (int i = 0; i < source.Length; i++)
					{
						if (source[i] == replace)
						{
							if (i < source.Length - 1 && source[i] != source[i + 1])
							{
								stringBuilder.Append(newchar);
							}
						}
						else
						{
							stringBuilder.Append(source[i]);
						}
					}
				}
				else
				{
					stringBuilder.Append(source);
				}
				result = stringBuilder.ToString().Trim();
			}
			return result;
		}

		// Token: 0x06000143 RID: 323 RVA: 0x0000E00C File Offset: 0x0000C20C
		public static string ReplaceIgnoreCase(string input, string oldValue, string newValue)
		{
			return Strings.Replace(input, oldValue, newValue, 1, -1, CompareMethod.Text);
		}

		// Token: 0x06000144 RID: 324 RVA: 0x0000E02C File Offset: 0x0000C22C
		public static string Sha1(string input)
		{
			string result;
			using (SHA1CryptoServiceProvider sha1CryptoServiceProvider = new SHA1CryptoServiceProvider())
			{
				result = BitConverter.ToString(sha1CryptoServiceProvider.ComputeHash(Encoding.UTF8.GetBytes(input))).Replace("-", string.Empty).ToLower(CultureInfo.CurrentCulture);
			}
			return result;
		}

		// Token: 0x06000145 RID: 325 RVA: 0x0000E098 File Offset: 0x0000C298
		public static string StripTags(string input)
		{
			Regex regex = new Regex("<([^<]|\n)+?>");
			return regex.Replace(input, string.Empty);
		}

		// Token: 0x06000146 RID: 326 RVA: 0x0000E0C4 File Offset: 0x0000C2C4
		public static string SubString(string demand, int length, string substitute)
		{
			demand = DataSecurity.HtmlDecode(demand);
			string result;
			if (Encoding.Default.GetBytes(demand).Length <= length)
			{
				result = demand;
			}
			else
			{
				ASCIIEncoding asciiencoding = new ASCIIEncoding();
				length -= Encoding.Default.GetBytes(substitute).Length;
				int num = 0;
				StringBuilder stringBuilder = new StringBuilder();
				byte[] bytes = asciiencoding.GetBytes(demand);
				for (int i = 0; i < bytes.Length; i++)
				{
					if (bytes[i] == 63)
					{
						num += 2;
					}
					else
					{
						num++;
					}
					if (num > length)
					{
						break;
					}
					stringBuilder.Append(demand.Substring(i, 1));
				}
				stringBuilder.Append(substitute);
				result = stringBuilder.ToString();
			}
			return result;
		}

		// Token: 0x06000147 RID: 327 RVA: 0x0000E190 File Offset: 0x0000C390
		public static int SubStringLength(string demand)
		{
			int result;
			if (string.IsNullOrEmpty(demand))
			{
				result = 0;
			}
			else
			{
				ASCIIEncoding asciiencoding = new ASCIIEncoding();
				int num = 0;
				byte[] bytes = asciiencoding.GetBytes(demand);
				for (int i = 0; i < bytes.Length; i++)
				{
					if (bytes[i] == 63)
					{
						num += 2;
					}
					else
					{
						num++;
					}
				}
				result = num;
			}
			return result;
		}

		// Token: 0x06000148 RID: 328 RVA: 0x0000E200 File Offset: 0x0000C400
		public static string Trim(string returnStr)
		{
			string result;
			if (!string.IsNullOrEmpty(returnStr))
			{
				result = returnStr.Trim();
			}
			else
			{
				result = string.Empty;
			}
			return result;
		}

		// Token: 0x06000149 RID: 329 RVA: 0x0000E22C File Offset: 0x0000C42C
		public static bool ValidateMD5(string password, string encryptedValue)
		{
			return string.Compare(password, encryptedValue, StringComparison.Ordinal) == 0 || string.Compare(password, encryptedValue.Substring(8, 16), StringComparison.Ordinal) == 0;
		}

		// Token: 0x0600014A RID: 330 RVA: 0x0000E268 File Offset: 0x0000C468
		public static string SubString(string toSub, int startIndex, int length)
		{
			byte[] bytes = Encoding.Default.GetBytes(toSub);
			string result = toSub;
			if (length > 0 && bytes.Length > length)
			{
				result = Encoding.Default.GetString(bytes, startIndex, length);
			}
			return result;
		}

		// Token: 0x0600014B RID: 331 RVA: 0x0000E2B0 File Offset: 0x0000C4B0
		public static string CutString(string inputString, int len)
		{
			string result;
			if (string.IsNullOrEmpty(inputString))
			{
				result = "";
			}
			else
			{
				ASCIIEncoding asciiencoding = new ASCIIEncoding();
				int num = 0;
				string text = "";
				byte[] bytes = asciiencoding.GetBytes(inputString);
				for (int i = 0; i < bytes.Length; i++)
				{
					if (bytes[i] == 63)
					{
						num += 2;
					}
					else
					{
						num++;
					}
					try
					{
						text += inputString.Substring(i, 1);
					}
					catch
					{
						break;
					}
					if (num > len)
					{
						break;
					}
				}
				byte[] bytes2 = Encoding.Default.GetBytes(inputString);
				if (bytes2.Length > len)
				{
					text += "…";
				}
				result = text;
			}
			return result;
		}

		// Token: 0x0600014C RID: 332 RVA: 0x0000E394 File Offset: 0x0000C594
		public static string DropHTML(string Htmlstring)
		{
			string result;
			if (string.IsNullOrEmpty(Htmlstring))
			{
				result = "";
			}
			else
			{
				Htmlstring = Regex.Replace(Htmlstring, "<script[^>]*?>.*?</script>", "", RegexOptions.IgnoreCase);
				Htmlstring = Regex.Replace(Htmlstring, "<(.[^>]*)>", "", RegexOptions.IgnoreCase);
				Htmlstring = Regex.Replace(Htmlstring, "([\\r\\n])[\\s]+", "", RegexOptions.IgnoreCase);
				Htmlstring = Regex.Replace(Htmlstring, "-->", "", RegexOptions.IgnoreCase);
				Htmlstring = Regex.Replace(Htmlstring, "<!--.*", "", RegexOptions.IgnoreCase);
				Htmlstring = Regex.Replace(Htmlstring, "&(quot|#34);", "\"", RegexOptions.IgnoreCase);
				Htmlstring = Regex.Replace(Htmlstring, "&(amp|#38);", "&", RegexOptions.IgnoreCase);
				Htmlstring = Regex.Replace(Htmlstring, "&(lt|#60);", "<", RegexOptions.IgnoreCase);
				Htmlstring = Regex.Replace(Htmlstring, "&(gt|#62);", ">", RegexOptions.IgnoreCase);
				Htmlstring = Regex.Replace(Htmlstring, "&(nbsp|#160);", " ", RegexOptions.IgnoreCase);
				Htmlstring = Regex.Replace(Htmlstring, "&(iexcl|#161);", "¡", RegexOptions.IgnoreCase);
				Htmlstring = Regex.Replace(Htmlstring, "&(cent|#162);", "¢", RegexOptions.IgnoreCase);
				Htmlstring = Regex.Replace(Htmlstring, "&(pound|#163);", "£", RegexOptions.IgnoreCase);
				Htmlstring = Regex.Replace(Htmlstring, "&(copy|#169);", "©", RegexOptions.IgnoreCase);
				Htmlstring = Regex.Replace(Htmlstring, "&#(\\d+);", "", RegexOptions.IgnoreCase);
				Htmlstring.Replace("<", "");
				Htmlstring.Replace(">", "");
				Htmlstring.Replace("\r\n", "");
				Htmlstring = HttpContext.Current.Server.HtmlEncode(Htmlstring).Trim();
				result = Htmlstring;
			}
			return result;
		}

		// Token: 0x0600014D RID: 333 RVA: 0x0000E528 File Offset: 0x0000C728
		public static string DropHTML(string Htmlstring, int strLen)
		{
			return StringHelper.CutString(StringHelper.DropHTML(Htmlstring), strLen);
		}
	}
}
