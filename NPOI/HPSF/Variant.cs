using System;
using System.Collections;

namespace NPOI.HPSF
{
	// Token: 0x02000161 RID: 353
	public class Variant
	{
		// Token: 0x06000A4A RID: 2634 RVA: 0x00027D3C File Offset: 0x00025F3C
		static Variant()
		{
			Hashtable hashtable = new Hashtable();
			hashtable[0] = "VT_EMPTY";
			hashtable[1] = "VT_NULL";
			hashtable[2] = "VT_I2";
			hashtable[3] = "VT_I4";
			hashtable[4] = "VT_R4";
			hashtable[5] = "VT_R8";
			hashtable[6] = "VT_CY";
			hashtable[7] = "VT_DATE";
			hashtable[8] = "VT_BSTR";
			hashtable[9] = "VT_DISPATCH";
			hashtable[10] = "VT_ERROR";
			hashtable[11] = "VT_BOOL";
			hashtable[12] = "VT_VARIANT";
			hashtable[13] = "VT_UNKNOWN";
			hashtable[14] = "VT_DECIMAL";
			hashtable[16] = "VT_I1";
			hashtable[17] = "VT_UI1";
			hashtable[18] = "VT_UI2";
			hashtable[19] = "VT_UI4";
			hashtable[20] = "VT_I8";
			hashtable[21] = "VT_UI8";
			hashtable[22] = "VT_INT";
			hashtable[23] = "VT_UINT";
			hashtable[24] = "VT_VOID";
			hashtable[25] = "VT_HRESULT";
			hashtable[26] = "VT_PTR";
			hashtable[27] = "VT_SAFEARRAY";
			hashtable[28] = "VT_CARRAY";
			hashtable[29] = "VT_USERDEFINED";
			hashtable[30] = "VT_LPSTR";
			hashtable[31] = "VT_LPWSTR";
			hashtable[64] = "VT_FILETIME";
			hashtable[65] = "VT_BLOB";
			hashtable[66] = "VT_STREAM";
			hashtable[67] = "VT_STORAGE";
			hashtable[68] = "VT_STREAMED_OBJECT";
			hashtable[69] = "VT_STORED_OBJECT";
			hashtable[70] = "VT_BLOB_OBJECT";
			hashtable[71] = "VT_CF";
			hashtable[72] = "VT_CLSID";
			Variant.numberToName = hashtable;
			Hashtable hashtable2 = new Hashtable();
			hashtable2[0] = 0;
			hashtable2[1] = -2;
			hashtable2[2] = 2;
			hashtable2[3] = 4;
			hashtable2[4] = 4;
			hashtable2[5] = 8;
			hashtable2[6] = -2;
			hashtable2[7] = -2;
			hashtable2[8] = -2;
			hashtable2[9] = -2;
			hashtable2[10] = -2;
			hashtable2[11] = -2;
			hashtable2[12] = -2;
			hashtable2[13] = -2;
			hashtable2[14] = -2;
			hashtable2[16] = -2;
			hashtable2[17] = -2;
			hashtable2[18] = -2;
			hashtable2[19] = -2;
			hashtable2[20] = -2;
			hashtable2[21] = -2;
			hashtable2[22] = -2;
			hashtable2[23] = -2;
			hashtable2[24] = -2;
			hashtable2[25] = -2;
			hashtable2[26] = -2;
			hashtable2[27] = -2;
			hashtable2[28] = -2;
			hashtable2[29] = -2;
			hashtable2[30] = -1;
			hashtable2[31] = -2;
			hashtable2[64] = 8;
			hashtable2[65] = -2;
			hashtable2[66] = -2;
			hashtable2[67] = -2;
			hashtable2[68] = -2;
			hashtable2[69] = -2;
			hashtable2[70] = -2;
			hashtable2[71] = -2;
			hashtable2[72] = -2;
			Variant.numberToLength = hashtable2;
		}

		// Token: 0x06000A4B RID: 2635 RVA: 0x00028338 File Offset: 0x00026538
		public static string GetVariantName(long variantType)
		{
			string text = (string)Variant.numberToName[variantType];
			if (text == null)
			{
				return "unknown variant type";
			}
			return text;
		}

		// Token: 0x06000A4C RID: 2636 RVA: 0x00028368 File Offset: 0x00026568
		public static int GetVariantLength(long variantType)
		{
			long num = (long)((int)variantType);
			if (Variant.numberToLength.Contains(num))
			{
				return -2;
			}
			long value = (long)Variant.numberToLength[num];
			return Convert.ToInt32(value);
		}

		// Token: 0x0400070C RID: 1804
		public const int VT_EMPTY = 0;

		// Token: 0x0400070D RID: 1805
		public const int VT_NULL = 1;

		// Token: 0x0400070E RID: 1806
		public const int VT_I2 = 2;

		// Token: 0x0400070F RID: 1807
		public const int VT_I4 = 3;

		// Token: 0x04000710 RID: 1808
		public const int VT_R4 = 4;

		// Token: 0x04000711 RID: 1809
		public const int VT_R8 = 5;

		// Token: 0x04000712 RID: 1810
		public const int VT_CY = 6;

		// Token: 0x04000713 RID: 1811
		public const int VT_DATE = 7;

		// Token: 0x04000714 RID: 1812
		public const int VT_BSTR = 8;

		// Token: 0x04000715 RID: 1813
		public const int VT_DISPATCH = 9;

		// Token: 0x04000716 RID: 1814
		public const int VT_ERROR = 10;

		// Token: 0x04000717 RID: 1815
		public const int VT_BOOL = 11;

		// Token: 0x04000718 RID: 1816
		public const int VT_VARIANT = 12;

		// Token: 0x04000719 RID: 1817
		public const int VT_UNKNOWN = 13;

		// Token: 0x0400071A RID: 1818
		public const int VT_DECIMAL = 14;

		// Token: 0x0400071B RID: 1819
		public const int VT_I1 = 16;

		// Token: 0x0400071C RID: 1820
		public const int VT_UI1 = 17;

		// Token: 0x0400071D RID: 1821
		public const int VT_UI2 = 18;

		// Token: 0x0400071E RID: 1822
		public const int VT_UI4 = 19;

		// Token: 0x0400071F RID: 1823
		public const int VT_I8 = 20;

		// Token: 0x04000720 RID: 1824
		public const int VT_UI8 = 21;

		// Token: 0x04000721 RID: 1825
		public const int VT_INT = 22;

		// Token: 0x04000722 RID: 1826
		public const int VT_UINT = 23;

		// Token: 0x04000723 RID: 1827
		public const int VT_VOID = 24;

		// Token: 0x04000724 RID: 1828
		public const int VT_HRESULT = 25;

		// Token: 0x04000725 RID: 1829
		public const int VT_PTR = 26;

		// Token: 0x04000726 RID: 1830
		public const int VT_SAFEARRAY = 27;

		// Token: 0x04000727 RID: 1831
		public const int VT_CARRAY = 28;

		// Token: 0x04000728 RID: 1832
		public const int VT_USERDEFINED = 29;

		// Token: 0x04000729 RID: 1833
		public const int VT_LPSTR = 30;

		// Token: 0x0400072A RID: 1834
		public const int VT_LPWSTR = 31;

		// Token: 0x0400072B RID: 1835
		public const int VT_FILETIME = 64;

		// Token: 0x0400072C RID: 1836
		public const int VT_BLOB = 65;

		// Token: 0x0400072D RID: 1837
		public const int VT_STREAM = 66;

		// Token: 0x0400072E RID: 1838
		public const int VT_STORAGE = 67;

		// Token: 0x0400072F RID: 1839
		public const int VT_STREAMED_OBJECT = 68;

		// Token: 0x04000730 RID: 1840
		public const int VT_STORED_OBJECT = 69;

		// Token: 0x04000731 RID: 1841
		public const int VT_BLOB_OBJECT = 70;

		// Token: 0x04000732 RID: 1842
		public const int VT_CF = 71;

		// Token: 0x04000733 RID: 1843
		public const int VT_CLSID = 72;

		// Token: 0x04000734 RID: 1844
		public const int VT_VERSIONED_STREAM = 73;

		// Token: 0x04000735 RID: 1845
		public const int VT_VECTOR = 4096;

		// Token: 0x04000736 RID: 1846
		public const int VT_ARRAY = 8192;

		// Token: 0x04000737 RID: 1847
		public const int VT_BYREF = 16384;

		// Token: 0x04000738 RID: 1848
		public const int VT_RESERVED = 32768;

		// Token: 0x04000739 RID: 1849
		public const int VT_ILLEGAL = 65535;

		// Token: 0x0400073A RID: 1850
		public const int VT_ILLEGALMASKED = 4095;

		// Token: 0x0400073B RID: 1851
		public const int VT_TYPEMASK = 4095;

		// Token: 0x0400073C RID: 1852
		public const int Length_UNKNOWN = -2;

		// Token: 0x0400073D RID: 1853
		public const int Length_VARIABLE = -1;

		// Token: 0x0400073E RID: 1854
		public const int Length_0 = 0;

		// Token: 0x0400073F RID: 1855
		public const int Length_2 = 2;

		// Token: 0x04000740 RID: 1856
		public const int Length_4 = 4;

		// Token: 0x04000741 RID: 1857
		public const int Length_8 = 8;

		// Token: 0x04000742 RID: 1858
		private static IDictionary numberToName;

		// Token: 0x04000743 RID: 1859
		private static IDictionary numberToLength;
	}
}
