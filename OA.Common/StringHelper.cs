using System;
using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using System.Web;
using Microsoft.VisualBasic;

namespace OA.Common
{
	// Token: 0x02000030 RID: 48
	public class StringHelper
	{
		// Token: 0x06000136 RID: 310 RVA: 0x00007CDB File Offset: 0x00005EDB
		public static void AppendString(StringBuilder sb, string append)
		{
			StringHelper.AppendString(sb, append, ",");
		}

		// Token: 0x06000137 RID: 311 RVA: 0x00007CE9 File Offset: 0x00005EE9
		public static void AppendString(StringBuilder sb, string append, string split)
		{
			if (sb.Length == 0)
			{
				sb.Append(append);
				return;
			}
			sb.Append(split);
			sb.Append(append);
		}

		// Token: 0x06000138 RID: 312 RVA: 0x00007D0C File Offset: 0x00005F0C
		public static string Base64StringDecode(string input)
		{
			byte[] bytes = Convert.FromBase64String(input);
			return Encoding.UTF8.GetString(bytes);
		}

		// Token: 0x06000139 RID: 313 RVA: 0x00007D2B File Offset: 0x00005F2B
		public static string Base64StringEncode(string input)
		{
			return Convert.ToBase64String(Encoding.UTF8.GetBytes(input));
		}

		// Token: 0x0600013A RID: 314 RVA: 0x00007D40 File Offset: 0x00005F40
		public static string CollectionFilter(string conStr, string tagName, int filterType)
		{
			switch (filterType)
			{
			case 1:
				return Regex.Replace(conStr, "<" + tagName + "([^>])*>", string.Empty, RegexOptions.IgnoreCase);
			case 2:
				return Regex.Replace(conStr, string.Concat(new string[]
				{
					"<",
					tagName,
					"([^>])*>.*?</",
					tagName,
					"([^>])*>"
				}), string.Empty, RegexOptions.IgnoreCase);
			case 3:
				return Regex.Replace(Regex.Replace(conStr, "<" + tagName + "([^>])*>", string.Empty, RegexOptions.IgnoreCase), "</" + tagName + "([^>])*>", string.Empty, RegexOptions.IgnoreCase);
			default:
				return conStr;
			}
		}

		// Token: 0x0600013B RID: 315 RVA: 0x00007DFC File Offset: 0x00005FFC
		public static string CopyString(string returnStr)
		{
			if (!returnStr.Contains("－复制"))
			{
				return returnStr + "－复制";
			}
			if (!returnStr.Contains("－复制("))
			{
				return returnStr + "(2)";
			}
			Regex regex = new Regex("^.*[/－]复制[/(](\\d)+[/)]$");
			if (regex.IsMatch(returnStr))
			{
				return StringHelper.CopyStringNum(returnStr.Remove(returnStr.Length - 1)) + ")";
			}
			return returnStr + "－复制";
		}

		// Token: 0x0600013C RID: 316 RVA: 0x00007E78 File Offset: 0x00006078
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
			if (num == 0)
			{
				return returnStr + "1";
			}
			int num2 = DataConverter.CLng(returnStr.Substring(returnStr.Length - num, num)) + 1;
			return returnStr.Remove(returnStr.Length - num, num) + num2.ToString(CultureInfo.CurrentCulture);
		}

		// Token: 0x0600013D RID: 317 RVA: 0x00007F00 File Offset: 0x00006100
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

		// Token: 0x0600013E RID: 318 RVA: 0x00007FA0 File Offset: 0x000061A0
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

		// Token: 0x0600013F RID: 319 RVA: 0x00008088 File Offset: 0x00006288
		public static double EncodeIP(string sip)
		{
			if (string.IsNullOrEmpty(sip))
			{
				return 0.0;
			}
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
			return (double)num;
		}

		// Token: 0x06000140 RID: 320 RVA: 0x00008104 File Offset: 0x00006304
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

		// Token: 0x06000141 RID: 321 RVA: 0x00008244 File Offset: 0x00006444
		public static string FilterInvalidChar(string str, FilterOptions options)
		{
			if (string.IsNullOrEmpty(str))
			{
				return string.Empty;
			}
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
			return stringBuilder.ToString();
		}

		// Token: 0x06000142 RID: 322 RVA: 0x00008348 File Offset: 0x00006548
		public static string FilterScript(string conStr, string filterItem)
		{
			string text = conStr.Replace("\r", "{$Chr13}").Replace("\n", "{$Chr10}");
			foreach (string text2 in filterItem.Split(new char[]
			{
				','
			}, StringSplitOptions.RemoveEmptyEntries))
			{
				string key;
				switch (key = text2)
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
					goto IL_22A;
				}
			}
			IL_22A:
			return text.Replace("{$Chr13}", "\r").Replace("{$Chr10}", "\n");
		}

		// Token: 0x06000143 RID: 323 RVA: 0x0000859E File Offset: 0x0000679E
		public static bool FoundCharInArr(string checkStr, string findStr)
		{
			return StringHelper.FoundCharInArr(checkStr, findStr, ",");
		}

		// Token: 0x06000144 RID: 324 RVA: 0x000085AC File Offset: 0x000067AC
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

		// Token: 0x06000145 RID: 325 RVA: 0x00008648 File Offset: 0x00006848
		private static string GetGbkX(char ch)
		{
			string text = ch.ToString();
			if (string.Compare(text, "吖", StringComparison.CurrentCulture) < 0)
			{
				return text;
			}
			if (string.Compare(text, "八", StringComparison.CurrentCulture) < 0)
			{
				return "A";
			}
			if (string.Compare(text, "嚓", StringComparison.CurrentCulture) < 0)
			{
				return "B";
			}
			if (string.Compare(text, "咑", StringComparison.CurrentCulture) < 0)
			{
				return "C";
			}
			if (string.Compare(text, "妸", StringComparison.CurrentCulture) < 0)
			{
				return "D";
			}
			if (string.Compare(text, "发", StringComparison.CurrentCulture) < 0)
			{
				return "E";
			}
			if (string.Compare(text, "旮", StringComparison.CurrentCulture) < 0)
			{
				return "F";
			}
			if (string.Compare(text, "铪", StringComparison.CurrentCulture) < 0)
			{
				return "G";
			}
			if (string.Compare(text, "讥", StringComparison.CurrentCulture) < 0)
			{
				return "H";
			}
			if (string.Compare(text, "咔", StringComparison.CurrentCulture) < 0)
			{
				return "J";
			}
			if (string.Compare(text, "垃", StringComparison.CurrentCulture) < 0)
			{
				return "K";
			}
			if (string.Compare(text, "嘸", StringComparison.CurrentCulture) < 0)
			{
				return "L";
			}
			if (string.Compare(text, "拏", StringComparison.CurrentCulture) < 0)
			{
				return "M";
			}
			if (string.Compare(text, "噢", StringComparison.CurrentCulture) < 0)
			{
				return "N";
			}
			if (string.Compare(text, "妑", StringComparison.CurrentCulture) < 0)
			{
				return "O";
			}
			if (string.Compare(text, "七", StringComparison.CurrentCulture) < 0)
			{
				return "P";
			}
			if (string.Compare(text, "亽", StringComparison.CurrentCulture) < 0)
			{
				return "Q";
			}
			if (string.Compare(text, "仨", StringComparison.CurrentCulture) < 0)
			{
				return "R";
			}
			if (string.Compare(text, "他", StringComparison.CurrentCulture) < 0)
			{
				return "S";
			}
			if (string.Compare(text, "哇", StringComparison.CurrentCulture) < 0)
			{
				return "T";
			}
			if (string.Compare(text, "夕", StringComparison.CurrentCulture) < 0)
			{
				return "W";
			}
			if (string.Compare(text, "丫", StringComparison.CurrentCulture) < 0)
			{
				return "X";
			}
			if (string.Compare(text, "帀", StringComparison.CurrentCulture) < 0)
			{
				return "Y";
			}
			if (string.Compare(text, "咗", StringComparison.CurrentCulture) < 0)
			{
				return "Z";
			}
			return text.ToString();
		}

		// Token: 0x06000146 RID: 326 RVA: 0x00008858 File Offset: 0x00006A58
		public static decimal GetHashKey(string input, FilterOptions options)
		{
			if (string.IsNullOrEmpty(input))
			{
				return 0m;
			}
			input = StringHelper.FilterInvalidChar(input, options);
			char[] array = StringHelper.MD5(input).Substring(8, 16).ToCharArray();
			byte[] array2 = new byte[array.Length];
			StringBuilder stringBuilder = new StringBuilder();
			for (int i = 0; i < array.Length; i++)
			{
				array2[i] = Convert.ToByte(array[i].ToString(), 16);
				stringBuilder.Append(array2[i].ToString());
			}
			return DataConverter.CDecimal(stringBuilder);
		}

		// Token: 0x06000147 RID: 327 RVA: 0x000088E0 File Offset: 0x00006AE0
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

		// Token: 0x06000148 RID: 328 RVA: 0x00008944 File Offset: 0x00006B44
		public static double GetStringHashKey(string input)
		{
			if (string.IsNullOrEmpty(input))
			{
				return 0.0;
			}
			input = StringHelper.FilterInvalidChar(input, (FilterOptions)14);
			string s = StringHelper.MD5(input).Substring(8, 16);
			return BitConverter.ToDouble(Encoding.UTF8.GetBytes(s), 0);
		}

		// Token: 0x06000149 RID: 329 RVA: 0x00008990 File Offset: 0x00006B90
		public static bool IsIncludeChinese(string inputData)
		{
			Regex regex = new Regex("[一-龥]");
			return regex.Match(inputData).Success;
		}

		// Token: 0x0600014A RID: 330 RVA: 0x000089B4 File Offset: 0x00006BB4
		public static string MD5(string input)
		{
			string result;
			using (MD5CryptoServiceProvider md5CryptoServiceProvider = new MD5CryptoServiceProvider())
			{
				result = BitConverter.ToString(md5CryptoServiceProvider.ComputeHash(Encoding.UTF8.GetBytes(input))).Replace("-", string.Empty).ToLower(CultureInfo.CurrentCulture);
			}
			return result;
		}

		// Token: 0x0600014B RID: 331 RVA: 0x00008A14 File Offset: 0x00006C14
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

		// Token: 0x0600014C RID: 332 RVA: 0x00008AE4 File Offset: 0x00006CE4
		public static string MD5GB2312(string input)
		{
			string result;
			using (MD5CryptoServiceProvider md5CryptoServiceProvider = new MD5CryptoServiceProvider())
			{
				result = BitConverter.ToString(md5CryptoServiceProvider.ComputeHash(Encoding.GetEncoding("gb2312").GetBytes(input))).Replace("-", string.Empty).ToLower(CultureInfo.CurrentCulture);
			}
			return result;
		}

		// Token: 0x0600014D RID: 333 RVA: 0x00008B4C File Offset: 0x00006D4C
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

		// Token: 0x0600014E RID: 334 RVA: 0x00008CD8 File Offset: 0x00006ED8
		public static string ReplaceChar(string source, char replace, char newchar)
		{
			StringBuilder stringBuilder = new StringBuilder();
			if (string.IsNullOrEmpty(source))
			{
				return stringBuilder.ToString();
			}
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
			return stringBuilder.ToString().Trim();
		}

		// Token: 0x0600014F RID: 335 RVA: 0x00008D76 File Offset: 0x00006F76
		public static string ReplaceIgnoreCase(string input, string oldValue, string newValue)
		{
			return Strings.Replace(input, oldValue, newValue, 1, -1, CompareMethod.Text);
		}

		// Token: 0x06000150 RID: 336 RVA: 0x00008D84 File Offset: 0x00006F84
		public static string Sha1(string input)
		{
			string result;
			using (SHA1CryptoServiceProvider sha1CryptoServiceProvider = new SHA1CryptoServiceProvider())
			{
				result = BitConverter.ToString(sha1CryptoServiceProvider.ComputeHash(Encoding.UTF8.GetBytes(input))).Replace("-", string.Empty).ToLower(CultureInfo.CurrentCulture);
			}
			return result;
		}

		// Token: 0x06000151 RID: 337 RVA: 0x00008DE4 File Offset: 0x00006FE4
		public static string StripTags(string input)
		{
			Regex regex = new Regex("<([^<]|\n)+?>");
			return regex.Replace(input, string.Empty);
		}

		// Token: 0x06000152 RID: 338 RVA: 0x00008E08 File Offset: 0x00007008
		public static string SubString(string demand, int length, string substitute)
		{
			demand = DataSecurity.HtmlDecode(demand);
			if (Encoding.Default.GetBytes(demand).Length <= length)
			{
				return demand;
			}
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
			return stringBuilder.ToString();
		}

		// Token: 0x06000153 RID: 339 RVA: 0x00008E9C File Offset: 0x0000709C
		public static int SubStringLength(string demand)
		{
			if (string.IsNullOrEmpty(demand))
			{
				return 0;
			}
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
			return num;
		}

		// Token: 0x06000154 RID: 340 RVA: 0x00008EE3 File Offset: 0x000070E3
		public static string Trim(string returnStr)
		{
			if (!string.IsNullOrEmpty(returnStr))
			{
				return returnStr.Trim();
			}
			return string.Empty;
		}

		// Token: 0x06000155 RID: 341 RVA: 0x00008EF9 File Offset: 0x000070F9
		public static bool ValidateMD5(string password, string encryptedValue)
		{
			return string.Compare(password, encryptedValue, StringComparison.Ordinal) == 0 || string.Compare(password, encryptedValue.Substring(8, 16), StringComparison.Ordinal) == 0;
		}

		// Token: 0x06000156 RID: 342 RVA: 0x00008F1C File Offset: 0x0000711C
		public static bool IsGUID(string str)
		{
			Match match = Regex.Match(str, "^[0-9a-f]{8}(-[0-9a-f]{4}){3}-[0-9a-f]{12}$", RegexOptions.IgnoreCase);
			return match.Success;
		}

		// Token: 0x06000157 RID: 343 RVA: 0x00008F44 File Offset: 0x00007144
		public static bool IsExists(string str, string strs)
		{
			bool result = false;
			foreach (string text in strs.Split(new char[]
			{
				'|'
			}))
			{
				if (str.ToLower().Equals(text.ToLower()))
				{
					result = true;
					break;
				}
			}
			return result;
		}
	}
}
