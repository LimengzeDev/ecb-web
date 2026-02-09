using System;

namespace NPOI.SS.UserModel
{
	// Token: 0x020000B3 RID: 179
	public class FontUnderline
	{
		// Token: 0x060005AE RID: 1454 RVA: 0x0000D59A File Offset: 0x0000B79A
		private FontUnderline(int val)
		{
			this.value = val;
			FontUnderline._table[val] = this;
		}

		// Token: 0x170001ED RID: 493
		// (get) Token: 0x060005AF RID: 1455 RVA: 0x0000D5B1 File Offset: 0x0000B7B1
		public int Value
		{
			get
			{
				return this.value;
			}
		}

		// Token: 0x170001EE RID: 494
		// (get) Token: 0x060005B0 RID: 1456 RVA: 0x0000D5B9 File Offset: 0x0000B7B9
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

		// Token: 0x060005B1 RID: 1457 RVA: 0x0000D5F0 File Offset: 0x0000B7F0
		public static FontUnderline ValueOf(int value)
		{
			return FontUnderline._table[value];
		}

		// Token: 0x060005B2 RID: 1458 RVA: 0x0000D5FC File Offset: 0x0000B7FC
		public static FontUnderline ValueOf(FontUnderlineType value)
		{
			FontUnderline result;
			switch (value)
			{
			case FontUnderlineType.SINGLE:
				result = FontUnderline.SINGLE;
				break;
			case FontUnderlineType.DOUBLE:
				result = FontUnderline.DOUBLE;
				break;
			default:
				switch (value)
				{
				case FontUnderlineType.SINGLE_ACCOUNTING:
					result = FontUnderline.SINGLE_ACCOUNTING;
					break;
				case FontUnderlineType.DOUBLE_ACCOUNTING:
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

		// Token: 0x0400028F RID: 655
		public static FontUnderline SINGLE = new FontUnderline(1);

		// Token: 0x04000290 RID: 656
		public static FontUnderline DOUBLE = new FontUnderline(2);

		// Token: 0x04000291 RID: 657
		public static FontUnderline SINGLE_ACCOUNTING = new FontUnderline(3);

		// Token: 0x04000292 RID: 658
		public static FontUnderline DOUBLE_ACCOUNTING = new FontUnderline(4);

		// Token: 0x04000293 RID: 659
		public static FontUnderline NONE = new FontUnderline(5);

		// Token: 0x04000294 RID: 660
		private int value;

		// Token: 0x04000295 RID: 661
		private static FontUnderline[] _table = new FontUnderline[6];
	}
}
