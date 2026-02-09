using System;

namespace NPOI.SS.UserModel
{
	// Token: 0x020002FB RID: 763
	public class FontUnderline
	{
		// Token: 0x06001CD2 RID: 7378 RVA: 0x00064767 File Offset: 0x00062967
		private FontUnderline(int val)
		{
			this.value = val;
		}

		// Token: 0x1700086A RID: 2154
		// (get) Token: 0x06001CD3 RID: 7379 RVA: 0x00064776 File Offset: 0x00062976
		public int Value
		{
			get
			{
				return this.value;
			}
		}

		// Token: 0x1700086B RID: 2155
		// (get) Token: 0x06001CD4 RID: 7380 RVA: 0x0006477E File Offset: 0x0006297E
		public byte ByteValue
		{
			get
			{
				if (this == FontUnderline.DOUBLE)
				{
					return 2;
				}
				if (this == FontUnderline.DOUBLE_ACCOUNTING)
				{
					return 34;
				}
				if (this == FontUnderline.SINGLE_ACCOUNTING)
				{
					return 33;
				}
				if (this == FontUnderline.NONE)
				{
					return 0;
				}
				if (this == FontUnderline.SINGLE)
				{
					return 1;
				}
				return 1;
			}
		}

		// Token: 0x06001CD5 RID: 7381 RVA: 0x000647B8 File Offset: 0x000629B8
		static FontUnderline()
		{
			if (FontUnderline._table == null)
			{
				FontUnderline._table = new FontUnderline[6];
				FontUnderline._table[1] = FontUnderline.SINGLE;
				FontUnderline._table[2] = FontUnderline.DOUBLE;
				FontUnderline._table[3] = FontUnderline.SINGLE_ACCOUNTING;
				FontUnderline._table[4] = FontUnderline.DOUBLE_ACCOUNTING;
				FontUnderline._table[5] = FontUnderline.NONE;
			}
		}

		// Token: 0x06001CD6 RID: 7382 RVA: 0x00064850 File Offset: 0x00062A50
		public static FontUnderline ValueOf(int value)
		{
			return FontUnderline._table[value];
		}

		// Token: 0x06001CD7 RID: 7383 RVA: 0x0006485C File Offset: 0x00062A5C
		public static FontUnderline ValueOf(FontUnderlineType value)
		{
			FontUnderline result;
			switch (value)
			{
			case FontUnderlineType.Single:
				result = FontUnderline.SINGLE;
				break;
			case FontUnderlineType.Double:
				result = FontUnderline.DOUBLE;
				break;
			default:
				switch (value)
				{
				case FontUnderlineType.SingleAccounting:
					result = FontUnderline.SINGLE_ACCOUNTING;
					break;
				case FontUnderlineType.DoubleAccounting:
					result = FontUnderline.DOUBLE_ACCOUNTING;
					break;
				default:
					result = FontUnderline.NONE;
					break;
				}
				break;
			}
			return result;
		}

		// Token: 0x0400106E RID: 4206
		public static readonly FontUnderline SINGLE = new FontUnderline(1);

		// Token: 0x0400106F RID: 4207
		public static readonly FontUnderline DOUBLE = new FontUnderline(2);

		// Token: 0x04001070 RID: 4208
		public static readonly FontUnderline SINGLE_ACCOUNTING = new FontUnderline(3);

		// Token: 0x04001071 RID: 4209
		public static readonly FontUnderline DOUBLE_ACCOUNTING = new FontUnderline(4);

		// Token: 0x04001072 RID: 4210
		public static readonly FontUnderline NONE = new FontUnderline(5);

		// Token: 0x04001073 RID: 4211
		private int value;

		// Token: 0x04001074 RID: 4212
		private static FontUnderline[] _table = null;
	}
}
