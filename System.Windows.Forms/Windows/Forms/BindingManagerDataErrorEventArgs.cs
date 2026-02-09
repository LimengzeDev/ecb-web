using System;

namespace System.Windows.Forms
{
	// Token: 0x02000126 RID: 294
	public class BindingManagerDataErrorEventArgs : EventArgs
	{
		// Token: 0x06000802 RID: 2050 RVA: 0x0001823D File Offset: 0x0001643D
		public BindingManagerDataErrorEventArgs(Exception exception)
		{
			this.exception = exception;
		}

		// Token: 0x1700025C RID: 604
		// (get) Token: 0x06000803 RID: 2051 RVA: 0x0001824C File Offset: 0x0001644C
		public Exception Exception
		{
			get
			{
				return this.exception;
			}
		}

		// Token: 0x04000610 RID: 1552
		private Exception exception;
	}
}
