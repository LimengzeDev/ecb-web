using System;
using System.ComponentModel;

namespace System.Windows.Forms
{
	// Token: 0x02000251 RID: 593
	public class FormClosingEventArgs : CancelEventArgs
	{
		// Token: 0x06002435 RID: 9269 RVA: 0x000B0AC5 File Offset: 0x000AECC5
		public FormClosingEventArgs(CloseReason closeReason, bool cancel) : base(cancel)
		{
			this.closeReason = closeReason;
		}

		// Token: 0x170008AE RID: 2222
		// (get) Token: 0x06002436 RID: 9270 RVA: 0x000B0AD5 File Offset: 0x000AECD5
		public CloseReason CloseReason
		{
			get
			{
				return this.closeReason;
			}
		}

		// Token: 0x04000F8D RID: 3981
		private CloseReason closeReason;
	}
}
