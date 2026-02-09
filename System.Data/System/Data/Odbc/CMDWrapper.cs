using System;
using System.Data.Common;

namespace System.Data.Odbc
{
	// Token: 0x0200028E RID: 654
	internal sealed class CMDWrapper
	{
		// Token: 0x06002774 RID: 10100 RVA: 0x0010B9A8 File Offset: 0x0010ADA8
		internal CMDWrapper(OdbcConnection connection)
		{
			this._connection = connection;
		}

		// Token: 0x1700065B RID: 1627
		// (get) Token: 0x06002775 RID: 10101 RVA: 0x0010B9C4 File Offset: 0x0010ADC4
		// (set) Token: 0x06002776 RID: 10102 RVA: 0x0010B9D8 File Offset: 0x0010ADD8
		internal bool Canceling
		{
			get
			{
				return this._canceling;
			}
			set
			{
				this._canceling = value;
			}
		}

		// Token: 0x1700065C RID: 1628
		// (get) Token: 0x06002777 RID: 10103 RVA: 0x0010B9EC File Offset: 0x0010ADEC
		internal OdbcConnection Connection
		{
			get
			{
				return this._connection;
			}
		}

		// Token: 0x1700065D RID: 1629
		// (set) Token: 0x06002778 RID: 10104 RVA: 0x0010BA00 File Offset: 0x0010AE00
		internal bool HasBoundColumns
		{
			set
			{
				this._hasBoundColumns = value;
			}
		}

		// Token: 0x1700065E RID: 1630
		// (get) Token: 0x06002779 RID: 10105 RVA: 0x0010BA14 File Offset: 0x0010AE14
		internal OdbcStatementHandle StatementHandle
		{
			get
			{
				return this._stmt;
			}
		}

		// Token: 0x1700065F RID: 1631
		// (get) Token: 0x0600277A RID: 10106 RVA: 0x0010BA28 File Offset: 0x0010AE28
		internal OdbcStatementHandle KeyInfoStatement
		{
			get
			{
				return this._keyinfostmt;
			}
		}

		// Token: 0x0600277B RID: 10107 RVA: 0x0010BA3C File Offset: 0x0010AE3C
		internal void CreateKeyInfoStatementHandle()
		{
			this.DisposeKeyInfoStatementHandle();
			this._keyinfostmt = this._connection.CreateStatementHandle();
		}

		// Token: 0x0600277C RID: 10108 RVA: 0x0010BA60 File Offset: 0x0010AE60
		internal void CreateStatementHandle()
		{
			this.DisposeStatementHandle();
			this._stmt = this._connection.CreateStatementHandle();
		}

		// Token: 0x0600277D RID: 10109 RVA: 0x0010BA84 File Offset: 0x0010AE84
		internal void Dispose()
		{
			if (this._dataReaderBuf != null)
			{
				this._dataReaderBuf.Dispose();
				this._dataReaderBuf = null;
			}
			this.DisposeStatementHandle();
			CNativeBuffer nativeParameterBuffer = this._nativeParameterBuffer;
			this._nativeParameterBuffer = null;
			if (nativeParameterBuffer != null)
			{
				nativeParameterBuffer.Dispose();
			}
			this._ssKeyInfoModeOn = false;
			this._ssKeyInfoModeOff = false;
		}

		// Token: 0x0600277E RID: 10110 RVA: 0x0010BAD8 File Offset: 0x0010AED8
		private void DisposeDescriptorHandle()
		{
			OdbcDescriptorHandle hdesc = this._hdesc;
			if (hdesc != null)
			{
				this._hdesc = null;
				hdesc.Dispose();
			}
		}

		// Token: 0x0600277F RID: 10111 RVA: 0x0010BAFC File Offset: 0x0010AEFC
		internal void DisposeStatementHandle()
		{
			this.DisposeKeyInfoStatementHandle();
			this.DisposeDescriptorHandle();
			OdbcStatementHandle stmt = this._stmt;
			if (stmt != null)
			{
				this._stmt = null;
				stmt.Dispose();
			}
		}

		// Token: 0x06002780 RID: 10112 RVA: 0x0010BB2C File Offset: 0x0010AF2C
		internal void DisposeKeyInfoStatementHandle()
		{
			OdbcStatementHandle keyinfostmt = this._keyinfostmt;
			if (keyinfostmt != null)
			{
				this._keyinfostmt = null;
				keyinfostmt.Dispose();
			}
		}

		// Token: 0x06002781 RID: 10113 RVA: 0x0010BB50 File Offset: 0x0010AF50
		internal void FreeStatementHandle(ODBC32.STMT stmt)
		{
			this.DisposeDescriptorHandle();
			OdbcStatementHandle stmt2 = this._stmt;
			if (stmt2 != null)
			{
				try
				{
					ODBC32.RetCode retcode = stmt2.FreeStatement(stmt);
					this.StatementErrorHandler(retcode);
				}
				catch (Exception e)
				{
					if (ADP.IsCatchableExceptionType(e))
					{
						this._stmt = null;
						stmt2.Dispose();
					}
					throw;
				}
			}
		}

		// Token: 0x06002782 RID: 10114 RVA: 0x0010BBB4 File Offset: 0x0010AFB4
		internal void FreeKeyInfoStatementHandle(ODBC32.STMT stmt)
		{
			OdbcStatementHandle keyinfostmt = this._keyinfostmt;
			if (keyinfostmt != null)
			{
				try
				{
					keyinfostmt.FreeStatement(stmt);
				}
				catch (Exception e)
				{
					if (ADP.IsCatchableExceptionType(e))
					{
						this._keyinfostmt = null;
						keyinfostmt.Dispose();
					}
					throw;
				}
			}
		}

		// Token: 0x06002783 RID: 10115 RVA: 0x0010BC0C File Offset: 0x0010B00C
		internal OdbcDescriptorHandle GetDescriptorHandle(ODBC32.SQL_ATTR attribute)
		{
			OdbcDescriptorHandle result = this._hdesc;
			if (this._hdesc == null)
			{
				result = (this._hdesc = new OdbcDescriptorHandle(this._stmt, attribute));
			}
			return result;
		}

		// Token: 0x06002784 RID: 10116 RVA: 0x0010BC40 File Offset: 0x0010B040
		internal string GetDiagSqlState()
		{
			string result;
			this._stmt.GetDiagnosticField(out result);
			return result;
		}

		// Token: 0x06002785 RID: 10117 RVA: 0x0010BC5C File Offset: 0x0010B05C
		internal void StatementErrorHandler(ODBC32.RetCode retcode)
		{
			if (retcode <= ODBC32.RetCode.SUCCESS_WITH_INFO)
			{
				this._connection.HandleErrorNoThrow(this._stmt, retcode);
				return;
			}
			throw this._connection.HandleErrorNoThrow(this._stmt, retcode);
		}

		// Token: 0x06002786 RID: 10118 RVA: 0x0010BC94 File Offset: 0x0010B094
		internal void UnbindStmtColumns()
		{
			if (this._hasBoundColumns)
			{
				this.FreeStatementHandle(ODBC32.STMT.UNBIND);
				this._hasBoundColumns = false;
			}
		}

		// Token: 0x04001A4A RID: 6730
		private OdbcStatementHandle _stmt;

		// Token: 0x04001A4B RID: 6731
		private OdbcStatementHandle _keyinfostmt;

		// Token: 0x04001A4C RID: 6732
		internal OdbcDescriptorHandle _hdesc;

		// Token: 0x04001A4D RID: 6733
		internal CNativeBuffer _nativeParameterBuffer;

		// Token: 0x04001A4E RID: 6734
		internal CNativeBuffer _dataReaderBuf;

		// Token: 0x04001A4F RID: 6735
		private readonly OdbcConnection _connection;

		// Token: 0x04001A50 RID: 6736
		private bool _canceling;

		// Token: 0x04001A51 RID: 6737
		internal bool _hasBoundColumns;

		// Token: 0x04001A52 RID: 6738
		internal bool _ssKeyInfoModeOn;

		// Token: 0x04001A53 RID: 6739
		internal bool _ssKeyInfoModeOff;
	}
}
