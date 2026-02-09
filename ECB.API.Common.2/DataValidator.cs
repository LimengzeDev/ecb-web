using System;
using System.Text.RegularExpressions;

namespace ECB.API.Common
{
	// Token: 0x02000018 RID: 24
	public class DataValidator
	{
		// Token: 0x06000048 RID: 72 RVA: 0x00003625 File Offset: 0x00001825
		protected DataValidator()
		{
		}

		// Token: 0x06000049 RID: 73 RVA: 0x00003630 File Offset: 0x00001830
		public static bool IsAreaCode(string input)
		{
			return DataValidator.IsNumber(input) && input.Length >= 3 && input.Length <= 5;
		}

		// Token: 0x0600004A RID: 74 RVA: 0x00003664 File Offset: 0x00001864
		public static bool IsDecimal(string input)
		{
			return !string.IsNullOrEmpty(input) && Regex.IsMatch(input, "^[0-9]+(\\.[0-9]+)?$");
		}

		// Token: 0x0600004B RID: 75 RVA: 0x00003694 File Offset: 0x00001894
		public static bool IsDecimalSign(string input)
		{
			return !string.IsNullOrEmpty(input) && Regex.IsMatch(input, "^[+-]?[0-9]+(\\.[0-9]+)?$");
		}

		// Token: 0x0600004C RID: 76 RVA: 0x000036C4 File Offset: 0x000018C4
		public static bool IsEmail(string input)
		{
			return !string.IsNullOrEmpty(input) && Regex.IsMatch(input, "^\\w+([-+.']\\w+)*@\\w+([-.]\\w+)*\\.\\w+([-.]\\w+)*$");
		}

		// Token: 0x0600004D RID: 77 RVA: 0x000036F4 File Offset: 0x000018F4
		public static bool IsIP(string input)
		{
			return !string.IsNullOrEmpty(input) && Regex.IsMatch(input.Trim(), "^(\\d{1,2}|1\\d\\d|2[0-4]\\d|25[0-5])\\.(\\d{1,2}|1\\d\\d|2[0-4]\\d|25[0-5])\\.(\\d{1,2}|1\\d\\d|2[0-4]\\d|25[0-5])\\.(\\d{1,2}|1\\d\\d|2[0-4]\\d|25[0-5])$");
		}

		// Token: 0x0600004E RID: 78 RVA: 0x00003724 File Offset: 0x00001924
		public static bool IsNumber(string input)
		{
			return !string.IsNullOrEmpty(input) && Regex.IsMatch(input, "^[0-9]+$");
		}

		// Token: 0x0600004F RID: 79 RVA: 0x00003754 File Offset: 0x00001954
		public static bool IsNumberSign(string input)
		{
			return !string.IsNullOrEmpty(input) && Regex.IsMatch(input, "^[+-]?[0-9]+$");
		}

		// Token: 0x06000050 RID: 80 RVA: 0x00003784 File Offset: 0x00001984
		public static bool IsPostCode(string input)
		{
			return DataValidator.IsNumber(input) && input.Length == 6;
		}

		// Token: 0x06000051 RID: 81 RVA: 0x000037AC File Offset: 0x000019AC
		public static bool IsUrl(string input)
		{
			return !string.IsNullOrEmpty(input) && Regex.IsMatch(input, "^http(s)?://([\\w-]+\\.)+[\\w-]+(/[\\w- ./?%&=]*)?$", RegexOptions.IgnoreCase);
		}

		// Token: 0x06000052 RID: 82 RVA: 0x000037DC File Offset: 0x000019DC
		public static bool IsUrl2(string input)
		{
			return !string.IsNullOrEmpty(input) && Regex.IsMatch(input, "((http|https|ftp):(\\/\\/|\\\\\\\\)((\\w)+[.]){1，}(net|com|cn|org|cc|tv|[0-9]{1，3})(((\\/[\\~]*|\\\\[\\~]*)(\\w)+)|[.](\\w)+)*(((([?](\\w)+){1}[=]*))*((\\w)+){1}([\\&](\\w)+[\\=](\\w)+)*)*)", RegexOptions.IgnoreCase);
		}

		// Token: 0x06000053 RID: 83 RVA: 0x0000380C File Offset: 0x00001A0C
		public static bool IsUrl3(string input)
		{
			bool result;
			if (string.IsNullOrEmpty(input))
			{
				result = false;
			}
			else if (input.Length >= 22)
			{
				result = (input.Substring(0, 22).ToLower().Equals("/user/topic_view.aspx?") || Regex.IsMatch(input, "http://([\\w-]+\\.)+[\\w-]+(/[\\w- ./?%&=]*)?", RegexOptions.IgnoreCase));
			}
			else
			{
				result = Regex.IsMatch(input, "http://([\\w-]+\\.)+[\\w-]+(/[\\w- ./?%&=]*)?", RegexOptions.IgnoreCase);
			}
			return result;
		}

		// Token: 0x06000054 RID: 84 RVA: 0x00003884 File Offset: 0x00001A84
		public static bool IsValidId(string input)
		{
			bool result;
			if (string.IsNullOrEmpty(input))
			{
				result = false;
			}
			else
			{
				input = input.Replace("|", string.Empty).Replace(",", string.Empty).Replace("-", string.Empty).Replace(" ", string.Empty).Trim();
				result = (!string.IsNullOrEmpty(input) && DataValidator.IsNumber(input));
			}
			return result;
		}

		// Token: 0x06000055 RID: 85 RVA: 0x00003904 File Offset: 0x00001B04
		public static bool IsValidUserName(string userName)
		{
			bool result;
			if (string.IsNullOrEmpty(userName))
			{
				result = false;
			}
			else if (userName.Length > 20)
			{
				result = false;
			}
			else if (userName.Trim().Length == 0)
			{
				result = false;
			}
			else if (userName.Trim(new char[]
			{
				'.'
			}).Length == 0)
			{
				result = false;
			}
			else
			{
				string text = "\\/\"[]:|<>+=;,?*@";
				for (int i = 0; i < userName.Length; i++)
				{
					if (text.IndexOf(userName[i]) >= 0)
					{
						return false;
					}
				}
				result = true;
			}
			return result;
		}

		// Token: 0x06000056 RID: 86 RVA: 0x000039BC File Offset: 0x00001BBC
		public static bool CheckIDCard(string Id)
		{
			bool result;
			if (Id.Length == 18)
			{
				bool flag = DataValidator.CheckIDCard18(Id);
				result = flag;
			}
			else if (Id.Length == 15)
			{
				bool flag = DataValidator.CheckIDCard15(Id);
				result = flag;
			}
			else
			{
				result = false;
			}
			return result;
		}

		// Token: 0x06000057 RID: 87 RVA: 0x00003A0C File Offset: 0x00001C0C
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
					if (!DateTime.TryParse(s, out dateTime))
					{
						result = false;
					}
					else
					{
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
						result = !(array[num3] != Id.Substring(17, 1).ToLower());
					}
				}
			}
			return result;
		}

		// Token: 0x06000058 RID: 88 RVA: 0x00003BA0 File Offset: 0x00001DA0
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
	}
}
