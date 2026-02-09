using System;

namespace System.Data.OleDb
{
	// Token: 0x02000253 RID: 595
	public sealed class OleDbInfoMessageEventArgs : EventArgs
	{
		// Token: 0x060025BE RID: 9662 RVA: 0x001020B4 File Offset: 0x001014B4
		internal OleDbInfoMessageEventArgs(OleDbException exception)
		{
			this.exception = exception;
		}

		// Token: 0x17000619 RID: 1561
		// (get) Token: 0x060025BF RID: 9663 RVA: 0x001020D0 File Offset: 0x001014D0
		public int ErrorCode
		{
			get
			{
				return this.exception.ErrorCode;
			}
		}

		// Token: 0x1700061A RID: 1562
		// (get) Token: 0x060025C0 RID: 9664 RVA: 0x001020E8 File Offset: 0x001014E8
		public OleDbErrorCollection Errors
		{
			get
			{
				return this.exception.Errors;
			}
		}

		// Token: 0x060025C1 RID: 9665 RVA: 0x00102100 File Offset: 0x00101500
		internal bool ShouldSerializeErrors()
		{
			return this.exception.ShouldSerializeErrors();
		}

		// Token: 0x1700061B RID: 1563
		// (get) Token: 0x060025C2 RID: 9666 RVA: 0x00102118 File Offset: 0x00101518
		public string Message
		{
			get
			{
				return this.exception.Message;
			}
		}

		// Token: 0x1700061C RID: 1564
		// (get) Token: 0x060025C3 RID: 9667 RVA: 0x00102130 File Offset: 0x00101530
		public string Source
		{
			get
			{
				return this.exception.Source;
			}
		}

		// Token: 0x060025C4 RID: 9668 RVA: 0x00102148 File Offset: 0x00101548
		public override string ToString()
		{
			return this.Message;
		}

		// Token: 0x0400171D RID: 5917
		private readonly OleDbException exception;
	}
}
