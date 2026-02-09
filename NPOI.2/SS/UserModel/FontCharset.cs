using System;

namespace NPOI.SS.UserModel
{
	// Token: 0x020002E2 RID: 738
	public class FontCharset
	{
		// Token: 0x06001ABF RID: 6847 RVA: 0x0004B4B4 File Offset: 0x000496B4
		private FontCharset(int value)
		{
			this.charset = value;
			FontCharset._table[this.charset] = this;
		}

		// Token: 0x170007B3 RID: 1971
		// (get) Token: 0x06001AC0 RID: 6848 RVA: 0x0004B4D0 File Offset: 0x000496D0
		public int Value
		{
			get
			{
				return this.charset;
			}
		}

		// Token: 0x06001AC1 RID: 6849 RVA: 0x0004B4D8 File Offset: 0x000496D8
		public static FontCharset ValueOf(int value)
		{
			return FontCharset._table[value];
		}

		// Token: 0x04000CE0 RID: 3296
		public static FontCharset ANSI = new FontCharset(0);

		// Token: 0x04000CE1 RID: 3297
		public static FontCharset DEFAULT = new FontCharset(1);

		// Token: 0x04000CE2 RID: 3298
		public static FontCharset SYMBOL = new FontCharset(2);

		// Token: 0x04000CE3 RID: 3299
		public static FontCharset MAC = new FontCharset(77);

		// Token: 0x04000CE4 RID: 3300
		public static FontCharset SHIFTJIS = new FontCharset(128);

		// Token: 0x04000CE5 RID: 3301
		public static FontCharset HANGEUL = new FontCharset(129);

		// Token: 0x04000CE6 RID: 3302
		public static FontCharset JOHAB = new FontCharset(130);

		// Token: 0x04000CE7 RID: 3303
		public static FontCharset GB2312 = new FontCharset(134);

		// Token: 0x04000CE8 RID: 3304
		public static FontCharset CHINESEBIG5 = new FontCharset(136);

		// Token: 0x04000CE9 RID: 3305
		public static FontCharset GREEK = new FontCharset(161);

		// Token: 0x04000CEA RID: 3306
		public static FontCharset TURKISH = new FontCharset(162);

		// Token: 0x04000CEB RID: 3307
		public static FontCharset VIETNAMESE = new FontCharset(163);

		// Token: 0x04000CEC RID: 3308
		public static FontCharset HEBREW = new FontCharset(177);

		// Token: 0x04000CED RID: 3309
		public static FontCharset ARABIC = new FontCharset(178);

		// Token: 0x04000CEE RID: 3310
		public static FontCharset BALTIC = new FontCharset(186);

		// Token: 0x04000CEF RID: 3311
		public static FontCharset RUSSIAN = new FontCharset(204);

		// Token: 0x04000CF0 RID: 3312
		public static FontCharset THAI = new FontCharset(222);

		// Token: 0x04000CF1 RID: 3313
		public static FontCharset EASTEUROPE = new FontCharset(238);

		// Token: 0x04000CF2 RID: 3314
		public static FontCharset OEM = new FontCharset(255);

		// Token: 0x04000CF3 RID: 3315
		private int charset;

		// Token: 0x04000CF4 RID: 3316
		private static FontCharset[] _table = new FontCharset[256];
	}
}
