using System;
using System.Text.RegularExpressions;

namespace YunEdu.Common
{
	// Token: 0x02000022 RID: 34
	public class DataValidator
	{
		// Token: 0x0600011E RID: 286 RVA: 0x0000A3DD File Offset: 0x000093DD
		protected DataValidator()
		{
		}

		// Token: 0x0600011F RID: 287 RVA: 0x0000D8B8 File Offset: 0x0000C8B8
		public static bool IsAreaCode(string input)
		{
			return DataValidator.IsNumber(input) && input.Length >= 3 && input.Length <= 5;
		}

		// Token: 0x06000120 RID: 288 RVA: 0x0000D8EC File Offset: 0x0000C8EC
		public static bool IsDecimal(string input)
		{
			bool flag = string.IsNullOrEmpty(input);
			return !flag && Regex.IsMatch(input, "^[0-9]+(\\.[0-9]+)?$");
		}

		// Token: 0x06000121 RID: 289 RVA: 0x0000D918 File Offset: 0x0000C918
		public static bool IsDecimalSign(string input)
		{
			bool flag = string.IsNullOrEmpty(input);
			return !flag && Regex.IsMatch(input, "^[+-]?[0-9]+(\\.[0-9]+)?$");
		}

		// Token: 0x06000122 RID: 290 RVA: 0x0000D944 File Offset: 0x0000C944
		public static bool IsEmail(string input)
		{
			bool flag = string.IsNullOrEmpty(input);
			return !flag && Regex.IsMatch(input, "^\\w+([-+.']\\w+)*@\\w+([-.]\\w+)*\\.\\w+([-.]\\w+)*$");
		}

		// Token: 0x06000123 RID: 291 RVA: 0x0000D970 File Offset: 0x0000C970
		public static bool IsIP(string input)
		{
			return !string.IsNullOrEmpty(input) && Regex.IsMatch(input.Trim(), "^(\\d{1,2}|1\\d\\d|2[0-4]\\d|25[0-5])\\.(\\d{1,2}|1\\d\\d|2[0-4]\\d|25[0-5])\\.(\\d{1,2}|1\\d\\d|2[0-4]\\d|25[0-5])\\.(\\d{1,2}|1\\d\\d|2[0-4]\\d|25[0-5])$");
		}

		// Token: 0x06000124 RID: 292 RVA: 0x0000D9A0 File Offset: 0x0000C9A0
		public static bool IsNumber(string input)
		{
			bool flag = string.IsNullOrEmpty(input);
			return !flag && Regex.IsMatch(input, "^[0-9]+$");
		}

		// Token: 0x06000125 RID: 293 RVA: 0x0000D9CC File Offset: 0x0000C9CC
		public static bool IsNumberSign(string input)
		{
			bool flag = string.IsNullOrEmpty(input);
			return !flag && Regex.IsMatch(input, "^[+-]?[0-9]+$");
		}

		// Token: 0x06000126 RID: 294 RVA: 0x0000D9F8 File Offset: 0x0000C9F8
		public static bool IsPostCode(string input)
		{
			return DataValidator.IsNumber(input) && input.Length == 6;
		}

		// Token: 0x06000127 RID: 295 RVA: 0x0000DA20 File Offset: 0x0000CA20
		public static bool IsUrl(string input)
		{
			bool flag = string.IsNullOrEmpty(input);
			return !flag && Regex.IsMatch(input, "^http(s)?://([\\w-]+\\.)+[\\w-]+(/[\\w- ./?%&=]*)?$", RegexOptions.IgnoreCase);
		}

		// Token: 0x06000128 RID: 296 RVA: 0x0000DA50 File Offset: 0x0000CA50
		public static bool IsUrl2(string input)
		{
			bool flag = string.IsNullOrEmpty(input);
			return !flag && Regex.IsMatch(input, "((http|https|ftp):(\\/\\/|\\\\\\\\)((\\w)+[.]){1，}(net|com|cn|org|cc|tv|[0-9]{1，3})(((\\/[\\~]*|\\\\[\\~]*)(\\w)+)|[.](\\w)+)*(((([?](\\w)+){1}[=]*))*((\\w)+){1}([\\&](\\w)+[\\=](\\w)+)*)*)", RegexOptions.IgnoreCase);
		}

		// Token: 0x06000129 RID: 297 RVA: 0x0000DA80 File Offset: 0x0000CA80
		public static bool IsUrl3(string input)
		{
			bool flag = string.IsNullOrEmpty(input);
			bool result;
			if (flag)
			{
				result = false;
			}
			else
			{
				bool flag2 = input.Length >= 22;
				if (flag2)
				{
					bool flag3 = input.Substring(0, 22).ToLower().Equals("/user/topic_view.aspx?");
					result = (flag3 || Regex.IsMatch(input, "http://([\\w-]+\\.)+[\\w-]+(/[\\w- ./?%&=]*)?", RegexOptions.IgnoreCase));
				}
				else
				{
					result = Regex.IsMatch(input, "http://([\\w-]+\\.)+[\\w-]+(/[\\w- ./?%&=]*)?", RegexOptions.IgnoreCase);
				}
			}
			return result;
		}

		// Token: 0x0600012A RID: 298 RVA: 0x0000DAF4 File Offset: 0x0000CAF4
		public static bool IsValidId(string input)
		{
			bool flag = string.IsNullOrEmpty(input);
			bool result;
			if (flag)
			{
				result = false;
			}
			else
			{
				input = input.Replace("|", string.Empty).Replace(",", string.Empty).Replace("-", string.Empty).Replace(" ", string.Empty).Trim();
				bool flag2 = string.IsNullOrEmpty(input);
				result = (!flag2 && DataValidator.IsNumber(input));
			}
			return result;
		}

		// Token: 0x0600012B RID: 299 RVA: 0x0000DB70 File Offset: 0x0000CB70
		public static bool IsValidUserName(string userName)
		{
			bool flag = string.IsNullOrEmpty(userName);
			bool result;
			if (flag)
			{
				result = false;
			}
			else
			{
				bool flag2 = userName.Length > 20;
				if (flag2)
				{
					result = false;
				}
				else
				{
					bool flag3 = userName.Trim().Length == 0;
					if (flag3)
					{
						result = false;
					}
					else
					{
						bool flag4 = userName.Trim(new char[]
						{
							'.'
						}).Length == 0;
						if (flag4)
						{
							result = false;
						}
						else
						{
							string text = "\\/\"[]:|<>+=;,?*@";
							for (int i = 0; i < userName.Length; i++)
							{
								bool flag5 = text.IndexOf(userName[i]) >= 0;
								if (flag5)
								{
									return false;
								}
							}
							result = true;
						}
					}
				}
			}
			return result;
		}

		// Token: 0x0600012C RID: 300 RVA: 0x0000DC2C File Offset: 0x0000CC2C
		public static bool CheckIDCard(string Id)
		{
			bool flag = Id.Length == 18;
			bool result;
			if (flag)
			{
				bool flag2 = DataValidator.CheckIDCard18(Id);
				result = flag2;
			}
			else
			{
				bool flag3 = Id.Length == 15;
				if (flag3)
				{
					bool flag4 = DataValidator.CheckIDCard15(Id);
					result = flag4;
				}
				else
				{
					result = false;
				}
			}
			return result;
		}

		// Token: 0x0600012D RID: 301 RVA: 0x0000DC78 File Offset: 0x0000CC78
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
					if (flag3)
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
						bool flag4 = array[num3] != Id.Substring(17, 1).ToLower();
						result = !flag4;
					}
				}
			}
			return result;
		}

		// Token: 0x0600012E RID: 302 RVA: 0x0000DE00 File Offset: 0x0000CE00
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
	}
}
