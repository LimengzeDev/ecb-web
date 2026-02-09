using System;

namespace System.Windows.Forms
{
	// Token: 0x02000431 RID: 1073
	public class WebBrowserProgressChangedEventArgs : EventArgs
	{
		// Token: 0x06004AD7 RID: 19159 RVA: 0x001357BB File Offset: 0x001339BB
		public WebBrowserProgressChangedEventArgs(long currentProgress, long maximumProgress)
		{
			this.currentProgress = currentProgress;
			this.maximumProgress = maximumProgress;
		}

		// Token: 0x1700124A RID: 4682
		// (get) Token: 0x06004AD8 RID: 19160 RVA: 0x001357D1 File Offset: 0x001339D1
		public long CurrentProgress
		{
			get
			{
				return this.currentProgress;
			}
		}

		// Token: 0x1700124B RID: 4683
		// (get) Token: 0x06004AD9 RID: 19161 RVA: 0x001357D9 File Offset: 0x001339D9
		public long MaximumProgress
		{
			get
			{
				return this.maximumProgress;
			}
		}

		// Token: 0x04002753 RID: 10067
		private long currentProgress;

		// Token: 0x04002754 RID: 10068
		private long maximumProgress;
	}
}
