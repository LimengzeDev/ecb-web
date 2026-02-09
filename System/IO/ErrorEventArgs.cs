using System;

namespace System.IO
{
	// Token: 0x020003FA RID: 1018
	public class ErrorEventArgs : EventArgs
	{
		// Token: 0x06002649 RID: 9801 RVA: 0x000B0706 File Offset: 0x000AE906
		public ErrorEventArgs(Exception exception)
		{
			this.exception = exception;
		}

		// Token: 0x0600264A RID: 9802 RVA: 0x000B0715 File Offset: 0x000AE915
		public virtual Exception GetException()
		{
			return this.exception;
		}

		// Token: 0x04002099 RID: 8345
		private Exception exception;
	}
}
