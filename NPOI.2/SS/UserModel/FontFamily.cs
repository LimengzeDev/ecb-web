using System;

namespace NPOI.SS.UserModel
{
	// Token: 0x020003DE RID: 990
	public class FontFamily
	{
		// Token: 0x060023D1 RID: 9169 RVA: 0x0006B611 File Offset: 0x00069811
		private FontFamily(int value)
		{
			this.family = value;
			FontFamily._table[this.family] = this;
		}

		// Token: 0x170009ED RID: 2541
		// (get) Token: 0x060023D2 RID: 9170 RVA: 0x0006B62D File Offset: 0x0006982D
		public int Value
		{
			get
			{
				return this.family;
			}
		}

		// Token: 0x060023D3 RID: 9171 RVA: 0x0006B635 File Offset: 0x00069835
		public static FontFamily ValueOf(int family)
		{
			return FontFamily._table[family];
		}

		// Token: 0x040010E6 RID: 4326
		public static FontFamily NOT_APPLICABLE = new FontFamily(0);

		// Token: 0x040010E7 RID: 4327
		public static FontFamily ROMAN = new FontFamily(1);

		// Token: 0x040010E8 RID: 4328
		public static FontFamily SWISS = new FontFamily(2);

		// Token: 0x040010E9 RID: 4329
		public static FontFamily MODERN = new FontFamily(3);

		// Token: 0x040010EA RID: 4330
		public static FontFamily SCRIPT = new FontFamily(4);

		// Token: 0x040010EB RID: 4331
		public static FontFamily DECORATIVE = new FontFamily(5);

		// Token: 0x040010EC RID: 4332
		private int family;

		// Token: 0x040010ED RID: 4333
		private static FontFamily[] _table = new FontFamily[6];
	}
}
