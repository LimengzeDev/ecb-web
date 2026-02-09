using System;
using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.UI.WebControls;

namespace OA.Common
{
	// Token: 0x0200002E RID: 46
	public class PageValidate
	{
		// Token: 0x0600011C RID: 284 RVA: 0x0000745C File Offset: 0x0000565C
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

		// Token: 0x0600011D RID: 285 RVA: 0x000074C0 File Offset: 0x000056C0
		public static bool IsNumber(string inputData)
		{
			Match match = PageValidate.RegNumber.Match(inputData);
			return match.Success;
		}

		// Token: 0x0600011E RID: 286 RVA: 0x000074DF File Offset: 0x000056DF
		public static bool IsDateTime(string inputData)
		{
			return PageValidate.RegDateTime1.Match(inputData).Success || PageValidate.RegDateTime2.Match(inputData).Success || PageValidate.RegDateTime3.Match(inputData).Success;
		}

		// Token: 0x0600011F RID: 287 RVA: 0x00007520 File Offset: 0x00005720
		public static bool IsNumberSign(string inputData)
		{
			Match match = PageValidate.RegNumberSign.Match(inputData);
			return match.Success;
		}

		// Token: 0x06000120 RID: 288 RVA: 0x00007540 File Offset: 0x00005740
		public static bool IsDecimal(string inputData)
		{
			Match match = PageValidate.RegDecimal.Match(inputData);
			return match.Success;
		}

		// Token: 0x06000121 RID: 289 RVA: 0x00007560 File Offset: 0x00005760
		public static bool IsDecimalSign(string inputData)
		{
			Match match = PageValidate.RegDecimalSign.Match(inputData);
			return match.Success;
		}

		// Token: 0x06000122 RID: 290 RVA: 0x00007580 File Offset: 0x00005780
		public static bool IsHasCHZN(string inputData)
		{
			Match match = PageValidate.RegCHZN.Match(inputData);
			return match.Success;
		}

		// Token: 0x06000123 RID: 291 RVA: 0x000075A0 File Offset: 0x000057A0
		public static bool IsEmail(string inputData)
		{
			Match match = PageValidate.RegEmail.Match(inputData);
			return match.Success;
		}

		// Token: 0x06000124 RID: 292 RVA: 0x000075BF File Offset: 0x000057BF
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

		// Token: 0x06000125 RID: 293 RVA: 0x000075ED File Offset: 0x000057ED
		public static string HtmlEncode(string inputData)
		{
			return HttpUtility.HtmlEncode(inputData);
		}

		// Token: 0x06000126 RID: 294 RVA: 0x000075F5 File Offset: 0x000057F5
		public static void SetLabel(Label lbl, string txtInput)
		{
			lbl.Text = PageValidate.HtmlEncode(txtInput);
		}

		// Token: 0x06000127 RID: 295 RVA: 0x00007603 File Offset: 0x00005803
		public static void SetLabel(Label lbl, object inputObj)
		{
			PageValidate.SetLabel(lbl, inputObj.ToString());
		}

		// Token: 0x06000128 RID: 296 RVA: 0x00007614 File Offset: 0x00005814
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

		// Token: 0x06000129 RID: 297 RVA: 0x000076DC File Offset: 0x000058DC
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

		// Token: 0x0600012A RID: 298 RVA: 0x00007768 File Offset: 0x00005968
		public static string Decode(string str)
		{
			str = str.Replace("<br>", "\n");
			str = str.Replace("&gt;", ">");
			str = str.Replace("&lt;", "<");
			str = str.Replace("&nbsp;", " ");
			str = str.Replace("&quot;", "\"");
			return str;
		}

		// Token: 0x0600012B RID: 299 RVA: 0x000077D0 File Offset: 0x000059D0
		public static string RemoveHtmlTag(string strHtml)
		{
			Regex regex = new Regex("<.+?>", RegexOptions.IgnoreCase);
			return regex.Replace(strHtml, "");
		}

		// Token: 0x0600012C RID: 300 RVA: 0x0000783C File Offset: 0x00005A3C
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

		// Token: 0x0600012D RID: 301 RVA: 0x0000796C File Offset: 0x00005B6C
		public static bool CheckIDCard(string Id)
		{
			if (Id.Length == 18)
			{
				return PageValidate.CheckIDCard18(Id);
			}
			return Id.Length == 15 && PageValidate.CheckIDCard15(Id);
		}

		// Token: 0x0600012E RID: 302 RVA: 0x000079A0 File Offset: 0x00005BA0
		private static bool CheckIDCard18(string Id)
		{
			long num = 0L;
			if (!long.TryParse(Id.Remove(17), out num) || (double)num < Math.Pow(10.0, 16.0) || !long.TryParse(Id.Replace('x', '0').Replace('X', '0'), out num))
			{
				return false;
			}
			string text = "11x22x35x44x53x12x23x36x45x54x13x31x37x46x61x14x32x41x50x62x15x33x42x51x63x21x34x43x52x64x65x71x81x82x91";
			if (text.IndexOf(Id.Remove(2)) == -1)
			{
				return false;
			}
			string s = Id.Substring(6, 8).Insert(6, "-").Insert(4, "-");
			DateTime dateTime = default(DateTime);
			if (!DateTime.TryParse(s, out dateTime))
			{
				return false;
			}
			string[] array = "1,0,x,9,8,7,6,5,4,3,2".Split(new char[]
			{
				','
			});
			string[] array2 = "7,9,10,5,8,4,2,1,6,3,7,9,10,5,8,4,2".Split(new char[]
			{
				','
			});
			char[] array3 = Id.Remove(17).ToCharArray();
			int num2 = 0;
			for (int i = 0; i < 17; i++)
			{
				num2 += int.Parse(array2[i]) * int.Parse(array3[i].ToString());
			}
			int num3 = -1;
			Math.DivRem(num2, 11, out num3);
			return !(array[num3] != Id.Substring(17, 1).ToLower());
		}

		// Token: 0x0600012F RID: 303 RVA: 0x00007AF0 File Offset: 0x00005CF0
		private static bool CheckIDCard15(string Id)
		{
			long num = 0L;
			if (!long.TryParse(Id, out num) || (double)num < Math.Pow(10.0, 14.0))
			{
				return false;
			}
			string text = "11x22x35x44x53x12x23x36x45x54x13x31x37x46x61x14x32x41x50x62x15x33x42x51x63x21x34x43x52x64x65x71x81x82x91";
			if (text.IndexOf(Id.Remove(2)) == -1)
			{
				return false;
			}
			string s = Id.Substring(6, 6).Insert(4, "-").Insert(2, "-");
			DateTime dateTime = default(DateTime);
			return DateTime.TryParse(s, out dateTime);
		}

		// Token: 0x06000130 RID: 304 RVA: 0x00007B74 File Offset: 0x00005D74
		public static string SafeLongFilter(string text, long defaultValue, char split = ',')
		{
			if (text.Trim().Length < 1)
			{
				return defaultValue.ToString(CultureInfo.InvariantCulture);
			}
			string[] array = text.Split(new char[]
			{
				split
			}, StringSplitOptions.RemoveEmptyEntries);
			if (array.Length < 1)
			{
				return defaultValue.ToString(CultureInfo.InvariantCulture);
			}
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
			return string.Join(split.ToString(CultureInfo.InvariantCulture), array);
		}

		// Token: 0x040000D2 RID: 210
		private static Regex RegNumber = new Regex("^[0-9]+$");

		// Token: 0x040000D3 RID: 211
		private static Regex RegNumberSign = new Regex("^[+-]?[0-9]+$");

		// Token: 0x040000D4 RID: 212
		private static Regex RegDecimal = new Regex("^[0-9]+[.]?[0-9]+$");

		// Token: 0x040000D5 RID: 213
		private static Regex RegDecimalSign = new Regex("^[+-]?[0-9]+[.]?[0-9]+$");

		// Token: 0x040000D6 RID: 214
		private static Regex RegEmail = new Regex("^[\\w-]+@[\\w-]+\\.(com|net|org|edu|mil|tv|biz|info)$");

		// Token: 0x040000D7 RID: 215
		private static Regex RegCHZN = new Regex("[一-龥]");

		// Token: 0x040000D8 RID: 216
		private static Regex RegDateTime1 = new Regex("[0-9]{4}\\-[0-9]{1,2}\\-[0-9]{1,2} [0-9]{2}\\:[0-9]{2}\\:[0-9]{2}");

		// Token: 0x040000D9 RID: 217
		private static Regex RegDateTime2 = new Regex("^((((1[6-9]|[2-9]\\d)\\d{2})-(0?[13578]|1[02])-(0?[1-9]|[12]\\d|3[01]))|(((1[6-9]|[2-9]\\d)\\d{2})-(0?[13456789]|1[012])-(0?[1-9]|[12]\\d|30))|(((1[6-9]|[2-9]\\d)\\d{2})-0?2-(0?[1-9]|1\\d|2[0-8]))|(((1[6-9]|[2-9]\\d)(0[48]|[2468][048]|[13579][26])|((16|[2468][048]|[3579][26])00))-0?2-29-))$");

		// Token: 0x040000DA RID: 218
		private static Regex RegDateTime3 = new Regex("=/^((20|21|22|23|[0-1]\\d)\\:[0-5][0-9])(\\:[0-5][0-9])?$/");
	}
}
