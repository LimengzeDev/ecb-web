using System;
using System.Data.SqlClient;

namespace System.Web.DataAccess
{
	// Token: 0x020001B0 RID: 432
	internal sealed class SqlConnectionHolder
	{
		// Token: 0x1700069C RID: 1692
		// (get) Token: 0x0600166A RID: 5738 RVA: 0x00047474 File Offset: 0x00045674
		internal SqlConnection Connection
		{
			get
			{
				return this._Connection;
			}
		}

		// Token: 0x0600166B RID: 5739 RVA: 0x0004747C File Offset: 0x0004567C
		internal SqlConnectionHolder(string connectionString)
		{
			try
			{
				this._Connection = new SqlConnection(connectionString);
			}
			catch (ArgumentException innerException)
			{
				throw new ArgumentException(SR.GetString("SqlError_Connection_String"), "connectionString", innerException);
			}
		}

		// Token: 0x0600166C RID: 5740 RVA: 0x000474C4 File Offset: 0x000456C4
		internal void Open(HttpContext context, bool revertImpersonate)
		{
			if (this._Opened)
			{
				return;
			}
			if (revertImpersonate)
			{
				using (new ApplicationImpersonationContext())
				{
					this.Connection.Open();
					goto IL_34;
				}
			}
			this.Connection.Open();
			IL_34:
			this._Opened = true;
		}

		// Token: 0x0600166D RID: 5741 RVA: 0x0004751C File Offset: 0x0004571C
		internal void Close()
		{
			if (!this._Opened)
			{
				return;
			}
			this.Connection.Close();
			this._Opened = false;
		}

		// Token: 0x0400169F RID: 5791
		internal SqlConnection _Connection;

		// Token: 0x040016A0 RID: 5792
		private bool _Opened;
	}
}
