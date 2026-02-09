using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data.Common;
using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;

namespace MySql.Data.MySqlClient
{
	// Token: 0x02000029 RID: 41
	public sealed class MySqlConnectionStringBuilder : DbConnectionStringBuilder
	{
		// Token: 0x060001BE RID: 446 RVA: 0x0000A988 File Offset: 0x00009988
		static MySqlConnectionStringBuilder()
		{
			MySqlConnectionStringBuilder.defaultValues.Add(Keyword.ConnectionTimeout, 15);
			MySqlConnectionStringBuilder.defaultValues.Add(Keyword.Pooling, true);
			MySqlConnectionStringBuilder.defaultValues.Add(Keyword.Port, 3306);
			MySqlConnectionStringBuilder.defaultValues.Add(Keyword.Server, "");
			MySqlConnectionStringBuilder.defaultValues.Add(Keyword.PersistSecurityInfo, false);
			MySqlConnectionStringBuilder.defaultValues.Add(Keyword.ConnectionLifetime, 0);
			MySqlConnectionStringBuilder.defaultValues.Add(Keyword.ConnectionReset, false);
			MySqlConnectionStringBuilder.defaultValues.Add(Keyword.MinimumPoolSize, 0);
			MySqlConnectionStringBuilder.defaultValues.Add(Keyword.MaximumPoolSize, 100);
			MySqlConnectionStringBuilder.defaultValues.Add(Keyword.UserID, "");
			MySqlConnectionStringBuilder.defaultValues.Add(Keyword.Password, "");
			MySqlConnectionStringBuilder.defaultValues.Add(Keyword.UseUsageAdvisor, false);
			MySqlConnectionStringBuilder.defaultValues.Add(Keyword.CharacterSet, "");
			MySqlConnectionStringBuilder.defaultValues.Add(Keyword.Compress, false);
			MySqlConnectionStringBuilder.defaultValues.Add(Keyword.PipeName, "MYSQL");
			MySqlConnectionStringBuilder.defaultValues.Add(Keyword.Logging, false);
			MySqlConnectionStringBuilder.defaultValues.Add(Keyword.OldSyntax, false);
			MySqlConnectionStringBuilder.defaultValues.Add(Keyword.SharedMemoryName, "MYSQL");
			MySqlConnectionStringBuilder.defaultValues.Add(Keyword.AllowBatch, true);
			MySqlConnectionStringBuilder.defaultValues.Add(Keyword.ConvertZeroDatetime, false);
			MySqlConnectionStringBuilder.defaultValues.Add(Keyword.Database, "");
			MySqlConnectionStringBuilder.defaultValues.Add(Keyword.DriverType, MySqlDriverType.Native);
			MySqlConnectionStringBuilder.defaultValues.Add(Keyword.Protocol, MySqlConnectionProtocol.Sockets);
			MySqlConnectionStringBuilder.defaultValues.Add(Keyword.AllowZeroDatetime, false);
			MySqlConnectionStringBuilder.defaultValues.Add(Keyword.UsePerformanceMonitor, false);
			MySqlConnectionStringBuilder.defaultValues.Add(Keyword.ProcedureCacheSize, 25);
			MySqlConnectionStringBuilder.defaultValues.Add(Keyword.UseSSL, false);
			MySqlConnectionStringBuilder.defaultValues.Add(Keyword.IgnorePrepare, true);
			MySqlConnectionStringBuilder.defaultValues.Add(Keyword.UseProcedureBodies, true);
			MySqlConnectionStringBuilder.defaultValues.Add(Keyword.AutoEnlist, true);
			MySqlConnectionStringBuilder.defaultValues.Add(Keyword.RespectBinaryFlags, true);
			MySqlConnectionStringBuilder.defaultValues.Add(Keyword.BlobAsUTF8ExcludePattern, null);
			MySqlConnectionStringBuilder.defaultValues.Add(Keyword.BlobAsUTF8IncludePattern, null);
			MySqlConnectionStringBuilder.defaultValues.Add(Keyword.TreatBlobsAsUTF8, false);
			MySqlConnectionStringBuilder.defaultValues.Add(Keyword.DefaultCommandTimeout, 30);
			MySqlConnectionStringBuilder.defaultValues.Add(Keyword.TreatTinyAsBoolean, true);
		}

		// Token: 0x060001BF RID: 447 RVA: 0x0000AC15 File Offset: 0x00009C15
		public MySqlConnectionStringBuilder()
		{
			this.persistConnString = new StringBuilder();
			this.Clear();
		}

		// Token: 0x060001C0 RID: 448 RVA: 0x0000AC2E File Offset: 0x00009C2E
		public MySqlConnectionStringBuilder(string connectionString) : this()
		{
			this.originalConnectionString = connectionString;
			this.persistConnString = new StringBuilder();
			base.ConnectionString = connectionString;
		}

		// Token: 0x17000075 RID: 117
		// (get) Token: 0x060001C1 RID: 449 RVA: 0x0000AC4F File Offset: 0x00009C4F
		// (set) Token: 0x060001C2 RID: 450 RVA: 0x0000AC57 File Offset: 0x00009C57
		[Category("Connection")]
		[RefreshProperties(RefreshProperties.All)]
		[Description("Server to connect to")]
		public string Server
		{
			get
			{
				return this.server;
			}
			set
			{
				this.SetValue("Server", value);
				this.server = value;
			}
		}

		// Token: 0x17000076 RID: 118
		// (get) Token: 0x060001C3 RID: 451 RVA: 0x0000AC6C File Offset: 0x00009C6C
		// (set) Token: 0x060001C4 RID: 452 RVA: 0x0000AC74 File Offset: 0x00009C74
		[RefreshProperties(RefreshProperties.All)]
		[Description("Database to use initially")]
		[Category("Connection")]
		public string Database
		{
			get
			{
				return this.database;
			}
			set
			{
				this.SetValue("Database", value);
				this.database = value;
			}
		}

		// Token: 0x17000077 RID: 119
		// (get) Token: 0x060001C5 RID: 453 RVA: 0x0000AC89 File Offset: 0x00009C89
		// (set) Token: 0x060001C6 RID: 454 RVA: 0x0000AC91 File Offset: 0x00009C91
		[RefreshProperties(RefreshProperties.All)]
		[DisplayName("Connection Protocol")]
		[DefaultValue(MySqlConnectionProtocol.Sockets)]
		[Category("Connection")]
		[Description("Protocol to use for connection to MySQL")]
		public MySqlConnectionProtocol ConnectionProtocol
		{
			get
			{
				return this.protocol;
			}
			set
			{
				this.SetValue("Connection Protocol", value);
				this.protocol = value;
			}
		}

		// Token: 0x17000078 RID: 120
		// (get) Token: 0x060001C7 RID: 455 RVA: 0x0000ACAB File Offset: 0x00009CAB
		// (set) Token: 0x060001C8 RID: 456 RVA: 0x0000ACB3 File Offset: 0x00009CB3
		[DisplayName("Pipe Name")]
		[Description("Name of pipe to use when connecting with named pipes (Win32 only)")]
		[DefaultValue("MYSQL")]
		[RefreshProperties(RefreshProperties.All)]
		[Category("Connection")]
		public string PipeName
		{
			get
			{
				return this.pipeName;
			}
			set
			{
				this.SetValue("Pipe Name", value);
				this.pipeName = value;
			}
		}

		// Token: 0x17000079 RID: 121
		// (get) Token: 0x060001C9 RID: 457 RVA: 0x0000ACC8 File Offset: 0x00009CC8
		// (set) Token: 0x060001CA RID: 458 RVA: 0x0000ACD0 File Offset: 0x00009CD0
		[RefreshProperties(RefreshProperties.All)]
		[Category("Connection")]
		[DisplayName("Use Compression")]
		[Description("Should the connection ues compression")]
		[DefaultValue(false)]
		public bool UseCompression
		{
			get
			{
				return this.compress;
			}
			set
			{
				this.SetValue("Use Compression", value);
				this.compress = value;
			}
		}

		// Token: 0x1700007A RID: 122
		// (get) Token: 0x060001CB RID: 459 RVA: 0x0000ACEA File Offset: 0x00009CEA
		// (set) Token: 0x060001CC RID: 460 RVA: 0x0000ACF2 File Offset: 0x00009CF2
		[RefreshProperties(RefreshProperties.All)]
		[DefaultValue(true)]
		[Category("Connection")]
		[DisplayName("Allow Batch")]
		[Description("Allows execution of multiple SQL commands in a single statement")]
		public bool AllowBatch
		{
			get
			{
				return this.allowBatch;
			}
			set
			{
				this.SetValue("Allow Batch", value);
				this.allowBatch = value;
			}
		}

		// Token: 0x1700007B RID: 123
		// (get) Token: 0x060001CD RID: 461 RVA: 0x0000AD0C File Offset: 0x00009D0C
		// (set) Token: 0x060001CE RID: 462 RVA: 0x0000AD14 File Offset: 0x00009D14
		[Description("Enables output of diagnostic messages")]
		[RefreshProperties(RefreshProperties.All)]
		[Category("Connection")]
		[DefaultValue(false)]
		public bool Logging
		{
			get
			{
				return this.logging;
			}
			set
			{
				this.SetValue("Logging", value);
				this.logging = value;
			}
		}

		// Token: 0x1700007C RID: 124
		// (get) Token: 0x060001CF RID: 463 RVA: 0x0000AD2E File Offset: 0x00009D2E
		// (set) Token: 0x060001D0 RID: 464 RVA: 0x0000AD36 File Offset: 0x00009D36
		[Category("Connection")]
		[Description("Name of the shared memory object to use")]
		[RefreshProperties(RefreshProperties.All)]
		[DisplayName("Shared Memory Name")]
		[DefaultValue("MYSQL")]
		public string SharedMemoryName
		{
			get
			{
				return this.sharedMemName;
			}
			set
			{
				this.SetValue("Shared Memory Name", value);
				this.sharedMemName = value;
			}
		}

		// Token: 0x1700007D RID: 125
		// (get) Token: 0x060001D1 RID: 465 RVA: 0x0000AD4B File Offset: 0x00009D4B
		// (set) Token: 0x060001D2 RID: 466 RVA: 0x0000AD53 File Offset: 0x00009D53
		[RefreshProperties(RefreshProperties.All)]
		[DefaultValue(false)]
		[Description("Allows the use of old style @ syntax for parameters")]
		[Category("Connection")]
		[DisplayName("Use Old Syntax")]
		public bool UseOldSyntax
		{
			get
			{
				return this.oldSyntax;
			}
			set
			{
				this.SetValue("Use Old Syntax", value);
				this.oldSyntax = value;
			}
		}

		// Token: 0x1700007E RID: 126
		// (get) Token: 0x060001D3 RID: 467 RVA: 0x0000AD6D File Offset: 0x00009D6D
		// (set) Token: 0x060001D4 RID: 468 RVA: 0x0000AD75 File Offset: 0x00009D75
		[Category("Connection")]
		[DefaultValue(MySqlDriverType.Native)]
		[RefreshProperties(RefreshProperties.All)]
		[Browsable(false)]
		[DisplayName("Driver Type")]
		[Description("Specifies the type of driver to use for this connection")]
		public MySqlDriverType DriverType
		{
			get
			{
				return this.driverType;
			}
			set
			{
				this.SetValue("Driver Type", value);
				this.driverType = value;
			}
		}

		// Token: 0x1700007F RID: 127
		// (get) Token: 0x060001D5 RID: 469 RVA: 0x0000AD8F File Offset: 0x00009D8F
		// (set) Token: 0x060001D6 RID: 470 RVA: 0x0000AD97 File Offset: 0x00009D97
		[RefreshProperties(RefreshProperties.All)]
		[DefaultValue(3306)]
		[Category("Connection")]
		[Description("Port to use for TCP/IP connections")]
		public uint Port
		{
			get
			{
				return this.port;
			}
			set
			{
				this.SetValue("Port", value);
				this.port = value;
			}
		}

		// Token: 0x17000080 RID: 128
		// (get) Token: 0x060001D7 RID: 471 RVA: 0x0000ADB1 File Offset: 0x00009DB1
		// (set) Token: 0x060001D8 RID: 472 RVA: 0x0000ADB9 File Offset: 0x00009DB9
		[RefreshProperties(RefreshProperties.All)]
		[Category("Connection")]
		[DisplayName("Connect Timeout")]
		[Description("The length of time (in seconds) to wait for a connection to the server before terminating the attempt and generating an error.")]
		[DefaultValue(15)]
		public uint ConnectionTimeout
		{
			get
			{
				return this.connectionTimeout;
			}
			set
			{
				this.SetValue("Connect Timeout", value);
				this.connectionTimeout = value;
			}
		}

		// Token: 0x17000081 RID: 129
		// (get) Token: 0x060001D9 RID: 473 RVA: 0x0000ADD3 File Offset: 0x00009DD3
		// (set) Token: 0x060001DA RID: 474 RVA: 0x0000ADDB File Offset: 0x00009DDB
		[Category("Connection")]
		[DisplayName("Default Command Timeout")]
		[Description("The default timeout that MySqlCommand objects will use\r\n                     unless changed.")]
		[DefaultValue(30)]
		[RefreshProperties(RefreshProperties.All)]
		public uint DefaultCommandTimeout
		{
			get
			{
				return this.defaultCommandTimeout;
			}
			set
			{
				this.SetValue("Default Command Timeout", value);
				this.defaultCommandTimeout = value;
			}
		}

		// Token: 0x17000082 RID: 130
		// (get) Token: 0x060001DB RID: 475 RVA: 0x0000ADF5 File Offset: 0x00009DF5
		// (set) Token: 0x060001DC RID: 476 RVA: 0x0000ADFD File Offset: 0x00009DFD
		[RefreshProperties(RefreshProperties.All)]
		[Category("Security")]
		[DisplayName("User Id")]
		[Description("Indicates the user ID to be used when connecting to the data source.")]
		public string UserID
		{
			get
			{
				return this.userId;
			}
			set
			{
				this.SetValue("User Id", value);
				this.userId = value;
			}
		}

		// Token: 0x17000083 RID: 131
		// (get) Token: 0x060001DD RID: 477 RVA: 0x0000AE12 File Offset: 0x00009E12
		// (set) Token: 0x060001DE RID: 478 RVA: 0x0000AE1A File Offset: 0x00009E1A
		[RefreshProperties(RefreshProperties.All)]
		[PasswordPropertyText(true)]
		[Category("Security")]
		[Description("Indicates the password to be used when connecting to the data source.")]
		public string Password
		{
			get
			{
				return this.password;
			}
			set
			{
				this.SetValue("Password", value);
				this.password = value;
			}
		}

		// Token: 0x17000084 RID: 132
		// (get) Token: 0x060001DF RID: 479 RVA: 0x0000AE2F File Offset: 0x00009E2F
		// (set) Token: 0x060001E0 RID: 480 RVA: 0x0000AE37 File Offset: 0x00009E37
		[Description("When false, security-sensitive information, such as the password, is not returned as part of the connection if the connection is open or has ever been in an open state.")]
		[RefreshProperties(RefreshProperties.All)]
		[DisplayName("Persist Security Info")]
		[Category("Security")]
		public bool PersistSecurityInfo
		{
			get
			{
				return this.persistSI;
			}
			set
			{
				this.SetValue("Persist Security Info", value);
				this.persistSI = value;
			}
		}

		// Token: 0x17000085 RID: 133
		// (get) Token: 0x060001E1 RID: 481 RVA: 0x0000AE51 File Offset: 0x00009E51
		// (set) Token: 0x060001E2 RID: 482 RVA: 0x0000AE59 File Offset: 0x00009E59
		[Description("Should the connection use SSL.  This currently has no effect.")]
		[RefreshProperties(RefreshProperties.All)]
		[Category("Authentication")]
		[DefaultValue(false)]
		internal bool UseSSL
		{
			get
			{
				return this.useSSL;
			}
			set
			{
				this.SetValue("UseSSL", value);
				this.useSSL = value;
			}
		}

		// Token: 0x17000086 RID: 134
		// (get) Token: 0x060001E3 RID: 483 RVA: 0x0000AE73 File Offset: 0x00009E73
		// (set) Token: 0x060001E4 RID: 484 RVA: 0x0000AE7B File Offset: 0x00009E7B
		[DefaultValue(false)]
		[RefreshProperties(RefreshProperties.All)]
		[Category("Advanced")]
		[DisplayName("Allow Zero Datetime")]
		[Description("Should zero datetimes be supported")]
		public bool AllowZeroDateTime
		{
			get
			{
				return this.allowZeroDatetime;
			}
			set
			{
				this.SetValue("Allow Zero Datetime", value);
				this.allowZeroDatetime = value;
			}
		}

		// Token: 0x17000087 RID: 135
		// (get) Token: 0x060001E5 RID: 485 RVA: 0x0000AE95 File Offset: 0x00009E95
		// (set) Token: 0x060001E6 RID: 486 RVA: 0x0000AE9D File Offset: 0x00009E9D
		[Category("Advanced")]
		[DefaultValue(false)]
		[RefreshProperties(RefreshProperties.All)]
		[DisplayName("Convert Zero Datetime")]
		[Description("Should illegal datetime values be converted to DateTime.MinValue")]
		public bool ConvertZeroDateTime
		{
			get
			{
				return this.convertZeroDatetime;
			}
			set
			{
				this.SetValue("Convert Zero Datetime", value);
				this.convertZeroDatetime = value;
			}
		}

		// Token: 0x17000088 RID: 136
		// (get) Token: 0x060001E7 RID: 487 RVA: 0x0000AEB7 File Offset: 0x00009EB7
		// (set) Token: 0x060001E8 RID: 488 RVA: 0x0000AEBF File Offset: 0x00009EBF
		[RefreshProperties(RefreshProperties.All)]
		[DefaultValue(false)]
		[Category("Advanced")]
		[DisplayName("Use Usage Advisor")]
		[Description("Logs inefficient database operations")]
		public bool UseUsageAdvisor
		{
			get
			{
				return this.useUsageAdvisor;
			}
			set
			{
				this.SetValue("Use Usage Advisor", value);
				this.useUsageAdvisor = value;
			}
		}

		// Token: 0x17000089 RID: 137
		// (get) Token: 0x060001E9 RID: 489 RVA: 0x0000AED9 File Offset: 0x00009ED9
		// (set) Token: 0x060001EA RID: 490 RVA: 0x0000AEE1 File Offset: 0x00009EE1
		[DisplayName("Procedure Cache Size")]
		[Category("Advanced")]
		[DefaultValue(25)]
		[RefreshProperties(RefreshProperties.All)]
		[Description("Indicates how many stored procedures can be cached at one time. A value of 0 effectively disables the procedure cache.")]
		public uint ProcedureCacheSize
		{
			get
			{
				return this.procCacheSize;
			}
			set
			{
				this.SetValue("Procedure Cache Size", value);
				this.procCacheSize = value;
			}
		}

		// Token: 0x1700008A RID: 138
		// (get) Token: 0x060001EB RID: 491 RVA: 0x0000AEFB File Offset: 0x00009EFB
		// (set) Token: 0x060001EC RID: 492 RVA: 0x0000AF03 File Offset: 0x00009F03
		[Description("Indicates that performance counters should be updated during execution.")]
		[DefaultValue(false)]
		[RefreshProperties(RefreshProperties.All)]
		[DisplayName("Use Performance Monitor")]
		[Category("Advanced")]
		public bool UsePerformanceMonitor
		{
			get
			{
				return this.usePerfMon;
			}
			set
			{
				this.SetValue("Use Performance Monitor", value);
				this.usePerfMon = value;
			}
		}

		// Token: 0x1700008B RID: 139
		// (get) Token: 0x060001ED RID: 493 RVA: 0x0000AF1D File Offset: 0x00009F1D
		// (set) Token: 0x060001EE RID: 494 RVA: 0x0000AF25 File Offset: 0x00009F25
		[Description("Instructs the provider to ignore any attempts to prepare a command.")]
		[Category("Advanced")]
		[RefreshProperties(RefreshProperties.All)]
		[DefaultValue(true)]
		[DisplayName("Ignore Prepare")]
		public bool IgnorePrepare
		{
			get
			{
				return this.ignorePrepare;
			}
			set
			{
				this.SetValue("Ignore Prepare", value);
				this.ignorePrepare = value;
			}
		}

		// Token: 0x1700008C RID: 140
		// (get) Token: 0x060001EF RID: 495 RVA: 0x0000AF3F File Offset: 0x00009F3F
		// (set) Token: 0x060001F0 RID: 496 RVA: 0x0000AF47 File Offset: 0x00009F47
		[Description("Indicates if stored procedure bodies will be available for parameter detection.")]
		[DefaultValue(true)]
		[RefreshProperties(RefreshProperties.All)]
		[DisplayName("Use Procedure Bodies")]
		[Category("Advanced")]
		public bool UseProcedureBodies
		{
			get
			{
				return this.useProcedureBodies;
			}
			set
			{
				this.SetValue("Use Procedure Bodies", value);
				this.useProcedureBodies = value;
			}
		}

		// Token: 0x1700008D RID: 141
		// (get) Token: 0x060001F1 RID: 497 RVA: 0x0000AF61 File Offset: 0x00009F61
		// (set) Token: 0x060001F2 RID: 498 RVA: 0x0000AF69 File Offset: 0x00009F69
		[RefreshProperties(RefreshProperties.All)]
		[Description("Should the connetion automatically enlist in the active connection, if there are any.")]
		[DefaultValue(true)]
		[Category("Advanced")]
		[DisplayName("Auto Enlist")]
		public bool AutoEnlist
		{
			get
			{
				return this.autoEnlist;
			}
			set
			{
				this.SetValue("Auto Enlist", value);
				this.autoEnlist = value;
			}
		}

		// Token: 0x1700008E RID: 142
		// (get) Token: 0x060001F3 RID: 499 RVA: 0x0000AF83 File Offset: 0x00009F83
		// (set) Token: 0x060001F4 RID: 500 RVA: 0x0000AF8B File Offset: 0x00009F8B
		[RefreshProperties(RefreshProperties.All)]
		[DefaultValue(true)]
		[Category("Advanced")]
		[DisplayName("Respect Binary Flags")]
		[Description("Should binary flags on column metadata be respected.")]
		public bool RespectBinaryFlags
		{
			get
			{
				return this.respectBinaryFlags;
			}
			set
			{
				this.SetValue("Respect Binary Flags", value);
				this.respectBinaryFlags = value;
			}
		}

		// Token: 0x1700008F RID: 143
		// (get) Token: 0x060001F5 RID: 501 RVA: 0x0000AFA5 File Offset: 0x00009FA5
		// (set) Token: 0x060001F6 RID: 502 RVA: 0x0000AFAD File Offset: 0x00009FAD
		[DefaultValue(true)]
		[RefreshProperties(RefreshProperties.All)]
		[DisplayName("Treat Tiny As Boolean")]
		[Description("Should the provider treat TINYINT(1) columns as boolean.")]
		[Category("Advanced")]
		public bool TreatTinyAsBoolean
		{
			get
			{
				return this.treatTinyAsBoolean;
			}
			set
			{
				this.SetValue("Treat Tiny As Boolean", value);
				this.treatTinyAsBoolean = value;
			}
		}

		// Token: 0x17000090 RID: 144
		// (get) Token: 0x060001F7 RID: 503 RVA: 0x0000AFC7 File Offset: 0x00009FC7
		// (set) Token: 0x060001F8 RID: 504 RVA: 0x0000AFCF File Offset: 0x00009FCF
		[DefaultValue(0)]
		[Description("The minimum amount of time (in seconds) for this connection to live in the pool before being destroyed.")]
		[Category("Pooling")]
		[RefreshProperties(RefreshProperties.All)]
		[DisplayName("Connection Lifetime")]
		public uint ConnectionLifeTime
		{
			get
			{
				return this.connectionLifetime;
			}
			set
			{
				this.SetValue("Connection Lifetime", value);
				this.connectionLifetime = value;
			}
		}

		// Token: 0x17000091 RID: 145
		// (get) Token: 0x060001F9 RID: 505 RVA: 0x0000AFE9 File Offset: 0x00009FE9
		// (set) Token: 0x060001FA RID: 506 RVA: 0x0000AFF1 File Offset: 0x00009FF1
		[DefaultValue(true)]
		[Description("When true, the connection object is drawn from the appropriate pool, or if necessary, is created and added to the appropriate pool.")]
		[Category("Pooling")]
		[RefreshProperties(RefreshProperties.All)]
		public bool Pooling
		{
			get
			{
				return this.pooling;
			}
			set
			{
				this.SetValue("Pooling", value);
				this.pooling = value;
			}
		}

		// Token: 0x17000092 RID: 146
		// (get) Token: 0x060001FB RID: 507 RVA: 0x0000B00B File Offset: 0x0000A00B
		// (set) Token: 0x060001FC RID: 508 RVA: 0x0000B013 File Offset: 0x0000A013
		[DefaultValue(0)]
		[Category("Pooling")]
		[RefreshProperties(RefreshProperties.All)]
		[DisplayName("Minimum Pool Size")]
		[Description("The minimum number of connections allowed in the pool.")]
		public uint MinimumPoolSize
		{
			get
			{
				return this.minPoolSize;
			}
			set
			{
				this.SetValue("Minimum Pool Size", value);
				this.minPoolSize = value;
			}
		}

		// Token: 0x17000093 RID: 147
		// (get) Token: 0x060001FD RID: 509 RVA: 0x0000B02D File Offset: 0x0000A02D
		// (set) Token: 0x060001FE RID: 510 RVA: 0x0000B035 File Offset: 0x0000A035
		[DefaultValue(100)]
		[RefreshProperties(RefreshProperties.All)]
		[DisplayName("Maximum Pool Size")]
		[Description("The maximum number of connections allowed in the pool.")]
		[Category("Pooling")]
		public uint MaximumPoolSize
		{
			get
			{
				return this.maxPoolSize;
			}
			set
			{
				this.SetValue("Maximum Pool Size", value);
				this.maxPoolSize = value;
			}
		}

		// Token: 0x17000094 RID: 148
		// (get) Token: 0x060001FF RID: 511 RVA: 0x0000B04F File Offset: 0x0000A04F
		// (set) Token: 0x06000200 RID: 512 RVA: 0x0000B057 File Offset: 0x0000A057
		[DefaultValue(true)]
		[DisplayName("Connection Reset")]
		[Description("When true, indicates the connection state is reset when removed from the pool.")]
		[Category("Pooling")]
		[RefreshProperties(RefreshProperties.All)]
		public bool ConnectionReset
		{
			get
			{
				return this.connectionReset;
			}
			set
			{
				this.SetValue("Connection Reset", value);
				this.connectionReset = value;
			}
		}

		// Token: 0x17000095 RID: 149
		// (get) Token: 0x06000201 RID: 513 RVA: 0x0000B071 File Offset: 0x0000A071
		// (set) Token: 0x06000202 RID: 514 RVA: 0x0000B079 File Offset: 0x0000A079
		[RefreshProperties(RefreshProperties.All)]
		[Description("Character set this connection should use")]
		[DisplayName("Character Set")]
		[Category("Advanced")]
		public string CharacterSet
		{
			get
			{
				return this.charSet;
			}
			set
			{
				this.SetValue("Character Set", value);
				this.charSet = value;
			}
		}

		// Token: 0x17000096 RID: 150
		// (get) Token: 0x06000203 RID: 515 RVA: 0x0000B08E File Offset: 0x0000A08E
		// (set) Token: 0x06000204 RID: 516 RVA: 0x0000B096 File Offset: 0x0000A096
		[Description("Should binary blobs be treated as UTF8")]
		[RefreshProperties(RefreshProperties.All)]
		[DisplayName("Treat Blobs As UTF8")]
		[Category("Advanced")]
		public bool TreatBlobsAsUTF8
		{
			get
			{
				return this.treatBlobsAsUTF8;
			}
			set
			{
				this.SetValue("TreatBlobsAsUTF8", value);
				this.treatBlobsAsUTF8 = value;
			}
		}

		// Token: 0x17000097 RID: 151
		// (get) Token: 0x06000205 RID: 517 RVA: 0x0000B0B0 File Offset: 0x0000A0B0
		// (set) Token: 0x06000206 RID: 518 RVA: 0x0000B0B8 File Offset: 0x0000A0B8
		[DisplayName("BlobAsUTF8IncludePattern")]
		[Description("Pattern that matches columns that should be treated as UTF8")]
		[Category("Advanced")]
		[RefreshProperties(RefreshProperties.All)]
		public string BlobAsUTF8IncludePattern
		{
			get
			{
				return this.blobAsUtf8IncludePattern;
			}
			set
			{
				this.SetValue("BlobAsUTF8IncludePattern", value);
				this.blobAsUtf8IncludePattern = value;
				this.blobAsUtf8IncludeRegex = null;
			}
		}

		// Token: 0x17000098 RID: 152
		// (get) Token: 0x06000207 RID: 519 RVA: 0x0000B0D4 File Offset: 0x0000A0D4
		// (set) Token: 0x06000208 RID: 520 RVA: 0x0000B0DC File Offset: 0x0000A0DC
		[RefreshProperties(RefreshProperties.All)]
		[Category("Advanced")]
		[Description("Pattern that matches columns that should not be treated as UTF8")]
		[DisplayName("BlobAsUTF8ExcludePattern")]
		public string BlobAsUTF8ExcludePattern
		{
			get
			{
				return this.blobAsUtf8ExcludePattern;
			}
			set
			{
				this.SetValue("BlobAsUTF8ExcludePattern", value);
				this.blobAsUtf8ExcludePattern = value;
				this.blobAsUtf8ExcludeRegex = null;
			}
		}

		// Token: 0x06000209 RID: 521 RVA: 0x0000B0F8 File Offset: 0x0000A0F8
		private static uint ConvertToUInt(object value)
		{
			uint result;
			try
			{
				uint num = (value as IConvertible).ToUInt32(CultureInfo.InvariantCulture);
				result = num;
			}
			catch (InvalidCastException)
			{
				throw new ArgumentException(Resources.ImproperValueFormat, value.ToString());
			}
			return result;
		}

		// Token: 0x0600020A RID: 522 RVA: 0x0000B140 File Offset: 0x0000A140
		private static bool ConvertToBool(object value)
		{
			if (!(value is string))
			{
				bool result;
				try
				{
					result = (value as IConvertible).ToBoolean(CultureInfo.InvariantCulture);
				}
				catch (InvalidCastException)
				{
					throw new ArgumentException(Resources.ImproperValueFormat, value.ToString());
				}
				return result;
			}
			string a = value.ToString().ToLower();
			if (a == "yes" || a == "true")
			{
				return true;
			}
			if (a == "no" || a == "false")
			{
				return false;
			}
			throw new ArgumentException(Resources.ImproperValueFormat, (string)value);
		}

		// Token: 0x0600020B RID: 523 RVA: 0x0000B1E0 File Offset: 0x0000A1E0
		private static MySqlConnectionProtocol ConvertToProtocol(object value)
		{
			try
			{
				if (value is MySqlConnectionProtocol)
				{
					return (MySqlConnectionProtocol)value;
				}
				return (MySqlConnectionProtocol)Enum.Parse(typeof(MySqlConnectionProtocol), value.ToString(), true);
			}
			catch (Exception)
			{
				if (value is string)
				{
					string a = (value as string).ToLower();
					if (a == "socket" || a == "tcp")
					{
						return MySqlConnectionProtocol.Sockets;
					}
					if (a == "pipe")
					{
						return MySqlConnectionProtocol.NamedPipe;
					}
					if (a == "unix")
					{
						return MySqlConnectionProtocol.UnixSocket;
					}
					if (a == "memory")
					{
						return MySqlConnectionProtocol.SharedMemory;
					}
				}
			}
			throw new ArgumentException(Resources.ImproperValueFormat, value.ToString());
		}

		// Token: 0x0600020C RID: 524 RVA: 0x0000B2AC File Offset: 0x0000A2AC
		private static MySqlDriverType ConvertToDriverType(object value)
		{
			if (value is MySqlDriverType)
			{
				return (MySqlDriverType)value;
			}
			return (MySqlDriverType)Enum.Parse(typeof(MySqlDriverType), value.ToString(), true);
		}

		// Token: 0x17000099 RID: 153
		// (get) Token: 0x0600020D RID: 525 RVA: 0x0000B2D8 File Offset: 0x0000A2D8
		internal Regex BlobAsUTF8IncludeRegex
		{
			get
			{
				if (this.blobAsUtf8IncludePattern == null)
				{
					return null;
				}
				if (this.blobAsUtf8IncludeRegex == null)
				{
					this.blobAsUtf8IncludeRegex = new Regex(this.blobAsUtf8IncludePattern);
				}
				return this.blobAsUtf8IncludeRegex;
			}
		}

		// Token: 0x1700009A RID: 154
		// (get) Token: 0x0600020E RID: 526 RVA: 0x0000B303 File Offset: 0x0000A303
		internal Regex BlobAsUTF8ExcludeRegex
		{
			get
			{
				if (this.blobAsUtf8ExcludePattern == null)
				{
					return null;
				}
				if (this.blobAsUtf8ExcludeRegex == null)
				{
					this.blobAsUtf8ExcludeRegex = new Regex(this.blobAsUtf8ExcludePattern);
				}
				return this.blobAsUtf8ExcludeRegex;
			}
		}

		// Token: 0x0600020F RID: 527 RVA: 0x0000B330 File Offset: 0x0000A330
		public string GetConnectionString(bool includePass)
		{
			if (includePass)
			{
				return this.originalConnectionString;
			}
			string text = this.persistConnString.ToString();
			return text.Remove(text.Length - 1, 1);
		}

		// Token: 0x06000210 RID: 528 RVA: 0x0000B364 File Offset: 0x0000A364
		public override void Clear()
		{
			base.Clear();
			this.persistConnString.Remove(0, this.persistConnString.Length);
			foreach (KeyValuePair<Keyword, object> keyValuePair in MySqlConnectionStringBuilder.defaultValues)
			{
				this.SetValue(keyValuePair.Key, keyValuePair.Value);
			}
		}

		// Token: 0x06000211 RID: 529 RVA: 0x0000B3E4 File Offset: 0x0000A3E4
		private static Keyword GetKey(string key)
		{
			string text = key.ToLower(CultureInfo.InvariantCulture);
			string key2;
			switch (key2 = text)
			{
			case "uid":
			case "username":
			case "user id":
			case "user name":
			case "userid":
			case "user":
				return Keyword.UserID;
			case "host":
			case "server":
			case "data source":
			case "datasource":
			case "address":
			case "addr":
			case "network address":
				return Keyword.Server;
			case "password":
			case "pwd":
				return Keyword.Password;
			case "useusageadvisor":
			case "usage advisor":
			case "use usage advisor":
				return Keyword.UseUsageAdvisor;
			case "character set":
			case "charset":
				return Keyword.CharacterSet;
			case "use compression":
			case "compress":
				return Keyword.Compress;
			case "pipe name":
			case "pipe":
				return Keyword.PipeName;
			case "logging":
				return Keyword.Logging;
			case "use old syntax":
			case "old syntax":
			case "oldsyntax":
				return Keyword.OldSyntax;
			case "shared memory name":
				return Keyword.SharedMemoryName;
			case "allow batch":
				return Keyword.AllowBatch;
			case "convert zero datetime":
			case "convertzerodatetime":
				return Keyword.ConvertZeroDatetime;
			case "persist security info":
				return Keyword.PersistSecurityInfo;
			case "initial catalog":
			case "database":
				return Keyword.Database;
			case "connection timeout":
			case "connect timeout":
				return Keyword.ConnectionTimeout;
			case "port":
				return Keyword.Port;
			case "pooling":
				return Keyword.Pooling;
			case "min pool size":
			case "minimum pool size":
				return Keyword.MinimumPoolSize;
			case "max pool size":
			case "maximum pool size":
				return Keyword.MaximumPoolSize;
			case "connection lifetime":
				return Keyword.ConnectionLifetime;
			case "driver":
				return Keyword.DriverType;
			case "protocol":
			case "connection protocol":
				return Keyword.Protocol;
			case "allow zero datetime":
			case "allowzerodatetime":
				return Keyword.AllowZeroDatetime;
			case "useperformancemonitor":
			case "use performance monitor":
				return Keyword.UsePerformanceMonitor;
			case "procedure cache size":
			case "procedurecachesize":
			case "procedure cache":
			case "procedurecache":
				return Keyword.ProcedureCacheSize;
			case "connection reset":
				return Keyword.ConnectionReset;
			case "ignore prepare":
				return Keyword.IgnorePrepare;
			case "encrypt":
				return Keyword.UseSSL;
			case "procedure bodies":
			case "use procedure bodies":
				return Keyword.UseProcedureBodies;
			case "auto enlist":
				return Keyword.AutoEnlist;
			case "respect binary flags":
				return Keyword.RespectBinaryFlags;
			case "blobasutf8excludepattern":
				return Keyword.BlobAsUTF8ExcludePattern;
			case "blobasutf8includepattern":
				return Keyword.BlobAsUTF8IncludePattern;
			case "treatblobsasutf8":
			case "treat blobs as utf8":
				return Keyword.TreatBlobsAsUTF8;
			case "default command timeout":
				return Keyword.DefaultCommandTimeout;
			case "treat tiny as boolean":
				return Keyword.TreatTinyAsBoolean;
			}
			throw new ArgumentException(Resources.KeywordNotSupported, key);
		}

		// Token: 0x06000212 RID: 530 RVA: 0x0000B924 File Offset: 0x0000A924
		private object GetValue(Keyword kw)
		{
			switch (kw)
			{
			case Keyword.UserID:
				return this.UserID;
			case Keyword.Password:
				return this.Password;
			case Keyword.Server:
				return this.Server;
			case Keyword.Port:
				return this.Port;
			case Keyword.UseUsageAdvisor:
				return this.UseUsageAdvisor;
			case Keyword.CharacterSet:
				return this.CharacterSet;
			case Keyword.Compress:
				return this.UseCompression;
			case Keyword.PipeName:
				return this.PipeName;
			case Keyword.Logging:
				return this.Logging;
			case Keyword.OldSyntax:
				return this.UseOldSyntax;
			case Keyword.SharedMemoryName:
				return this.SharedMemoryName;
			case Keyword.AllowBatch:
				return this.AllowBatch;
			case Keyword.ConvertZeroDatetime:
				return this.ConvertZeroDateTime;
			case Keyword.PersistSecurityInfo:
				return this.PersistSecurityInfo;
			case Keyword.Database:
				return this.Database;
			case Keyword.ConnectionTimeout:
				return this.ConnectionTimeout;
			case Keyword.Pooling:
				return this.Pooling;
			case Keyword.MinimumPoolSize:
				return this.MinimumPoolSize;
			case Keyword.MaximumPoolSize:
				return this.MaximumPoolSize;
			case Keyword.ConnectionLifetime:
				return this.ConnectionLifeTime;
			case Keyword.DriverType:
				return this.DriverType;
			case Keyword.Protocol:
				return this.ConnectionProtocol;
			case Keyword.ConnectionReset:
				return this.ConnectionReset;
			case Keyword.AllowZeroDatetime:
				return this.AllowZeroDateTime;
			case Keyword.UsePerformanceMonitor:
				return this.UsePerformanceMonitor;
			case Keyword.ProcedureCacheSize:
				return this.ProcedureCacheSize;
			case Keyword.IgnorePrepare:
				return this.IgnorePrepare;
			case Keyword.UseSSL:
				return this.UseSSL;
			case Keyword.UseProcedureBodies:
				return this.UseProcedureBodies;
			case Keyword.AutoEnlist:
				return this.AutoEnlist;
			case Keyword.RespectBinaryFlags:
				return this.RespectBinaryFlags;
			case Keyword.TreatBlobsAsUTF8:
				return this.TreatBlobsAsUTF8;
			case Keyword.BlobAsUTF8IncludePattern:
				return this.blobAsUtf8IncludePattern;
			case Keyword.BlobAsUTF8ExcludePattern:
				return this.blobAsUtf8ExcludePattern;
			case Keyword.DefaultCommandTimeout:
				return this.defaultCommandTimeout;
			case Keyword.TreatTinyAsBoolean:
				return this.treatTinyAsBoolean;
			default:
				return null;
			}
		}

		// Token: 0x06000213 RID: 531 RVA: 0x0000BB54 File Offset: 0x0000AB54
		private void SetValue(string keyword, object value)
		{
			if (value == null)
			{
				throw new ArgumentException(Resources.KeywordNoNull, keyword);
			}
			Keyword key = MySqlConnectionStringBuilder.GetKey(keyword);
			this.SetValue(key, value);
			base[keyword] = value;
			if (key != Keyword.Password)
			{
				this.persistConnString.AppendFormat(CultureInfo.InvariantCulture, "{0}={1};", new object[]
				{
					keyword,
					value
				});
			}
		}

		// Token: 0x06000214 RID: 532 RVA: 0x0000BBB4 File Offset: 0x0000ABB4
		private void SetValue(Keyword kw, object value)
		{
			switch (kw)
			{
			case Keyword.UserID:
				this.userId = (string)value;
				return;
			case Keyword.Password:
				this.password = (string)value;
				return;
			case Keyword.Server:
				this.server = (string)value;
				return;
			case Keyword.Port:
				this.port = MySqlConnectionStringBuilder.ConvertToUInt(value);
				return;
			case Keyword.UseUsageAdvisor:
				this.useUsageAdvisor = MySqlConnectionStringBuilder.ConvertToBool(value);
				return;
			case Keyword.CharacterSet:
				this.charSet = (string)value;
				return;
			case Keyword.Compress:
				this.compress = MySqlConnectionStringBuilder.ConvertToBool(value);
				return;
			case Keyword.PipeName:
				this.pipeName = (string)value;
				return;
			case Keyword.Logging:
				this.logging = MySqlConnectionStringBuilder.ConvertToBool(value);
				return;
			case Keyword.OldSyntax:
				this.oldSyntax = MySqlConnectionStringBuilder.ConvertToBool(value);
				return;
			case Keyword.SharedMemoryName:
				this.sharedMemName = (string)value;
				return;
			case Keyword.AllowBatch:
				this.allowBatch = MySqlConnectionStringBuilder.ConvertToBool(value);
				return;
			case Keyword.ConvertZeroDatetime:
				this.convertZeroDatetime = MySqlConnectionStringBuilder.ConvertToBool(value);
				return;
			case Keyword.PersistSecurityInfo:
				this.persistSI = MySqlConnectionStringBuilder.ConvertToBool(value);
				return;
			case Keyword.Database:
				this.database = (string)value;
				return;
			case Keyword.ConnectionTimeout:
				this.connectionTimeout = MySqlConnectionStringBuilder.ConvertToUInt(value);
				return;
			case Keyword.Pooling:
				this.pooling = MySqlConnectionStringBuilder.ConvertToBool(value);
				return;
			case Keyword.MinimumPoolSize:
				this.minPoolSize = MySqlConnectionStringBuilder.ConvertToUInt(value);
				return;
			case Keyword.MaximumPoolSize:
				this.maxPoolSize = MySqlConnectionStringBuilder.ConvertToUInt(value);
				return;
			case Keyword.ConnectionLifetime:
				this.connectionLifetime = MySqlConnectionStringBuilder.ConvertToUInt(value);
				return;
			case Keyword.DriverType:
				this.driverType = MySqlConnectionStringBuilder.ConvertToDriverType(value);
				return;
			case Keyword.Protocol:
				this.protocol = MySqlConnectionStringBuilder.ConvertToProtocol(value);
				return;
			case Keyword.ConnectionReset:
				this.connectionReset = MySqlConnectionStringBuilder.ConvertToBool(value);
				return;
			case Keyword.AllowZeroDatetime:
				this.allowZeroDatetime = MySqlConnectionStringBuilder.ConvertToBool(value);
				return;
			case Keyword.UsePerformanceMonitor:
				this.usePerfMon = MySqlConnectionStringBuilder.ConvertToBool(value);
				return;
			case Keyword.ProcedureCacheSize:
				this.procCacheSize = MySqlConnectionStringBuilder.ConvertToUInt(value);
				return;
			case Keyword.IgnorePrepare:
				this.ignorePrepare = MySqlConnectionStringBuilder.ConvertToBool(value);
				return;
			case Keyword.UseSSL:
				this.useSSL = MySqlConnectionStringBuilder.ConvertToBool(value);
				return;
			case Keyword.UseProcedureBodies:
				this.useProcedureBodies = MySqlConnectionStringBuilder.ConvertToBool(value);
				return;
			case Keyword.AutoEnlist:
				this.autoEnlist = MySqlConnectionStringBuilder.ConvertToBool(value);
				return;
			case Keyword.RespectBinaryFlags:
				this.respectBinaryFlags = MySqlConnectionStringBuilder.ConvertToBool(value);
				return;
			case Keyword.TreatBlobsAsUTF8:
				this.treatBlobsAsUTF8 = MySqlConnectionStringBuilder.ConvertToBool(value);
				return;
			case Keyword.BlobAsUTF8IncludePattern:
				this.blobAsUtf8IncludePattern = (string)value;
				return;
			case Keyword.BlobAsUTF8ExcludePattern:
				this.blobAsUtf8ExcludePattern = (string)value;
				return;
			case Keyword.DefaultCommandTimeout:
				this.defaultCommandTimeout = MySqlConnectionStringBuilder.ConvertToUInt(value);
				return;
			case Keyword.TreatTinyAsBoolean:
				this.treatTinyAsBoolean = MySqlConnectionStringBuilder.ConvertToBool(value);
				return;
			default:
				return;
			}
		}

		// Token: 0x1700009B RID: 155
		public override object this[string keyword]
		{
			get
			{
				Keyword key = MySqlConnectionStringBuilder.GetKey(keyword);
				return this.GetValue(key);
			}
			set
			{
				if (value == null)
				{
					this.Remove(keyword);
					return;
				}
				this.SetValue(keyword, value);
			}
		}

		// Token: 0x06000217 RID: 535 RVA: 0x0000BE64 File Offset: 0x0000AE64
		protected override void GetProperties(Hashtable propertyDescriptors)
		{
			base.GetProperties(propertyDescriptors);
			PropertyDescriptor propertyDescriptor = (PropertyDescriptor)propertyDescriptors["Connection Protocol"];
			Attribute[] array = new Attribute[propertyDescriptor.Attributes.Count];
			propertyDescriptor.Attributes.CopyTo(array, 0);
			ConnectionProtocolDescriptor value = new ConnectionProtocolDescriptor(propertyDescriptor.Name, array);
			propertyDescriptors["Connection Protocol"] = value;
		}

		// Token: 0x06000218 RID: 536 RVA: 0x0000BEC0 File Offset: 0x0000AEC0
		public override bool Remove(string keyword)
		{
			Keyword key = MySqlConnectionStringBuilder.GetKey(keyword);
			this.SetValue(key, MySqlConnectionStringBuilder.defaultValues[key]);
			return base.Remove(keyword);
		}

		// Token: 0x06000219 RID: 537 RVA: 0x0000BEF0 File Offset: 0x0000AEF0
		public override bool TryGetValue(string keyword, out object value)
		{
			try
			{
				Keyword key = MySqlConnectionStringBuilder.GetKey(keyword);
				value = this.GetValue(key);
				return true;
			}
			catch (ArgumentException)
			{
			}
			value = null;
			return false;
		}

		// Token: 0x0400018A RID: 394
		private static Dictionary<Keyword, object> defaultValues = new Dictionary<Keyword, object>();

		// Token: 0x0400018B RID: 395
		private string userId;

		// Token: 0x0400018C RID: 396
		private string password;

		// Token: 0x0400018D RID: 397
		private string server;

		// Token: 0x0400018E RID: 398
		private string database;

		// Token: 0x0400018F RID: 399
		private string sharedMemName;

		// Token: 0x04000190 RID: 400
		private string pipeName;

		// Token: 0x04000191 RID: 401
		private string charSet;

		// Token: 0x04000192 RID: 402
		private string originalConnectionString;

		// Token: 0x04000193 RID: 403
		private StringBuilder persistConnString;

		// Token: 0x04000194 RID: 404
		private uint port;

		// Token: 0x04000195 RID: 405
		private uint connectionTimeout;

		// Token: 0x04000196 RID: 406
		private uint minPoolSize;

		// Token: 0x04000197 RID: 407
		private uint maxPoolSize;

		// Token: 0x04000198 RID: 408
		private uint procCacheSize;

		// Token: 0x04000199 RID: 409
		private uint connectionLifetime;

		// Token: 0x0400019A RID: 410
		private MySqlConnectionProtocol protocol;

		// Token: 0x0400019B RID: 411
		private MySqlDriverType driverType;

		// Token: 0x0400019C RID: 412
		private bool compress;

		// Token: 0x0400019D RID: 413
		private bool connectionReset;

		// Token: 0x0400019E RID: 414
		private bool allowBatch;

		// Token: 0x0400019F RID: 415
		private bool logging;

		// Token: 0x040001A0 RID: 416
		private bool oldSyntax;

		// Token: 0x040001A1 RID: 417
		private bool persistSI;

		// Token: 0x040001A2 RID: 418
		private bool usePerfMon;

		// Token: 0x040001A3 RID: 419
		private bool pooling;

		// Token: 0x040001A4 RID: 420
		private bool allowZeroDatetime;

		// Token: 0x040001A5 RID: 421
		private bool convertZeroDatetime;

		// Token: 0x040001A6 RID: 422
		private bool useUsageAdvisor;

		// Token: 0x040001A7 RID: 423
		private bool useSSL;

		// Token: 0x040001A8 RID: 424
		private bool ignorePrepare;

		// Token: 0x040001A9 RID: 425
		private bool useProcedureBodies;

		// Token: 0x040001AA RID: 426
		private bool autoEnlist;

		// Token: 0x040001AB RID: 427
		private bool respectBinaryFlags;

		// Token: 0x040001AC RID: 428
		private bool treatBlobsAsUTF8;

		// Token: 0x040001AD RID: 429
		private string blobAsUtf8IncludePattern;

		// Token: 0x040001AE RID: 430
		private string blobAsUtf8ExcludePattern;

		// Token: 0x040001AF RID: 431
		private Regex blobAsUtf8ExcludeRegex;

		// Token: 0x040001B0 RID: 432
		private Regex blobAsUtf8IncludeRegex;

		// Token: 0x040001B1 RID: 433
		private uint defaultCommandTimeout;

		// Token: 0x040001B2 RID: 434
		private bool treatTinyAsBoolean;
	}
}
