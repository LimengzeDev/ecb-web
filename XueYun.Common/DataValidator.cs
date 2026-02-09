using System;
using System.Text.RegularExpressions;

namespace XueYun.Common
{
	// Token: 0x0200001B RID: 27
	public class DataValidator
	{
		// Token: 0x0600007A RID: 122 RVA: 0x00005F13 File Offset: 0x00004113
		protected DataValidator()
		{
		}

		// Token: 0x0600007B RID: 123 RVA: 0x00005F20 File Offset: 0x00004120
		public static bool IsAreaCode(string input)
		{
			return DataValidator.IsNumber(input) && input.Length >= 3 && input.Length <= 5;
		}

		// Token: 0x0600007C RID: 124 RVA: 0x00005F54 File Offset: 0x00004154
		public static bool IsDecimal(string input)
		{
			return !string.IsNullOrEmpty(input) && Regex.IsMatch(input, "^[0-9]+(\\.[0-9]+)?$");
		}

		// Token: 0x0600007D RID: 125 RVA: 0x00005F84 File Offset: 0x00004184
		public static bool IsDecimalSign(string input)
		{
			return !string.IsNullOrEmpty(input) && Regex.IsMatch(input, "^[+-]?[0-9]+(\\.[0-9]+)?$");
		}

		// Token: 0x0600007E RID: 126 RVA: 0x00005FB4 File Offset: 0x000041B4
		public static bool IsEmail(string input)
		{
			return !string.IsNullOrEmpty(input) && Regex.IsMatch(input, "^\\w+([-+.']\\w+)*@\\w+([-.]\\w+)*\\.\\w+([-.]\\w+)*$");
		}

		// Token: 0x0600007F RID: 127 RVA: 0x00005FE4 File Offset: 0x000041E4
		public static bool IsIP(string input)
		{
			return !string.IsNullOrEmpty(input) && Regex.IsMatch(input.Trim(), "^(\\d{1,2}|1\\d\\d|2[0-4]\\d|25[0-5])\\.(\\d{1,2}|1\\d\\d|2[0-4]\\d|25[0-5])\\.(\\d{1,2}|1\\d\\d|2[0-4]\\d|25[0-5])\\.(\\d{1,2}|1\\d\\d|2[0-4]\\d|25[0-5])$");
		}

		// Token: 0x06000080 RID: 128 RVA: 0x00006014 File Offset: 0x00004214
		public static bool IsNumber(string input)
		{
			return !string.IsNullOrEmpty(input) && Regex.IsMatch(input, "^[0-9]+$");
		}

		// Token: 0x06000081 RID: 129 RVA: 0x00006044 File Offset: 0x00004244
		public static bool IsNumberSign(string input)
		{
			return !string.IsNullOrEmpty(input) && Regex.IsMatch(input, "^[+-]?[0-9]+$");
		}

		// Token: 0x06000082 RID: 130 RVA: 0x00006074 File Offset: 0x00004274
		public static bool IsPostCode(string input)
		{
			return DataValidator.IsNumber(input) && input.Length == 6;
		}

		// Token: 0x06000083 RID: 131 RVA: 0x0000609C File Offset: 0x0000429C
		public static bool IsUrl(string input)
		{
			return !string.IsNullOrEmpty(input) && Regex.IsMatch(input, "^http(s)?://([\\w-]+\\.)+[\\w-]+(/[\\w- ./?%&=]*)?$", RegexOptions.IgnoreCase);
		}

		// Token: 0x06000084 RID: 132 RVA: 0x000060CC File Offset: 0x000042CC
		public static bool IsUrl2(string input)
		{
			return !string.IsNullOrEmpty(input) && Regex.IsMatch(input, "((http|https|ftp):(\\/\\/|\\\\\\\\)((\\w)+[.]){1，}(net|com|cn|org|cc|tv|[0-9]{1，3})(((\\/[\\~]*|\\\\[\\~]*)(\\w)+)|[.](\\w)+)*(((([?](\\w)+){1}[=]*))*((\\w)+){1}([\\&](\\w)+[\\=](\\w)+)*)*)", RegexOptions.IgnoreCase);
		}

		// Token: 0x06000085 RID: 133 RVA: 0x000060FC File Offset: 0x000042FC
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

		// Token: 0x06000086 RID: 134 RVA: 0x00006174 File Offset: 0x00004374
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

		// Token: 0x06000087 RID: 135 RVA: 0x000061F4 File Offset: 0x000043F4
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

		// Token: 0x06000088 RID: 136 RVA: 0x000062AC File Offset: 0x000044AC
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

		// Token: 0x06000089 RID: 137 RVA: 0x000062FC File Offset: 0x000044FC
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

		// Token: 0x0600008A RID: 138 RVA: 0x00006490 File Offset: 0x00004690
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
