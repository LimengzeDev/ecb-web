using System;
using System.Globalization;
using System.Net;
using System.Text;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.UI.WebControls;

namespace YunEdu.Common
{
	// Token: 0x0200003E RID: 62
	public class PageValidate
	{
		// Token: 0x0600021C RID: 540 RVA: 0x00016CC0 File Offset: 0x00015CC0
		public static string FetchInputDigit(HttpRequest req, string inputKey, int maxLen)
		{
			string text = string.Empty;
			bool flag = inputKey != null && inputKey != string.Empty;
			if (flag)
			{
				text = req.QueryString[inputKey];
				bool flag2 = text == null;
				if (flag2)
				{
					text = req.Form[inputKey];
				}
				bool flag3 = text != null;
				if (flag3)
				{
					text = PageValidate.SqlText(text, maxLen);
					bool flag4 = !PageValidate.IsNumber(text);
					if (flag4)
					{
						text = string.Empty;
					}
				}
			}
			bool flag5 = text == null;
			if (flag5)
			{
				text = string.Empty;
			}
			return text;
		}

		// Token: 0x0600021D RID: 541 RVA: 0x00016D4C File Offset: 0x00015D4C
		public static bool IsNumber(string inputData)
		{
			Match match = PageValidate.RegNumber.Match(inputData);
			return match.Success;
		}

		// Token: 0x0600021E RID: 542 RVA: 0x00016D70 File Offset: 0x00015D70
		public static bool IsDateTime(string inputData)
		{
			bool success = PageValidate.RegDateTime1.Match(inputData).Success;
			bool result;
			if (success)
			{
				result = true;
			}
			else
			{
				bool success2 = PageValidate.RegDateTime2.Match(inputData).Success;
				if (success2)
				{
					result = true;
				}
				else
				{
					bool success3 = PageValidate.RegDateTime3.Match(inputData).Success;
					result = success3;
				}
			}
			return result;
		}

		// Token: 0x0600021F RID: 543 RVA: 0x00016DCC File Offset: 0x00015DCC
		public static bool IsNumberSign(string inputData)
		{
			Match match = PageValidate.RegNumberSign.Match(inputData);
			return match.Success;
		}

		// Token: 0x06000220 RID: 544 RVA: 0x00016DF0 File Offset: 0x00015DF0
		public static bool IsDecimal(string inputData)
		{
			Match match = PageValidate.RegDecimal.Match(inputData);
			return match.Success;
		}

		// Token: 0x06000221 RID: 545 RVA: 0x00016E14 File Offset: 0x00015E14
		public static bool IsDecimalSign(string inputData)
		{
			Match match = PageValidate.RegDecimalSign.Match(inputData);
			return match.Success;
		}

		// Token: 0x06000222 RID: 546 RVA: 0x00016E38 File Offset: 0x00015E38
		public static bool IsHasCHZN(string inputData)
		{
			Match match = PageValidate.RegCHZN.Match(inputData);
			return match.Success;
		}

		// Token: 0x06000223 RID: 547 RVA: 0x00016E5C File Offset: 0x00015E5C
		public static bool IsEmail(string inputData)
		{
			Match match = PageValidate.RegEmail.Match(inputData);
			return match.Success;
		}

		// Token: 0x06000224 RID: 548 RVA: 0x00016E80 File Offset: 0x00015E80
		public static string SqlText(string sqlInput, int maxLength)
		{
			bool flag = sqlInput != null && sqlInput != string.Empty;
			if (flag)
			{
				sqlInput = sqlInput.Trim();
				bool flag2 = sqlInput.Length > maxLength;
				if (flag2)
				{
					sqlInput = sqlInput.Substring(0, maxLength);
				}
			}
			return sqlInput;
		}

		// Token: 0x06000225 RID: 549 RVA: 0x00016ECC File Offset: 0x00015ECC
		public static string HtmlEncode(string inputData)
		{
			return HttpUtility.HtmlEncode(inputData);
		}

		// Token: 0x06000226 RID: 550 RVA: 0x00016EE4 File Offset: 0x00015EE4
		public static void SetLabel(Label lbl, string txtInput)
		{
			lbl.Text = PageValidate.HtmlEncode(txtInput);
		}

		// Token: 0x06000227 RID: 551 RVA: 0x00016EF4 File Offset: 0x00015EF4
		public static void SetLabel(Label lbl, object inputObj)
		{
			PageValidate.SetLabel(lbl, inputObj.ToString());
		}

		// Token: 0x06000228 RID: 552 RVA: 0x00016F04 File Offset: 0x00015F04
		public static string InputText(string inputString, int maxLength)
		{
			StringBuilder stringBuilder = new StringBuilder();
			bool flag = inputString != null && inputString != string.Empty;
			if (flag)
			{
				inputString = inputString.Trim();
				bool flag2 = inputString.Length > maxLength;
				if (flag2)
				{
					inputString = inputString.Substring(0, maxLength);
				}
				for (int i = 0; i < inputString.Length; i++)
				{
					char c = inputString[i];
					char c2 = c;
					if (c2 != '"')
					{
						if (c2 != '<')
						{
							if (c2 != '>')
							{
								stringBuilder.Append(inputString[i]);
							}
							else
							{
								stringBuilder.Append("&gt;");
							}
						}
						else
						{
							stringBuilder.Append("&lt;");
						}
					}
					else
					{
						stringBuilder.Append("&quot;");
					}
				}
				stringBuilder.Replace("'", " ");
			}
			return stringBuilder.ToString();
		}

		// Token: 0x06000229 RID: 553 RVA: 0x00016FE8 File Offset: 0x00015FE8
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

		// Token: 0x0600022A RID: 554 RVA: 0x0001707C File Offset: 0x0001607C
		public static string Decode(string str)
		{
			str = str.Replace("<br>", "\n");
			str = str.Replace("&gt;", ">");
			str = str.Replace("&lt;", "<");
			str = str.Replace("&nbsp;", " ");
			str = str.Replace("&quot;", "\"");
			return str;
		}

		// Token: 0x0600022B RID: 555 RVA: 0x000170EC File Offset: 0x000160EC
		public static string RemoveHtmlTag(string strHtml)
		{
			Regex regex = new Regex("<.+?>", RegexOptions.IgnoreCase);
			return regex.Replace(strHtml, "");
		}

		// Token: 0x0600022C RID: 556 RVA: 0x00017118 File Offset: 0x00016118
		public bool CheckIdNumber(string strIdNumber, int intIdNumberLength)
		{
			bool flag = intIdNumberLength < 18 || intIdNumberLength > 18;
			bool result;
			if (flag)
			{
				result = false;
			}
			else
			{
				bool flag2 = !Regex.IsMatch(strIdNumber.Substring(0, 16), "^-?\\d+$");
				if (flag2)
				{
					result = false;
				}
				else
				{
					int num = 0;
					int[] array = new int[]
					{
						7,
						9,
						10,
						5,
						8,
						4,
						2,
						1,
						6,
						3,
						7,
						9,
						10,
						5,
						8,
						4,
						2
					};
					for (int i = 0; i < intIdNumberLength - 1; i++)
					{
						num += Convert.ToInt32(strIdNumber.Substring(i, 1)) * array[i];
					}
					string a = "";
					switch (num % 11)
					{
					case 0:
						a = "1";
						break;
					case 1:
						a = "0";
						break;
					case 2:
						a = "X";
						break;
					case 3:
						a = "9";
						break;
					case 4:
						a = "8";
						break;
					case 5:
						a = "7";
						break;
					case 6:
						a = "6";
						break;
					case 7:
						a = "5";
						break;
					case 8:
						a = "4";
						break;
					case 9:
						a = "3";
						break;
					case 10:
						a = "2";
						break;
					}
					bool flag3 = a == strIdNumber.Substring(17, 1);
					result = flag3;
				}
			}
			return result;
		}

		// Token: 0x0600022D RID: 557 RVA: 0x00017280 File Offset: 0x00016280
		public static bool CheckIDCard(string Id)
		{
			bool flag = Id.Length == 18;
			bool result;
			if (flag)
			{
				bool flag2 = PageValidate.CheckIDCard18(Id);
				result = flag2;
			}
			else
			{
				bool flag3 = Id.Length == 15;
				if (flag3)
				{
					bool flag4 = PageValidate.CheckIDCard15(Id);
					result = flag4;
				}
				else
				{
					result = false;
				}
			}
			return result;
		}

		// Token: 0x0600022E RID: 558 RVA: 0x000172CC File Offset: 0x000162CC
		private static bool CheckIDCard18(string Id)
		{
			long num = 0L;
			bool flag = !long.TryParse(Id.Remove(17), out num) || (double)num < Math.Pow(10.0, 16.0) || !long.TryParse(Id.Replace('x', '0').Replace('X', '0'), out num);
			bool result;
			if (flag)
			{
				result = false;
			}
			else
			{
				string text = "11x22x35x44x53x12x23x36x45x54x13x31x37x46x61x14x32x41x50x62x15x33x42x51x63x21x34x43x52x64x65x71x81x82x91";
				bool flag2 = text.IndexOf(Id.Remove(2)) == -1;
				if (flag2)
				{
					result = false;
				}
				else
				{
					string s = Id.Substring(6, 8).Insert(6, "-").Insert(4, "-");
					DateTime dateTime = default(DateTime);
					bool flag3 = !DateTime.TryParse(s, out dateTime);
					result = !flag3;
				}
			}
			return result;
		}

		// Token: 0x0600022F RID: 559 RVA: 0x0001739C File Offset: 0x0001639C
		private static bool CheckIDCard15(string Id)
		{
			long num = 0L;
			bool flag = !long.TryParse(Id, out num) || (double)num < Math.Pow(10.0, 14.0);
			bool result;
			if (flag)
			{
				result = false;
			}
			else
			{
				string text = "11x22x35x44x53x12x23x36x45x54x13x31x37x46x61x14x32x41x50x62x15x33x42x51x63x21x34x43x52x64x65x71x81x82x91";
				bool flag2 = text.IndexOf(Id.Remove(2)) == -1;
				if (flag2)
				{
					result = false;
				}
				else
				{
					string s = Id.Substring(6, 6).Insert(4, "-").Insert(2, "-");
					DateTime dateTime = default(DateTime);
					bool flag3 = !DateTime.TryParse(s, out dateTime);
					result = !flag3;
				}
			}
			return result;
		}

		// Token: 0x06000230 RID: 560 RVA: 0x00017448 File Offset: 0x00016448
		public static string SafeLongFilter(string text, long defaultValue, char split = ',')
		{
			bool flag = text.Trim().Length < 1;
			string result;
			if (flag)
			{
				result = defaultValue.ToString(CultureInfo.InvariantCulture);
			}
			else
			{
				string[] array = text.Split(new char[]
				{
					split
				}, StringSplitOptions.RemoveEmptyEntries);
				bool flag2 = array.Length < 1;
				if (flag2)
				{
					result = defaultValue.ToString(CultureInfo.InvariantCulture);
				}
				else
				{
					for (int i = 0; i < array.Length; i++)
					{
						long num;
						bool flag3 = long.TryParse(array[i], out num);
						if (flag3)
						{
							array[i] = num.ToString(CultureInfo.InvariantCulture);
						}
						else
						{
							array[i] = defaultValue.ToString(CultureInfo.InvariantCulture);
						}
					}
					result = string.Join(split.ToString(CultureInfo.InvariantCulture), array);
				}
			}
			return result;
		}

		// Token: 0x06000231 RID: 561 RVA: 0x0001750C File Offset: 0x0001650C
		public static bool IsMobilePhone(object MobilePhone)
		{
			bool flag = MobilePhone != null && MobilePhone.ToString() != "";
			return flag && Regex.IsMatch(MobilePhone.ToString().Trim(), "^[1][0-9][0-9]{9}$");
		}

		// Token: 0x06000232 RID: 562 RVA: 0x00017554 File Offset: 0x00016554
		public static bool UrlCheck(string strUrl)
		{
			bool flag = !strUrl.Contains("http://") && !strUrl.Contains("https://");
			if (flag)
			{
				strUrl = "http://" + strUrl;
			}
			bool result;
			try
			{
				HttpWebRequest httpWebRequest = (HttpWebRequest)WebRequest.Create(strUrl);
				httpWebRequest.Method = "HEAD";
				httpWebRequest.Timeout = 10000;
				HttpWebResponse httpWebResponse = (HttpWebResponse)httpWebRequest.GetResponse();
				result = (httpWebResponse.StatusCode == HttpStatusCode.OK);
			}
			catch
			{
				result = false;
			}
			return result;
		}

		// Token: 0x0400009B RID: 155
		private static Regex RegNumber = new Regex("^[0-9]+$");

		// Token: 0x0400009C RID: 156
		private static Regex RegNumberSign = new Regex("^[+-]?[0-9]+$");

		// Token: 0x0400009D RID: 157
		private static Regex RegDecimal = new Regex("^[0-9]+[.]?[0-9]+$");

		// Token: 0x0400009E RID: 158
		private static Regex RegDecimalSign = new Regex("^[+-]?[0-9]+[.]?[0-9]+$");

		// Token: 0x0400009F RID: 159
		private static Regex RegEmail = new Regex("^[\\w-]+@[\\w-]+\\.(com|net|org|edu|mil|tv|biz|info)$");

		// Token: 0x040000A0 RID: 160
		private static Regex RegCHZN = new Regex("[一-龥]");

		// Token: 0x040000A1 RID: 161
		private static Regex RegDateTime1 = new Regex("[0-9]{4}\\-[0-9]{1,2}\\-[0-9]{1,2} [0-9]{2}\\:[0-9]{2}\\:[0-9]{2}");

		// Token: 0x040000A2 RID: 162
		private static Regex RegDateTime2 = new Regex("^((((1[6-9]|[2-9]\\d)\\d{2})-(0?[13578]|1[02])-(0?[1-9]|[12]\\d|3[01]))|(((1[6-9]|[2-9]\\d)\\d{2})-(0?[13456789]|1[012])-(0?[1-9]|[12]\\d|30))|(((1[6-9]|[2-9]\\d)\\d{2})-0?2-(0?[1-9]|1\\d|2[0-8]))|(((1[6-9]|[2-9]\\d)(0[48]|[2468][048]|[13579][26])|((16|[2468][048]|[3579][26])00))-0?2-29-))$");

		// Token: 0x040000A3 RID: 163
		private static Regex RegDateTime3 = new Regex("=/^((20|21|22|23|[0-1]\\d)\\:[0-5][0-9])(\\:[0-5][0-9])?$/");
	}
}
