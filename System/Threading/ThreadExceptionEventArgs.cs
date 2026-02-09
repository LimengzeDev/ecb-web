using System;

namespace System.Threading
{
	// Token: 0x020003D6 RID: 982
	public class ThreadExceptionEventArgs : EventArgs
	{
		// Token: 0x060025D1 RID: 9681 RVA: 0x000AFA0E File Offset: 0x000ADC0E
		public ThreadExceptionEventArgs(Exception t)
		{
			this.exception = t;
		}

		// Token: 0x17000964 RID: 2404
		// (get) Token: 0x060025D2 RID: 9682 RVA: 0x000AFA1D File Offset: 0x000ADC1D
		public Exception Exception
		{
			get
			{
				return this.exception;
			}
		}

		// Token: 0x04002053 RID: 8275
		private Exception exception;
	}
}
