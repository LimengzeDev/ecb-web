using System;

namespace System.Windows.Forms
{
	// Token: 0x020001BE RID: 446
	public class DataGridViewDataErrorEventArgs : DataGridViewCellCancelEventArgs
	{
		// Token: 0x06001D0B RID: 7435 RVA: 0x0009376D File Offset: 0x0009196D
		public DataGridViewDataErrorEventArgs(Exception exception, int columnIndex, int rowIndex, DataGridViewDataErrorContexts context) : base(columnIndex, rowIndex)
		{
			this.exception = exception;
			this.context = context;
		}

		// Token: 0x170006DD RID: 1757
		// (get) Token: 0x06001D0C RID: 7436 RVA: 0x00093786 File Offset: 0x00091986
		public DataGridViewDataErrorContexts Context
		{
			get
			{
				return this.context;
			}
		}

		// Token: 0x170006DE RID: 1758
		// (get) Token: 0x06001D0D RID: 7437 RVA: 0x0009378E File Offset: 0x0009198E
		public Exception Exception
		{
			get
			{
				return this.exception;
			}
		}

		// Token: 0x170006DF RID: 1759
		// (get) Token: 0x06001D0E RID: 7438 RVA: 0x00093796 File Offset: 0x00091996
		// (set) Token: 0x06001D0F RID: 7439 RVA: 0x0009379E File Offset: 0x0009199E
		public bool ThrowException
		{
			get
			{
				return this.throwException;
			}
			set
			{
				if (value && this.exception == null)
				{
					throw new ArgumentException(SR.GetString("DataGridView_CannotThrowNullException"));
				}
				this.throwException = value;
			}
		}

		// Token: 0x04000CF8 RID: 3320
		private Exception exception;

		// Token: 0x04000CF9 RID: 3321
		private bool throwException;

		// Token: 0x04000CFA RID: 3322
		private DataGridViewDataErrorContexts context;
	}
}
