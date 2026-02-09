using System;
using System.Collections;
using System.Globalization;
using System.Text;
using MySql.Data.Common;
using MySql.Data.Types;

namespace MySql.Data.MySqlClient
{
	// Token: 0x02000009 RID: 9
	internal abstract class Driver : IDisposable
	{
		// Token: 0x06000041 RID: 65 RVA: 0x000032CD File Offset: 0x000022CD
		public Driver(MySqlConnectionStringBuilder settings)
		{
			this.encoding = Encoding.GetEncoding(1252);
			this.connectionString = settings;
			this.threadId = -1;
			this.serverCharSetIndex = -1;
			this.serverCharSet = null;
			this.hasWarnings = false;
		}

		// Token: 0x17000014 RID: 20
		// (get) Token: 0x06000042 RID: 66 RVA: 0x00003308 File Offset: 0x00002308
		public MySqlConnection Connection
		{
			get
			{
				return this.connection;
			}
		}

		// Token: 0x17000015 RID: 21
		// (get) Token: 0x06000043 RID: 67 RVA: 0x00003310 File Offset: 0x00002310
		public int ThreadID
		{
			get
			{
				return this.threadId;
			}
		}

		// Token: 0x17000016 RID: 22
		// (get) Token: 0x06000044 RID: 68 RVA: 0x00003318 File Offset: 0x00002318
		public DBVersion Version
		{
			get
			{
				return this.version;
			}
		}

		// Token: 0x17000017 RID: 23
		// (get) Token: 0x06000045 RID: 69 RVA: 0x00003320 File Offset: 0x00002320
		// (set) Token: 0x06000046 RID: 70 RVA: 0x00003328 File Offset: 0x00002328
		public MySqlConnectionStringBuilder Settings
		{
			get
			{
				return this.connectionString;
			}
			set
			{
				this.connectionString = value;
			}
		}

		// Token: 0x17000018 RID: 24
		// (get) Token: 0x06000047 RID: 71 RVA: 0x00003331 File Offset: 0x00002331
		// (set) Token: 0x06000048 RID: 72 RVA: 0x00003339 File Offset: 0x00002339
		public Encoding Encoding
		{
			get
			{
				return this.encoding;
			}
			set
			{
				this.encoding = value;
			}
		}

		// Token: 0x17000019 RID: 25
		// (get) Token: 0x06000049 RID: 73 RVA: 0x00003342 File Offset: 0x00002342
		public ServerStatusFlags ServerStatus
		{
			get
			{
				return this.serverStatus;
			}
		}

		// Token: 0x1700001A RID: 26
		// (get) Token: 0x0600004A RID: 74 RVA: 0x0000334A File Offset: 0x0000234A
		public bool HasWarnings
		{
			get
			{
				return this.hasWarnings;
			}
		}

		// Token: 0x1700001B RID: 27
		// (get) Token: 0x0600004B RID: 75 RVA: 0x00003352 File Offset: 0x00002352
		// (set) Token: 0x0600004C RID: 76 RVA: 0x0000335A File Offset: 0x0000235A
		public MySqlPromotableTransaction CurrentTransaction
		{
			get
			{
				return this.currentTransaction;
			}
			set
			{
				this.currentTransaction = value;
			}
		}

		// Token: 0x1700001C RID: 28
		// (get) Token: 0x0600004D RID: 77 RVA: 0x00003363 File Offset: 0x00002363
		// (set) Token: 0x0600004E RID: 78 RVA: 0x0000336B File Offset: 0x0000236B
		public bool IsInActiveUse
		{
			get
			{
				return this.inActiveUse;
			}
			set
			{
				this.inActiveUse = value;
			}
		}

		// Token: 0x0600004F RID: 79 RVA: 0x00003374 File Offset: 0x00002374
		public string Property(string key)
		{
			return (string)this.serverProps[key];
		}

		// Token: 0x06000050 RID: 80 RVA: 0x00003388 File Offset: 0x00002388
		public bool IsTooOld()
		{
			TimeSpan timeSpan = DateTime.Now.Subtract(this.creationTime);
			return this.Settings.ConnectionLifeTime != 0U && timeSpan.TotalSeconds > this.Settings.ConnectionLifeTime;
		}

		// Token: 0x06000051 RID: 81 RVA: 0x000033D0 File Offset: 0x000023D0
		public static Driver Create(MySqlConnectionStringBuilder settings)
		{
			Driver driver = null;
			if (settings.DriverType == MySqlDriverType.Native)
			{
				driver = new NativeDriver(settings);
			}
			driver.Open();
			return driver;
		}

		// Token: 0x06000052 RID: 82 RVA: 0x000033F5 File Offset: 0x000023F5
		public virtual void Open()
		{
			this.creationTime = DateTime.Now;
		}

		// Token: 0x06000053 RID: 83 RVA: 0x00003404 File Offset: 0x00002404
		public virtual void SafeClose()
		{
			try
			{
				this.Close();
			}
			catch (Exception)
			{
			}
		}

		// Token: 0x06000054 RID: 84 RVA: 0x0000342C File Offset: 0x0000242C
		public virtual void Close()
		{
			this.Dispose(true);
			GC.SuppressFinalize(this);
		}

		// Token: 0x06000055 RID: 85 RVA: 0x0000343C File Offset: 0x0000243C
		public virtual void Configure(MySqlConnection connection)
		{
			this.connection = connection;
			bool flag = false;
			if (this.serverProps == null)
			{
				flag = true;
				this.serverProps = new Hashtable();
				MySqlCommand mySqlCommand = new MySqlCommand("SHOW VARIABLES", connection);
				using (MySqlDataReader mySqlDataReader = mySqlCommand.ExecuteReader())
				{
					try
					{
						while (mySqlDataReader.Read())
						{
							string @string = mySqlDataReader.GetString(0);
							string string2 = mySqlDataReader.GetString(1);
							this.serverProps[@string] = string2;
						}
					}
					catch (Exception ex)
					{
						Logger.LogException(ex);
						throw;
					}
				}
				if (this.serverProps.Contains("max_allowed_packet"))
				{
					this.maxPacketSize = Convert.ToInt64(this.serverProps["max_allowed_packet"]);
				}
				this.LoadCharacterSets();
			}
			if (!this.Settings.ConnectionReset && !flag)
			{
				return;
			}
			string text = this.connectionString.CharacterSet;
			if (text == null || text.Length == 0)
			{
				if (!this.version.isAtLeast(4, 1, 0))
				{
					if (this.serverProps.Contains("character_set"))
					{
						text = this.serverProps["character_set"].ToString();
					}
				}
				else if (this.serverCharSetIndex >= 0)
				{
					text = (string)this.charSets[this.serverCharSetIndex];
				}
				else
				{
					text = this.serverCharSet;
				}
			}
			if (this.version.isAtLeast(4, 1, 0))
			{
				MySqlCommand mySqlCommand2 = new MySqlCommand("SET character_set_results=NULL", connection);
				object obj = this.serverProps["character_set_client"];
				object obj2 = this.serverProps["character_set_connection"];
				if ((obj != null && obj.ToString() != text) || (obj2 != null && obj2.ToString() != text))
				{
					mySqlCommand2.CommandText = "SET NAMES " + text + ";" + mySqlCommand2.CommandText;
				}
				mySqlCommand2.ExecuteNonQuery();
			}
			if (text != null)
			{
				this.Encoding = CharSetMap.GetEncoding(this.version, text);
				return;
			}
			this.Encoding = CharSetMap.GetEncoding(this.version, "latin1");
		}

		// Token: 0x06000056 RID: 86 RVA: 0x00003668 File Offset: 0x00002668
		private void LoadCharacterSets()
		{
			if (!this.version.isAtLeast(4, 1, 0))
			{
				return;
			}
			MySqlCommand mySqlCommand = new MySqlCommand("SHOW COLLATION", this.connection);
			MySqlDataReader mySqlDataReader = null;
			try
			{
				mySqlDataReader = mySqlCommand.ExecuteReader();
				this.charSets = new Hashtable();
				while (mySqlDataReader.Read())
				{
					this.charSets[Convert.ToInt32(mySqlDataReader["id"], NumberFormatInfo.InvariantInfo)] = mySqlDataReader.GetString(mySqlDataReader.GetOrdinal("charset"));
				}
			}
			catch (Exception ex)
			{
				Logger.LogException(ex);
				throw;
			}
			finally
			{
				if (mySqlDataReader != null)
				{
					mySqlDataReader.Close();
				}
			}
		}

		// Token: 0x06000057 RID: 87 RVA: 0x00003720 File Offset: 0x00002720
		public void ReportWarnings()
		{
			ArrayList arrayList = new ArrayList();
			MySqlCommand mySqlCommand = new MySqlCommand("SHOW WARNINGS", this.connection);
			using (MySqlDataReader mySqlDataReader = mySqlCommand.ExecuteReader())
			{
				while (mySqlDataReader.Read())
				{
					arrayList.Add(new MySqlError(mySqlDataReader.GetString(0), mySqlDataReader.GetInt32(1), mySqlDataReader.GetString(2)));
				}
				this.hasWarnings = false;
				if (arrayList.Count != 0)
				{
					MySqlInfoMessageEventArgs mySqlInfoMessageEventArgs = new MySqlInfoMessageEventArgs();
					mySqlInfoMessageEventArgs.errors = (MySqlError[])arrayList.ToArray(typeof(MySqlError));
					if (this.connection != null)
					{
						this.connection.OnInfoMessage(mySqlInfoMessageEventArgs);
					}
				}
			}
		}

		// Token: 0x1700001D RID: 29
		// (get) Token: 0x06000058 RID: 88
		public abstract bool SupportsBatch { get; }

		// Token: 0x06000059 RID: 89
		public abstract void SetDatabase(string dbName);

		// Token: 0x0600005A RID: 90
		public abstract int PrepareStatement(string sql, ref MySqlField[] parameters);

		// Token: 0x0600005B RID: 91
		public abstract void Reset();

		// Token: 0x0600005C RID: 92
		public abstract void Query(byte[] bytes, int length);

		// Token: 0x0600005D RID: 93
		public abstract long ReadResult(ref ulong affectedRows, ref long lastInsertId);

		// Token: 0x0600005E RID: 94
		public abstract bool FetchDataRow(int statementId, int pageSize, int columns);

		// Token: 0x0600005F RID: 95
		public abstract bool SkipDataRow();

		// Token: 0x06000060 RID: 96
		public abstract IMySqlValue ReadColumnValue(int index, MySqlField field, IMySqlValue value);

		// Token: 0x06000061 RID: 97
		public abstract void ExecuteStatement(byte[] bytes);

		// Token: 0x06000062 RID: 98
		public abstract void SkipColumnValue(IMySqlValue valObject);

		// Token: 0x06000063 RID: 99
		public abstract MySqlField[] ReadColumnMetadata(int count);

		// Token: 0x06000064 RID: 100
		public abstract bool Ping();

		// Token: 0x06000065 RID: 101
		public abstract void CloseStatement(int id);

		// Token: 0x06000066 RID: 102 RVA: 0x000037D8 File Offset: 0x000027D8
		protected virtual void Dispose(bool disposing)
		{
			if (this.connectionString.Pooling)
			{
				MySqlPoolManager.RemoveConnection(this);
			}
			this.isOpen = false;
		}

		// Token: 0x06000067 RID: 103 RVA: 0x000037F4 File Offset: 0x000027F4
		public void Dispose()
		{
			this.Dispose(true);
			GC.SuppressFinalize(this);
		}

		// Token: 0x0400003B RID: 59
		protected int threadId;

		// Token: 0x0400003C RID: 60
		protected DBVersion version;

		// Token: 0x0400003D RID: 61
		protected Encoding encoding;

		// Token: 0x0400003E RID: 62
		protected ServerStatusFlags serverStatus;

		// Token: 0x0400003F RID: 63
		protected MySqlConnectionStringBuilder connectionString;

		// Token: 0x04000040 RID: 64
		protected ClientFlags serverCaps;

		// Token: 0x04000041 RID: 65
		protected bool isOpen;

		// Token: 0x04000042 RID: 66
		protected DateTime creationTime;

		// Token: 0x04000043 RID: 67
		protected string serverCharSet;

		// Token: 0x04000044 RID: 68
		protected int serverCharSetIndex;

		// Token: 0x04000045 RID: 69
		protected Hashtable serverProps;

		// Token: 0x04000046 RID: 70
		protected MySqlConnection connection;

		// Token: 0x04000047 RID: 71
		protected Hashtable charSets;

		// Token: 0x04000048 RID: 72
		protected bool hasWarnings;

		// Token: 0x04000049 RID: 73
		protected long maxPacketSize;

		// Token: 0x0400004A RID: 74
		protected MySqlPromotableTransaction currentTransaction;

		// Token: 0x0400004B RID: 75
		protected bool inActiveUse;
	}
}
