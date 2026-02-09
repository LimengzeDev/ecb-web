using System;
using System.Text;

namespace NPOI.XSSF.UserModel.Helpers
{
	// Token: 0x02000035 RID: 53
	public class HeaderFooterHelper
	{
		// Token: 0x0600026E RID: 622 RVA: 0x0000BB11 File Offset: 0x00009D11
		public string GetLeftSection(string str)
		{
			return this.GetParts(str)[0];
		}

		// Token: 0x0600026F RID: 623 RVA: 0x0000BB1C File Offset: 0x00009D1C
		public string GetCenterSection(string str)
		{
			return this.GetParts(str)[1];
		}

		// Token: 0x06000270 RID: 624 RVA: 0x0000BB27 File Offset: 0x00009D27
		public string GetRightSection(string str)
		{
			return this.GetParts(str)[2];
		}

		// Token: 0x06000271 RID: 625 RVA: 0x0000BB34 File Offset: 0x00009D34
		public string SetLeftSection(string str, string newLeft)
		{
			string[] parts = this.GetParts(str);
			parts[0] = newLeft;
			return this.JoinParts(parts);
		}

		// Token: 0x06000272 RID: 626 RVA: 0x0000BB54 File Offset: 0x00009D54
		public string SetCenterSection(string str, string newCenter)
		{
			string[] parts = this.GetParts(str);
			parts[1] = newCenter;
			return this.JoinParts(parts);
		}

		// Token: 0x06000273 RID: 627 RVA: 0x0000BB74 File Offset: 0x00009D74
		public string SetRightSection(string str, string newRight)
		{
			string[] parts = this.GetParts(str);
			parts[2] = newRight;
			return this.JoinParts(parts);
		}

		// Token: 0x06000274 RID: 628 RVA: 0x0000BB94 File Offset: 0x00009D94
		private string[] GetParts(string str)
		{
			string[] array = new string[]
			{
				"",
				"",
				""
			};
			if (str == null)
			{
				return array;
			}
			int num;
			int num2;
			int num3;
			while ((num = str.IndexOf(HeaderFooterHelper.HeaderFooterEntity_L)) > -2 && (num2 = str.IndexOf(HeaderFooterHelper.HeaderFooterEntity_C)) > -2 && (num3 = str.IndexOf(HeaderFooterHelper.HeaderFooterEntity_R)) > -2 && (num > -1 || num2 > -1 || num3 > -1))
			{
				if (num3 > num2 && num3 > num)
				{
					array[2] = str.Substring(num3 + HeaderFooterHelper.HeaderFooterEntity_R.Length);
					str = str.Substring(0, num3);
				}
				else if (num2 > num3 && num2 > num)
				{
					array[1] = str.Substring(num2 + HeaderFooterHelper.HeaderFooterEntity_C.Length);
					str = str.Substring(0, num2);
				}
				else
				{
					array[0] = str.Substring(num + HeaderFooterHelper.HeaderFooterEntity_L.Length);
					str = str.Substring(0, num);
				}
			}
			return array;
		}

		// Token: 0x06000275 RID: 629 RVA: 0x0000BC8E File Offset: 0x00009E8E
		private string JoinParts(string[] parts)
		{
			return this.JoinParts(parts[0], parts[1], parts[2]);
		}

		// Token: 0x06000276 RID: 630 RVA: 0x0000BCA0 File Offset: 0x00009EA0
		private string JoinParts(string l, string c, string r)
		{
			StringBuilder stringBuilder = new StringBuilder();
			if (c.Length > 0)
			{
				stringBuilder.Append(HeaderFooterHelper.HeaderFooterEntity_C);
				stringBuilder.Append(c);
			}
			if (l.Length > 0)
			{
				stringBuilder.Append(HeaderFooterHelper.HeaderFooterEntity_L);
				stringBuilder.Append(l);
			}
			if (r.Length > 0)
			{
				stringBuilder.Append(HeaderFooterHelper.HeaderFooterEntity_R);
				stringBuilder.Append(r);
			}
			return stringBuilder.ToString();
		}

		// Token: 0x040000BB RID: 187
		private static string HeaderFooterEntity_L = "&L";

		// Token: 0x040000BC RID: 188
		private static string HeaderFooterEntity_C = "&C";

		// Token: 0x040000BD RID: 189
		private static string HeaderFooterEntity_R = "&R";

		// Token: 0x040000BE RID: 190
		public static string HeaderFooterEntity_File = "&F";

		// Token: 0x040000BF RID: 191
		public static string HeaderFooterEntity_Date = "&D";

		// Token: 0x040000C0 RID: 192
		public static string HeaderFooterEntity_Time = "&T";
	}
}
