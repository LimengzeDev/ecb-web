using System;

namespace XueYun.Common
{
	// Token: 0x0200002D RID: 45
	public class Rmb
	{
		// Token: 0x06000122 RID: 290 RVA: 0x0000ACC4 File Offset: 0x00008EC4
		public static string CmycurD(decimal num)
		{
			string text = "零壹贰叁肆伍陆柒捌玖";
			string text2 = "万仟佰拾亿仟佰拾万仟佰拾元角分";
			string text3 = "";
			string str = "";
			int num2 = 0;
			num = Math.Round(Math.Abs(num), 2);
			string text4 = ((long)(num * 100m)).ToString();
			int length = text4.Length;
			string result;
			if (length > 15)
			{
				result = "溢出";
			}
			else
			{
				text2 = text2.Substring(15 - length);
				for (int i = 0; i < length; i++)
				{
					string text5 = text4.Substring(i, 1);
					int startIndex = Convert.ToInt32(text5);
					string str2;
					if (i != length - 3 && i != length - 7 && i != length - 11 && i != length - 15)
					{
						if (text5 == "0")
						{
							str2 = "";
							str = "";
							num2++;
						}
						else if (text5 != "0" && num2 != 0)
						{
							str2 = "零" + text.Substring(startIndex, 1);
							str = text2.Substring(i, 1);
							num2 = 0;
						}
						else
						{
							str2 = text.Substring(startIndex, 1);
							str = text2.Substring(i, 1);
							num2 = 0;
						}
					}
					else if (text5 != "0" && num2 != 0)
					{
						str2 = "零" + text.Substring(startIndex, 1);
						str = text2.Substring(i, 1);
						num2 = 0;
					}
					else if (text5 != "0" && num2 == 0)
					{
						str2 = text.Substring(startIndex, 1);
						str = text2.Substring(i, 1);
						num2 = 0;
					}
					else if (text5 == "0" && num2 >= 3)
					{
						str2 = "";
						str = "";
						num2++;
					}
					else if (length >= 11)
					{
						str2 = "";
						num2++;
					}
					else
					{
						str2 = "";
						str = text2.Substring(i, 1);
						num2++;
					}
					if (i == length - 11 || i == length - 3)
					{
						str = text2.Substring(i, 1);
					}
					text3 = text3 + str2 + str;
					if (i == length - 1 && text5 == "0")
					{
						text3 += '整';
					}
				}
				if (num == 0m)
				{
					text3 = "零元整";
				}
				result = text3;
			}
			return result;
		}

		// Token: 0x06000123 RID: 291 RVA: 0x0000AFD8 File Offset: 0x000091D8
		public static string CmycurD(string numstr)
		{
			string result;
			try
			{
				decimal num = Convert.ToDecimal(numstr);
				result = Rmb.CmycurD(num);
			}
			catch
			{
				result = "非数字形式！";
			}
			return result;
		}
	}
}
