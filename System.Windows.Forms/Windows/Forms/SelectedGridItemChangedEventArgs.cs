using System;

namespace System.Windows.Forms
{
	// Token: 0x02000352 RID: 850
	public class SelectedGridItemChangedEventArgs : EventArgs
	{
		// Token: 0x0600351F RID: 13599 RVA: 0x000F23D4 File Offset: 0x000F05D4
		public SelectedGridItemChangedEventArgs(GridItem oldSel, GridItem newSel)
		{
			this.oldSelection = oldSel;
			this.newSelection = newSel;
		}

		// Token: 0x17000CF7 RID: 3319
		// (get) Token: 0x06003520 RID: 13600 RVA: 0x000F23EA File Offset: 0x000F05EA
		public GridItem NewSelection
		{
			get
			{
				return this.newSelection;
			}
		}

		// Token: 0x17000CF8 RID: 3320
		// (get) Token: 0x06003521 RID: 13601 RVA: 0x000F23F2 File Offset: 0x000F05F2
		public GridItem OldSelection
		{
			get
			{
				return this.oldSelection;
			}
		}

		// Token: 0x040020AE RID: 8366
		private GridItem oldSelection;

		// Token: 0x040020AF RID: 8367
		private GridItem newSelection;
	}
}
