using System;

namespace System.Data.SqlClient
{
	// Token: 0x020001A2 RID: 418
	public class SqlRowsCopiedEventArgs : EventArgs
	{
		// Token: 0x0600184F RID: 6223 RVA: 0x000AD754 File Offset: 0x000ACB54
		public SqlRowsCopiedEventArgs(long rowsCopied)
		{
			this._rowsCopied = rowsCopied;
		}

		// Token: 0x1700034E RID: 846
		// (get) Token: 0x06001850 RID: 6224 RVA: 0x000AD770 File Offset: 0x000ACB70
		// (set) Token: 0x06001851 RID: 6225 RVA: 0x000AD784 File Offset: 0x000ACB84
		public bool Abort
		{
			get
			{
				return this._abort;
			}
			set
			{
				this._abort = value;
			}
		}

		// Token: 0x1700034F RID: 847
		// (get) Token: 0x06001852 RID: 6226 RVA: 0x000AD798 File Offset: 0x000ACB98
		public long RowsCopied
		{
			get
			{
				return this._rowsCopied;
			}
		}

		// Token: 0x04000EA7 RID: 3751
		private bool _abort;

		// Token: 0x04000EA8 RID: 3752
		private long _rowsCopied;
	}
}
