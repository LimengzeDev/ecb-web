using System;

namespace NPOI.SS.UserModel
{
	// Token: 0x02000539 RID: 1337
	public class FontCharset
	{
		// Token: 0x06002D48 RID: 11592 RVA: 0x00090604 File Offset: 0x0008E804
		private FontCharset(int value)
		{
			this.charset = value;
		}

		// Token: 0x17000CA9 RID: 3241
		// (get) Token: 0x06002D49 RID: 11593 RVA: 0x00090613 File Offset: 0x0008E813
		public int Value
		{
			get
			{
				return this.charset;
			}
		}

		// Token: 0x06002D4A RID: 11594 RVA: 0x0009061C File Offset: 0x0008E81C
		static FontCharset()
		{
			if (FontCharset._table == null)
			{
				FontCharset._table = new FontCharset[256];
				FontCharset._table[0] = FontCharset.ANSI;
				FontCharset._table[1] = FontCharset.DEFAULT;
				FontCharset._table[2] = FontCharset.SYMBOL;
				FontCharset._table[77] = FontCharset.MAC;
				FontCharset._table[128] = FontCharset.SHIFTJIS;
				FontCharset._table[129] = FontCharset.HANGEUL;
				FontCharset._table[130] = FontCharset.JOHAB;
				FontCharset._table[134] = FontCharset.GB2312;
				FontCharset._table[136] = FontCharset.CHINESEBIG5;
				FontCharset._table[161] = FontCharset.GREEK;
				FontCharset._table[162] = FontCharset.TURKISH;
				FontCharset._table[163] = FontCharset.VIETNAMESE;
				FontCharset._table[177] = FontCharset.HEBREW;
				FontCharset._table[178] = FontCharset.ARABIC;
				FontCharset._table[186] = FontCharset.BALTIC;
				FontCharset._table[204] = FontCharset.RUSSIAN;
				FontCharset._table[222] = FontCharset.THAI;
				FontCharset._table[238] = FontCharset.EASTEUROPE;
				FontCharset._table[255] = FontCharset.OEM;
			}
		}

		// Token: 0x06002D4B RID: 11595 RVA: 0x00090877 File Offset: 0x0008EA77
		public static FontCharset ValueOf(int value)
		{
			if (value >= 0 && value <= 255)
			{
				return FontCharset._table[value];
			}
			return null;
		}

		// Token: 0x04001579 RID: 5497
		public static readonly FontCharset ANSI = new FontCharset(0);

		// Token: 0x0400157A RID: 5498
		public static readonly FontCharset DEFAULT = new FontCharset(1);

		// Token: 0x0400157B RID: 5499
		public static readonly FontCharset SYMBOL = new FontCharset(2);

		// Token: 0x0400157C RID: 5500
		public static readonly FontCharset MAC = new FontCharset(77);

		// Token: 0x0400157D RID: 5501
		public static readonly FontCharset SHIFTJIS = new FontCharset(128);

		// Token: 0x0400157E RID: 5502
		public static readonly FontCharset HANGEUL = new FontCharset(129);

		// Token: 0x0400157F RID: 5503
		public static readonly FontCharset JOHAB = new FontCharset(130);

		// Token: 0x04001580 RID: 5504
		public static readonly FontCharset GB2312 = new FontCharset(134);

		// Token: 0x04001581 RID: 5505
		public static readonly FontCharset CHINESEBIG5 = new FontCharset(136);

		// Token: 0x04001582 RID: 5506
		public static readonly FontCharset GREEK = new FontCharset(161);

		// Token: 0x04001583 RID: 5507
		public static readonly FontCharset TURKISH = new FontCharset(162);

		// Token: 0x04001584 RID: 5508
		public static readonly FontCharset VIETNAMESE = new FontCharset(163);

		// Token: 0x04001585 RID: 5509
		public static readonly FontCharset HEBREW = new FontCharset(177);

		// Token: 0x04001586 RID: 5510
		public static readonly FontCharset ARABIC = new FontCharset(178);

		// Token: 0x04001587 RID: 5511
		public static readonly FontCharset BALTIC = new FontCharset(186);

		// Token: 0x04001588 RID: 5512
		public static readonly FontCharset RUSSIAN = new FontCharset(204);

		// Token: 0x04001589 RID: 5513
		public static readonly FontCharset THAI = new FontCharset(222);

		// Token: 0x0400158A RID: 5514
		public static readonly FontCharset EASTEUROPE = new FontCharset(238);

		// Token: 0x0400158B RID: 5515
		public static readonly FontCharset OEM = new FontCharset(255);

		// Token: 0x0400158C RID: 5516
		private int charset;

		// Token: 0x0400158D RID: 5517
		private static FontCharset[] _table = null;
	}
}
