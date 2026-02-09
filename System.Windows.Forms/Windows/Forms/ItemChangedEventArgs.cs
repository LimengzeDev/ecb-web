using System;

namespace System.Windows.Forms
{
	// Token: 0x02000297 RID: 663
	public class ItemChangedEventArgs : EventArgs
	{
		// Token: 0x060026EE RID: 9966 RVA: 0x000B78F2 File Offset: 0x000B5AF2
		internal ItemChangedEventArgs(int index)
		{
			this.index = index;
		}

		// Token: 0x1700096D RID: 2413
		// (get) Token: 0x060026EF RID: 9967 RVA: 0x000B7901 File Offset: 0x000B5B01
		public int Index
		{
			get
			{
				return this.index;
			}
		}

		// Token: 0x04001073 RID: 4211
		private int index;
	}
}
