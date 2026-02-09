using System;

namespace ICSharpCode.SharpZipLib.Core
{
	// Token: 0x0200000F RID: 15
	public class ScanFailureEventArgs : EventArgs
	{
		// Token: 0x0600008E RID: 142 RVA: 0x00006FFC File Offset: 0x00005FFC
		public ScanFailureEventArgs(string name, Exception e)
		{
			this.name_ = name;
			this.exception_ = e;
			this.continueRunning_ = true;
		}

		// Token: 0x1700001A RID: 26
		// (get) Token: 0x0600008F RID: 143 RVA: 0x00007024 File Offset: 0x00006024
		public string Name
		{
			get
			{
				return this.name_;
			}
		}

		// Token: 0x1700001B RID: 27
		// (get) Token: 0x06000090 RID: 144 RVA: 0x00007038 File Offset: 0x00006038
		public Exception Exception
		{
			get
			{
				return this.exception_;
			}
		}

		// Token: 0x1700001C RID: 28
		// (get) Token: 0x06000091 RID: 145 RVA: 0x0000704C File Offset: 0x0000604C
		// (set) Token: 0x06000092 RID: 146 RVA: 0x00007060 File Offset: 0x00006060
		public bool ContinueRunning
		{
			get
			{
				return this.continueRunning_;
			}
			set
			{
				this.continueRunning_ = value;
			}
		}

		// Token: 0x04000074 RID: 116
		private string name_;

		// Token: 0x04000075 RID: 117
		private Exception exception_;

		// Token: 0x04000076 RID: 118
		private bool continueRunning_;
	}
}
