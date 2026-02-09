using System;
using System.Collections;

namespace NPOI.HPSF
{
	// Token: 0x02000188 RID: 392
	public class Variant
	{
		// Token: 0x06000E81 RID: 3713 RVA: 0x00025360 File Offset: 0x00023560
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

		// Token: 0x06000E82 RID: 3714 RVA: 0x0002595C File Offset: 0x00023B5C
		public static string GetVariantName(long variantType)
		{
			string text = (string)Variant.numberToName[variantType];
			if (text == null)
			{
				return "unknown variant type";
			}
			return text;
		}

		// Token: 0x06000E83 RID: 3715 RVA: 0x0002598C File Offset: 0x00023B8C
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

		// Token: 0x04000595 RID: 1429
		public const int VT_EMPTY = 0;

		// Token: 0x04000596 RID: 1430
		public const int VT_NULL = 1;

		// Token: 0x04000597 RID: 1431
		public const int VT_I2 = 2;

		// Token: 0x04000598 RID: 1432
		public const int VT_I4 = 3;

		// Token: 0x04000599 RID: 1433
		public const int VT_R4 = 4;

		// Token: 0x0400059A RID: 1434
		public const int VT_R8 = 5;

		// Token: 0x0400059B RID: 1435
		public const int VT_CY = 6;

		// Token: 0x0400059C RID: 1436
		public const int VT_DATE = 7;

		// Token: 0x0400059D RID: 1437
		public const int VT_BSTR = 8;

		// Token: 0x0400059E RID: 1438
		public const int VT_DISPATCH = 9;

		// Token: 0x0400059F RID: 1439
		public const int VT_ERROR = 10;

		// Token: 0x040005A0 RID: 1440
		public const int VT_BOOL = 11;

		// Token: 0x040005A1 RID: 1441
		public const int VT_VARIANT = 12;

		// Token: 0x040005A2 RID: 1442
		public const int VT_UNKNOWN = 13;

		// Token: 0x040005A3 RID: 1443
		public const int VT_DECIMAL = 14;

		// Token: 0x040005A4 RID: 1444
		public const int VT_I1 = 16;

		// Token: 0x040005A5 RID: 1445
		public const int VT_UI1 = 17;

		// Token: 0x040005A6 RID: 1446
		public const int VT_UI2 = 18;

		// Token: 0x040005A7 RID: 1447
		public const int VT_UI4 = 19;

		// Token: 0x040005A8 RID: 1448
		public const int VT_I8 = 20;

		// Token: 0x040005A9 RID: 1449
		public const int VT_UI8 = 21;

		// Token: 0x040005AA RID: 1450
		public const int VT_INT = 22;

		// Token: 0x040005AB RID: 1451
		public const int VT_UINT = 23;

		// Token: 0x040005AC RID: 1452
		public const int VT_VOID = 24;

		// Token: 0x040005AD RID: 1453
		public const int VT_HRESULT = 25;

		// Token: 0x040005AE RID: 1454
		public const int VT_PTR = 26;

		// Token: 0x040005AF RID: 1455
		public const int VT_SAFEARRAY = 27;

		// Token: 0x040005B0 RID: 1456
		public const int VT_CARRAY = 28;

		// Token: 0x040005B1 RID: 1457
		public const int VT_USERDEFINED = 29;

		// Token: 0x040005B2 RID: 1458
		public const int VT_LPSTR = 30;

		// Token: 0x040005B3 RID: 1459
		public const int VT_LPWSTR = 31;

		// Token: 0x040005B4 RID: 1460
		public const int VT_FILETIME = 64;

		// Token: 0x040005B5 RID: 1461
		public const int VT_BLOB = 65;

		// Token: 0x040005B6 RID: 1462
		public const int VT_STREAM = 66;

		// Token: 0x040005B7 RID: 1463
		public const int VT_STORAGE = 67;

		// Token: 0x040005B8 RID: 1464
		public const int VT_STREAMED_OBJECT = 68;

		// Token: 0x040005B9 RID: 1465
		public const int VT_STORED_OBJECT = 69;

		// Token: 0x040005BA RID: 1466
		public const int VT_BLOB_OBJECT = 70;

		// Token: 0x040005BB RID: 1467
		public const int VT_CF = 71;

		// Token: 0x040005BC RID: 1468
		public const int VT_CLSID = 72;

		// Token: 0x040005BD RID: 1469
		public const int VT_VECTOR = 4096;

		// Token: 0x040005BE RID: 1470
		public const int VT_ARRAY = 8192;

		// Token: 0x040005BF RID: 1471
		public const int VT_BYREF = 16384;

		// Token: 0x040005C0 RID: 1472
		public const int VT_RESERVED = 32768;

		// Token: 0x040005C1 RID: 1473
		public const int VT_ILLEGAL = 65535;

		// Token: 0x040005C2 RID: 1474
		public const int VT_ILLEGALMASKED = 4095;

		// Token: 0x040005C3 RID: 1475
		public const int VT_TYPEMASK = 4095;

		// Token: 0x040005C4 RID: 1476
		public const int Length_UNKNOWN = -2;

		// Token: 0x040005C5 RID: 1477
		public const int Length_VARIABLE = -1;

		// Token: 0x040005C6 RID: 1478
		public const int Length_0 = 0;

		// Token: 0x040005C7 RID: 1479
		public const int Length_2 = 2;

		// Token: 0x040005C8 RID: 1480
		public const int Length_4 = 4;

		// Token: 0x040005C9 RID: 1481
		public const int Length_8 = 8;

		// Token: 0x040005CA RID: 1482
		private static IDictionary numberToName;

		// Token: 0x040005CB RID: 1483
		private static IDictionary numberToLength;
	}
}
