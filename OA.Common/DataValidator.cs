using System;
using System.Text.RegularExpressions;

namespace OA.Common
{
	// Token: 0x0200001B RID: 27
	public class DataValidator
	{
		// Token: 0x06000066 RID: 102 RVA: 0x00003D44 File Offset: 0x00001F44
		protected DataValidator()
		{
		}

		// Token: 0x06000067 RID: 103 RVA: 0x00003D4C File Offset: 0x00001F4C
		public static bool IsAreaCode(string input)
		{
			return DataValidator.IsNumber(input) && input.Length >= 3 && input.Length <= 5;
		}

		// Token: 0x06000068 RID: 104 RVA: 0x00003D6D File Offset: 0x00001F6D
		public static bool IsDecimal(string input)
		{
			return !string.IsNullOrEmpty(input) && Regex.IsMatch(input, "^[0-9]+(\\.[0-9]+)?$");
		}

		// Token: 0x06000069 RID: 105 RVA: 0x00003D84 File Offset: 0x00001F84
		public static bool IsDecimalSign(string input)
		{
			return !string.IsNullOrEmpty(input) && Regex.IsMatch(input, "^[+-]?[0-9]+(\\.[0-9]+)?$");
		}

		// Token: 0x0600006A RID: 106 RVA: 0x00003D9B File Offset: 0x00001F9B
		public static bool IsEmail(string input)
		{
			return !string.IsNullOrEmpty(input) && Regex.IsMatch(input, "^\\w+([-+.']\\w+)*@\\w+([-.]\\w+)*\\.\\w+([-.]\\w+)*$");
		}

		// Token: 0x0600006B RID: 107 RVA: 0x00003DB2 File Offset: 0x00001FB2
		public static bool IsIP(string input)
		{
			return !string.IsNullOrEmpty(input) && Regex.IsMatch(input.Trim(), "^(\\d{1,2}|1\\d\\d|2[0-4]\\d|25[0-5])\\.(\\d{1,2}|1\\d\\d|2[0-4]\\d|25[0-5])\\.(\\d{1,2}|1\\d\\d|2[0-4]\\d|25[0-5])\\.(\\d{1,2}|1\\d\\d|2[0-4]\\d|25[0-5])$");
		}

		// Token: 0x0600006C RID: 108 RVA: 0x00003DCE File Offset: 0x00001FCE
		public static bool IsNumber(string input)
		{
			return !string.IsNullOrEmpty(input) && Regex.IsMatch(input, "^[0-9]+$");
		}

		// Token: 0x0600006D RID: 109 RVA: 0x00003DE5 File Offset: 0x00001FE5
		public static bool IsNumberSign(string input)
		{
			return !string.IsNullOrEmpty(input) && Regex.IsMatch(input, "^[+-]?[0-9]+$");
		}

		// Token: 0x0600006E RID: 110 RVA: 0x00003DFC File Offset: 0x00001FFC
		public static bool IsPostCode(string input)
		{
			return DataValidator.IsNumber(input) && input.Length == 6;
		}

		// Token: 0x0600006F RID: 111 RVA: 0x00003E11 File Offset: 0x00002011
		public static bool IsUrl(string input)
		{
			return !string.IsNullOrEmpty(input) && Regex.IsMatch(input, "^http(s)?://([\\w-]+\\.)+[\\w-]+(/[\\w- ./?%&=]*)?$", RegexOptions.IgnoreCase);
		}

		// Token: 0x06000070 RID: 112 RVA: 0x00003E29 File Offset: 0x00002029
		public static bool IsUrl2(string input)
		{
			return !string.IsNullOrEmpty(input) && Regex.IsMatch(input, "((http|https|ftp):(\\/\\/|\\\\\\\\)((\\w)+[.]){1，}(net|com|cn|org|cc|tv|[0-9]{1，3})(((\\/[\\~]*|\\\\[\\~]*)(\\w)+)|[.](\\w)+)*(((([?](\\w)+){1}[=]*))*((\\w)+){1}([\\&](\\w)+[\\=](\\w)+)*)*)", RegexOptions.IgnoreCase);
		}

		// Token: 0x06000071 RID: 113 RVA: 0x00003E44 File Offset: 0x00002044
		public static bool IsUrl3(string input)
		{
			if (string.IsNullOrEmpty(input))
			{
				return false;
			}
			if (input.Length >= 22)
			{
				return input.Substring(0, 22).ToLower().Equals("/user/topic_view.aspx?") || Regex.IsMatch(input, "http://([\\w-]+\\.)+[\\w-]+(/[\\w- ./?%&=]*)?", RegexOptions.IgnoreCase);
			}
			return Regex.IsMatch(input, "http://([\\w-]+\\.)+[\\w-]+(/[\\w- ./?%&=]*)?", RegexOptions.IgnoreCase);
		}

		// Token: 0x06000072 RID: 114 RVA: 0x00003E9C File Offset: 0x0000209C
		public static bool IsValidId(string input)
		{
			if (string.IsNullOrEmpty(input))
			{
				return false;
			}
			input = input.Replace("|", string.Empty).Replace(",", string.Empty).Replace("-", string.Empty).Replace(" ", string.Empty).Trim();
			return !string.IsNullOrEmpty(input) && DataValidator.IsNumber(input);
		}

		// Token: 0x06000073 RID: 115 RVA: 0x00003F08 File Offset: 0x00002108
		public static bool IsValidUserName(string userName)
		{
			if (string.IsNullOrEmpty(userName))
			{
				return false;
			}
			if (userName.Length > 20)
			{
				return false;
			}
			if (userName.Trim().Length == 0)
			{
				return false;
			}
			if (userName.Trim(new char[]
			{
				'.'
			}).Length == 0)
			{
				return false;
			}
			string text = "\\/\"[]:|<>+=;,?*@";
			for (int i = 0; i < userName.Length; i++)
			{
				if (text.IndexOf(userName[i]) >= 0)
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x06000074 RID: 116 RVA: 0x00003F80 File Offset: 0x00002180
		public static bool CheckIDCard(string Id)
		{
			if (Id.Length == 18)
			{
				return DataValidator.CheckIDCard18(Id);
			}
			return Id.Length == 15 && DataValidator.CheckIDCard15(Id);
		}

		// Token: 0x06000075 RID: 117 RVA: 0x00003FB4 File Offset: 0x000021B4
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

		// Token: 0x06000076 RID: 118 RVA: 0x00004104 File Offset: 0x00002304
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
	}
}
