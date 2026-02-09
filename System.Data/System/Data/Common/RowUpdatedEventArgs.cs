using System;

namespace System.Data.Common
{
	// Token: 0x0200030C RID: 780
	public class RowUpdatedEventArgs : EventArgs
	{
		// Token: 0x06003154 RID: 12628 RVA: 0x00133FDC File Offset: 0x001333DC
		public RowUpdatedEventArgs(DataRow dataRow, IDbCommand command, StatementType statementType, DataTableMapping tableMapping)
		{
			if (statementType > StatementType.Batch)
			{
				throw ADP.InvalidStatementType(statementType);
			}
			this._dataRow = dataRow;
			this._command = command;
			this._statementType = statementType;
			this._tableMapping = tableMapping;
		}

		// Token: 0x17000817 RID: 2071
		// (get) Token: 0x06003155 RID: 12629 RVA: 0x00134018 File Offset: 0x00133418
		public IDbCommand Command
		{
			get
			{
				return this._command;
			}
		}

		// Token: 0x17000818 RID: 2072
		// (get) Token: 0x06003156 RID: 12630 RVA: 0x0013402C File Offset: 0x0013342C
		// (set) Token: 0x06003157 RID: 12631 RVA: 0x00134040 File Offset: 0x00133440
		public Exception Errors
		{
			get
			{
				return this._errors;
			}
			set
			{
				this._errors = value;
			}
		}

		// Token: 0x17000819 RID: 2073
		// (get) Token: 0x06003158 RID: 12632 RVA: 0x00134054 File Offset: 0x00133454
		public int RecordsAffected
		{
			get
			{
				return this._recordsAffected;
			}
		}

		// Token: 0x1700081A RID: 2074
		// (get) Token: 0x06003159 RID: 12633 RVA: 0x00134068 File Offset: 0x00133468
		public DataRow Row
		{
			get
			{
				return this._dataRow;
			}
		}

		// Token: 0x1700081B RID: 2075
		// (get) Token: 0x0600315A RID: 12634 RVA: 0x0013407C File Offset: 0x0013347C
		internal DataRow[] Rows
		{
			get
			{
				return this._dataRows;
			}
		}

		// Token: 0x1700081C RID: 2076
		// (get) Token: 0x0600315B RID: 12635 RVA: 0x00134090 File Offset: 0x00133490
		public int RowCount
		{
			get
			{
				DataRow[] dataRows = this._dataRows;
				if (dataRows != null)
				{
					return dataRows.Length;
				}
				if (this._dataRow == null)
				{
					return 0;
				}
				return 1;
			}
		}

		// Token: 0x1700081D RID: 2077
		// (get) Token: 0x0600315C RID: 12636 RVA: 0x001340B8 File Offset: 0x001334B8
		public StatementType StatementType
		{
			get
			{
				return this._statementType;
			}
		}

		// Token: 0x1700081E RID: 2078
		// (get) Token: 0x0600315D RID: 12637 RVA: 0x001340CC File Offset: 0x001334CC
		// (set) Token: 0x0600315E RID: 12638 RVA: 0x001340E0 File Offset: 0x001334E0
		public UpdateStatus Status
		{
			get
			{
				return this._status;
			}
			set
			{
				if (value <= UpdateStatus.SkipAllRemainingRows)
				{
					this._status = value;
					return;
				}
				throw ADP.InvalidUpdateStatus(value);
			}
		}

		// Token: 0x1700081F RID: 2079
		// (get) Token: 0x0600315F RID: 12639 RVA: 0x00134100 File Offset: 0x00133500
		public DataTableMapping TableMapping
		{
			get
			{
				return this._tableMapping;
			}
		}

		// Token: 0x06003160 RID: 12640 RVA: 0x00134114 File Offset: 0x00133514
		internal void AdapterInit(DataRow[] dataRows)
		{
			this._statementType = StatementType.Batch;
			this._dataRows = dataRows;
			if (dataRows != null && 1 == dataRows.Length)
			{
				this._dataRow = dataRows[0];
			}
		}

		// Token: 0x06003161 RID: 12641 RVA: 0x00134144 File Offset: 0x00133544
		internal void AdapterInit(int recordsAffected)
		{
			this._recordsAffected = recordsAffected;
		}

		// Token: 0x06003162 RID: 12642 RVA: 0x00134158 File Offset: 0x00133558
		public void CopyToRows(DataRow[] array)
		{
			this.CopyToRows(array, 0);
		}

		// Token: 0x06003163 RID: 12643 RVA: 0x00134170 File Offset: 0x00133570
		public void CopyToRows(DataRow[] array, int arrayIndex)
		{
			DataRow[] dataRows = this._dataRows;
			if (dataRows != null)
			{
				dataRows.CopyTo(array, arrayIndex);
				return;
			}
			if (array == null)
			{
				throw ADP.ArgumentNull("array");
			}
			array[arrayIndex] = this.Row;
		}

		// Token: 0x04001D76 RID: 7542
		private IDbCommand _command;

		// Token: 0x04001D77 RID: 7543
		private StatementType _statementType;

		// Token: 0x04001D78 RID: 7544
		private DataTableMapping _tableMapping;

		// Token: 0x04001D79 RID: 7545
		private Exception _errors;

		// Token: 0x04001D7A RID: 7546
		private DataRow _dataRow;

		// Token: 0x04001D7B RID: 7547
		private DataRow[] _dataRows;

		// Token: 0x04001D7C RID: 7548
		private UpdateStatus _status;

		// Token: 0x04001D7D RID: 7549
		private int _recordsAffected;
	}
}
