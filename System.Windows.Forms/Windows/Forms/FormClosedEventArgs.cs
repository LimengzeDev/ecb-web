using System;

namespace System.Windows.Forms
{
	// Token: 0x0200024F RID: 591
	public class FormClosedEventArgs : EventArgs
	{
		// Token: 0x0600242F RID: 9263 RVA: 0x000B0AAE File Offset: 0x000AECAE
		public FormClosedEventArgs(CloseReason closeReason)
		{
			this.closeReason = closeReason;
		}

		// Token: 0x170008AD RID: 2221
		// (get) Token: 0x06002430 RID: 9264 RVA: 0x000B0ABD File Offset: 0x000AECBD
		public CloseReason CloseReason
		{
			get
			{
				return this.closeReason;
			}
		}

		// Token: 0x04000F8C RID: 3980
		private CloseReason closeReason;
	}
}
