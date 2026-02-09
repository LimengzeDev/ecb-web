using System;

namespace System.Windows.Forms
{
	// Token: 0x0200041C RID: 1052
	public class UpDownEventArgs : EventArgs
	{
		// Token: 0x06004941 RID: 18753 RVA: 0x00132502 File Offset: 0x00130702
		public UpDownEventArgs(int buttonPushed)
		{
			this.buttonID = buttonPushed;
		}

		// Token: 0x17001201 RID: 4609
		// (get) Token: 0x06004942 RID: 18754 RVA: 0x00132511 File Offset: 0x00130711
		public int ButtonID
		{
			get
			{
				return this.buttonID;
			}
		}

		// Token: 0x040026E0 RID: 9952
		private int buttonID;
	}
}
