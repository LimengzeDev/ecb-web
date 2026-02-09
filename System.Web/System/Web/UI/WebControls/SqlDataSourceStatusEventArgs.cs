using System;
using System.Data.Common;

namespace System.Web.UI.WebControls
{
	// Token: 0x020004D8 RID: 1240
	public class SqlDataSourceStatusEventArgs : EventArgs
	{
		// Token: 0x06003D98 RID: 15768 RVA: 0x000C6352 File Offset: 0x000C4552
		public SqlDataSourceStatusEventArgs(DbCommand command, int affectedRows, Exception exception)
		{
			this._command = command;
			this._affectedRows = affectedRows;
			this._exception = exception;
		}

		// Token: 0x170011FA RID: 4602
		// (get) Token: 0x06003D99 RID: 15769 RVA: 0x000C636F File Offset: 0x000C456F
		public int AffectedRows
		{
			get
			{
				return this._affectedRows;
			}
		}

		// Token: 0x170011FB RID: 4603
		// (get) Token: 0x06003D9A RID: 15770 RVA: 0x000C6377 File Offset: 0x000C4577
		public DbCommand Command
		{
			get
			{
				return this._command;
			}
		}

		// Token: 0x170011FC RID: 4604
		// (get) Token: 0x06003D9B RID: 15771 RVA: 0x000C637F File Offset: 0x000C457F
		public Exception Exception
		{
			get
			{
				return this._exception;
			}
		}

		// Token: 0x170011FD RID: 4605
		// (get) Token: 0x06003D9C RID: 15772 RVA: 0x000C6387 File Offset: 0x000C4587
		// (set) Token: 0x06003D9D RID: 15773 RVA: 0x000C638F File Offset: 0x000C458F
		public bool ExceptionHandled
		{
			get
			{
				return this._exceptionHandled;
			}
			set
			{
				this._exceptionHandled = value;
			}
		}

		// Token: 0x040023C6 RID: 9158
		private DbCommand _command;

		// Token: 0x040023C7 RID: 9159
		private Exception _exception;

		// Token: 0x040023C8 RID: 9160
		private bool _exceptionHandled;

		// Token: 0x040023C9 RID: 9161
		private int _affectedRows;
	}
}
