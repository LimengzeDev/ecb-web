using System;

namespace System.Transactions
{
	// Token: 0x02000079 RID: 121
	public struct TransactionOptions
	{
		// Token: 0x1700007E RID: 126
		// (get) Token: 0x06000399 RID: 921 RVA: 0x00013158 File Offset: 0x00012558
		// (set) Token: 0x0600039A RID: 922 RVA: 0x0001316C File Offset: 0x0001256C
		public TimeSpan Timeout
		{
			get
			{
				return this.timeout;
			}
			set
			{
				this.timeout = value;
			}
		}

		// Token: 0x1700007F RID: 127
		// (get) Token: 0x0600039B RID: 923 RVA: 0x00013180 File Offset: 0x00012580
		// (set) Token: 0x0600039C RID: 924 RVA: 0x00013194 File Offset: 0x00012594
		public IsolationLevel IsolationLevel
		{
			get
			{
				return this.isolationLevel;
			}
			set
			{
				this.isolationLevel = value;
			}
		}

		// Token: 0x0600039D RID: 925 RVA: 0x000131A8 File Offset: 0x000125A8
		public override int GetHashCode()
		{
			return base.GetHashCode();
		}

		// Token: 0x0600039E RID: 926 RVA: 0x000131C8 File Offset: 0x000125C8
		public override bool Equals(object obj)
		{
			if (!(obj is TransactionOptions))
			{
				return false;
			}
			TransactionOptions transactionOptions = (TransactionOptions)obj;
			return transactionOptions.timeout == this.timeout && transactionOptions.isolationLevel == this.isolationLevel;
		}

		// Token: 0x0600039F RID: 927 RVA: 0x0001320C File Offset: 0x0001260C
		public static bool operator ==(TransactionOptions x, TransactionOptions y)
		{
			return x.Equals(y);
		}

		// Token: 0x060003A0 RID: 928 RVA: 0x0001322C File Offset: 0x0001262C
		public static bool operator !=(TransactionOptions x, TransactionOptions y)
		{
			return !x.Equals(y);
		}

		// Token: 0x040000F5 RID: 245
		private TimeSpan timeout;

		// Token: 0x040000F6 RID: 246
		private IsolationLevel isolationLevel;
	}
}
