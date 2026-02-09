using System;
using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using System.Web;
using Microsoft.VisualBasic;

namespace YunEdu.Common
{
	// Token: 0x02000042 RID: 66
	public class StringHelper
	{
		// Token: 0x0600023F RID: 575 RVA: 0x00017BE8 File Offset: 0x00016BE8
		public static void AppendString(StringBuilder sb, string append)
		{
			StringHelper.AppendString(sb, append, ",");
		}

		// Token: 0x06000240 RID: 576 RVA: 0x00017BF8 File Offset: 0x00016BF8
		public static void AppendString(StringBuilder sb, string append, string split)
		{
			bool flag = sb.Length == 0;
			if (flag)
			{
				sb.Append(append);
			}
			else
			{
				sb.Append(split);
				sb.Append(append);
			}
		}

		// Token: 0x06000241 RID: 577 RVA: 0x00017C34 File Offset: 0x00016C34
		public static string Base64StringDecode(string input)
		{
			byte[] bytes = Convert.FromBase64String(input);
			return Encoding.UTF8.GetString(bytes);
		}

		// Token: 0x06000242 RID: 578 RVA: 0x00017C58 File Offset: 0x00016C58
		public static string Base64StringEncode(string input)
		{
			return Convert.ToBase64String(Encoding.UTF8.GetBytes(input));
		}

		// Token: 0x06000243 RID: 579 RVA: 0x00017C7C File Offset: 0x00016C7C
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

		// Token: 0x06000244 RID: 580 RVA: 0x00017D44 File Offset: 0x00016D44
		public static string CopyString(string returnStr)
		{
			bool flag = returnStr.Contains("－复制");
			string result;
			if (flag)
			{
				bool flag2 = returnStr.Contains("－复制(");
				if (flag2)
				{
					Regex regex = new Regex("^.*[/－]复制[/(](\\d)+[/)]$");
					bool flag3 = regex.IsMatch(returnStr);
					if (flag3)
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

		// Token: 0x06000245 RID: 581 RVA: 0x00017DDC File Offset: 0x00016DDC
		public static string CopyStringNum(string returnStr)
		{
			int num = 0;
			foreach (char c in returnStr)
			{
				bool flag = char.IsDigit(c);
				if (flag)
				{
					num++;
				}
				else
				{
					num = 0;
				}
			}
			bool flag2 = num == 0;
			string result;
			if (flag2)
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

		// Token: 0x06000246 RID: 582 RVA: 0x00017E7C File Offset: 0x00016E7C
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

		// Token: 0x06000247 RID: 583 RVA: 0x00017F1C File Offset: 0x00016F1C
		public static string DecodeLockIP(string lockIP)
		{
			StringBuilder stringBuilder = new StringBuilder(256);
			bool flag = !string.IsNullOrEmpty(lockIP);
			if (flag)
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

		// Token: 0x06000248 RID: 584 RVA: 0x0001800C File Offset: 0x0001700C
		public static double EncodeIP(string sip)
		{
			bool flag = string.IsNullOrEmpty(sip);
			double result;
			if (flag)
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
					bool flag2 = byte.TryParse(s, out b);
					if (!flag2)
					{
						return 0.0;
					}
					num = (num << 8 | (long)((ulong)b));
				}
				result = (double)num;
			}
			return result;
		}

		// Token: 0x06000249 RID: 585 RVA: 0x00018094 File Offset: 0x00017094
		public static string EncodeLockIP(string iplist)
		{
			StringBuilder stringBuilder = new StringBuilder(256);
			bool flag = !string.IsNullOrEmpty(iplist.Trim());
			if (flag)
			{
				string[] array = iplist.Split(new char[]
				{
					'\n'
				});
				for (int i = 0; i < array.Length; i++)
				{
					bool flag2 = !string.IsNullOrEmpty(array[i]) && array[i].Contains("----");
					if (flag2)
					{
						string[] array2 = array[i].Split(new string[]
						{
							"----"
						}, StringSplitOptions.RemoveEmptyEntries);
						bool flag3 = array2.Length < 2;
						if (flag3)
						{
							throw new ArgumentException("请填写正确网站黑白名单中的IP地址！");
						}
						bool flag4 = !DataValidator.IsIP(array2[0]) || !DataValidator.IsIP(array2[1]);
						if (flag4)
						{
							throw new ArgumentException("请填写正确网站黑白名单中的IP地址！");
						}
						bool flag5 = i == 0;
						if (flag5)
						{
							stringBuilder.Append(StringHelper.EncodeIP(array2[0]).ToString() + "----" + StringHelper.EncodeIP(array2[1]).ToString());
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

		// Token: 0x0600024A RID: 586 RVA: 0x0001820C File Offset: 0x0001720C
		public static string FilterInvalidChar(string str, FilterOptions options)
		{
			bool flag = string.IsNullOrEmpty(str);
			string result;
			if (flag)
			{
				result = string.Empty;
			}
			else
			{
				StringBuilder stringBuilder = new StringBuilder(str.Length);
				for (int i = 0; i < str.Length; i++)
				{
					int num = (int)str[i];
					bool flag2 = num >= 48 && num <= 57 && (FilterOptions.HoldNumber & options) == FilterOptions.HoldNumber;
					if (flag2)
					{
						stringBuilder.Append(str[i]);
					}
					else
					{
						bool flag3 = ((num >= 65 && num <= 90) || (num >= 97 && num <= 122)) && (FilterOptions.HoldLetter & options) == FilterOptions.HoldLetter;
						if (flag3)
						{
							stringBuilder.Append(str[i]);
						}
						else
						{
							bool flag4 = num >= 19968 && num <= 40869 && (FilterOptions.HoldChinese & options) == FilterOptions.HoldChinese;
							if (flag4)
							{
								stringBuilder.Append(str[i]);
							}
							else
							{
								bool flag5 = ((num >= 65296 && num <= 65305) || (num >= 65313 && num <= 65338) || (num >= 65345 && num <= 65370)) && (FilterOptions.SBCToDBC & options) == FilterOptions.SBCToDBC;
								if (flag5)
								{
									stringBuilder.Append((char)(num - 65248));
								}
							}
						}
					}
				}
				result = stringBuilder.ToString();
			}
			return result;
		}

		// Token: 0x0600024B RID: 587 RVA: 0x00018364 File Offset: 0x00017364
		public static string FilterScript(string conStr, string filterItem)
		{
			string text = conStr.Replace("\r", "{$Chr13}").Replace("\n", "{$Chr10}");
			foreach (string text2 in filterItem.Split(new char[]
			{
				','
			}, StringSplitOptions.RemoveEmptyEntries))
			{
				string text3 = text2;
				string text4 = text3;
				uint num = <PrivateImplementationDetails>.ComputeStringHash(text4);
				if (num <= 1716644298U)
				{
					if (num <= 1248411368U)
					{
						if (num != 370409409U)
						{
							if (num == 1248411368U)
							{
								if (text4 == "Div")
								{
									text = StringHelper.CollectionFilter(text, text2, 3);
								}
							}
						}
						else if (text4 == "Iframe")
						{
							text = StringHelper.CollectionFilter(text, text2, 2);
						}
					}
					else if (num != 1416096886U)
					{
						if (num != 1470231536U)
						{
							if (num == 1716644298U)
							{
								if (text4 == "Script")
								{
									text = StringHelper.CollectionFilter(text, text2, 2);
								}
							}
						}
						else if (text4 == "Html")
						{
							text = StringHelper.StripTags(text);
							bool flag = !string.IsNullOrEmpty(text);
							if (flag)
							{
								text = text.Replace("{$Chr13}", string.Empty).Replace("{$Chr10}", string.Empty).Trim();
							}
							break;
						}
					}
					else if (text4 == "Style")
					{
						text = StringHelper.CollectionFilter(text, text2, 2);
					}
				}
				else if (num <= 3289118412U)
				{
					if (num != 2809814704U)
					{
						if (num != 2879928289U)
						{
							if (num == 3289118412U)
							{
								if (text4 == "A")
								{
									text = StringHelper.CollectionFilter(text, text2, 3);
								}
							}
						}
						else if (text4 == "Span")
						{
							text = StringHelper.CollectionFilter(text, text2, 3);
						}
					}
					else if (text4 == "Font")
					{
						text = StringHelper.CollectionFilter(text, text2, 3);
					}
				}
				else if (num != 3607948159U)
				{
					if (num != 3851314394U)
					{
						if (num == 3882990756U)
						{
							if (text4 == "Img")
							{
								text = StringHelper.CollectionFilter(text, text2, 1);
							}
						}
					}
					else if (text4 == "Object")
					{
						text = StringHelper.CollectionFilter(text, text2, 2);
					}
				}
				else if (text4 == "Table")
				{
					text = StringHelper.CollectionFilter(StringHelper.CollectionFilter(StringHelper.CollectionFilter(StringHelper.CollectionFilter(StringHelper.CollectionFilter(text, text2, 3), "Tbody", 3), "Tr", 3), "Td", 3), "Th", 3);
				}
			}
			return text.Replace("{$Chr13}", "\r").Replace("{$Chr10}", "\n");
		}

		// Token: 0x0600024C RID: 588 RVA: 0x00018694 File Offset: 0x00017694
		public static bool FoundCharInArr(string checkStr, string findStr)
		{
			return StringHelper.FoundCharInArr(checkStr, findStr, ",");
		}

		// Token: 0x0600024D RID: 589 RVA: 0x000186B4 File Offset: 0x000176B4
		public static bool FoundCharInArr(string checkStr, string findStr, string split)
		{
			bool result = false;
			bool flag = string.IsNullOrEmpty(split);
			if (flag)
			{
				split = ",";
			}
			bool flag2 = !string.IsNullOrEmpty(checkStr);
			if (flag2)
			{
				bool flag3 = string.IsNullOrEmpty(checkStr);
				if (flag3)
				{
					return result;
				}
				checkStr = split + checkStr + split;
				bool flag4 = findStr.IndexOf(split, StringComparison.Ordinal) != -1;
				if (flag4)
				{
					string[] array = findStr.Split(new char[]
					{
						Convert.ToChar(split, CultureInfo.CurrentCulture)
					});
					for (int i = 0; i < array.Length; i++)
					{
						bool flag5 = checkStr.Contains(split + array[i] + split);
						if (flag5)
						{
							return true;
						}
					}
					return result;
				}
				bool flag6 = checkStr.Contains(split + findStr + split);
				if (flag6)
				{
					result = true;
				}
			}
			return result;
		}

		// Token: 0x0600024E RID: 590 RVA: 0x00018794 File Offset: 0x00017794
		private static string GetGbkX(char ch)
		{
			string text = ch.ToString();
			bool flag = string.Compare(text, "吖", StringComparison.CurrentCulture) < 0;
			string result;
			if (flag)
			{
				result = text;
			}
			else
			{
				bool flag2 = string.Compare(text, "八", StringComparison.CurrentCulture) < 0;
				if (flag2)
				{
					result = "A";
				}
				else
				{
					bool flag3 = string.Compare(text, "嚓", StringComparison.CurrentCulture) < 0;
					if (flag3)
					{
						result = "B";
					}
					else
					{
						bool flag4 = string.Compare(text, "咑", StringComparison.CurrentCulture) < 0;
						if (flag4)
						{
							result = "C";
						}
						else
						{
							bool flag5 = string.Compare(text, "妸", StringComparison.CurrentCulture) < 0;
							if (flag5)
							{
								result = "D";
							}
							else
							{
								bool flag6 = string.Compare(text, "发", StringComparison.CurrentCulture) < 0;
								if (flag6)
								{
									result = "E";
								}
								else
								{
									bool flag7 = string.Compare(text, "旮", StringComparison.CurrentCulture) < 0;
									if (flag7)
									{
										result = "F";
									}
									else
									{
										bool flag8 = string.Compare(text, "铪", StringComparison.CurrentCulture) < 0;
										if (flag8)
										{
											result = "G";
										}
										else
										{
											bool flag9 = string.Compare(text, "讥", StringComparison.CurrentCulture) < 0;
											if (flag9)
											{
												result = "H";
											}
											else
											{
												bool flag10 = string.Compare(text, "咔", StringComparison.CurrentCulture) < 0;
												if (flag10)
												{
													result = "J";
												}
												else
												{
													bool flag11 = string.Compare(text, "垃", StringComparison.CurrentCulture) < 0;
													if (flag11)
													{
														result = "K";
													}
													else
													{
														bool flag12 = string.Compare(text, "嘸", StringComparison.CurrentCulture) < 0;
														if (flag12)
														{
															result = "L";
														}
														else
														{
															bool flag13 = string.Compare(text, "拏", StringComparison.CurrentCulture) < 0;
															if (flag13)
															{
																result = "M";
															}
															else
															{
																bool flag14 = string.Compare(text, "噢", StringComparison.CurrentCulture) < 0;
																if (flag14)
																{
																	result = "N";
																}
																else
																{
																	bool flag15 = string.Compare(text, "妑", StringComparison.CurrentCulture) < 0;
																	if (flag15)
																	{
																		result = "O";
																	}
																	else
																	{
																		bool flag16 = string.Compare(text, "七", StringComparison.CurrentCulture) < 0;
																		if (flag16)
																		{
																			result = "P";
																		}
																		else
																		{
																			bool flag17 = string.Compare(text, "亽", StringComparison.CurrentCulture) < 0;
																			if (flag17)
																			{
																				result = "Q";
																			}
																			else
																			{
																				bool flag18 = string.Compare(text, "仨", StringComparison.CurrentCulture) < 0;
																				if (flag18)
																				{
																					result = "R";
																				}
																				else
																				{
																					bool flag19 = string.Compare(text, "他", StringComparison.CurrentCulture) < 0;
																					if (flag19)
																					{
																						result = "S";
																					}
																					else
																					{
																						bool flag20 = string.Compare(text, "哇", StringComparison.CurrentCulture) < 0;
																						if (flag20)
																						{
																							result = "T";
																						}
																						else
																						{
																							bool flag21 = string.Compare(text, "夕", StringComparison.CurrentCulture) < 0;
																							if (flag21)
																							{
																								result = "W";
																							}
																							else
																							{
																								bool flag22 = string.Compare(text, "丫", StringComparison.CurrentCulture) < 0;
																								if (flag22)
																								{
																									result = "X";
																								}
																								else
																								{
																									bool flag23 = string.Compare(text, "帀", StringComparison.CurrentCulture) < 0;
																									if (flag23)
																									{
																										result = "Y";
																									}
																									else
																									{
																										bool flag24 = string.Compare(text, "咗", StringComparison.CurrentCulture) < 0;
																										if (flag24)
																										{
																											result = "Z";
																										}
																										else
																										{
																											result = text.ToString();
																										}
																									}
																								}
																							}
																						}
																					}
																				}
																			}
																		}
																	}
																}
															}
														}
													}
												}
											}
										}
									}
								}
							}
						}
					}
				}
			}
			return result;
		}

		// Token: 0x0600024F RID: 591 RVA: 0x00018AB8 File Offset: 0x00017AB8
		public static decimal GetHashKey(string input, FilterOptions options)
		{
			bool flag = string.IsNullOrEmpty(input);
			decimal result;
			if (flag)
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

		// Token: 0x06000250 RID: 592 RVA: 0x00018B58 File Offset: 0x00017B58
		public static string GetInitial(string str)
		{
			str = StringHelper.FilterInvalidChar(str, (FilterOptions)15);
			StringBuilder stringBuilder = new StringBuilder();
			for (int i = 0; i < str.Length; i++)
			{
				int num = (int)str[i];
				bool flag = num < 123;
				if (flag)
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

		// Token: 0x06000251 RID: 593 RVA: 0x00018BD4 File Offset: 0x00017BD4
		public static double GetStringHashKey(string input)
		{
			bool flag = string.IsNullOrEmpty(input);
			double result;
			if (flag)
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

		// Token: 0x06000252 RID: 594 RVA: 0x00018C28 File Offset: 0x00017C28
		public static bool IsIncludeChinese(string inputData)
		{
			Regex regex = new Regex("[一-龥]");
			return regex.Match(inputData).Success;
		}

		// Token: 0x06000253 RID: 595 RVA: 0x00018C54 File Offset: 0x00017C54
		public static string MD5(string input)
		{
			string result;
			using (MD5CryptoServiceProvider md5CryptoServiceProvider = new MD5CryptoServiceProvider())
			{
				result = BitConverter.ToString(md5CryptoServiceProvider.ComputeHash(Encoding.UTF8.GetBytes(input))).Replace("-", string.Empty).ToLower(CultureInfo.CurrentCulture);
			}
			return result;
		}

		// Token: 0x06000254 RID: 596 RVA: 0x00018CB8 File Offset: 0x00017CB8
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
				bool flag = text.Length >= 9;
				if (flag)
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

		// Token: 0x06000255 RID: 597 RVA: 0x00018D98 File Offset: 0x00017D98
		public static string MD5GB2312(string input)
		{
			string result;
			using (MD5CryptoServiceProvider md5CryptoServiceProvider = new MD5CryptoServiceProvider())
			{
				result = BitConverter.ToString(md5CryptoServiceProvider.ComputeHash(Encoding.GetEncoding("gb2312").GetBytes(input))).Replace("-", string.Empty).ToLower(CultureInfo.CurrentCulture);
			}
			return result;
		}

		// Token: 0x06000256 RID: 598 RVA: 0x00018E00 File Offset: 0x00017E00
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

		// Token: 0x06000257 RID: 599 RVA: 0x00018FA0 File Offset: 0x00017FA0
		public static string ReplaceChar(string source, char replace, char newchar)
		{
			StringBuilder stringBuilder = new StringBuilder();
			bool flag = string.IsNullOrEmpty(source);
			string result;
			if (flag)
			{
				result = stringBuilder.ToString();
			}
			else
			{
				source = source.Trim();
				bool flag2 = source.Contains(replace.ToString());
				if (flag2)
				{
					for (int i = 0; i < source.Length; i++)
					{
						bool flag3 = source[i] == replace;
						if (flag3)
						{
							bool flag4 = i < source.Length - 1 && source[i] != source[i + 1];
							if (flag4)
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

		// Token: 0x06000258 RID: 600 RVA: 0x0001907C File Offset: 0x0001807C
		public static string ReplaceIgnoreCase(string input, string oldValue, string newValue)
		{
			return Strings.Replace(input, oldValue, newValue, 1, -1, CompareMethod.Text);
		}

		// Token: 0x06000259 RID: 601 RVA: 0x0001909C File Offset: 0x0001809C
		public static string Sha1(string input)
		{
			string result;
			using (SHA1CryptoServiceProvider sha1CryptoServiceProvider = new SHA1CryptoServiceProvider())
			{
				result = BitConverter.ToString(sha1CryptoServiceProvider.ComputeHash(Encoding.UTF8.GetBytes(input))).Replace("-", string.Empty).ToLower(CultureInfo.CurrentCulture);
			}
			return result;
		}

		// Token: 0x0600025A RID: 602 RVA: 0x00019100 File Offset: 0x00018100
		public static string StripTags(string input)
		{
			Regex regex = new Regex("<([^<]|\n)+?>");
			return regex.Replace(input, string.Empty);
		}

		// Token: 0x0600025B RID: 603 RVA: 0x0001912C File Offset: 0x0001812C
		public static string SubString(string demand, int length, string substitute)
		{
			demand = DataSecurity.HtmlDecode(demand);
			bool flag = Encoding.Default.GetBytes(demand).Length <= length;
			string result;
			if (flag)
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
					bool flag2 = bytes[i] == 63;
					if (flag2)
					{
						num += 2;
					}
					else
					{
						num++;
					}
					bool flag3 = num > length;
					if (flag3)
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

		// Token: 0x0600025C RID: 604 RVA: 0x000191F4 File Offset: 0x000181F4
		public static int SubStringLength(string demand)
		{
			bool flag = string.IsNullOrEmpty(demand);
			int result;
			if (flag)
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
					bool flag2 = bytes[i] == 63;
					if (flag2)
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

		// Token: 0x0600025D RID: 605 RVA: 0x00019260 File Offset: 0x00018260
		public static string Trim(string returnStr)
		{
			bool flag = !string.IsNullOrEmpty(returnStr);
			string result;
			if (flag)
			{
				result = returnStr.Trim();
			}
			else
			{
				result = string.Empty;
			}
			return result;
		}

		// Token: 0x0600025E RID: 606 RVA: 0x00019290 File Offset: 0x00018290
		public static bool ValidateMD5(string password, string encryptedValue)
		{
			bool flag = string.Compare(password, encryptedValue, StringComparison.Ordinal) != 0;
			return !flag || string.Compare(password, encryptedValue.Substring(8, 16), StringComparison.Ordinal) == 0;
		}

		// Token: 0x0600025F RID: 607 RVA: 0x000192CC File Offset: 0x000182CC
		public static string SubString(string toSub, int startIndex, int length)
		{
			byte[] bytes = Encoding.Default.GetBytes(toSub);
			string result = toSub;
			bool flag = length > 0 && bytes.Length > length;
			if (flag)
			{
				result = Encoding.Default.GetString(bytes, startIndex, length);
			}
			return result;
		}

		// Token: 0x06000260 RID: 608 RVA: 0x00019310 File Offset: 0x00018310
		public static string CutString(string inputString, int len)
		{
			bool flag = string.IsNullOrEmpty(inputString);
			string result;
			if (flag)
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
					bool flag2 = bytes[i] == 63;
					if (flag2)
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
					bool flag3 = num > len;
					if (flag3)
					{
						break;
					}
				}
				byte[] bytes2 = Encoding.Default.GetBytes(inputString);
				bool flag4 = bytes2.Length > len;
				if (flag4)
				{
					text += "…";
				}
				result = text;
			}
			return result;
		}

		// Token: 0x06000261 RID: 609 RVA: 0x000193E4 File Offset: 0x000183E4
		public static string DropHTML(string Htmlstring)
		{
			bool flag = string.IsNullOrEmpty(Htmlstring);
			string result;
			if (flag)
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

		// Token: 0x06000262 RID: 610 RVA: 0x00019574 File Offset: 0x00018574
		public static string DropHTML(string Htmlstring, int strLen)
		{
			return StringHelper.CutString(StringHelper.DropHTML(Htmlstring), strLen);
		}

		// Token: 0x06000263 RID: 611 RVA: 0x00019594 File Offset: 0x00018594
		public static string ToText(string htmlString)
		{
			htmlString = Regex.Replace(htmlString, "<", "&lt;", RegexOptions.IgnoreCase);
			htmlString = Regex.Replace(htmlString, ">", "&gt;", RegexOptions.IgnoreCase);
			htmlString = Regex.Replace(htmlString, "\\\\", "&quot;", RegexOptions.IgnoreCase);
			htmlString = Regex.Replace(htmlString, "'", "&#39;", RegexOptions.IgnoreCase);
			return htmlString;
		}

		// Token: 0x06000264 RID: 612 RVA: 0x000195F4 File Offset: 0x000185F4
		public static string ToHtml(string str)
		{
			str = Regex.Replace(str, "&lt;", "<", RegexOptions.IgnoreCase);
			str = Regex.Replace(str, "&gt;", ">", RegexOptions.IgnoreCase);
			str = Regex.Replace(str, "&quot;", "\\\\", RegexOptions.IgnoreCase);
			str = Regex.Replace(str, "&#39;", "'", RegexOptions.IgnoreCase);
			return str;
		}

		// Token: 0x06000265 RID: 613 RVA: 0x00019654 File Offset: 0x00018654
		public static string FilterIllegalWords(string str)
		{
			string[] array = ConfigHelper.GetConfigString("FilterWord").Split(new char[]
			{
				'|'
			});
			bool flag = array.Length != 0;
			if (flag)
			{
				foreach (string text in array)
				{
					str = str.Replace(text, "".PadLeft(text.Length, '*'));
				}
			}
			return str;
		}
	}
}
