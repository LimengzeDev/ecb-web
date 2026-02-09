using System;

namespace NPOI.SS.UserModel
{
	// Token: 0x0200015E RID: 350
	public class FontScheme
	{
		// Token: 0x06000D31 RID: 3377 RVA: 0x00021102 File Offset: 0x0001F302
		private FontScheme(int val)
		{
			this.value = val;
			FontScheme._table[val] = this;
		}

		// Token: 0x170003E9 RID: 1001
		// (get) Token: 0x06000D32 RID: 3378 RVA: 0x00021119 File Offset: 0x0001F319
		public int Value
		{
			get
			{
				return this.value;
			}
		}

		// Token: 0x06000D33 RID: 3379 RVA: 0x00021121 File Offset: 0x0001F321
		public static FontScheme ValueOf(int value)
		{
			return FontScheme._table[value];
		}

		// Token: 0x040004E1 RID: 1249
		public static FontScheme NONE = new FontScheme(1);

		// Token: 0x040004E2 RID: 1250
		public static FontScheme MAJOR = new FontScheme(2);

		// Token: 0x040004E3 RID: 1251
		public static FontScheme MINOR = new FontScheme(3);

		// Token: 0x040004E4 RID: 1252
		private int value;

		// Token: 0x040004E5 RID: 1253
		private static FontScheme[] _table = new FontScheme[4];
	}
}
