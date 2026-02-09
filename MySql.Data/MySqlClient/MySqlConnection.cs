using System;
using System.ComponentModel;
using System.Data;
using System.Data.Common;
using System.Drawing;
using System.Drawing.Design;
using System.Text;
using System.Transactions;
using MySql.Data.Common;

namespace MySql.Data.MySqlClient
{
	// Token: 0x02000012 RID: 18
	[ToolboxBitmap(typeof(MySqlConnection), "MySqlClient.resources.connection.bmp")]
	[DesignerCategory("Code")]
	[ToolboxItem(true)]
	public sealed class MySqlConnection : DbConnection, ICloneable
	{
		// Token: 0x14000001 RID: 1
		// (add) Token: 0x0600008A RID: 138 RVA: 0x00004934 File Offset: 0x00003934
		// (remove) Token: 0x0600008B RID: 139 RVA: 0x0000494D File Offset: 0x0000394D
		public event MySqlInfoMessageEventHandler InfoMessage;

		// Token: 0x0600008C RID: 140 RVA: 0x00004966 File Offset: 0x00003966
		public MySqlConnection()
		{
			this.settings = new MySqlConnectionStringBuilder();
			this.advisor = new UsageAdvisor(this);
			this.database = string.Empty;
		}

		// Token: 0x0600008D RID: 141 RVA: 0x00004990 File Offset: 0x00003990
		public MySqlConnection(string connectionString) : this()
		{
			this.ConnectionString = connectionString;
		}

		// Token: 0x17000020 RID: 32
		// (get) Token: 0x0600008E RID: 142 RVA: 0x0000499F File Offset: 0x0000399F
		internal PerformanceMonitor PerfMonitor
		{
			get
			{
				return this.perfMonitor;
			}
		}

		// Token: 0x17000021 RID: 33
		// (get) Token: 0x0600008F RID: 143 RVA: 0x000049A7 File Offset: 0x000039A7
		internal ProcedureCache ProcedureCache
		{
			get
			{
				return this.procedureCache;
			}
		}

		// Token: 0x17000022 RID: 34
		// (get) Token: 0x06000090 RID: 144 RVA: 0x000049AF File Offset: 0x000039AF
		internal MySqlConnectionStringBuilder Settings
		{
			get
			{
				return this.settings;
			}
		}

		// Token: 0x17000023 RID: 35
		// (get) Token: 0x06000091 RID: 145 RVA: 0x000049B7 File Offset: 0x000039B7
		// (set) Token: 0x06000092 RID: 146 RVA: 0x000049BF File Offset: 0x000039BF
		internal MySqlDataReader Reader
		{
			get
			{
				return this.dataReader;
			}
			set
			{
				this.dataReader = value;
			}
		}

		// Token: 0x17000024 RID: 36
		// (get) Token: 0x06000093 RID: 147 RVA: 0x000049C8 File Offset: 0x000039C8
		internal char ParameterMarker
		{
			get
			{
				if (this.settings.UseOldSyntax)
				{
					return '@';
				}
				return '?';
			}
		}

		// Token: 0x06000094 RID: 148 RVA: 0x000049DC File Offset: 0x000039DC
		internal void OnInfoMessage(MySqlInfoMessageEventArgs args)
		{
			if (this.InfoMessage != null)
			{
				this.InfoMessage(this, args);
			}
		}

		// Token: 0x17000025 RID: 37
		// (get) Token: 0x06000095 RID: 149 RVA: 0x000049F3 File Offset: 0x000039F3
		// (set) Token: 0x06000096 RID: 150 RVA: 0x000049FB File Offset: 0x000039FB
		internal bool IsExecutingBuggyQuery
		{
			get
			{
				return this.isExecutingBuggyQuery;
			}
			set
			{
				this.isExecutingBuggyQuery = value;
			}
		}

		// Token: 0x17000026 RID: 38
		// (get) Token: 0x06000097 RID: 151 RVA: 0x00004A04 File Offset: 0x00003A04
		internal bool SoftClosed
		{
			get
			{
				return this.State == ConnectionState.Closed && this.driver != null && this.driver.CurrentTransaction != null;
			}
		}

		// Token: 0x17000027 RID: 39
		// (get) Token: 0x06000098 RID: 152 RVA: 0x00004A29 File Offset: 0x00003A29
		[Browsable(false)]
		internal UsageAdvisor UsageAdvisor
		{
			get
			{
				return this.advisor;
			}
		}

		// Token: 0x17000028 RID: 40
		// (get) Token: 0x06000099 RID: 153 RVA: 0x00004A31 File Offset: 0x00003A31
		[Browsable(false)]
		public int ServerThread
		{
			get
			{
				return this.driver.ThreadID;
			}
		}

		// Token: 0x17000029 RID: 41
		// (get) Token: 0x0600009A RID: 154 RVA: 0x00004A3E File Offset: 0x00003A3E
		[Browsable(true)]
		public override string DataSource
		{
			get
			{
				return this.settings.Server;
			}
		}

		// Token: 0x1700002A RID: 42
		// (get) Token: 0x0600009B RID: 155 RVA: 0x00004A4B File Offset: 0x00003A4B
		[Browsable(true)]
		public override int ConnectionTimeout
		{
			get
			{
				return (int)this.settings.ConnectionTimeout;
			}
		}

		// Token: 0x1700002B RID: 43
		// (get) Token: 0x0600009C RID: 156 RVA: 0x00004A58 File Offset: 0x00003A58
		[Browsable(true)]
		public override string Database
		{
			get
			{
				return this.database;
			}
		}

		// Token: 0x1700002C RID: 44
		// (get) Token: 0x0600009D RID: 157 RVA: 0x00004A60 File Offset: 0x00003A60
		[Browsable(false)]
		public bool UseCompression
		{
			get
			{
				return this.settings.UseCompression;
			}
		}

		// Token: 0x1700002D RID: 45
		// (get) Token: 0x0600009E RID: 158 RVA: 0x00004A6D File Offset: 0x00003A6D
		[Browsable(false)]
		public override ConnectionState State
		{
			get
			{
				return this.connectionState;
			}
		}

		// Token: 0x1700002E RID: 46
		// (get) Token: 0x0600009F RID: 159 RVA: 0x00004A78 File Offset: 0x00003A78
		[Browsable(false)]
		public override string ServerVersion
		{
			get
			{
				return this.driver.Version.ToString();
			}
		}

		// Token: 0x1700002F RID: 47
		// (get) Token: 0x060000A0 RID: 160 RVA: 0x00004A9E File Offset: 0x00003A9E
		internal Encoding Encoding
		{
			get
			{
				if (this.driver == null)
				{
					return Encoding.Default;
				}
				return this.driver.Encoding;
			}
		}

		// Token: 0x17000030 RID: 48
		// (get) Token: 0x060000A1 RID: 161 RVA: 0x00004AB9 File Offset: 0x00003AB9
		// (set) Token: 0x060000A2 RID: 162 RVA: 0x00004ADC File Offset: 0x00003ADC
		[Description("Information used to connect to a DataSource, such as 'Server=xxx;UserId=yyy;Password=zzz;Database=dbdb'.")]
		[Category("Data")]
		[Browsable(true)]
		[Editor("MySql.Data.MySqlClient.Design.ConnectionStringTypeEditor,MySqlClient.Design", typeof(UITypeEditor))]
		public override string ConnectionString
		{
			get
			{
				return this.settings.GetConnectionString(!this.hasBeenOpen || this.settings.PersistSecurityInfo);
			}
			set
			{
				if (this.State != ConnectionState.Closed)
				{
					throw new MySqlException("Not allowed to change the 'ConnectionString' property while the connection (state=" + this.State + ").");
				}
				MySqlConnectionStringBuilder mySqlConnectionStringBuilder;
				lock (MySqlConnection.connectionStringCache)
				{
					mySqlConnectionStringBuilder = MySqlConnection.connectionStringCache[value];
					if (mySqlConnectionStringBuilder == null)
					{
						mySqlConnectionStringBuilder = new MySqlConnectionStringBuilder(value);
						MySqlConnection.connectionStringCache.Add(value, mySqlConnectionStringBuilder);
					}
				}
				this.settings = mySqlConnectionStringBuilder;
				if (this.settings.Database != null && this.settings.Database.Length > 0)
				{
					this.database = this.settings.Database;
				}
				if (this.driver != null)
				{
					this.driver.Settings = mySqlConnectionStringBuilder;
				}
			}
		}

		// Token: 0x060000A3 RID: 163 RVA: 0x00004BA4 File Offset: 0x00003BA4
		public override void EnlistTransaction(Transaction transaction)
		{
			if (transaction == null)
			{
				return;
			}
			if (this.driver.CurrentTransaction == null)
			{
				Driver driverInTransaction = DriverTransactionManager.GetDriverInTransaction(transaction);
				if (driverInTransaction != null)
				{
					if (driverInTransaction.IsInActiveUse)
					{
						throw new NotSupportedException(Resources.MultipleConnectionsInTransactionNotSupported);
					}
					string connectionString = driverInTransaction.Settings.GetConnectionString(true);
					string connectionString2 = this.Settings.GetConnectionString(true);
					if (string.Compare(connectionString, connectionString2, true) != 0)
					{
						throw new NotSupportedException(Resources.MultipleConnectionsInTransactionNotSupported);
					}
					this.CloseFully();
					this.driver = driverInTransaction;
				}
				if (this.driver.CurrentTransaction == null)
				{
					MySqlPromotableTransaction mySqlPromotableTransaction = new MySqlPromotableTransaction(this, transaction);
					if (!transaction.EnlistPromotableSinglePhase(mySqlPromotableTransaction))
					{
						throw new NotSupportedException(Resources.DistributedTxnNotSupported);
					}
					this.driver.CurrentTransaction = mySqlPromotableTransaction;
					DriverTransactionManager.SetDriverInTransaction(this.driver);
					this.driver.IsInActiveUse = true;
				}
				return;
			}
			if (this.driver.CurrentTransaction.BaseTransaction == transaction)
			{
				return;
			}
			throw new MySqlException("Already enlisted");
		}

		// Token: 0x060000A4 RID: 164 RVA: 0x00004C91 File Offset: 0x00003C91
		public new MySqlTransaction BeginTransaction()
		{
			return this.BeginTransaction(System.Data.IsolationLevel.RepeatableRead);
		}

		// Token: 0x060000A5 RID: 165 RVA: 0x00004CA0 File Offset: 0x00003CA0
		public new MySqlTransaction BeginTransaction(System.Data.IsolationLevel iso)
		{
			if (this.State != ConnectionState.Open)
			{
				throw new InvalidOperationException(Resources.ConnectionNotOpen);
			}
			if ((this.driver.ServerStatus & ServerStatusFlags.InTransaction) != (ServerStatusFlags)0)
			{
				throw new InvalidOperationException(Resources.NoNestedTransactions);
			}
			MySqlTransaction result = new MySqlTransaction(this, iso);
			MySqlCommand mySqlCommand = new MySqlCommand("", this);
			mySqlCommand.CommandText = "SET SESSION TRANSACTION ISOLATION LEVEL ";
			if (iso <= System.Data.IsolationLevel.ReadUncommitted)
			{
				if (iso == System.Data.IsolationLevel.Chaos)
				{
					throw new NotSupportedException(Resources.ChaosNotSupported);
				}
				if (iso == System.Data.IsolationLevel.ReadUncommitted)
				{
					MySqlCommand mySqlCommand2 = mySqlCommand;
					mySqlCommand2.CommandText += "READ UNCOMMITTED";
				}
			}
			else if (iso != System.Data.IsolationLevel.ReadCommitted)
			{
				if (iso != System.Data.IsolationLevel.RepeatableRead)
				{
					if (iso == System.Data.IsolationLevel.Serializable)
					{
						MySqlCommand mySqlCommand3 = mySqlCommand;
						mySqlCommand3.CommandText += "SERIALIZABLE";
					}
				}
				else
				{
					MySqlCommand mySqlCommand4 = mySqlCommand;
					mySqlCommand4.CommandText += "REPEATABLE READ";
				}
			}
			else
			{
				MySqlCommand mySqlCommand5 = mySqlCommand;
				mySqlCommand5.CommandText += "READ COMMITTED";
			}
			mySqlCommand.ExecuteNonQuery();
			mySqlCommand.CommandText = "BEGIN";
			mySqlCommand.ExecuteNonQuery();
			return result;
		}

		// Token: 0x060000A6 RID: 166 RVA: 0x00004DB8 File Offset: 0x00003DB8
		public override void ChangeDatabase(string databaseName)
		{
			if (databaseName == null || databaseName.Trim().Length == 0)
			{
				throw new ArgumentException(Resources.ParameterIsInvalid, "databaseName");
			}
			if (this.State != ConnectionState.Open)
			{
				throw new InvalidOperationException(Resources.ConnectionNotOpen);
			}
			this.driver.SetDatabase(databaseName);
			this.database = databaseName;
		}

		// Token: 0x060000A7 RID: 167 RVA: 0x00004E0C File Offset: 0x00003E0C
		internal void SetState(ConnectionState newConnectionState, bool broadcast)
		{
			if (newConnectionState == this.connectionState && !broadcast)
			{
				return;
			}
			ConnectionState originalState = this.connectionState;
			this.connectionState = newConnectionState;
			if (broadcast)
			{
				this.OnStateChange(new StateChangeEventArgs(originalState, this.connectionState));
			}
		}

		// Token: 0x060000A8 RID: 168 RVA: 0x00004E49 File Offset: 0x00003E49
		public bool Ping()
		{
			if (this.driver != null && this.driver.Ping())
			{
				return true;
			}
			this.driver = null;
			this.SetState(ConnectionState.Closed, true);
			return false;
		}

		// Token: 0x060000A9 RID: 169 RVA: 0x00004E74 File Offset: 0x00003E74
		public override void Open()
		{
			if (this.State == ConnectionState.Open)
			{
				throw new InvalidOperationException(Resources.ConnectionAlreadyOpen);
			}
			this.SetState(ConnectionState.Connecting, true);
			if (this.settings.AutoEnlist && Transaction.Current != null)
			{
				this.driver = DriverTransactionManager.GetDriverInTransaction(Transaction.Current);
				if (this.driver != null && (this.driver.IsInActiveUse || !this.driver.Settings.EquivalentTo(this.Settings)))
				{
					throw new NotSupportedException(Resources.MultipleConnectionsInTransactionNotSupported);
				}
			}
			try
			{
				if (this.settings.Pooling)
				{
					MySqlPool pool = MySqlPoolManager.GetPool(this.settings);
					if (this.driver == null)
					{
						this.driver = pool.GetConnection();
					}
					this.procedureCache = pool.ProcedureCache;
				}
				else
				{
					if (this.driver == null)
					{
						this.driver = Driver.Create(this.settings);
					}
					this.procedureCache = new ProcedureCache((int)this.settings.ProcedureCacheSize);
				}
			}
			catch (Exception)
			{
				this.SetState(ConnectionState.Closed, true);
				throw;
			}
			if (this.driver.Settings.UseOldSyntax)
			{
				Logger.LogWarning("You are using old syntax that will be removed in future versions");
			}
			this.SetState(ConnectionState.Open, false);
			this.driver.Configure(this);
			if (this.settings.Database != null && this.settings.Database != string.Empty)
			{
				this.ChangeDatabase(this.settings.Database);
			}
			if (this.driver.Version.isAtLeast(5, 0, 0))
			{
				this.schemaProvider = new ISSchemaProvider(this);
			}
			else
			{
				this.schemaProvider = new SchemaProvider(this);
			}
			this.perfMonitor = new PerformanceMonitor(this);
			if (Transaction.Current != null && this.settings.AutoEnlist)
			{
				this.EnlistTransaction(Transaction.Current);
			}
			this.hasBeenOpen = true;
			this.SetState(ConnectionState.Open, true);
		}

		// Token: 0x060000AA RID: 170 RVA: 0x00005060 File Offset: 0x00004060
		public new MySqlCommand CreateCommand()
		{
			return new MySqlCommand
			{
				Connection = this
			};
		}

		// Token: 0x060000AB RID: 171 RVA: 0x0000507C File Offset: 0x0000407C
		object ICloneable.Clone()
		{
			return new MySqlConnection
			{
				ConnectionString = this.settings.GetConnectionString(true)
			};
		}

		// Token: 0x060000AC RID: 172 RVA: 0x000050A2 File Offset: 0x000040A2
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.State == ConnectionState.Open)
			{
				this.Close();
			}
			base.Dispose(disposing);
		}

		// Token: 0x060000AD RID: 173 RVA: 0x000050BD File Offset: 0x000040BD
		protected override DbTransaction BeginDbTransaction(System.Data.IsolationLevel isolationLevel)
		{
			if (isolationLevel == System.Data.IsolationLevel.Unspecified)
			{
				return this.BeginTransaction();
			}
			return this.BeginTransaction(isolationLevel);
		}

		// Token: 0x060000AE RID: 174 RVA: 0x000050D1 File Offset: 0x000040D1
		protected override DbCommand CreateDbCommand()
		{
			return this.CreateCommand();
		}

		// Token: 0x060000AF RID: 175 RVA: 0x000050DC File Offset: 0x000040DC
		internal void Abort()
		{
			try
			{
				if (this.settings.Pooling)
				{
					MySqlPoolManager.ReleaseConnection(this.driver);
				}
				else
				{
					this.driver.Close();
				}
			}
			catch (Exception)
			{
			}
			this.SetState(ConnectionState.Closed, true);
		}

		// Token: 0x060000B0 RID: 176 RVA: 0x0000512C File Offset: 0x0000412C
		internal void CloseFully()
		{
			if (this.settings.Pooling)
			{
				if ((this.driver.ServerStatus & ServerStatusFlags.InTransaction) != (ServerStatusFlags)0)
				{
					MySqlTransaction mySqlTransaction = new MySqlTransaction(this, System.Data.IsolationLevel.Unspecified);
					mySqlTransaction.Rollback();
				}
				MySqlPoolManager.ReleaseConnection(this.driver);
			}
			else
			{
				this.driver.Close();
			}
			this.driver = null;
		}

		// Token: 0x060000B1 RID: 177 RVA: 0x00005184 File Offset: 0x00004184
		public override void Close()
		{
			if (this.State == ConnectionState.Closed)
			{
				return;
			}
			if (this.dataReader != null)
			{
				this.dataReader.Close();
			}
			if (this.driver != null)
			{
				if (this.driver.CurrentTransaction == null)
				{
					this.CloseFully();
				}
				else
				{
					this.driver.IsInActiveUse = false;
				}
			}
			this.SetState(ConnectionState.Closed, true);
		}

		// Token: 0x060000B2 RID: 178 RVA: 0x000051E0 File Offset: 0x000041E0
		internal string CurrentDatabase()
		{
			if (this.Database != null && this.Database.Length > 0)
			{
				return this.Database;
			}
			MySqlCommand mySqlCommand = new MySqlCommand("SELECT database()", this);
			return mySqlCommand.ExecuteScalar().ToString();
		}

		// Token: 0x060000B3 RID: 179 RVA: 0x00005221 File Offset: 0x00004221
		public override DataTable GetSchema()
		{
			return this.GetSchema(null);
		}

		// Token: 0x060000B4 RID: 180 RVA: 0x0000522A File Offset: 0x0000422A
		public override DataTable GetSchema(string collectionName)
		{
			if (collectionName == null)
			{
				collectionName = SchemaProvider.MetaCollection;
			}
			return this.GetSchema(collectionName, null);
		}

		// Token: 0x060000B5 RID: 181 RVA: 0x00005240 File Offset: 0x00004240
		public override DataTable GetSchema(string collectionName, string[] restrictionValues)
		{
			if (collectionName == null)
			{
				collectionName = SchemaProvider.MetaCollection;
			}
			string[] array = null;
			if (restrictionValues != null)
			{
				array = (string[])restrictionValues.Clone();
				for (int i = 0; i < array.Length; i++)
				{
					string text = array[i];
					if (text != null)
					{
						if (text.StartsWith("`"))
						{
							text = text.Substring(1);
						}
						if (text.EndsWith("`"))
						{
							text = text.Substring(0, text.Length - 1);
						}
						array[i] = text;
					}
				}
			}
			return this.schemaProvider.GetSchema(collectionName, array);
		}

		// Token: 0x040000D5 RID: 213
		internal ConnectionState connectionState;

		// Token: 0x040000D6 RID: 214
		internal Driver driver;

		// Token: 0x040000D7 RID: 215
		private MySqlDataReader dataReader;

		// Token: 0x040000D8 RID: 216
		private MySqlConnectionStringBuilder settings;

		// Token: 0x040000D9 RID: 217
		private UsageAdvisor advisor;

		// Token: 0x040000DA RID: 218
		private bool hasBeenOpen;

		// Token: 0x040000DB RID: 219
		private SchemaProvider schemaProvider;

		// Token: 0x040000DC RID: 220
		private ProcedureCache procedureCache;

		// Token: 0x040000DD RID: 221
		private PerformanceMonitor perfMonitor;

		// Token: 0x040000DE RID: 222
		private bool isExecutingBuggyQuery;

		// Token: 0x040000DF RID: 223
		private string database;

		// Token: 0x040000E1 RID: 225
		private static Cache<string, MySqlConnectionStringBuilder> connectionStringCache = new Cache<string, MySqlConnectionStringBuilder>(0, 25);
	}
}
