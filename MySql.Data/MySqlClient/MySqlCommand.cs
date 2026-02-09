using System;
using System.ComponentModel;
using System.Data;
using System.Data.Common;
using System.Drawing;
using System.Drawing.Design;
using System.Globalization;
using System.Text;
using System.Threading;

namespace MySql.Data.MySqlClient
{
	// Token: 0x02000024 RID: 36
	[ToolboxBitmap(typeof(MySqlCommand), "MySqlClient.resources.command.bmp")]
	[DesignerCategory("Code")]
	public sealed class MySqlCommand : DbCommand, ICloneable
	{
		// Token: 0x06000173 RID: 371 RVA: 0x0000961C File Offset: 0x0000861C
		public MySqlCommand()
		{
			this.designTimeVisible = true;
			this.cmdType = CommandType.Text;
			this.parameters = new MySqlParameterCollection(this);
			this.updatedRowSource = UpdateRowSource.Both;
			this.cursorPageSize = 0;
			this.cmdText = string.Empty;
			this.canCancel = false;
			this.timedOut = false;
		}

		// Token: 0x06000174 RID: 372 RVA: 0x00009670 File Offset: 0x00008670
		public MySqlCommand(string cmdText) : this()
		{
			this.CommandText = cmdText;
		}

		// Token: 0x06000175 RID: 373 RVA: 0x0000967F File Offset: 0x0000867F
		public MySqlCommand(string cmdText, MySqlConnection connection) : this(cmdText)
		{
			this.Connection = connection;
		}

		// Token: 0x06000176 RID: 374 RVA: 0x0000968F File Offset: 0x0000868F
		public MySqlCommand(string cmdText, MySqlConnection connection, MySqlTransaction transaction) : this(cmdText, connection)
		{
			this.curTransaction = transaction;
		}

		// Token: 0x17000060 RID: 96
		// (get) Token: 0x06000177 RID: 375 RVA: 0x000096A0 File Offset: 0x000086A0
		[Browsable(false)]
		public long LastInsertedId
		{
			get
			{
				return this.lastInsertedId;
			}
		}

		// Token: 0x17000061 RID: 97
		// (get) Token: 0x06000178 RID: 376 RVA: 0x000096A8 File Offset: 0x000086A8
		// (set) Token: 0x06000179 RID: 377 RVA: 0x000096B0 File Offset: 0x000086B0
		[Description("Command text to execute")]
		[Editor("MySql.Data.Common.Design.SqlCommandTextEditor,MySqlClient.Design", typeof(UITypeEditor))]
		[Category("Data")]
		public override string CommandText
		{
			get
			{
				return this.cmdText;
			}
			set
			{
				this.cmdText = value;
				this.statement = null;
				if (this.cmdText.EndsWith("DEFAULT VALUES"))
				{
					this.cmdText = this.cmdText.Substring(0, this.cmdText.Length - 14);
					this.cmdText += "() VALUES ()";
				}
			}
		}

		// Token: 0x17000062 RID: 98
		// (get) Token: 0x0600017A RID: 378 RVA: 0x00009713 File Offset: 0x00008713
		internal int UpdateCount
		{
			get
			{
				return (int)this.updatedRowCount;
			}
		}

		// Token: 0x17000063 RID: 99
		// (get) Token: 0x0600017B RID: 379 RVA: 0x0000971C File Offset: 0x0000871C
		// (set) Token: 0x0600017C RID: 380 RVA: 0x0000972F File Offset: 0x0000872F
		[Description("Time to wait for command to execute")]
		[DefaultValue(30)]
		[Category("Misc")]
		public override int CommandTimeout
		{
			get
			{
				if (this.commandTimeout != 0)
				{
					return this.commandTimeout;
				}
				return 30;
			}
			set
			{
				this.commandTimeout = value;
			}
		}

		// Token: 0x17000064 RID: 100
		// (get) Token: 0x0600017D RID: 381 RVA: 0x00009738 File Offset: 0x00008738
		// (set) Token: 0x0600017E RID: 382 RVA: 0x00009740 File Offset: 0x00008740
		[Category("Data")]
		public override CommandType CommandType
		{
			get
			{
				return this.cmdType;
			}
			set
			{
				this.cmdType = value;
			}
		}

		// Token: 0x17000065 RID: 101
		// (get) Token: 0x0600017F RID: 383 RVA: 0x00009749 File Offset: 0x00008749
		[Browsable(false)]
		public bool IsPrepared
		{
			get
			{
				return this.statement != null && this.statement.IsPrepared;
			}
		}

		// Token: 0x17000066 RID: 102
		// (get) Token: 0x06000180 RID: 384 RVA: 0x00009760 File Offset: 0x00008760
		// (set) Token: 0x06000181 RID: 385 RVA: 0x00009768 File Offset: 0x00008768
		[Category("Behavior")]
		[Description("Connection used by the command")]
		public new MySqlConnection Connection
		{
			get
			{
				return this.connection;
			}
			set
			{
				if (this.connection != value)
				{
					this.Transaction = null;
				}
				this.connection = value;
				if (this.connection != null && this.commandTimeout == 0)
				{
					this.commandTimeout = (int)this.connection.Settings.DefaultCommandTimeout;
				}
			}
		}

		// Token: 0x17000067 RID: 103
		// (get) Token: 0x06000182 RID: 386 RVA: 0x000097A7 File Offset: 0x000087A7
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[Description("The parameters collection")]
		[Category("Data")]
		public new MySqlParameterCollection Parameters
		{
			get
			{
				return this.parameters;
			}
		}

		// Token: 0x17000068 RID: 104
		// (get) Token: 0x06000183 RID: 387 RVA: 0x000097AF File Offset: 0x000087AF
		// (set) Token: 0x06000184 RID: 388 RVA: 0x000097B7 File Offset: 0x000087B7
		[Browsable(false)]
		public new MySqlTransaction Transaction
		{
			get
			{
				return this.curTransaction;
			}
			set
			{
				this.curTransaction = value;
			}
		}

		// Token: 0x06000185 RID: 389 RVA: 0x000097C0 File Offset: 0x000087C0
		public override void Cancel()
		{
			if (!this.connection.driver.Version.isAtLeast(5, 0, 0))
			{
				throw new NotSupportedException(Resources.CancelNotSupported);
			}
			if (!this.canCancel)
			{
				return;
			}
			using (MySqlConnection mySqlConnection = new MySqlConnection(this.connection.Settings.GetConnectionString(true)))
			{
				mySqlConnection.Open();
				MySqlCommand mySqlCommand = new MySqlCommand(string.Format("KILL QUERY {0}", this.connection.ServerThread), mySqlConnection);
				mySqlCommand.ExecuteNonQuery();
				this.canceled = true;
			}
		}

		// Token: 0x06000186 RID: 390 RVA: 0x00009868 File Offset: 0x00008868
		public new MySqlParameter CreateParameter()
		{
			return (MySqlParameter)this.CreateDbParameter();
		}

		// Token: 0x06000187 RID: 391 RVA: 0x00009878 File Offset: 0x00008878
		private void CheckState()
		{
			if ((this.connection == null || this.connection.State != ConnectionState.Open) && !this.connection.SoftClosed)
			{
				throw new InvalidOperationException("Connection must be valid and open");
			}
			if (this.connection.Reader != null && this.cursorPageSize == 0)
			{
				throw new MySqlException("There is already an open DataReader associated with this Connection which must be closed first.");
			}
			if (this.CommandType == CommandType.StoredProcedure && !this.connection.driver.Version.isAtLeast(5, 0, 0))
			{
				throw new MySqlException("Stored procedures are not supported on this version of MySQL");
			}
		}

		// Token: 0x06000188 RID: 392 RVA: 0x00009904 File Offset: 0x00008904
		public override int ExecuteNonQuery()
		{
			this.lastInsertedId = -1L;
			this.updatedRowCount = -1L;
			MySqlDataReader mySqlDataReader = this.ExecuteReader();
			if (mySqlDataReader != null)
			{
				mySqlDataReader.Close();
				this.lastInsertedId = mySqlDataReader.InsertedId;
				this.updatedRowCount = (long)mySqlDataReader.RecordsAffected;
			}
			return (int)this.updatedRowCount;
		}

		// Token: 0x06000189 RID: 393 RVA: 0x00009951 File Offset: 0x00008951
		internal void Close()
		{
			if (this.statement != null)
			{
				this.statement.Close();
			}
			if (this.resetSqlSelect)
			{
				new MySqlCommand("SET SQL_SELECT_LIMIT=-1", this.connection).ExecuteNonQuery();
			}
			this.resetSqlSelect = false;
		}

		// Token: 0x0600018A RID: 394 RVA: 0x0000998B File Offset: 0x0000898B
		public new MySqlDataReader ExecuteReader()
		{
			return this.ExecuteReader(CommandBehavior.Default);
		}

		// Token: 0x0600018B RID: 395 RVA: 0x00009994 File Offset: 0x00008994
		private void TimeoutExpired(object commandObject)
		{
			MySqlCommand mySqlCommand = commandObject as MySqlCommand;
			if (mySqlCommand.canCancel)
			{
				mySqlCommand.timedOut = true;
				try
				{
					mySqlCommand.Cancel();
				}
				catch (Exception ex)
				{
					if (this.connection.Settings.Logging)
					{
						Logger.LogException(ex);
					}
				}
			}
		}

		// Token: 0x0600018C RID: 396 RVA: 0x000099EC File Offset: 0x000089EC
		public new MySqlDataReader ExecuteReader(CommandBehavior behavior)
		{
			this.lastInsertedId = -1L;
			this.CheckState();
			if (this.cmdText == null || this.cmdText.Trim().Length == 0)
			{
				throw new InvalidOperationException(Resources.CommandTextNotInitialized);
			}
			string text = MySqlCommand.TrimSemicolons(this.cmdText);
			this.connection.IsExecutingBuggyQuery = false;
			if (!this.connection.driver.Version.isAtLeast(5, 0, 0) && this.connection.driver.Version.isAtLeast(4, 1, 0))
			{
				string text2 = text;
				if (text2.Length > 17)
				{
					text2 = text.Substring(0, 17);
				}
				text2 = text2.ToLower(CultureInfo.InvariantCulture);
				this.connection.IsExecutingBuggyQuery = (text2.StartsWith("describe") || text2.StartsWith("show table status"));
			}
			if (this.statement == null || !this.statement.IsPrepared)
			{
				if (this.CommandType == CommandType.StoredProcedure)
				{
					this.statement = new StoredProcedure(this, text);
				}
				else
				{
					this.statement = new PreparableStatement(this, text);
				}
			}
			this.statement.Resolve();
			this.HandleCommandBehaviors(behavior);
			this.updatedRowCount = -1L;
			Timer timer = null;
			MySqlDataReader result;
			try
			{
				MySqlDataReader mySqlDataReader = new MySqlDataReader(this, this.statement, behavior);
				this.timedOut = false;
				this.canceled = false;
				this.statement.Execute();
				this.canCancel = true;
				if (this.connection.driver.Version.isAtLeast(5, 0, 0) && this.commandTimeout > 0)
				{
					TimerCallback callback = new TimerCallback(this.TimeoutExpired);
					timer = new Timer(callback, this, this.CommandTimeout * 1000, -1);
				}
				mySqlDataReader.NextResult();
				this.canCancel = false;
				if (this.canceled || this.timedOut)
				{
					mySqlDataReader.Close();
				}
				this.connection.Reader = mySqlDataReader;
				result = mySqlDataReader;
			}
			catch (MySqlException ex)
			{
				if (ex.Number != 1317)
				{
					throw;
				}
				if (this.timedOut)
				{
					throw new MySqlException(Resources.Timeout);
				}
				result = null;
			}
			finally
			{
				this.canCancel = false;
				if (timer != null)
				{
					timer.Dispose();
				}
			}
			return result;
		}

		// Token: 0x0600018D RID: 397 RVA: 0x00009C28 File Offset: 0x00008C28
		public override object ExecuteScalar()
		{
			this.lastInsertedId = -1L;
			object result = null;
			MySqlDataReader mySqlDataReader = this.ExecuteReader();
			if (mySqlDataReader == null)
			{
				return null;
			}
			try
			{
				if (mySqlDataReader.Read())
				{
					result = mySqlDataReader.GetValue(0);
				}
			}
			finally
			{
				if (mySqlDataReader != null)
				{
					mySqlDataReader.Close();
					this.lastInsertedId = mySqlDataReader.InsertedId;
				}
				mySqlDataReader = null;
			}
			return result;
		}

		// Token: 0x0600018E RID: 398 RVA: 0x00009C88 File Offset: 0x00008C88
		private void HandleCommandBehaviors(CommandBehavior behavior)
		{
			if ((behavior & CommandBehavior.SchemaOnly) != CommandBehavior.Default)
			{
				new MySqlCommand("SET SQL_SELECT_LIMIT=0", this.connection).ExecuteNonQuery();
				this.resetSqlSelect = true;
				return;
			}
			if ((behavior & CommandBehavior.SingleRow) != CommandBehavior.Default)
			{
				new MySqlCommand("SET SQL_SELECT_LIMIT=1", this.connection).ExecuteNonQuery();
				this.resetSqlSelect = true;
			}
		}

		// Token: 0x0600018F RID: 399 RVA: 0x00009CDC File Offset: 0x00008CDC
		private void Prepare(int cursorPageSize)
		{
			if (!this.connection.driver.Version.isAtLeast(5, 0, 0) && cursorPageSize > 0)
			{
				throw new InvalidOperationException("Nested commands are only supported on MySQL 5.0 and later");
			}
			string commandText = this.CommandText;
			if (commandText == null || commandText.Trim().Length == 0)
			{
				return;
			}
			if (this.CommandType == CommandType.StoredProcedure)
			{
				this.statement = new StoredProcedure(this, this.CommandText);
			}
			else
			{
				this.statement = new PreparableStatement(this, this.CommandText);
			}
			this.statement.Prepare();
		}

		// Token: 0x06000190 RID: 400 RVA: 0x00009D68 File Offset: 0x00008D68
		public override void Prepare()
		{
			if (this.connection == null)
			{
				throw new InvalidOperationException("The connection property has not been set.");
			}
			if (this.connection.State != ConnectionState.Open)
			{
				throw new InvalidOperationException("The connection is not open.");
			}
			if (!this.connection.driver.Version.isAtLeast(4, 1, 0) || this.connection.Settings.IgnorePrepare)
			{
				return;
			}
			this.Prepare(0);
		}

		// Token: 0x06000191 RID: 401 RVA: 0x00009DD8 File Offset: 0x00008DD8
		private static string TrimSemicolons(string sql)
		{
			StringBuilder stringBuilder = new StringBuilder(sql);
			int num = 0;
			while (stringBuilder[num] == ';')
			{
				num++;
			}
			int num2 = stringBuilder.Length - 1;
			while (stringBuilder[num2] == ';')
			{
				num2--;
			}
			return stringBuilder.ToString(num, num2 - num + 1);
		}

		// Token: 0x06000192 RID: 402 RVA: 0x00009E28 File Offset: 0x00008E28
		internal void AsyncExecuteWrapper(int type, CommandBehavior behavior)
		{
			this.thrownException = null;
			try
			{
				if (type == 1)
				{
					this.ExecuteReader(behavior);
				}
				else
				{
					this.ExecuteNonQuery();
				}
			}
			catch (Exception ex)
			{
				this.thrownException = ex;
			}
		}

		// Token: 0x06000193 RID: 403 RVA: 0x00009E70 File Offset: 0x00008E70
		public IAsyncResult BeginExecuteReader()
		{
			return this.BeginExecuteReader(CommandBehavior.Default);
		}

		// Token: 0x06000194 RID: 404 RVA: 0x00009E7C File Offset: 0x00008E7C
		public IAsyncResult BeginExecuteReader(CommandBehavior behavior)
		{
			MySqlCommand.AsyncDelegate asyncDelegate = new MySqlCommand.AsyncDelegate(this.AsyncExecuteWrapper);
			this.asyncResult = asyncDelegate.BeginInvoke(1, behavior, null, null);
			return this.asyncResult;
		}

		// Token: 0x06000195 RID: 405 RVA: 0x00009EAC File Offset: 0x00008EAC
		public MySqlDataReader EndExecuteReader(IAsyncResult result)
		{
			result.AsyncWaitHandle.WaitOne();
			if (this.thrownException != null)
			{
				throw this.thrownException;
			}
			return this.connection.Reader;
		}

		// Token: 0x06000196 RID: 406 RVA: 0x00009ED4 File Offset: 0x00008ED4
		public IAsyncResult BeginExecuteNonQuery(AsyncCallback callback, object stateObject)
		{
			MySqlCommand.AsyncDelegate asyncDelegate = new MySqlCommand.AsyncDelegate(this.AsyncExecuteWrapper);
			this.asyncResult = asyncDelegate.BeginInvoke(2, CommandBehavior.Default, callback, stateObject);
			return this.asyncResult;
		}

		// Token: 0x06000197 RID: 407 RVA: 0x00009F04 File Offset: 0x00008F04
		public IAsyncResult BeginExecuteNonQuery()
		{
			MySqlCommand.AsyncDelegate asyncDelegate = new MySqlCommand.AsyncDelegate(this.AsyncExecuteWrapper);
			this.asyncResult = asyncDelegate.BeginInvoke(2, CommandBehavior.Default, null, null);
			return this.asyncResult;
		}

		// Token: 0x06000198 RID: 408 RVA: 0x00009F34 File Offset: 0x00008F34
		public int EndExecuteNonQuery(IAsyncResult asyncResult)
		{
			asyncResult.AsyncWaitHandle.WaitOne();
			if (this.thrownException != null)
			{
				throw this.thrownException;
			}
			return (int)this.updatedRowCount;
		}

		// Token: 0x06000199 RID: 409 RVA: 0x00009F58 File Offset: 0x00008F58
		object ICloneable.Clone()
		{
			MySqlCommand mySqlCommand = new MySqlCommand(this.cmdText, this.connection, this.curTransaction);
			mySqlCommand.CommandType = this.CommandType;
			mySqlCommand.CommandTimeout = this.CommandTimeout;
			foreach (object obj in this.parameters)
			{
				MySqlParameter mySqlParameter = (MySqlParameter)obj;
				mySqlCommand.Parameters.Add(((ICloneable)mySqlParameter).Clone());
			}
			return mySqlCommand;
		}

		// Token: 0x0600019A RID: 410 RVA: 0x00009FF0 File Offset: 0x00008FF0
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.statement != null && this.statement.IsPrepared)
			{
				this.statement.CloseStatement();
			}
			base.Dispose(disposing);
		}

		// Token: 0x17000069 RID: 105
		// (get) Token: 0x0600019B RID: 411 RVA: 0x0000A01C File Offset: 0x0000901C
		// (set) Token: 0x0600019C RID: 412 RVA: 0x0000A024 File Offset: 0x00009024
		[Browsable(false)]
		public override bool DesignTimeVisible
		{
			get
			{
				return this.designTimeVisible;
			}
			set
			{
				this.designTimeVisible = value;
			}
		}

		// Token: 0x1700006A RID: 106
		// (get) Token: 0x0600019D RID: 413 RVA: 0x0000A02D File Offset: 0x0000902D
		// (set) Token: 0x0600019E RID: 414 RVA: 0x0000A035 File Offset: 0x00009035
		public override UpdateRowSource UpdatedRowSource
		{
			get
			{
				return this.updatedRowSource;
			}
			set
			{
				this.updatedRowSource = value;
			}
		}

		// Token: 0x0600019F RID: 415 RVA: 0x0000A03E File Offset: 0x0000903E
		protected override DbParameter CreateDbParameter()
		{
			return new MySqlParameter();
		}

		// Token: 0x1700006B RID: 107
		// (get) Token: 0x060001A0 RID: 416 RVA: 0x0000A045 File Offset: 0x00009045
		// (set) Token: 0x060001A1 RID: 417 RVA: 0x0000A04D File Offset: 0x0000904D
		protected override DbConnection DbConnection
		{
			get
			{
				return this.Connection;
			}
			set
			{
				this.Connection = (MySqlConnection)value;
			}
		}

		// Token: 0x1700006C RID: 108
		// (get) Token: 0x060001A2 RID: 418 RVA: 0x0000A05B File Offset: 0x0000905B
		protected override DbParameterCollection DbParameterCollection
		{
			get
			{
				return this.Parameters;
			}
		}

		// Token: 0x1700006D RID: 109
		// (get) Token: 0x060001A3 RID: 419 RVA: 0x0000A063 File Offset: 0x00009063
		// (set) Token: 0x060001A4 RID: 420 RVA: 0x0000A06B File Offset: 0x0000906B
		protected override DbTransaction DbTransaction
		{
			get
			{
				return this.Transaction;
			}
			set
			{
				this.Transaction = (MySqlTransaction)value;
			}
		}

		// Token: 0x060001A5 RID: 421 RVA: 0x0000A079 File Offset: 0x00009079
		protected override DbDataReader ExecuteDbDataReader(CommandBehavior behavior)
		{
			return this.ExecuteReader(behavior);
		}

		// Token: 0x04000173 RID: 371
		private MySqlConnection connection;

		// Token: 0x04000174 RID: 372
		private MySqlTransaction curTransaction;

		// Token: 0x04000175 RID: 373
		private string cmdText;

		// Token: 0x04000176 RID: 374
		private CommandType cmdType;

		// Token: 0x04000177 RID: 375
		private long updatedRowCount;

		// Token: 0x04000178 RID: 376
		private UpdateRowSource updatedRowSource;

		// Token: 0x04000179 RID: 377
		private MySqlParameterCollection parameters;

		// Token: 0x0400017A RID: 378
		private int cursorPageSize;

		// Token: 0x0400017B RID: 379
		private IAsyncResult asyncResult;

		// Token: 0x0400017C RID: 380
		private bool designTimeVisible;

		// Token: 0x0400017D RID: 381
		internal long lastInsertedId;

		// Token: 0x0400017E RID: 382
		private PreparableStatement statement;

		// Token: 0x0400017F RID: 383
		private int commandTimeout;

		// Token: 0x04000180 RID: 384
		private bool canCancel;

		// Token: 0x04000181 RID: 385
		private bool timedOut;

		// Token: 0x04000182 RID: 386
		private bool canceled;

		// Token: 0x04000183 RID: 387
		private bool resetSqlSelect;

		// Token: 0x04000184 RID: 388
		internal Exception thrownException;

		// Token: 0x02000025 RID: 37
		// (Invoke) Token: 0x060001A7 RID: 423
		internal delegate void AsyncDelegate(int type, CommandBehavior behavior);
	}
}
