using System;
using System.Runtime.InteropServices;

namespace System.Windows.Forms
{
	// Token: 0x020002F7 RID: 759
	[ComVisible(true)]
	public class NavigateEventArgs : EventArgs
	{
		// Token: 0x17000B23 RID: 2851
		// (get) Token: 0x06002E0A RID: 11786 RVA: 0x000D721C File Offset: 0x000D541C
		public bool Forward
		{
			get
			{
				return this.isForward;
			}
		}

		// Token: 0x06002E0B RID: 11787 RVA: 0x000D7224 File Offset: 0x000D5424
		public NavigateEventArgs(bool isForward)
		{
			this.isForward = isForward;
		}

		// Token: 0x04001D0A RID: 7434
		private bool isForward = true;
	}
}
