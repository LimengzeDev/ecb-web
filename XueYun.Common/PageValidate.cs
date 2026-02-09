using System;
using System.Globalization;
using System.Net;
using System.Text;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.UI.WebControls;

namespace XueYun.Common
{
	// Token: 0x0200002C RID: 44
	public class PageValidate
	{
		// Token: 0x0600010A RID: 266 RVA: 0x0000A29C File Offset: 0x0000849C
		public static string FetchInputDigit(HttpRequest req, string inputKey, int maxLen)
		{
			string text = string.Empty;
			if (inputKey != null && inputKey != string.Empty)
			{
				text = req.QueryString[inputKey];
				if (null == text)
				{
					text = req.Form[inputKey];
				}
				if (null != text)
				{
					text = PageValidate.SqlText(text, maxLen);
					if (!PageValidate.IsNumber(text))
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

		// Token: 0x0600010B RID: 267 RVA: 0x0000A328 File Offset: 0x00008528
		public static bool IsNumber(string inputData)
		{
			Match match = PageValidate.RegNumber.Match(inputData);
			return match.Success;
		}

		// Token: 0x0600010C RID: 268 RVA: 0x0000A34C File Offset: 0x0000854C
		public static bool IsDateTime(string inputData)
		{
			return PageValidate.RegDateTime1.Match(inputData).Success || PageValidate.RegDateTime2.Match(inputData).Success || PageValidate.RegDateTime3.Match(inputData).Success;
		}

		// Token: 0x0600010D RID: 269 RVA: 0x0000A3B0 File Offset: 0x000085B0
		public static bool IsNumberSign(string inputData)
		{
			Match match = PageValidate.RegNumberSign.Match(inputData);
			return match.Success;
		}

		// Token: 0x0600010E RID: 270 RVA: 0x0000A3D4 File Offset: 0x000085D4
		public static bool IsDecimal(string inputData)
		{
			Match match = PageValidate.RegDecimal.Match(inputData);
			return match.Success;
		}

		// Token: 0x0600010F RID: 271 RVA: 0x0000A3F8 File Offset: 0x000085F8
		public static bool IsDecimalSign(string inputData)
		{
			Match match = PageValidate.RegDecimalSign.Match(inputData);
			return match.Success;
		}

		// Token: 0x06000110 RID: 272 RVA: 0x0000A41C File Offset: 0x0000861C
		public static bool IsHasCHZN(string inputData)
		{
			Match match = PageValidate.RegCHZN.Match(inputData);
			return match.Success;
		}

		// Token: 0x06000111 RID: 273 RVA: 0x0000A440 File Offset: 0x00008640
		public static bool IsEmail(string inputData)
		{
			Match match = PageValidate.RegEmail.Match(inputData);
			return match.Success;
		}

		// Token: 0x06000112 RID: 274 RVA: 0x0000A464 File Offset: 0x00008664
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

		// Token: 0x06000113 RID: 275 RVA: 0x0000A4B4 File Offset: 0x000086B4
		public static string HtmlEncode(string inputData)
		{
			return HttpUtility.HtmlEncode(inputData);
		}

		// Token: 0x06000114 RID: 276 RVA: 0x0000A4CC File Offset: 0x000086CC
		public static void SetLabel(Label lbl, string txtInput)
		{
			lbl.Text = PageValidate.HtmlEncode(txtInput);
		}

		// Token: 0x06000115 RID: 277 RVA: 0x0000A4DC File Offset: 0x000086DC
		public static void SetLabel(Label lbl, object inputObj)
		{
			PageValidate.SetLabel(lbl, inputObj.ToString());
		}

		// Token: 0x06000116 RID: 278 RVA: 0x0000A4EC File Offset: 0x000086EC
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
							goto IL_AC;
						case '>':
							stringBuilder.Append("&gt;");
							goto IL_AC;
						}
						stringBuilder.Append(inputString[i]);
					}
					else
					{
						stringBuilder.Append("&quot;");
					}
					IL_AC:;
				}
				stringBuilder.Replace("'", " ");
			}
			return stringBuilder.ToString();
		}

		// Token: 0x06000117 RID: 279 RVA: 0x0000A5D4 File Offset: 0x000087D4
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

		// Token: 0x06000118 RID: 280 RVA: 0x0000A668 File Offset: 0x00008868
		public static string Decode(string str)
		{
			str = str.Replace("<br>", "\n");
			str = str.Replace("&gt;", ">");
			str = str.Replace("&lt;", "<");
			str = str.Replace("&nbsp;", " ");
			str = str.Replace("&quot;", "\"");
			return str;
		}

		// Token: 0x06000119 RID: 281 RVA: 0x0000A6D8 File Offset: 0x000088D8
		public static string RemoveHtmlTag(string strHtml)
		{
			Regex regex = new Regex("<.+?>", RegexOptions.IgnoreCase);
			return regex.Replace(strHtml, "");
		}

		// Token: 0x0600011A RID: 282 RVA: 0x0000A74C File Offset: 0x0000894C
		public bool CheckIdNumber(string strIdNumber, int intIdNumberLength)
		{
			bool result;
			if (intIdNumberLength < 18 || intIdNumberLength > 18)
			{
				result = false;
			}
			else if (!Regex.IsMatch(strIdNumber.Substring(0, 16), "^-?\\d+$"))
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
				result = (a == strIdNumber.Substring(17, 1));
			}
			return result;
		}

		// Token: 0x0600011B RID: 283 RVA: 0x0000A8B0 File Offset: 0x00008AB0
		public static bool CheckIDCard(string Id)
		{
			bool result;
			if (Id.Length == 18)
			{
				bool flag = PageValidate.CheckIDCard18(Id);
				result = flag;
			}
			else if (Id.Length == 15)
			{
				bool flag = PageValidate.CheckIDCard15(Id);
				result = flag;
			}
			else
			{
				result = false;
			}
			return result;
		}

		// Token: 0x0600011C RID: 284 RVA: 0x0000A900 File Offset: 0x00008B00
		private static bool CheckIDCard18(string Id)
		{
			long num = 0L;
			bool result;
			if (!long.TryParse(Id.Remove(17), out num) || (double)num < Math.Pow(10.0, 16.0) || !long.TryParse(Id.Replace('x', '0').Replace('X', '0'), out num))
			{
				result = false;
			}
			else
			{
				string text = "11x22x35x44x53x12x23x36x45x54x13x31x37x46x61x14x32x41x50x62x15x33x42x51x63x21x34x43x52x64x65x71x81x82x91";
				if (text.IndexOf(Id.Remove(2)) == -1)
				{
					result = false;
				}
				else
				{
					string s = Id.Substring(6, 8).Insert(6, "-").Insert(4, "-");
					DateTime dateTime = default(DateTime);
					result = DateTime.TryParse(s, out dateTime);
				}
			}
			return result;
		}

		// Token: 0x0600011D RID: 285 RVA: 0x0000A9D0 File Offset: 0x00008BD0
		private static bool CheckIDCard15(string Id)
		{
			long num = 0L;
			bool result;
			if (!long.TryParse(Id, out num) || (double)num < Math.Pow(10.0, 14.0))
			{
				result = false;
			}
			else
			{
				string text = "11x22x35x44x53x12x23x36x45x54x13x31x37x46x61x14x32x41x50x62x15x33x42x51x63x21x34x43x52x64x65x71x81x82x91";
				if (text.IndexOf(Id.Remove(2)) == -1)
				{
					result = false;
				}
				else
				{
					string s = Id.Substring(6, 6).Insert(4, "-").Insert(2, "-");
					DateTime dateTime = default(DateTime);
					result = DateTime.TryParse(s, out dateTime);
				}
			}
			return result;
		}

		// Token: 0x0600011E RID: 286 RVA: 0x0000AA80 File Offset: 0x00008C80
		public static string SafeLongFilter(string text, long defaultValue, char split = ',')
		{
			string result;
			if (text.Trim().Length < 1)
			{
				result = defaultValue.ToString(CultureInfo.InvariantCulture);
			}
			else
			{
				string[] array = text.Split(new char[]
				{
					split
				}, StringSplitOptions.RemoveEmptyEntries);
				if (array.Length < 1)
				{
					result = defaultValue.ToString(CultureInfo.InvariantCulture);
				}
				else
				{
					for (int i = 0; i < array.Length; i++)
					{
						long num;
						if (long.TryParse(array[i], out num))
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

		// Token: 0x0600011F RID: 287 RVA: 0x0000AB4C File Offset: 0x00008D4C
		public static bool IsMobilePhone(object MobilePhone)
		{
			return MobilePhone != null && MobilePhone.ToString() != "" && Regex.IsMatch(MobilePhone.ToString().Trim(), "^[1][34578][0-9]{9}$");
		}

		// Token: 0x06000120 RID: 288 RVA: 0x0000AB98 File Offset: 0x00008D98
		public static bool UrlCheck(string strUrl)
		{
			if (!strUrl.Contains("http://") && !strUrl.Contains("https://"))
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

		// Token: 0x040000A9 RID: 169
		private static Regex RegNumber = new Regex("^[0-9]+$");

		// Token: 0x040000AA RID: 170
		private static Regex RegNumberSign = new Regex("^[+-]?[0-9]+$");

		// Token: 0x040000AB RID: 171
		private static Regex RegDecimal = new Regex("^[0-9]+[.]?[0-9]+$");

		// Token: 0x040000AC RID: 172
		private static Regex RegDecimalSign = new Regex("^[+-]?[0-9]+[.]?[0-9]+$");

		// Token: 0x040000AD RID: 173
		private static Regex RegEmail = new Regex("^[\\w-]+@[\\w-]+\\.(com|net|org|edu|mil|tv|biz|info)$");

		// Token: 0x040000AE RID: 174
		private static Regex RegCHZN = new Regex("[一-龥]");

		// Token: 0x040000AF RID: 175
		private static Regex RegDateTime1 = new Regex("[0-9]{4}\\-[0-9]{1,2}\\-[0-9]{1,2} [0-9]{2}\\:[0-9]{2}\\:[0-9]{2}");

		// Token: 0x040000B0 RID: 176
		private static Regex RegDateTime2 = new Regex("^((((1[6-9]|[2-9]\\d)\\d{2})-(0?[13578]|1[02])-(0?[1-9]|[12]\\d|3[01]))|(((1[6-9]|[2-9]\\d)\\d{2})-(0?[13456789]|1[012])-(0?[1-9]|[12]\\d|30))|(((1[6-9]|[2-9]\\d)\\d{2})-0?2-(0?[1-9]|1\\d|2[0-8]))|(((1[6-9]|[2-9]\\d)(0[48]|[2468][048]|[13579][26])|((16|[2468][048]|[3579][26])00))-0?2-29-))$");

		// Token: 0x040000B1 RID: 177
		private static Regex RegDateTime3 = new Regex("=/^((20|21|22|23|[0-1]\\d)\\:[0-5][0-9])(\\:[0-5][0-9])?$/");
	}
}
