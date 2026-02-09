using System;

namespace System.Data.SqlClient
{
	// Token: 0x020001D0 RID: 464
	public sealed class SqlInfoMessageEventArgs : EventArgs
	{
		// Token: 0x06001D42 RID: 7490 RVA: 0x000D03A0 File Offset: 0x000CF7A0
		internal SqlInfoMessageEventArgs(SqlException exception)
		{
			this.exception = exception;
		}

		// Token: 0x17000484 RID: 1156
		// (get) Token: 0x06001D43 RID: 7491 RVA: 0x000D03BC File Offset: 0x000CF7BC
		public SqlErrorCollection Errors
		{
			get
			{
				return this.exception.Errors;
			}
		}

		// Token: 0x06001D44 RID: 7492 RVA: 0x000D03D4 File Offset: 0x000CF7D4
		private bool ShouldSerializeErrors()
		{
			return this.exception != null && 0 < this.exception.Errors.Count;
		}

		// Token: 0x17000485 RID: 1157
		// (get) Token: 0x06001D45 RID: 7493 RVA: 0x000D0400 File Offset: 0x000CF800
		public string Message
		{
			get
			{
				return this.exception.Message;
			}
		}

		// Token: 0x17000486 RID: 1158
		// (get) Token: 0x06001D46 RID: 7494 RVA: 0x000D0418 File Offset: 0x000CF818
		public string Source
		{
			get
			{
				return this.exception.Source;
			}
		}

		// Token: 0x06001D47 RID: 7495 RVA: 0x000D0430 File Offset: 0x000CF830
		public override string ToString()
		{
			return this.Message;
		}

		// Token: 0x040010BB RID: 4283
		private SqlException exception;
	}
}
