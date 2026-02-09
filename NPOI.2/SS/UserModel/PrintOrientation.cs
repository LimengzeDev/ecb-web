using System;

namespace NPOI.SS.UserModel
{
	// Token: 0x020003B7 RID: 951
	public class PrintOrientation
	{
		// Token: 0x0600229B RID: 8859 RVA: 0x000656AF File Offset: 0x000638AF
		private PrintOrientation(int orientation)
		{
			this.orientation = orientation;
			PrintOrientation._table[this.Value] = this;
		}

		// Token: 0x1700099E RID: 2462
		// (get) Token: 0x0600229C RID: 8860 RVA: 0x000656CB File Offset: 0x000638CB
		public int Value
		{
			get
			{
				return this.orientation;
			}
		}

		// Token: 0x0600229D RID: 8861 RVA: 0x000656D3 File Offset: 0x000638D3
		public static PrintOrientation ValueOf(int value)
		{
			return PrintOrientation._table[value];
		}

		// Token: 0x0400104C RID: 4172
		public static PrintOrientation DEFAULT = new PrintOrientation(1);

		// Token: 0x0400104D RID: 4173
		public static PrintOrientation PORTRAIT = new PrintOrientation(2);

		// Token: 0x0400104E RID: 4174
		public static PrintOrientation LANDSCAPE = new PrintOrientation(3);

		// Token: 0x0400104F RID: 4175
		private int orientation;

		// Token: 0x04001050 RID: 4176
		private static PrintOrientation[] _table = new PrintOrientation[4];
	}
}
