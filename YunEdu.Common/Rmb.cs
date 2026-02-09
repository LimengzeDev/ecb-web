using System;

namespace YunEdu.Common
{
	// Token: 0x0200003F RID: 63
	public class Rmb
	{
		// Token: 0x06000234 RID: 564 RVA: 0x00017680 File Offset: 0x00016680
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
			bool flag = length > 15;
			string result;
			if (flag)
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
					bool flag2 = i != length - 3 && i != length - 7 && i != length - 11 && i != length - 15;
					string str2;
					if (flag2)
					{
						bool flag3 = text5 == "0";
						if (flag3)
						{
							str2 = "";
							str = "";
							num2++;
						}
						else
						{
							bool flag4 = text5 != "0" && num2 != 0;
							if (flag4)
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
					}
					else
					{
						bool flag5 = text5 != "0" && num2 != 0;
						if (flag5)
						{
							str2 = "零" + text.Substring(startIndex, 1);
							str = text2.Substring(i, 1);
							num2 = 0;
						}
						else
						{
							bool flag6 = text5 != "0" && num2 == 0;
							if (flag6)
							{
								str2 = text.Substring(startIndex, 1);
								str = text2.Substring(i, 1);
								num2 = 0;
							}
							else
							{
								bool flag7 = text5 == "0" && num2 >= 3;
								if (flag7)
								{
									str2 = "";
									str = "";
									num2++;
								}
								else
								{
									bool flag8 = length >= 11;
									if (flag8)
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
								}
							}
						}
					}
					bool flag9 = i == length - 11 || i == length - 3;
					if (flag9)
					{
						str = text2.Substring(i, 1);
					}
					text3 = text3 + str2 + str;
					bool flag10 = i == length - 1 && text5 == "0";
					if (flag10)
					{
						text3 += "整";
					}
				}
				bool flag11 = num == 0m;
				if (flag11)
				{
					text3 = "零元整";
				}
				result = text3;
			}
			return result;
		}

		// Token: 0x06000235 RID: 565 RVA: 0x00017980 File Offset: 0x00016980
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
