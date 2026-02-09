using System;

namespace System.Data.Common
{
	// Token: 0x0200030D RID: 781
	public class RowUpdatingEventArgs : EventArgs
	{
		// Token: 0x06003164 RID: 12644 RVA: 0x001341A8 File Offset: 0x001335A8
		public RowUpdatingEventArgs(DataRow dataRow, IDbCommand command, StatementType statementType, DataTableMapping tableMapping)
		{
			ADP.CheckArgumentNull(dataRow, "dataRow");
			ADP.CheckArgumentNull(tableMapping, "tableMapping");
			if (statementType <= StatementType.Delete)
			{
				this._dataRow = dataRow;
				this._command = command;
				this._statementType = statementType;
				this._tableMapping = tableMapping;
				return;
			}
			if (statementType == StatementType.Batch)
			{
				throw ADP.NotSupportedStatementType(statementType, "RowUpdatingEventArgs");
			}
			throw ADP.InvalidStatementType(statementType);
		}

		// Token: 0x17000820 RID: 2080
		// (get) Token: 0x06003165 RID: 12645 RVA: 0x0013420C File Offset: 0x0013360C
		// (set) Token: 0x06003166 RID: 12646 RVA: 0x00134220 File Offset: 0x00133620
		protected virtual IDbCommand BaseCommand
		{
			get
			{
				return this._command;
			}
			set
			{
				this._command = value;
			}
		}

		// Token: 0x17000821 RID: 2081
		// (get) Token: 0x06003167 RID: 12647 RVA: 0x00134234 File Offset: 0x00133634
		// (set) Token: 0x06003168 RID: 12648 RVA: 0x00134248 File Offset: 0x00133648
		public IDbCommand Command
		{
			get
			{
				return this.BaseCommand;
			}
			set
			{
				this.BaseCommand = value;
			}
		}

		// Token: 0x17000822 RID: 2082
		// (get) Token: 0x06003169 RID: 12649 RVA: 0x0013425C File Offset: 0x0013365C
		// (set) Token: 0x0600316A RID: 12650 RVA: 0x00134270 File Offset: 0x00133670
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

		// Token: 0x17000823 RID: 2083
		// (get) Token: 0x0600316B RID: 12651 RVA: 0x00134284 File Offset: 0x00133684
		public DataRow Row
		{
			get
			{
				return this._dataRow;
			}
		}

		// Token: 0x17000824 RID: 2084
		// (get) Token: 0x0600316C RID: 12652 RVA: 0x00134298 File Offset: 0x00133698
		public StatementType StatementType
		{
			get
			{
				return this._statementType;
			}
		}

		// Token: 0x17000825 RID: 2085
		// (get) Token: 0x0600316D RID: 12653 RVA: 0x001342AC File Offset: 0x001336AC
		// (set) Token: 0x0600316E RID: 12654 RVA: 0x001342C0 File Offset: 0x001336C0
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

		// Token: 0x17000826 RID: 2086
		// (get) Token: 0x0600316F RID: 12655 RVA: 0x001342E0 File Offset: 0x001336E0
		public DataTableMapping TableMapping
		{
			get
			{
				return this._tableMapping;
			}
		}

		// Token: 0x04001D7E RID: 7550
		private IDbCommand _command;

		// Token: 0x04001D7F RID: 7551
		private StatementType _statementType;

		// Token: 0x04001D80 RID: 7552
		private DataTableMapping _tableMapping;

		// Token: 0x04001D81 RID: 7553
		private Exception _errors;

		// Token: 0x04001D82 RID: 7554
		private DataRow _dataRow;

		// Token: 0x04001D83 RID: 7555
		private UpdateStatus _status;
	}
}
