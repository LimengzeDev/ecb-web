using System;
using System.ComponentModel;
using System.Data.Common;
using System.Runtime.CompilerServices;
using System.Threading;

namespace System.Data.Odbc
{
	// Token: 0x0200028D RID: 653
	[Designer("Microsoft.VSDesigner.Data.VS.OdbcCommandDesigner, Microsoft.VSDesigner, Version=10.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a")]
	[ToolboxItem(true)]
	[DefaultEvent("RecordsAffected")]
	public sealed class OdbcCommand : DbCommand, ICloneable
	{
		// Token: 0x0600273C RID: 10044 RVA: 0x0010A9BC File Offset: 0x00109DBC
		public OdbcCommand()
		{
			GC.SuppressFinalize(this);
		}

		// Token: 0x0600273D RID: 10045 RVA: 0x0010A9F4 File Offset: 0x00109DF4
		public OdbcCommand(string cmdText) : this()
		{
			this.CommandText = cmdText;
		}

		// Token: 0x0600273E RID: 10046 RVA: 0x0010AA10 File Offset: 0x00109E10
		public OdbcCommand(string cmdText, OdbcConnection connection) : this()
		{
			this.CommandText = cmdText;
			this.Connection = connection;
		}

		// Token: 0x0600273F RID: 10047 RVA: 0x0010AA34 File Offset: 0x00109E34
		public OdbcCommand(string cmdText, OdbcConnection connection, OdbcTransaction transaction) : this()
		{
			this.CommandText = cmdText;
			this.Connection = connection;
			this.Transaction = transaction;
		}

		// Token: 0x06002740 RID: 10048 RVA: 0x0010AA5C File Offset: 0x00109E5C
		private void DisposeDeadDataReader()
		{
			if (ConnectionState.Fetching == this.cmdState && this.weakDataReaderReference != null && !this.weakDataReaderReference.IsAlive)
			{
				if (this._cmdWrapper != null)
				{
					this._cmdWrapper.FreeKeyInfoStatementHandle(ODBC32.STMT.CLOSE);
					this._cmdWrapper.FreeStatementHandle(ODBC32.STMT.CLOSE);
				}
				this.CloseFromDataReader();
			}
		}

		// Token: 0x06002741 RID: 10049 RVA: 0x0010AAB0 File Offset: 0x00109EB0
		private void DisposeDataReader()
		{
			if (this.weakDataReaderReference != null)
			{
				IDisposable disposable = (IDisposable)this.weakDataReaderReference.Target;
				if (disposable != null && this.weakDataReaderReference.IsAlive)
				{
					disposable.Dispose();
				}
				this.CloseFromDataReader();
			}
		}

		// Token: 0x06002742 RID: 10050 RVA: 0x0010AAF4 File Offset: 0x00109EF4
		internal void DisconnectFromDataReaderAndConnection()
		{
			OdbcDataReader odbcDataReader = null;
			if (this.weakDataReaderReference != null)
			{
				OdbcDataReader odbcDataReader2 = (OdbcDataReader)this.weakDataReaderReference.Target;
				if (this.weakDataReaderReference.IsAlive)
				{
					odbcDataReader = odbcDataReader2;
				}
			}
			if (odbcDataReader != null)
			{
				odbcDataReader.Command = null;
			}
			this._transaction = null;
			if (this._connection != null)
			{
				this._connection.RemoveWeakReference(this);
				this._connection = null;
			}
			if (odbcDataReader == null)
			{
				this.CloseCommandWrapper();
			}
			this._cmdWrapper = null;
		}

		// Token: 0x06002743 RID: 10051 RVA: 0x0010AB68 File Offset: 0x00109F68
		protected override void Dispose(bool disposing)
		{
			if (disposing)
			{
				this.DisconnectFromDataReaderAndConnection();
				this._parameterCollection = null;
				this.CommandText = null;
			}
			this._cmdWrapper = null;
			this._isPrepared = false;
			base.Dispose(disposing);
		}

		// Token: 0x1700064E RID: 1614
		// (get) Token: 0x06002744 RID: 10052 RVA: 0x0010ABA4 File Offset: 0x00109FA4
		internal bool Canceling
		{
			get
			{
				return this._cmdWrapper.Canceling;
			}
		}

		// Token: 0x1700064F RID: 1615
		// (get) Token: 0x06002745 RID: 10053 RVA: 0x0010ABBC File Offset: 0x00109FBC
		// (set) Token: 0x06002746 RID: 10054 RVA: 0x0010ABDC File Offset: 0x00109FDC
		[ResCategory("DataCategory_Data")]
		[RefreshProperties(RefreshProperties.All)]
		[DefaultValue("")]
		[ResDescription("DbCommand_CommandText")]
		[Editor("Microsoft.VSDesigner.Data.Odbc.Design.OdbcCommandTextEditor, Microsoft.VSDesigner, Version=10.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", "System.Drawing.Design.UITypeEditor, System.Drawing, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a")]
		public override string CommandText
		{
			get
			{
				string commandText = this._commandText;
				if (commandText == null)
				{
					return ADP.StrEmpty;
				}
				return commandText;
			}
			set
			{
				if (Bid.TraceOn)
				{
					Bid.Trace("<odbc.OdbcCommand.set_CommandText|API> %d#, '", this.ObjectID);
					Bid.PutStr(value);
					Bid.Trace("'\n");
				}
				if (ADP.SrcCompare(this._commandText, value) != 0)
				{
					this.PropertyChanging();
					this._commandText = value;
				}
			}
		}

		// Token: 0x17000650 RID: 1616
		// (get) Token: 0x06002747 RID: 10055 RVA: 0x0010AC2C File Offset: 0x0010A02C
		// (set) Token: 0x06002748 RID: 10056 RVA: 0x0010AC40 File Offset: 0x0010A040
		[ResDescription("DbCommand_CommandTimeout")]
		[ResCategory("DataCategory_Data")]
		public override int CommandTimeout
		{
			get
			{
				return this._commandTimeout;
			}
			set
			{
				Bid.Trace("<odbc.OdbcCommand.set_CommandTimeout|API> %d#, %d\n", this.ObjectID, value);
				if (value < 0)
				{
					throw ADP.InvalidCommandTimeout(value);
				}
				if (value != this._commandTimeout)
				{
					this.PropertyChanging();
					this._commandTimeout = value;
				}
			}
		}

		// Token: 0x06002749 RID: 10057 RVA: 0x0010AC80 File Offset: 0x0010A080
		public void ResetCommandTimeout()
		{
			if (30 != this._commandTimeout)
			{
				this.PropertyChanging();
				this._commandTimeout = 30;
			}
		}

		// Token: 0x0600274A RID: 10058 RVA: 0x0010ACA8 File Offset: 0x0010A0A8
		private bool ShouldSerializeCommandTimeout()
		{
			return 30 != this._commandTimeout;
		}

		// Token: 0x17000651 RID: 1617
		// (get) Token: 0x0600274B RID: 10059 RVA: 0x0010ACC4 File Offset: 0x0010A0C4
		// (set) Token: 0x0600274C RID: 10060 RVA: 0x0010ACE0 File Offset: 0x0010A0E0
		[DefaultValue(CommandType.Text)]
		[ResDescription("DbCommand_CommandType")]
		[RefreshProperties(RefreshProperties.All)]
		[ResCategory("DataCategory_Data")]
		public override CommandType CommandType
		{
			get
			{
				CommandType commandType = this._commandType;
				if (commandType == (CommandType)0)
				{
					return CommandType.Text;
				}
				return commandType;
			}
			set
			{
				if (value == CommandType.Text || value == CommandType.StoredProcedure)
				{
					this.PropertyChanging();
					this._commandType = value;
					return;
				}
				if (value != CommandType.TableDirect)
				{
					throw ADP.InvalidCommandType(value);
				}
				throw ODBC.NotSupportedCommandType(value);
			}
		}

		// Token: 0x17000652 RID: 1618
		// (get) Token: 0x0600274D RID: 10061 RVA: 0x0010AD1C File Offset: 0x0010A11C
		// (set) Token: 0x0600274E RID: 10062 RVA: 0x0010AD30 File Offset: 0x0010A130
		[Editor("Microsoft.VSDesigner.Data.Design.DbConnectionEditor, Microsoft.VSDesigner, Version=10.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", "System.Drawing.Design.UITypeEditor, System.Drawing, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a")]
		[ResDescription("DbCommand_Connection")]
		[DefaultValue(null)]
		[ResCategory("DataCategory_Behavior")]
		public new OdbcConnection Connection
		{
			get
			{
				return this._connection;
			}
			set
			{
				if (value != this._connection)
				{
					this.PropertyChanging();
					this.DisconnectFromDataReaderAndConnection();
					this._connection = value;
				}
			}
		}

		// Token: 0x17000653 RID: 1619
		// (get) Token: 0x0600274F RID: 10063 RVA: 0x0010AD5C File Offset: 0x0010A15C
		// (set) Token: 0x06002750 RID: 10064 RVA: 0x0010AD70 File Offset: 0x0010A170
		protected override DbConnection DbConnection
		{
			get
			{
				return this.Connection;
			}
			set
			{
				this.Connection = (OdbcConnection)value;
			}
		}

		// Token: 0x17000654 RID: 1620
		// (get) Token: 0x06002751 RID: 10065 RVA: 0x0010AD8C File Offset: 0x0010A18C
		protected override DbParameterCollection DbParameterCollection
		{
			get
			{
				return this.Parameters;
			}
		}

		// Token: 0x17000655 RID: 1621
		// (get) Token: 0x06002752 RID: 10066 RVA: 0x0010ADA0 File Offset: 0x0010A1A0
		// (set) Token: 0x06002753 RID: 10067 RVA: 0x0010ADB4 File Offset: 0x0010A1B4
		protected override DbTransaction DbTransaction
		{
			get
			{
				return this.Transaction;
			}
			set
			{
				this.Transaction = (OdbcTransaction)value;
			}
		}

		// Token: 0x17000656 RID: 1622
		// (get) Token: 0x06002754 RID: 10068 RVA: 0x0010ADD0 File Offset: 0x0010A1D0
		// (set) Token: 0x06002755 RID: 10069 RVA: 0x0010ADE8 File Offset: 0x0010A1E8
		[DesignOnly(true)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		[Browsable(false)]
		[DefaultValue(true)]
		public override bool DesignTimeVisible
		{
			get
			{
				return !this._designTimeInvisible;
			}
			set
			{
				this._designTimeInvisible = !value;
				TypeDescriptor.Refresh(this);
			}
		}

		// Token: 0x17000657 RID: 1623
		// (get) Token: 0x06002756 RID: 10070 RVA: 0x0010AE08 File Offset: 0x0010A208
		internal bool HasParameters
		{
			get
			{
				return this._parameterCollection != null;
			}
		}

		// Token: 0x17000658 RID: 1624
		// (get) Token: 0x06002757 RID: 10071 RVA: 0x0010AE20 File Offset: 0x0010A220
		[ResDescription("DbCommand_Parameters")]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[ResCategory("DataCategory_Data")]
		public new OdbcParameterCollection Parameters
		{
			get
			{
				if (this._parameterCollection == null)
				{
					this._parameterCollection = new OdbcParameterCollection();
				}
				return this._parameterCollection;
			}
		}

		// Token: 0x17000659 RID: 1625
		// (get) Token: 0x06002758 RID: 10072 RVA: 0x0010AE48 File Offset: 0x0010A248
		// (set) Token: 0x06002759 RID: 10073 RVA: 0x0010AE78 File Offset: 0x0010A278
		[ResDescription("DbCommand_Transaction")]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public new OdbcTransaction Transaction
		{
			get
			{
				if (this._transaction != null && this._transaction.Connection == null)
				{
					this._transaction = null;
				}
				return this._transaction;
			}
			set
			{
				if (this._transaction != value)
				{
					this.PropertyChanging();
					this._transaction = value;
				}
			}
		}

		// Token: 0x1700065A RID: 1626
		// (get) Token: 0x0600275A RID: 10074 RVA: 0x0010AE9C File Offset: 0x0010A29C
		// (set) Token: 0x0600275B RID: 10075 RVA: 0x0010AEB0 File Offset: 0x0010A2B0
		[ResDescription("DbCommand_UpdatedRowSource")]
		[DefaultValue(UpdateRowSource.Both)]
		[ResCategory("DataCategory_Update")]
		public override UpdateRowSource UpdatedRowSource
		{
			get
			{
				return this._updatedRowSource;
			}
			set
			{
				if (value <= UpdateRowSource.Both)
				{
					this._updatedRowSource = value;
					return;
				}
				throw ADP.InvalidUpdateRowSource(value);
			}
		}

		// Token: 0x0600275C RID: 10076 RVA: 0x0010AED0 File Offset: 0x0010A2D0
		internal OdbcDescriptorHandle GetDescriptorHandle(ODBC32.SQL_ATTR attribute)
		{
			return this._cmdWrapper.GetDescriptorHandle(attribute);
		}

		// Token: 0x0600275D RID: 10077 RVA: 0x0010AEEC File Offset: 0x0010A2EC
		internal CMDWrapper GetStatementHandle()
		{
			if (this._cmdWrapper == null)
			{
				this._cmdWrapper = new CMDWrapper(this._connection);
				this._connection.AddWeakReference(this, 1);
			}
			if (this._cmdWrapper._dataReaderBuf == null)
			{
				this._cmdWrapper._dataReaderBuf = new CNativeBuffer(4096);
			}
			if (this._cmdWrapper.StatementHandle == null)
			{
				this._isPrepared = false;
				this._cmdWrapper.CreateStatementHandle();
			}
			else if (this._parameterCollection != null && this._parameterCollection.RebindCollection)
			{
				this._cmdWrapper.FreeStatementHandle(ODBC32.STMT.RESET_PARAMS);
			}
			return this._cmdWrapper;
		}

		// Token: 0x0600275E RID: 10078 RVA: 0x0010AF8C File Offset: 0x0010A38C
		public override void Cancel()
		{
			CMDWrapper cmdWrapper = this._cmdWrapper;
			if (cmdWrapper != null)
			{
				cmdWrapper.Canceling = true;
				OdbcStatementHandle statementHandle = cmdWrapper.StatementHandle;
				if (statementHandle != null)
				{
					OdbcStatementHandle obj = statementHandle;
					lock (obj)
					{
						ODBC32.RetCode retCode = statementHandle.Cancel();
						if (retCode > ODBC32.RetCode.SUCCESS_WITH_INFO)
						{
							throw cmdWrapper.Connection.HandleErrorNoThrow(statementHandle, retCode);
						}
					}
				}
			}
		}

		// Token: 0x0600275F RID: 10079 RVA: 0x0010B004 File Offset: 0x0010A404
		object ICloneable.Clone()
		{
			OdbcCommand odbcCommand = new OdbcCommand();
			Bid.Trace("<odbc.OdbcCommand.Clone|API> %d#, clone=%d#\n", this.ObjectID, odbcCommand.ObjectID);
			odbcCommand.CommandText = this.CommandText;
			odbcCommand.CommandTimeout = this.CommandTimeout;
			odbcCommand.CommandType = this.CommandType;
			odbcCommand.Connection = this.Connection;
			odbcCommand.Transaction = this.Transaction;
			odbcCommand.UpdatedRowSource = this.UpdatedRowSource;
			if (this._parameterCollection != null && 0 < this.Parameters.Count)
			{
				OdbcParameterCollection parameters = odbcCommand.Parameters;
				foreach (object obj in this.Parameters)
				{
					ICloneable cloneable = (ICloneable)obj;
					parameters.Add(cloneable.Clone());
				}
			}
			return odbcCommand;
		}

		// Token: 0x06002760 RID: 10080 RVA: 0x0010B0F4 File Offset: 0x0010A4F4
		internal bool RecoverFromConnection()
		{
			this.DisposeDeadDataReader();
			return this.cmdState == ConnectionState.Closed;
		}

		// Token: 0x06002761 RID: 10081 RVA: 0x0010B110 File Offset: 0x0010A510
		private void CloseCommandWrapper()
		{
			CMDWrapper cmdWrapper = this._cmdWrapper;
			if (cmdWrapper != null)
			{
				try
				{
					cmdWrapper.Dispose();
					if (this._connection != null)
					{
						this._connection.RemoveWeakReference(this);
					}
				}
				finally
				{
					this._cmdWrapper = null;
				}
			}
		}

		// Token: 0x06002762 RID: 10082 RVA: 0x0010B168 File Offset: 0x0010A568
		internal void CloseFromConnection()
		{
			if (this._parameterCollection != null)
			{
				this._parameterCollection.RebindCollection = true;
			}
			this.DisposeDataReader();
			this.CloseCommandWrapper();
			this._isPrepared = false;
			this._transaction = null;
		}

		// Token: 0x06002763 RID: 10083 RVA: 0x0010B1A4 File Offset: 0x0010A5A4
		internal void CloseFromDataReader()
		{
			this.weakDataReaderReference = null;
			this.cmdState = ConnectionState.Closed;
		}

		// Token: 0x06002764 RID: 10084 RVA: 0x0010B1C0 File Offset: 0x0010A5C0
		public new OdbcParameter CreateParameter()
		{
			return new OdbcParameter();
		}

		// Token: 0x06002765 RID: 10085 RVA: 0x0010B1D4 File Offset: 0x0010A5D4
		protected override DbParameter CreateDbParameter()
		{
			return this.CreateParameter();
		}

		// Token: 0x06002766 RID: 10086 RVA: 0x0010B1E8 File Offset: 0x0010A5E8
		protected override DbDataReader ExecuteDbDataReader(CommandBehavior behavior)
		{
			return this.ExecuteReader(behavior);
		}

		// Token: 0x06002767 RID: 10087 RVA: 0x0010B1FC File Offset: 0x0010A5FC
		public override int ExecuteNonQuery()
		{
			OdbcConnection.ExecutePermission.Demand();
			int recordsAffected;
			using (OdbcDataReader odbcDataReader = this.ExecuteReaderObject(CommandBehavior.Default, "ExecuteNonQuery", false))
			{
				odbcDataReader.Close();
				recordsAffected = odbcDataReader.RecordsAffected;
			}
			return recordsAffected;
		}

		// Token: 0x06002768 RID: 10088 RVA: 0x0010B258 File Offset: 0x0010A658
		public new OdbcDataReader ExecuteReader()
		{
			return this.ExecuteReader(CommandBehavior.Default);
		}

		// Token: 0x06002769 RID: 10089 RVA: 0x0010B26C File Offset: 0x0010A66C
		public new OdbcDataReader ExecuteReader(CommandBehavior behavior)
		{
			OdbcConnection.ExecutePermission.Demand();
			return this.ExecuteReaderObject(behavior, "ExecuteReader", true);
		}

		// Token: 0x0600276A RID: 10090 RVA: 0x0010B290 File Offset: 0x0010A690
		internal OdbcDataReader ExecuteReaderFromSQLMethod(object[] methodArguments, ODBC32.SQL_API method)
		{
			return this.ExecuteReaderObject(CommandBehavior.Default, method.ToString(), true, methodArguments, method);
		}

		// Token: 0x0600276B RID: 10091 RVA: 0x0010B2B4 File Offset: 0x0010A6B4
		private OdbcDataReader ExecuteReaderObject(CommandBehavior behavior, string method, bool needReader)
		{
			if (this.CommandText == null || this.CommandText.Length == 0)
			{
				throw ADP.CommandTextRequired(method);
			}
			return this.ExecuteReaderObject(behavior, method, needReader, null, ODBC32.SQL_API.SQLEXECDIRECT);
		}

		// Token: 0x0600276C RID: 10092 RVA: 0x0010B2EC File Offset: 0x0010A6EC
		private OdbcDataReader ExecuteReaderObject(CommandBehavior behavior, string method, bool needReader, object[] methodArguments, ODBC32.SQL_API odbcApiMethod)
		{
			OdbcDataReader odbcDataReader = null;
			try
			{
				this.DisposeDeadDataReader();
				this.ValidateConnectionAndTransaction(method);
				if ((CommandBehavior.SingleRow & behavior) != CommandBehavior.Default)
				{
					behavior |= CommandBehavior.SingleResult;
				}
				OdbcStatementHandle statementHandle = this.GetStatementHandle().StatementHandle;
				this._cmdWrapper.Canceling = false;
				if (this.weakDataReaderReference != null && this.weakDataReaderReference.IsAlive)
				{
					object target = this.weakDataReaderReference.Target;
					if (target != null && this.weakDataReaderReference.IsAlive && !((OdbcDataReader)target).IsClosed)
					{
						throw ADP.OpenReaderExists();
					}
				}
				odbcDataReader = new OdbcDataReader(this, this._cmdWrapper, behavior);
				if (!this.Connection.ProviderInfo.NoQueryTimeout)
				{
					this.TrySetStatementAttribute(statementHandle, ODBC32.SQL_ATTR.QUERY_TIMEOUT, (IntPtr)this.CommandTimeout);
				}
				if (needReader && this.Connection.IsV3Driver && !this.Connection.ProviderInfo.NoSqlSoptSSNoBrowseTable && !this.Connection.ProviderInfo.NoSqlSoptSSHiddenColumns)
				{
					if (odbcDataReader.IsBehavior(CommandBehavior.KeyInfo))
					{
						if (!this._cmdWrapper._ssKeyInfoModeOn)
						{
							this.TrySetStatementAttribute(statementHandle, (ODBC32.SQL_ATTR)1228, (IntPtr)1);
							this.TrySetStatementAttribute(statementHandle, ODBC32.SQL_ATTR.SQL_COPT_SS_TXN_ISOLATION, (IntPtr)1);
							this._cmdWrapper._ssKeyInfoModeOff = false;
							this._cmdWrapper._ssKeyInfoModeOn = true;
						}
					}
					else if (!this._cmdWrapper._ssKeyInfoModeOff)
					{
						this.TrySetStatementAttribute(statementHandle, (ODBC32.SQL_ATTR)1228, (IntPtr)0);
						this.TrySetStatementAttribute(statementHandle, ODBC32.SQL_ATTR.SQL_COPT_SS_TXN_ISOLATION, (IntPtr)0);
						this._cmdWrapper._ssKeyInfoModeOff = true;
						this._cmdWrapper._ssKeyInfoModeOn = false;
					}
				}
				if (odbcDataReader.IsBehavior(CommandBehavior.KeyInfo) || odbcDataReader.IsBehavior(CommandBehavior.SchemaOnly))
				{
					ODBC32.RetCode retCode = statementHandle.Prepare(this.CommandText);
					if (retCode != ODBC32.RetCode.SUCCESS)
					{
						this._connection.HandleError(statementHandle, retCode);
					}
				}
				bool flag = false;
				CNativeBuffer cnativeBuffer = this._cmdWrapper._nativeParameterBuffer;
				RuntimeHelpers.PrepareConstrainedRegions();
				try
				{
					if (this._parameterCollection != null && 0 < this._parameterCollection.Count)
					{
						int num = this._parameterCollection.CalcParameterBufferSize(this);
						if (cnativeBuffer == null || cnativeBuffer.Length < num)
						{
							if (cnativeBuffer != null)
							{
								cnativeBuffer.Dispose();
							}
							cnativeBuffer = new CNativeBuffer(num);
							this._cmdWrapper._nativeParameterBuffer = cnativeBuffer;
						}
						else
						{
							cnativeBuffer.ZeroMemory();
						}
						cnativeBuffer.DangerousAddRef(ref flag);
						this._parameterCollection.Bind(this, this._cmdWrapper, cnativeBuffer);
					}
					if (!odbcDataReader.IsBehavior(CommandBehavior.SchemaOnly))
					{
						ODBC32.RetCode retCode;
						if ((odbcDataReader.IsBehavior(CommandBehavior.KeyInfo) || odbcDataReader.IsBehavior(CommandBehavior.SchemaOnly)) && this.CommandType != CommandType.StoredProcedure)
						{
							short num2;
							retCode = statementHandle.NumberOfResultColumns(out num2);
							if (retCode == ODBC32.RetCode.SUCCESS || retCode == ODBC32.RetCode.SUCCESS_WITH_INFO)
							{
								if (num2 > 0)
								{
									odbcDataReader.GetSchemaTable();
								}
							}
							else if (retCode != ODBC32.RetCode.NO_DATA)
							{
								this._connection.HandleError(statementHandle, retCode);
							}
						}
						if (odbcApiMethod <= ODBC32.SQL_API.SQLGETTYPEINFO)
						{
							if (odbcApiMethod != ODBC32.SQL_API.SQLEXECDIRECT)
							{
								if (odbcApiMethod == ODBC32.SQL_API.SQLCOLUMNS)
								{
									retCode = statementHandle.Columns((string)methodArguments[0], (string)methodArguments[1], (string)methodArguments[2], (string)methodArguments[3]);
									goto IL_421;
								}
								if (odbcApiMethod == ODBC32.SQL_API.SQLGETTYPEINFO)
								{
									retCode = statementHandle.GetTypeInfo((short)methodArguments[0]);
									goto IL_421;
								}
							}
							else
							{
								if (odbcDataReader.IsBehavior(CommandBehavior.KeyInfo) || this._isPrepared)
								{
									retCode = statementHandle.Execute();
									goto IL_421;
								}
								retCode = statementHandle.ExecuteDirect(this.CommandText);
								goto IL_421;
							}
						}
						else if (odbcApiMethod <= ODBC32.SQL_API.SQLTABLES)
						{
							if (odbcApiMethod == ODBC32.SQL_API.SQLSTATISTICS)
							{
								retCode = statementHandle.Statistics((string)methodArguments[0], (string)methodArguments[1], (string)methodArguments[2], (short)methodArguments[3], (short)methodArguments[4]);
								goto IL_421;
							}
							if (odbcApiMethod == ODBC32.SQL_API.SQLTABLES)
							{
								retCode = statementHandle.Tables((string)methodArguments[0], (string)methodArguments[1], (string)methodArguments[2], (string)methodArguments[3]);
								goto IL_421;
							}
						}
						else
						{
							if (odbcApiMethod == ODBC32.SQL_API.SQLPROCEDURECOLUMNS)
							{
								retCode = statementHandle.ProcedureColumns((string)methodArguments[0], (string)methodArguments[1], (string)methodArguments[2], (string)methodArguments[3]);
								goto IL_421;
							}
							if (odbcApiMethod == ODBC32.SQL_API.SQLPROCEDURES)
							{
								retCode = statementHandle.Procedures((string)methodArguments[0], (string)methodArguments[1], (string)methodArguments[2]);
								goto IL_421;
							}
						}
						throw ADP.InvalidOperation(method.ToString());
						IL_421:
						if (retCode != ODBC32.RetCode.SUCCESS && ODBC32.RetCode.NO_DATA != retCode)
						{
							this._connection.HandleError(statementHandle, retCode);
						}
					}
				}
				finally
				{
					if (flag)
					{
						cnativeBuffer.DangerousRelease();
					}
				}
				this.weakDataReaderReference = new WeakReference(odbcDataReader);
				if (!odbcDataReader.IsBehavior(CommandBehavior.SchemaOnly))
				{
					odbcDataReader.FirstResult();
				}
				this.cmdState = ConnectionState.Fetching;
			}
			finally
			{
				if (ConnectionState.Fetching != this.cmdState)
				{
					if (odbcDataReader != null)
					{
						if (this._parameterCollection != null)
						{
							this._parameterCollection.ClearBindings();
						}
						((IDisposable)odbcDataReader).Dispose();
					}
					if (this.cmdState != ConnectionState.Closed)
					{
						this.cmdState = ConnectionState.Closed;
					}
				}
			}
			return odbcDataReader;
		}

		// Token: 0x0600276D RID: 10093 RVA: 0x0010B7CC File Offset: 0x0010ABCC
		public override object ExecuteScalar()
		{
			OdbcConnection.ExecutePermission.Demand();
			object result = null;
			using (IDataReader dataReader = this.ExecuteReaderObject(CommandBehavior.Default, "ExecuteScalar", false))
			{
				if (dataReader.Read() && 0 < dataReader.FieldCount)
				{
					result = dataReader.GetValue(0);
				}
				dataReader.Close();
			}
			return result;
		}

		// Token: 0x0600276E RID: 10094 RVA: 0x0010B83C File Offset: 0x0010AC3C
		internal string GetDiagSqlState()
		{
			return this._cmdWrapper.GetDiagSqlState();
		}

		// Token: 0x0600276F RID: 10095 RVA: 0x0010B854 File Offset: 0x0010AC54
		private void PropertyChanging()
		{
			this._isPrepared = false;
		}

		// Token: 0x06002770 RID: 10096 RVA: 0x0010B868 File Offset: 0x0010AC68
		public override void Prepare()
		{
			OdbcConnection.ExecutePermission.Demand();
			this.ValidateOpenConnection("Prepare");
			if ((ConnectionState.Fetching & this._connection.InternalState) != ConnectionState.Closed)
			{
				throw ADP.OpenReaderExists();
			}
			if (this.CommandType == CommandType.TableDirect)
			{
				return;
			}
			this.DisposeDeadDataReader();
			this.GetStatementHandle();
			OdbcStatementHandle statementHandle = this._cmdWrapper.StatementHandle;
			ODBC32.RetCode retCode = statementHandle.Prepare(this.CommandText);
			if (retCode != ODBC32.RetCode.SUCCESS)
			{
				this._connection.HandleError(statementHandle, retCode);
			}
			this._isPrepared = true;
		}

		// Token: 0x06002771 RID: 10097 RVA: 0x0010B8EC File Offset: 0x0010ACEC
		private void TrySetStatementAttribute(OdbcStatementHandle stmt, ODBC32.SQL_ATTR stmtAttribute, IntPtr value)
		{
			ODBC32.RetCode retCode = stmt.SetStatementAttribute(stmtAttribute, value, ODBC32.SQL_IS.UINTEGER);
			if (retCode == ODBC32.RetCode.ERROR)
			{
				string a;
				stmt.GetDiagnosticField(out a);
				if (a == "HYC00" || a == "HY092")
				{
					this.Connection.FlagUnsupportedStmtAttr(stmtAttribute);
				}
			}
		}

		// Token: 0x06002772 RID: 10098 RVA: 0x0010B938 File Offset: 0x0010AD38
		private void ValidateOpenConnection(string methodName)
		{
			OdbcConnection connection = this.Connection;
			if (connection == null)
			{
				throw ADP.ConnectionRequired(methodName);
			}
			ConnectionState state = connection.State;
			if (ConnectionState.Open != state)
			{
				throw ADP.OpenConnectionRequired(methodName, state);
			}
		}

		// Token: 0x06002773 RID: 10099 RVA: 0x0010B96C File Offset: 0x0010AD6C
		private void ValidateConnectionAndTransaction(string method)
		{
			if (this._connection == null)
			{
				throw ADP.ConnectionRequired(method);
			}
			this._transaction = this._connection.SetStateExecuting(method, this.Transaction);
			this.cmdState = ConnectionState.Executing;
		}

		// Token: 0x04001A3C RID: 6716
		private static int _objectTypeCount;

		// Token: 0x04001A3D RID: 6717
		internal readonly int ObjectID = Interlocked.Increment(ref OdbcCommand._objectTypeCount);

		// Token: 0x04001A3E RID: 6718
		private string _commandText;

		// Token: 0x04001A3F RID: 6719
		private CommandType _commandType;

		// Token: 0x04001A40 RID: 6720
		private int _commandTimeout = 30;

		// Token: 0x04001A41 RID: 6721
		private UpdateRowSource _updatedRowSource = UpdateRowSource.Both;

		// Token: 0x04001A42 RID: 6722
		private bool _designTimeInvisible;

		// Token: 0x04001A43 RID: 6723
		private bool _isPrepared;

		// Token: 0x04001A44 RID: 6724
		private OdbcConnection _connection;

		// Token: 0x04001A45 RID: 6725
		private OdbcTransaction _transaction;

		// Token: 0x04001A46 RID: 6726
		private WeakReference weakDataReaderReference;

		// Token: 0x04001A47 RID: 6727
		private CMDWrapper _cmdWrapper;

		// Token: 0x04001A48 RID: 6728
		private OdbcParameterCollection _parameterCollection;

		// Token: 0x04001A49 RID: 6729
		private ConnectionState cmdState;
	}
}
