using System;

namespace NPOI.SS.UserModel
{
	// Token: 0x02000544 RID: 1348
	public class PrintOrientation
	{
		// Token: 0x06002D65 RID: 11621 RVA: 0x00090CFF File Offset: 0x0008EEFF
		static PrintOrientation()
		{
			PrintOrientation.DEFAULT = new PrintOrientation(1);
			PrintOrientation.PORTRAIT = new PrintOrientation(2);
			PrintOrientation.LANDSCAPE = new PrintOrientation(3);
		}

		// Token: 0x06002D66 RID: 11622 RVA: 0x00090D2D File Offset: 0x0008EF2D
		private PrintOrientation(int orientation)
		{
			this.orientation = orientation;
			PrintOrientation._table[this.Value] = this;
		}

		// Token: 0x17000CB1 RID: 3249
		// (get) Token: 0x06002D67 RID: 11623 RVA: 0x00090D49 File Offset: 0x0008EF49
		public int Value
		{
			get
			{
				return this.orientation;
			}
		}

		// Token: 0x06002D68 RID: 11624 RVA: 0x00090D51 File Offset: 0x0008EF51
		public static PrintOrientation ValueOf(int value)
		{
			return PrintOrientation._table[value];
		}

		// Token: 0x04001602 RID: 5634
		public static PrintOrientation DEFAULT;

		// Token: 0x04001603 RID: 5635
		public static PrintOrientation PORTRAIT;

		// Token: 0x04001604 RID: 5636
		public static PrintOrientation LANDSCAPE;

		// Token: 0x04001605 RID: 5637
		private int orientation;

		// Token: 0x04001606 RID: 5638
		private static PrintOrientation[] _table = new PrintOrientation[4];
	}
}
