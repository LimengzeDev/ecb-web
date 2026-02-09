using System;

namespace System.Windows.Forms.PropertyGridInternal
{
	// Token: 0x02000484 RID: 1156
	internal class GridEntryRecreateChildrenEventArgs : EventArgs
	{
		// Token: 0x06004E28 RID: 20008 RVA: 0x001403A0 File Offset: 0x0013E5A0
		public GridEntryRecreateChildrenEventArgs(int oldCount, int newCount)
		{
			this.OldChildCount = oldCount;
			this.NewChildCount = newCount;
		}

		// Token: 0x04003333 RID: 13107
		public readonly int OldChildCount;

		// Token: 0x04003334 RID: 13108
		public readonly int NewChildCount;
	}
}
