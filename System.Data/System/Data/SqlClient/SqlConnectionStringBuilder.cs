using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.Design.Serialization;
using System.Data.Common;
using System.Globalization;
using System.Reflection;

namespace System.Data.SqlClient
{
	// Token: 0x020001BF RID: 447
	[TypeConverter(typeof(SqlConnectionStringBuilder.SqlConnectionStringBuilderConverter))]
	[DefaultProperty("DataSource")]
	public sealed class SqlConnectionStringBuilder : DbConnectionStringBuilder
	{
		// Token: 0x06001B2F RID: 6959 RVA: 0x000C0A7C File Offset: 0x000BFE7C
		static SqlConnectionStringBuilder()
		{
			string[] array = new string[38];
			array[31] = "ApplicationIntent";
			array[25] = "Application Name";
			array[13] = "Asynchronous Processing";
			array[2] = "AttachDbFilename";
			array[12] = "PoolBlockingPeriod";
			array[14] = "Connection Reset";
			array[29] = "Context Connection";
			array[17] = "Connect Timeout";
			array[26] = "Current Language";
			array[0] = "Data Source";
			array[18] = "Encrypt";
			array[8] = "Enlist";
			array[1] = "Failover Partner";
			array[3] = "Initial Catalog";
			array[4] = "Integrated Security";
			array[20] = "Load Balance Timeout";
			array[11] = "Max Pool Size";
			array[10] = "Min Pool Size";
			array[15] = "MultipleActiveResultSets";
			array[32] = "MultiSubnetFailover";
			array[33] = "TransparentNetworkIPResolution";
			array[21] = "Network Library";
			array[22] = "Packet Size";
			array[7] = "Password";
			array[5] = "Persist Security Info";
			array[9] = "Pooling";
			array[16] = "Replication";
			array[30] = "Transaction Binding";
			array[19] = "TrustServerCertificate";
			array[23] = "Type System Version";
			array[6] = "User ID";
			array[28] = "User Instance";
			array[27] = "Workstation ID";
			array[34] = "ConnectRetryCount";
			array[35] = "ConnectRetryInterval";
			array[24] = "Authentication";
			array[36] = "Column Encryption Setting";
			array[37] = "Enclave Attestation Url";
			SqlConnectionStringBuilder._validKeywords = array;
			SqlConnectionStringBuilder._keywords = new Dictionary<string, SqlConnectionStringBuilder.Keywords>(59, StringComparer.OrdinalIgnoreCase)
			{
				{
					"ApplicationIntent",
					SqlConnectionStringBuilder.Keywords.ApplicationIntent
				},
				{
					"Application Name",
					SqlConnectionStringBuilder.Keywords.ApplicationName
				},
				{
					"Asynchronous Processing",
					SqlConnectionStringBuilder.Keywords.AsynchronousProcessing
				},
				{
					"AttachDbFilename",
					SqlConnectionStringBuilder.Keywords.AttachDBFilename
				},
				{
					"PoolBlockingPeriod",
					SqlConnectionStringBuilder.Keywords.PoolBlockingPeriod
				},
				{
					"Connect Timeout",
					SqlConnectionStringBuilder.Keywords.ConnectTimeout
				},
				{
					"Connection Reset",
					SqlConnectionStringBuilder.Keywords.ConnectionReset
				},
				{
					"Context Connection",
					SqlConnectionStringBuilder.Keywords.ContextConnection
				},
				{
					"Current Language",
					SqlConnectionStringBuilder.Keywords.CurrentLanguage
				},
				{
					"Data Source",
					SqlConnectionStringBuilder.Keywords.DataSource
				},
				{
					"Encrypt",
					SqlConnectionStringBuilder.Keywords.Encrypt
				},
				{
					"Enlist",
					SqlConnectionStringBuilder.Keywords.Enlist
				},
				{
					"Failover Partner",
					SqlConnectionStringBuilder.Keywords.FailoverPartner
				},
				{
					"Initial Catalog",
					SqlConnectionStringBuilder.Keywords.InitialCatalog
				},
				{
					"Integrated Security",
					SqlConnectionStringBuilder.Keywords.IntegratedSecurity
				},
				{
					"Load Balance Timeout",
					SqlConnectionStringBuilder.Keywords.LoadBalanceTimeout
				},
				{
					"MultipleActiveResultSets",
					SqlConnectionStringBuilder.Keywords.MultipleActiveResultSets
				},
				{
					"Max Pool Size",
					SqlConnectionStringBuilder.Keywords.MaxPoolSize
				},
				{
					"Min Pool Size",
					SqlConnectionStringBuilder.Keywords.MinPoolSize
				},
				{
					"MultiSubnetFailover",
					SqlConnectionStringBuilder.Keywords.MultiSubnetFailover
				},
				{
					"TransparentNetworkIPResolution",
					SqlConnectionStringBuilder.Keywords.TransparentNetworkIPResolution
				},
				{
					"Network Library",
					SqlConnectionStringBuilder.Keywords.NetworkLibrary
				},
				{
					"Packet Size",
					SqlConnectionStringBuilder.Keywords.PacketSize
				},
				{
					"Password",
					SqlConnectionStringBuilder.Keywords.Password
				},
				{
					"Persist Security Info",
					SqlConnectionStringBuilder.Keywords.PersistSecurityInfo
				},
				{
					"Pooling",
					SqlConnectionStringBuilder.Keywords.Pooling
				},
				{
					"Replication",
					SqlConnectionStringBuilder.Keywords.Replication
				},
				{
					"Transaction Binding",
					SqlConnectionStringBuilder.Keywords.TransactionBinding
				},
				{
					"TrustServerCertificate",
					SqlConnectionStringBuilder.Keywords.TrustServerCertificate
				},
				{
					"Type System Version",
					SqlConnectionStringBuilder.Keywords.TypeSystemVersion
				},
				{
					"User ID",
					SqlConnectionStringBuilder.Keywords.UserID
				},
				{
					"User Instance",
					SqlConnectionStringBuilder.Keywords.UserInstance
				},
				{
					"Workstation ID",
					SqlConnectionStringBuilder.Keywords.WorkstationID
				},
				{
					"ConnectRetryCount",
					SqlConnectionStringBuilder.Keywords.ConnectRetryCount
				},
				{
					"ConnectRetryInterval",
					SqlConnectionStringBuilder.Keywords.ConnectRetryInterval
				},
				{
					"Authentication",
					SqlConnectionStringBuilder.Keywords.Authentication
				},
				{
					"Column Encryption Setting",
					SqlConnectionStringBuilder.Keywords.ColumnEncryptionSetting
				},
				{
					"Enclave Attestation Url",
					SqlConnectionStringBuilder.Keywords.EnclaveAttestationUrl
				},
				{
					"app",
					SqlConnectionStringBuilder.Keywords.ApplicationName
				},
				{
					"async",
					SqlConnectionStringBuilder.Keywords.AsynchronousProcessing
				},
				{
					"extended properties",
					SqlConnectionStringBuilder.Keywords.AttachDBFilename
				},
				{
					"initial file name",
					SqlConnectionStringBuilder.Keywords.AttachDBFilename
				},
				{
					"connection timeout",
					SqlConnectionStringBuilder.Keywords.ConnectTimeout
				},
				{
					"timeout",
					SqlConnectionStringBuilder.Keywords.ConnectTimeout
				},
				{
					"language",
					SqlConnectionStringBuilder.Keywords.CurrentLanguage
				},
				{
					"addr",
					SqlConnectionStringBuilder.Keywords.DataSource
				},
				{
					"address",
					SqlConnectionStringBuilder.Keywords.DataSource
				},
				{
					"network address",
					SqlConnectionStringBuilder.Keywords.DataSource
				},
				{
					"server",
					SqlConnectionStringBuilder.Keywords.DataSource
				},
				{
					"database",
					SqlConnectionStringBuilder.Keywords.InitialCatalog
				},
				{
					"trusted_connection",
					SqlConnectionStringBuilder.Keywords.IntegratedSecurity
				},
				{
					"connection lifetime",
					SqlConnectionStringBuilder.Keywords.LoadBalanceTimeout
				},
				{
					"net",
					SqlConnectionStringBuilder.Keywords.NetworkLibrary
				},
				{
					"network",
					SqlConnectionStringBuilder.Keywords.NetworkLibrary
				},
				{
					"pwd",
					SqlConnectionStringBuilder.Keywords.Password
				},
				{
					"persistsecurityinfo",
					SqlConnectionStringBuilder.Keywords.PersistSecurityInfo
				},
				{
					"uid",
					SqlConnectionStringBuilder.Keywords.UserID
				},
				{
					"user",
					SqlConnectionStringBuilder.Keywords.UserID
				},
				{
					"wsid",
					SqlConnectionStringBuilder.Keywords.WorkstationID
				}
			};
		}

		// Token: 0x06001B30 RID: 6960 RVA: 0x000C0EE4 File Offset: 0x000C02E4
		public SqlConnectionStringBuilder() : this(null)
		{
		}

		// Token: 0x06001B31 RID: 6961 RVA: 0x000C0EF8 File Offset: 0x000C02F8
		public SqlConnectionStringBuilder(string connectionString)
		{
			if (!ADP.IsEmpty(connectionString))
			{
				base.ConnectionString = connectionString;
			}
		}

		// Token: 0x17000410 RID: 1040
		public override object this[string keyword]
		{
			get
			{
				SqlConnectionStringBuilder.Keywords index = this.GetIndex(keyword);
				return this.GetAt(index);
			}
			set
			{
				if (value == null)
				{
					this.Remove(keyword);
					return;
				}
				switch (this.GetIndex(keyword))
				{
				case SqlConnectionStringBuilder.Keywords.DataSource:
					this.DataSource = SqlConnectionStringBuilder.ConvertToString(value);
					return;
				case SqlConnectionStringBuilder.Keywords.FailoverPartner:
					this.FailoverPartner = SqlConnectionStringBuilder.ConvertToString(value);
					return;
				case SqlConnectionStringBuilder.Keywords.AttachDBFilename:
					this.AttachDBFilename = SqlConnectionStringBuilder.ConvertToString(value);
					return;
				case SqlConnectionStringBuilder.Keywords.InitialCatalog:
					this.InitialCatalog = SqlConnectionStringBuilder.ConvertToString(value);
					return;
				case SqlConnectionStringBuilder.Keywords.IntegratedSecurity:
					this.IntegratedSecurity = SqlConnectionStringBuilder.ConvertToIntegratedSecurity(value);
					return;
				case SqlConnectionStringBuilder.Keywords.PersistSecurityInfo:
					this.PersistSecurityInfo = SqlConnectionStringBuilder.ConvertToBoolean(value);
					return;
				case SqlConnectionStringBuilder.Keywords.UserID:
					this.UserID = SqlConnectionStringBuilder.ConvertToString(value);
					return;
				case SqlConnectionStringBuilder.Keywords.Password:
					this.Password = SqlConnectionStringBuilder.ConvertToString(value);
					return;
				case SqlConnectionStringBuilder.Keywords.Enlist:
					this.Enlist = SqlConnectionStringBuilder.ConvertToBoolean(value);
					return;
				case SqlConnectionStringBuilder.Keywords.Pooling:
					this.Pooling = SqlConnectionStringBuilder.ConvertToBoolean(value);
					return;
				case SqlConnectionStringBuilder.Keywords.MinPoolSize:
					this.MinPoolSize = SqlConnectionStringBuilder.ConvertToInt32(value);
					return;
				case SqlConnectionStringBuilder.Keywords.MaxPoolSize:
					this.MaxPoolSize = SqlConnectionStringBuilder.ConvertToInt32(value);
					return;
				case SqlConnectionStringBuilder.Keywords.PoolBlockingPeriod:
					this.PoolBlockingPeriod = SqlConnectionStringBuilder.ConvertToPoolBlockingPeriod(keyword, value);
					return;
				case SqlConnectionStringBuilder.Keywords.AsynchronousProcessing:
					this.AsynchronousProcessing = SqlConnectionStringBuilder.ConvertToBoolean(value);
					return;
				case SqlConnectionStringBuilder.Keywords.ConnectionReset:
					this.ConnectionReset = SqlConnectionStringBuilder.ConvertToBoolean(value);
					return;
				case SqlConnectionStringBuilder.Keywords.MultipleActiveResultSets:
					this.MultipleActiveResultSets = SqlConnectionStringBuilder.ConvertToBoolean(value);
					return;
				case SqlConnectionStringBuilder.Keywords.Replication:
					this.Replication = SqlConnectionStringBuilder.ConvertToBoolean(value);
					return;
				case SqlConnectionStringBuilder.Keywords.ConnectTimeout:
					this.ConnectTimeout = SqlConnectionStringBuilder.ConvertToInt32(value);
					return;
				case SqlConnectionStringBuilder.Keywords.Encrypt:
					this.Encrypt = SqlConnectionStringBuilder.ConvertToBoolean(value);
					return;
				case SqlConnectionStringBuilder.Keywords.TrustServerCertificate:
					this.TrustServerCertificate = SqlConnectionStringBuilder.ConvertToBoolean(value);
					return;
				case SqlConnectionStringBuilder.Keywords.LoadBalanceTimeout:
					this.LoadBalanceTimeout = SqlConnectionStringBuilder.ConvertToInt32(value);
					return;
				case SqlConnectionStringBuilder.Keywords.NetworkLibrary:
					this.NetworkLibrary = SqlConnectionStringBuilder.ConvertToString(value);
					return;
				case SqlConnectionStringBuilder.Keywords.PacketSize:
					this.PacketSize = SqlConnectionStringBuilder.ConvertToInt32(value);
					return;
				case SqlConnectionStringBuilder.Keywords.TypeSystemVersion:
					this.TypeSystemVersion = SqlConnectionStringBuilder.ConvertToString(value);
					return;
				case SqlConnectionStringBuilder.Keywords.Authentication:
					this.Authentication = SqlConnectionStringBuilder.ConvertToAuthenticationType(keyword, value);
					return;
				case SqlConnectionStringBuilder.Keywords.ApplicationName:
					this.ApplicationName = SqlConnectionStringBuilder.ConvertToString(value);
					return;
				case SqlConnectionStringBuilder.Keywords.CurrentLanguage:
					this.CurrentLanguage = SqlConnectionStringBuilder.ConvertToString(value);
					return;
				case SqlConnectionStringBuilder.Keywords.WorkstationID:
					this.WorkstationID = SqlConnectionStringBuilder.ConvertToString(value);
					return;
				case SqlConnectionStringBuilder.Keywords.UserInstance:
					this.UserInstance = SqlConnectionStringBuilder.ConvertToBoolean(value);
					return;
				case SqlConnectionStringBuilder.Keywords.ContextConnection:
					this.ContextConnection = SqlConnectionStringBuilder.ConvertToBoolean(value);
					return;
				case SqlConnectionStringBuilder.Keywords.TransactionBinding:
					this.TransactionBinding = SqlConnectionStringBuilder.ConvertToString(value);
					return;
				case SqlConnectionStringBuilder.Keywords.ApplicationIntent:
					this.ApplicationIntent = SqlConnectionStringBuilder.ConvertToApplicationIntent(keyword, value);
					return;
				case SqlConnectionStringBuilder.Keywords.MultiSubnetFailover:
					this.MultiSubnetFailover = SqlConnectionStringBuilder.ConvertToBoolean(value);
					return;
				case SqlConnectionStringBuilder.Keywords.TransparentNetworkIPResolution:
					this.TransparentNetworkIPResolution = SqlConnectionStringBuilder.ConvertToBoolean(value);
					return;
				case SqlConnectionStringBuilder.Keywords.ConnectRetryCount:
					this.ConnectRetryCount = SqlConnectionStringBuilder.ConvertToInt32(value);
					return;
				case SqlConnectionStringBuilder.Keywords.ConnectRetryInterval:
					this.ConnectRetryInterval = SqlConnectionStringBuilder.ConvertToInt32(value);
					return;
				case SqlConnectionStringBuilder.Keywords.ColumnEncryptionSetting:
					this.ColumnEncryptionSetting = SqlConnectionStringBuilder.ConvertToColumnEncryptionSetting(keyword, value);
					return;
				case SqlConnectionStringBuilder.Keywords.EnclaveAttestationUrl:
					this.EnclaveAttestationUrl = SqlConnectionStringBuilder.ConvertToString(value);
					return;
				default:
					throw ADP.KeywordNotSupported(keyword);
				}
			}
		}

		// Token: 0x17000411 RID: 1041
		// (get) Token: 0x06001B34 RID: 6964 RVA: 0x000C12E8 File Offset: 0x000C06E8
		// (set) Token: 0x06001B35 RID: 6965 RVA: 0x000C12FC File Offset: 0x000C06FC
		[RefreshProperties(RefreshProperties.All)]
		[DisplayName("ApplicationIntent")]
		[ResCategory("DataCategory_Initialization")]
		[ResDescription("DbConnectionString_ApplicationIntent")]
		public ApplicationIntent ApplicationIntent
		{
			get
			{
				return this._applicationIntent;
			}
			set
			{
				if (!DbConnectionStringBuilderUtil.IsValidApplicationIntentValue(value))
				{
					throw ADP.InvalidEnumerationValue(typeof(ApplicationIntent), (int)value);
				}
				this.SetApplicationIntentValue(value);
				this._applicationIntent = value;
			}
		}

		// Token: 0x17000412 RID: 1042
		// (get) Token: 0x06001B36 RID: 6966 RVA: 0x000C1330 File Offset: 0x000C0730
		// (set) Token: 0x06001B37 RID: 6967 RVA: 0x000C1344 File Offset: 0x000C0744
		[ResCategory("DataCategory_Context")]
		[DisplayName("Application Name")]
		[RefreshProperties(RefreshProperties.All)]
		[ResDescription("DbConnectionString_ApplicationName")]
		public string ApplicationName
		{
			get
			{
				return this._applicationName;
			}
			set
			{
				this.SetValue("Application Name", value);
				this._applicationName = value;
			}
		}

		// Token: 0x17000413 RID: 1043
		// (get) Token: 0x06001B38 RID: 6968 RVA: 0x000C1364 File Offset: 0x000C0764
		// (set) Token: 0x06001B39 RID: 6969 RVA: 0x000C1378 File Offset: 0x000C0778
		[DisplayName("Asynchronous Processing")]
		[RefreshProperties(RefreshProperties.All)]
		[ResCategory("DataCategory_Initialization")]
		[ResDescription("DbConnectionString_AsynchronousProcessing")]
		public bool AsynchronousProcessing
		{
			get
			{
				return this._asynchronousProcessing;
			}
			set
			{
				this.SetValue("Asynchronous Processing", value);
				this._asynchronousProcessing = value;
			}
		}

		// Token: 0x17000414 RID: 1044
		// (get) Token: 0x06001B3A RID: 6970 RVA: 0x000C1398 File Offset: 0x000C0798
		// (set) Token: 0x06001B3B RID: 6971 RVA: 0x000C13AC File Offset: 0x000C07AC
		[RefreshProperties(RefreshProperties.All)]
		[ResDescription("DbConnectionString_AttachDBFilename")]
		[Editor("System.Windows.Forms.Design.FileNameEditor, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", "System.Drawing.Design.UITypeEditor, System.Drawing, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a")]
		[DisplayName("AttachDbFilename")]
		[ResCategory("DataCategory_Source")]
		public string AttachDBFilename
		{
			get
			{
				return this._attachDBFilename;
			}
			set
			{
				this.SetValue("AttachDbFilename", value);
				this._attachDBFilename = value;
			}
		}

		// Token: 0x17000415 RID: 1045
		// (get) Token: 0x06001B3C RID: 6972 RVA: 0x000C13CC File Offset: 0x000C07CC
		// (set) Token: 0x06001B3D RID: 6973 RVA: 0x000C13E0 File Offset: 0x000C07E0
		[RefreshProperties(RefreshProperties.All)]
		[DisplayName("PoolBlockingPeriod")]
		[ResCategory("DataCategory_Pooling")]
		[ResDescription("DbConnectionString_PoolBlockingPeriod")]
		public PoolBlockingPeriod PoolBlockingPeriod
		{
			get
			{
				return this._poolBlockingPeriod;
			}
			set
			{
				if (!DbConnectionStringBuilderUtil.IsValidPoolBlockingPeriodValue(value))
				{
					throw ADP.InvalidEnumerationValue(typeof(PoolBlockingPeriod), (int)value);
				}
				this.SetPoolBlockingPeriodValue(value);
				this._poolBlockingPeriod = value;
			}
		}

		// Token: 0x17000416 RID: 1046
		// (get) Token: 0x06001B3E RID: 6974 RVA: 0x000C1414 File Offset: 0x000C0814
		// (set) Token: 0x06001B3F RID: 6975 RVA: 0x000C1428 File Offset: 0x000C0828
		[Obsolete("ConnectionReset has been deprecated.  SqlConnection will ignore the 'connection reset' keyword and always reset the connection")]
		[RefreshProperties(RefreshProperties.All)]
		[Browsable(false)]
		[DisplayName("Connection Reset")]
		[ResCategory("DataCategory_Pooling")]
		[ResDescription("DbConnectionString_ConnectionReset")]
		public bool ConnectionReset
		{
			get
			{
				return this._connectionReset;
			}
			set
			{
				this.SetValue("Connection Reset", value);
				this._connectionReset = value;
			}
		}

		// Token: 0x17000417 RID: 1047
		// (get) Token: 0x06001B40 RID: 6976 RVA: 0x000C1448 File Offset: 0x000C0848
		// (set) Token: 0x06001B41 RID: 6977 RVA: 0x000C145C File Offset: 0x000C085C
		[ResCategory("DataCategory_Source")]
		[RefreshProperties(RefreshProperties.All)]
		[DisplayName("Context Connection")]
		[ResDescription("DbConnectionString_ContextConnection")]
		public bool ContextConnection
		{
			get
			{
				return this._contextConnection;
			}
			set
			{
				this.SetValue("Context Connection", value);
				this._contextConnection = value;
			}
		}

		// Token: 0x17000418 RID: 1048
		// (get) Token: 0x06001B42 RID: 6978 RVA: 0x000C147C File Offset: 0x000C087C
		// (set) Token: 0x06001B43 RID: 6979 RVA: 0x000C1490 File Offset: 0x000C0890
		[DisplayName("Connect Timeout")]
		[ResDescription("DbConnectionString_ConnectTimeout")]
		[RefreshProperties(RefreshProperties.All)]
		[ResCategory("DataCategory_Initialization")]
		public int ConnectTimeout
		{
			get
			{
				return this._connectTimeout;
			}
			set
			{
				if (value < 0)
				{
					throw ADP.InvalidConnectionOptionValue("Connect Timeout");
				}
				this.SetValue("Connect Timeout", value);
				this._connectTimeout = value;
			}
		}

		// Token: 0x17000419 RID: 1049
		// (get) Token: 0x06001B44 RID: 6980 RVA: 0x000C14C0 File Offset: 0x000C08C0
		// (set) Token: 0x06001B45 RID: 6981 RVA: 0x000C14D4 File Offset: 0x000C08D4
		[ResDescription("DbConnectionString_CurrentLanguage")]
		[RefreshProperties(RefreshProperties.All)]
		[DisplayName("Current Language")]
		[ResCategory("DataCategory_Initialization")]
		public string CurrentLanguage
		{
			get
			{
				return this._currentLanguage;
			}
			set
			{
				this.SetValue("Current Language", value);
				this._currentLanguage = value;
			}
		}

		// Token: 0x1700041A RID: 1050
		// (get) Token: 0x06001B46 RID: 6982 RVA: 0x000C14F4 File Offset: 0x000C08F4
		// (set) Token: 0x06001B47 RID: 6983 RVA: 0x000C1508 File Offset: 0x000C0908
		[ResCategory("DataCategory_Source")]
		[TypeConverter(typeof(SqlConnectionStringBuilder.SqlDataSourceConverter))]
		[RefreshProperties(RefreshProperties.All)]
		[ResDescription("DbConnectionString_DataSource")]
		[DisplayName("Data Source")]
		public string DataSource
		{
			get
			{
				return this._dataSource;
			}
			set
			{
				this.SetValue("Data Source", value);
				this._dataSource = value;
			}
		}

		// Token: 0x1700041B RID: 1051
		// (get) Token: 0x06001B48 RID: 6984 RVA: 0x000C1528 File Offset: 0x000C0928
		// (set) Token: 0x06001B49 RID: 6985 RVA: 0x000C153C File Offset: 0x000C093C
		[ResCategory("DataCategory_Security")]
		[RefreshProperties(RefreshProperties.All)]
		[DisplayName("Encrypt")]
		[ResDescription("DbConnectionString_Encrypt")]
		public bool Encrypt
		{
			get
			{
				return this._encrypt;
			}
			set
			{
				this.SetValue("Encrypt", value);
				this._encrypt = value;
			}
		}

		// Token: 0x1700041C RID: 1052
		// (get) Token: 0x06001B4A RID: 6986 RVA: 0x000C155C File Offset: 0x000C095C
		// (set) Token: 0x06001B4B RID: 6987 RVA: 0x000C1570 File Offset: 0x000C0970
		[RefreshProperties(RefreshProperties.All)]
		[ResCategory("DataCategory_Security")]
		[ResDescription("TCE_DbConnectionString_ColumnEncryptionSetting")]
		[DisplayName("Column Encryption Setting")]
		public SqlConnectionColumnEncryptionSetting ColumnEncryptionSetting
		{
			get
			{
				return this._columnEncryptionSetting;
			}
			set
			{
				if (!DbConnectionStringBuilderUtil.IsValidColumnEncryptionSetting(value))
				{
					throw ADP.InvalidEnumerationValue(typeof(SqlConnectionColumnEncryptionSetting), (int)value);
				}
				this.SetColumnEncryptionSettingValue(value);
				this._columnEncryptionSetting = value;
			}
		}

		// Token: 0x1700041D RID: 1053
		// (get) Token: 0x06001B4C RID: 6988 RVA: 0x000C15A4 File Offset: 0x000C09A4
		// (set) Token: 0x06001B4D RID: 6989 RVA: 0x000C15B8 File Offset: 0x000C09B8
		[ResDescription("TCE_DbConnectionString_EnclaveAttestationUrl")]
		[RefreshProperties(RefreshProperties.All)]
		[ResCategory("DataCategory_Security")]
		[DisplayName("Enclave Attestation Url")]
		public string EnclaveAttestationUrl
		{
			get
			{
				return this._enclaveAttestationUrl;
			}
			set
			{
				this.SetValue("Enclave Attestation Url", value);
				this._enclaveAttestationUrl = value;
			}
		}

		// Token: 0x1700041E RID: 1054
		// (get) Token: 0x06001B4E RID: 6990 RVA: 0x000C15D8 File Offset: 0x000C09D8
		// (set) Token: 0x06001B4F RID: 6991 RVA: 0x000C15EC File Offset: 0x000C09EC
		[DisplayName("TrustServerCertificate")]
		[RefreshProperties(RefreshProperties.All)]
		[ResCategory("DataCategory_Security")]
		[ResDescription("DbConnectionString_TrustServerCertificate")]
		public bool TrustServerCertificate
		{
			get
			{
				return this._trustServerCertificate;
			}
			set
			{
				this.SetValue("TrustServerCertificate", value);
				this._trustServerCertificate = value;
			}
		}

		// Token: 0x1700041F RID: 1055
		// (get) Token: 0x06001B50 RID: 6992 RVA: 0x000C160C File Offset: 0x000C0A0C
		// (set) Token: 0x06001B51 RID: 6993 RVA: 0x000C1620 File Offset: 0x000C0A20
		[ResDescription("DbConnectionString_Enlist")]
		[ResCategory("DataCategory_Pooling")]
		[DisplayName("Enlist")]
		[RefreshProperties(RefreshProperties.All)]
		public bool Enlist
		{
			get
			{
				return this._enlist;
			}
			set
			{
				this.SetValue("Enlist", value);
				this._enlist = value;
			}
		}

		// Token: 0x17000420 RID: 1056
		// (get) Token: 0x06001B52 RID: 6994 RVA: 0x000C1640 File Offset: 0x000C0A40
		// (set) Token: 0x06001B53 RID: 6995 RVA: 0x000C1654 File Offset: 0x000C0A54
		[ResDescription("DbConnectionString_FailoverPartner")]
		[RefreshProperties(RefreshProperties.All)]
		[TypeConverter(typeof(SqlConnectionStringBuilder.SqlDataSourceConverter))]
		[ResCategory("DataCategory_Source")]
		[DisplayName("Failover Partner")]
		public string FailoverPartner
		{
			get
			{
				return this._failoverPartner;
			}
			set
			{
				this.SetValue("Failover Partner", value);
				this._failoverPartner = value;
			}
		}

		// Token: 0x17000421 RID: 1057
		// (get) Token: 0x06001B54 RID: 6996 RVA: 0x000C1674 File Offset: 0x000C0A74
		// (set) Token: 0x06001B55 RID: 6997 RVA: 0x000C1688 File Offset: 0x000C0A88
		[TypeConverter(typeof(SqlConnectionStringBuilder.SqlInitialCatalogConverter))]
		[ResDescription("DbConnectionString_InitialCatalog")]
		[DisplayName("Initial Catalog")]
		[RefreshProperties(RefreshProperties.All)]
		[ResCategory("DataCategory_Source")]
		public string InitialCatalog
		{
			get
			{
				return this._initialCatalog;
			}
			set
			{
				this.SetValue("Initial Catalog", value);
				this._initialCatalog = value;
			}
		}

		// Token: 0x17000422 RID: 1058
		// (get) Token: 0x06001B56 RID: 6998 RVA: 0x000C16A8 File Offset: 0x000C0AA8
		// (set) Token: 0x06001B57 RID: 6999 RVA: 0x000C16BC File Offset: 0x000C0ABC
		[RefreshProperties(RefreshProperties.All)]
		[ResDescription("DbConnectionString_IntegratedSecurity")]
		[DisplayName("Integrated Security")]
		[ResCategory("DataCategory_Security")]
		public bool IntegratedSecurity
		{
			get
			{
				return this._integratedSecurity;
			}
			set
			{
				this.SetValue("Integrated Security", value);
				this._integratedSecurity = value;
			}
		}

		// Token: 0x17000423 RID: 1059
		// (get) Token: 0x06001B58 RID: 7000 RVA: 0x000C16DC File Offset: 0x000C0ADC
		// (set) Token: 0x06001B59 RID: 7001 RVA: 0x000C16F0 File Offset: 0x000C0AF0
		[ResDescription("DbConnectionString_Authentication")]
		[RefreshProperties(RefreshProperties.All)]
		[ResCategory("DataCategory_Security")]
		[DisplayName("Authentication")]
		public SqlAuthenticationMethod Authentication
		{
			get
			{
				return this._authentication;
			}
			set
			{
				if (!DbConnectionStringBuilderUtil.IsValidAuthenticationTypeValue(value))
				{
					throw ADP.InvalidEnumerationValue(typeof(SqlAuthenticationMethod), (int)value);
				}
				this.SetAuthenticationValue(value);
				this._authentication = value;
			}
		}

		// Token: 0x17000424 RID: 1060
		// (get) Token: 0x06001B5A RID: 7002 RVA: 0x000C1724 File Offset: 0x000C0B24
		// (set) Token: 0x06001B5B RID: 7003 RVA: 0x000C1738 File Offset: 0x000C0B38
		[ResCategory("DataCategory_Pooling")]
		[ResDescription("DbConnectionString_LoadBalanceTimeout")]
		[RefreshProperties(RefreshProperties.All)]
		[DisplayName("Load Balance Timeout")]
		public int LoadBalanceTimeout
		{
			get
			{
				return this._loadBalanceTimeout;
			}
			set
			{
				if (value < 0)
				{
					throw ADP.InvalidConnectionOptionValue("Load Balance Timeout");
				}
				this.SetValue("Load Balance Timeout", value);
				this._loadBalanceTimeout = value;
			}
		}

		// Token: 0x17000425 RID: 1061
		// (get) Token: 0x06001B5C RID: 7004 RVA: 0x000C1768 File Offset: 0x000C0B68
		// (set) Token: 0x06001B5D RID: 7005 RVA: 0x000C177C File Offset: 0x000C0B7C
		[ResDescription("DbConnectionString_MaxPoolSize")]
		[RefreshProperties(RefreshProperties.All)]
		[ResCategory("DataCategory_Pooling")]
		[DisplayName("Max Pool Size")]
		public int MaxPoolSize
		{
			get
			{
				return this._maxPoolSize;
			}
			set
			{
				if (value < 1)
				{
					throw ADP.InvalidConnectionOptionValue("Max Pool Size");
				}
				this.SetValue("Max Pool Size", value);
				this._maxPoolSize = value;
			}
		}

		// Token: 0x17000426 RID: 1062
		// (get) Token: 0x06001B5E RID: 7006 RVA: 0x000C17AC File Offset: 0x000C0BAC
		// (set) Token: 0x06001B5F RID: 7007 RVA: 0x000C17C0 File Offset: 0x000C0BC0
		[DisplayName("ConnectRetryCount")]
		[RefreshProperties(RefreshProperties.All)]
		[ResCategory("DataCategory_ConnectionResilency")]
		[ResDescription("DbConnectionString_ConnectRetryCount")]
		public int ConnectRetryCount
		{
			get
			{
				return this._connectRetryCount;
			}
			set
			{
				if (value < 0 || value > 255)
				{
					throw ADP.InvalidConnectionOptionValue("ConnectRetryCount");
				}
				this.SetValue("ConnectRetryCount", value);
				this._connectRetryCount = value;
			}
		}

		// Token: 0x17000427 RID: 1063
		// (get) Token: 0x06001B60 RID: 7008 RVA: 0x000C17F8 File Offset: 0x000C0BF8
		// (set) Token: 0x06001B61 RID: 7009 RVA: 0x000C180C File Offset: 0x000C0C0C
		[DisplayName("ConnectRetryInterval")]
		[ResDescription("DbConnectionString_ConnectRetryInterval")]
		[RefreshProperties(RefreshProperties.All)]
		[ResCategory("DataCategory_ConnectionResilency")]
		public int ConnectRetryInterval
		{
			get
			{
				return this._connectRetryInterval;
			}
			set
			{
				if (value < 1 || value > 60)
				{
					throw ADP.InvalidConnectionOptionValue("ConnectRetryInterval");
				}
				this.SetValue("ConnectRetryInterval", value);
				this._connectRetryInterval = value;
			}
		}

		// Token: 0x17000428 RID: 1064
		// (get) Token: 0x06001B62 RID: 7010 RVA: 0x000C1840 File Offset: 0x000C0C40
		// (set) Token: 0x06001B63 RID: 7011 RVA: 0x000C1854 File Offset: 0x000C0C54
		[ResDescription("DbConnectionString_MinPoolSize")]
		[RefreshProperties(RefreshProperties.All)]
		[ResCategory("DataCategory_Pooling")]
		[DisplayName("Min Pool Size")]
		public int MinPoolSize
		{
			get
			{
				return this._minPoolSize;
			}
			set
			{
				if (value < 0)
				{
					throw ADP.InvalidConnectionOptionValue("Min Pool Size");
				}
				this.SetValue("Min Pool Size", value);
				this._minPoolSize = value;
			}
		}

		// Token: 0x17000429 RID: 1065
		// (get) Token: 0x06001B64 RID: 7012 RVA: 0x000C1884 File Offset: 0x000C0C84
		// (set) Token: 0x06001B65 RID: 7013 RVA: 0x000C1898 File Offset: 0x000C0C98
		[ResDescription("DbConnectionString_MultipleActiveResultSets")]
		[RefreshProperties(RefreshProperties.All)]
		[ResCategory("DataCategory_Advanced")]
		[DisplayName("MultipleActiveResultSets")]
		public bool MultipleActiveResultSets
		{
			get
			{
				return this._multipleActiveResultSets;
			}
			set
			{
				this.SetValue("MultipleActiveResultSets", value);
				this._multipleActiveResultSets = value;
			}
		}

		// Token: 0x1700042A RID: 1066
		// (get) Token: 0x06001B66 RID: 7014 RVA: 0x000C18B8 File Offset: 0x000C0CB8
		// (set) Token: 0x06001B67 RID: 7015 RVA: 0x000C18CC File Offset: 0x000C0CCC
		[ResDescription("DbConnectionString_MultiSubnetFailover")]
		[RefreshProperties(RefreshProperties.All)]
		[ResCategory("DataCategory_Source")]
		[DisplayName("MultiSubnetFailover")]
		public bool MultiSubnetFailover
		{
			get
			{
				return this._multiSubnetFailover;
			}
			set
			{
				this.SetValue("MultiSubnetFailover", value);
				this._multiSubnetFailover = value;
			}
		}

		// Token: 0x1700042B RID: 1067
		// (get) Token: 0x06001B68 RID: 7016 RVA: 0x000C18EC File Offset: 0x000C0CEC
		// (set) Token: 0x06001B69 RID: 7017 RVA: 0x000C1900 File Offset: 0x000C0D00
		[DisplayName("TransparentNetworkIPResolution")]
		[RefreshProperties(RefreshProperties.All)]
		[ResCategory("DataCategory_Source")]
		[ResDescription("DbConnectionString_TransparentNetworkIPResolution")]
		public bool TransparentNetworkIPResolution
		{
			get
			{
				return this._transparentNetworkIPResolution;
			}
			set
			{
				this.SetValue("TransparentNetworkIPResolution", value);
				this._transparentNetworkIPResolution = value;
			}
		}

		// Token: 0x1700042C RID: 1068
		// (get) Token: 0x06001B6A RID: 7018 RVA: 0x000C1920 File Offset: 0x000C0D20
		// (set) Token: 0x06001B6B RID: 7019 RVA: 0x000C1934 File Offset: 0x000C0D34
		[DisplayName("Network Library")]
		[ResDescription("DbConnectionString_NetworkLibrary")]
		[TypeConverter(typeof(SqlConnectionStringBuilder.NetworkLibraryConverter))]
		[RefreshProperties(RefreshProperties.All)]
		[ResCategory("DataCategory_Advanced")]
		public string NetworkLibrary
		{
			get
			{
				return this._networkLibrary;
			}
			set
			{
				if (value != null)
				{
					string text = value.Trim().ToLower(CultureInfo.InvariantCulture);
					uint num = <PrivateImplementationDetails><System_Data_netmodule>.ComputeStringHash(text);
					if (num <= 2020728718U)
					{
						if (num <= 994024157U)
						{
							if (num != 631123172U)
							{
								if (num == 994024157U)
								{
									if (text == "dbnmpntw")
									{
										value = "dbnmpntw";
										goto IL_170;
									}
								}
							}
							else if (text == "dbmssocn")
							{
								value = "dbmssocn";
								goto IL_170;
							}
						}
						else if (num != 1378252155U)
						{
							if (num == 2020728718U)
							{
								if (text == "dbmslpcn")
								{
									value = "dbmslpcn";
									goto IL_170;
								}
							}
						}
						else if (text == "dbmsadsn")
						{
							value = "dbmsadsn";
							goto IL_170;
						}
					}
					else if (num <= 2988123455U)
					{
						if (num != 2313954678U)
						{
							if (num == 2988123455U)
							{
								if (text == "dbmsgnet")
								{
									value = "dbmsgnet";
									goto IL_170;
								}
							}
						}
						else if (text == "dbmsvinn")
						{
							value = "dbmsvinn";
							goto IL_170;
						}
					}
					else if (num != 3296403786U)
					{
						if (num == 3357720472U)
						{
							if (text == "dbmsrpcn")
							{
								value = "dbmsrpcn";
								goto IL_170;
							}
						}
					}
					else if (text == "dbmsspxn")
					{
						value = "dbmsspxn";
						goto IL_170;
					}
					throw ADP.InvalidConnectionOptionValue("Network Library");
				}
				IL_170:
				this.SetValue("Network Library", value);
				this._networkLibrary = value;
			}
		}

		// Token: 0x1700042D RID: 1069
		// (get) Token: 0x06001B6C RID: 7020 RVA: 0x000C1AC4 File Offset: 0x000C0EC4
		// (set) Token: 0x06001B6D RID: 7021 RVA: 0x000C1AD8 File Offset: 0x000C0ED8
		[ResCategory("DataCategory_Advanced")]
		[RefreshProperties(RefreshProperties.All)]
		[DisplayName("Packet Size")]
		[ResDescription("DbConnectionString_PacketSize")]
		public int PacketSize
		{
			get
			{
				return this._packetSize;
			}
			set
			{
				if (value < 512 || 32768 < value)
				{
					throw SQL.InvalidPacketSizeValue();
				}
				this.SetValue("Packet Size", value);
				this._packetSize = value;
			}
		}

		// Token: 0x1700042E RID: 1070
		// (get) Token: 0x06001B6E RID: 7022 RVA: 0x000C1B10 File Offset: 0x000C0F10
		// (set) Token: 0x06001B6F RID: 7023 RVA: 0x000C1B24 File Offset: 0x000C0F24
		[RefreshProperties(RefreshProperties.All)]
		[ResCategory("DataCategory_Security")]
		[ResDescription("DbConnectionString_Password")]
		[DisplayName("Password")]
		[PasswordPropertyText(true)]
		public string Password
		{
			get
			{
				return this._password;
			}
			set
			{
				this.SetValue("Password", value);
				this._password = value;
			}
		}

		// Token: 0x1700042F RID: 1071
		// (get) Token: 0x06001B70 RID: 7024 RVA: 0x000C1B44 File Offset: 0x000C0F44
		// (set) Token: 0x06001B71 RID: 7025 RVA: 0x000C1B58 File Offset: 0x000C0F58
		[ResCategory("DataCategory_Security")]
		[ResDescription("DbConnectionString_PersistSecurityInfo")]
		[RefreshProperties(RefreshProperties.All)]
		[DisplayName("Persist Security Info")]
		public bool PersistSecurityInfo
		{
			get
			{
				return this._persistSecurityInfo;
			}
			set
			{
				this.SetValue("Persist Security Info", value);
				this._persistSecurityInfo = value;
			}
		}

		// Token: 0x17000430 RID: 1072
		// (get) Token: 0x06001B72 RID: 7026 RVA: 0x000C1B78 File Offset: 0x000C0F78
		// (set) Token: 0x06001B73 RID: 7027 RVA: 0x000C1B8C File Offset: 0x000C0F8C
		[DisplayName("Pooling")]
		[ResCategory("DataCategory_Pooling")]
		[ResDescription("DbConnectionString_Pooling")]
		[RefreshProperties(RefreshProperties.All)]
		public bool Pooling
		{
			get
			{
				return this._pooling;
			}
			set
			{
				this.SetValue("Pooling", value);
				this._pooling = value;
			}
		}

		// Token: 0x17000431 RID: 1073
		// (get) Token: 0x06001B74 RID: 7028 RVA: 0x000C1BAC File Offset: 0x000C0FAC
		// (set) Token: 0x06001B75 RID: 7029 RVA: 0x000C1BC0 File Offset: 0x000C0FC0
		[DisplayName("Replication")]
		[RefreshProperties(RefreshProperties.All)]
		[ResCategory("DataCategory_Replication")]
		[ResDescription("DbConnectionString_Replication")]
		public bool Replication
		{
			get
			{
				return this._replication;
			}
			set
			{
				this.SetValue("Replication", value);
				this._replication = value;
			}
		}

		// Token: 0x17000432 RID: 1074
		// (get) Token: 0x06001B76 RID: 7030 RVA: 0x000C1BE0 File Offset: 0x000C0FE0
		// (set) Token: 0x06001B77 RID: 7031 RVA: 0x000C1BF4 File Offset: 0x000C0FF4
		[DisplayName("Transaction Binding")]
		[ResCategory("DataCategory_Advanced")]
		[ResDescription("DbConnectionString_TransactionBinding")]
		[RefreshProperties(RefreshProperties.All)]
		public string TransactionBinding
		{
			get
			{
				return this._transactionBinding;
			}
			set
			{
				this.SetValue("Transaction Binding", value);
				this._transactionBinding = value;
			}
		}

		// Token: 0x17000433 RID: 1075
		// (get) Token: 0x06001B78 RID: 7032 RVA: 0x000C1C14 File Offset: 0x000C1014
		// (set) Token: 0x06001B79 RID: 7033 RVA: 0x000C1C28 File Offset: 0x000C1028
		[ResDescription("DbConnectionString_TypeSystemVersion")]
		[DisplayName("Type System Version")]
		[RefreshProperties(RefreshProperties.All)]
		[ResCategory("DataCategory_Advanced")]
		public string TypeSystemVersion
		{
			get
			{
				return this._typeSystemVersion;
			}
			set
			{
				this.SetValue("Type System Version", value);
				this._typeSystemVersion = value;
			}
		}

		// Token: 0x17000434 RID: 1076
		// (get) Token: 0x06001B7A RID: 7034 RVA: 0x000C1C48 File Offset: 0x000C1048
		// (set) Token: 0x06001B7B RID: 7035 RVA: 0x000C1C5C File Offset: 0x000C105C
		[ResCategory("DataCategory_Security")]
		[ResDescription("DbConnectionString_UserID")]
		[RefreshProperties(RefreshProperties.All)]
		[DisplayName("User ID")]
		public string UserID
		{
			get
			{
				return this._userID;
			}
			set
			{
				this.SetValue("User ID", value);
				this._userID = value;
			}
		}

		// Token: 0x17000435 RID: 1077
		// (get) Token: 0x06001B7C RID: 7036 RVA: 0x000C1C7C File Offset: 0x000C107C
		// (set) Token: 0x06001B7D RID: 7037 RVA: 0x000C1C90 File Offset: 0x000C1090
		[ResCategory("DataCategory_Source")]
		[DisplayName("User Instance")]
		[RefreshProperties(RefreshProperties.All)]
		[ResDescription("DbConnectionString_UserInstance")]
		public bool UserInstance
		{
			get
			{
				return this._userInstance;
			}
			set
			{
				this.SetValue("User Instance", value);
				this._userInstance = value;
			}
		}

		// Token: 0x17000436 RID: 1078
		// (get) Token: 0x06001B7E RID: 7038 RVA: 0x000C1CB0 File Offset: 0x000C10B0
		// (set) Token: 0x06001B7F RID: 7039 RVA: 0x000C1CC4 File Offset: 0x000C10C4
		[ResCategory("DataCategory_Context")]
		[ResDescription("DbConnectionString_WorkstationID")]
		[RefreshProperties(RefreshProperties.All)]
		[DisplayName("Workstation ID")]
		public string WorkstationID
		{
			get
			{
				return this._workstationID;
			}
			set
			{
				this.SetValue("Workstation ID", value);
				this._workstationID = value;
			}
		}

		// Token: 0x17000437 RID: 1079
		// (get) Token: 0x06001B80 RID: 7040 RVA: 0x000C1CE4 File Offset: 0x000C10E4
		public override bool IsFixedSize
		{
			get
			{
				return true;
			}
		}

		// Token: 0x17000438 RID: 1080
		// (get) Token: 0x06001B81 RID: 7041 RVA: 0x000C1CF4 File Offset: 0x000C10F4
		public override ICollection Keys
		{
			get
			{
				return new ReadOnlyCollection<string>(SqlConnectionStringBuilder._validKeywords);
			}
		}

		// Token: 0x17000439 RID: 1081
		// (get) Token: 0x06001B82 RID: 7042 RVA: 0x000C1D0C File Offset: 0x000C110C
		public override ICollection Values
		{
			get
			{
				object[] array = new object[SqlConnectionStringBuilder._validKeywords.Length];
				for (int i = 0; i < array.Length; i++)
				{
					array[i] = this.GetAt((SqlConnectionStringBuilder.Keywords)i);
				}
				return new ReadOnlyCollection<object>(array);
			}
		}

		// Token: 0x06001B83 RID: 7043 RVA: 0x000C1D44 File Offset: 0x000C1144
		public override void Clear()
		{
			base.Clear();
			for (int i = 0; i < SqlConnectionStringBuilder._validKeywords.Length; i++)
			{
				this.Reset((SqlConnectionStringBuilder.Keywords)i);
			}
		}

		// Token: 0x06001B84 RID: 7044 RVA: 0x000C1D70 File Offset: 0x000C1170
		public override bool ContainsKey(string keyword)
		{
			ADP.CheckArgumentNull(keyword, "keyword");
			return SqlConnectionStringBuilder._keywords.ContainsKey(keyword);
		}

		// Token: 0x06001B85 RID: 7045 RVA: 0x000C1D94 File Offset: 0x000C1194
		private static bool ConvertToBoolean(object value)
		{
			return DbConnectionStringBuilderUtil.ConvertToBoolean(value);
		}

		// Token: 0x06001B86 RID: 7046 RVA: 0x000C1DA8 File Offset: 0x000C11A8
		private static int ConvertToInt32(object value)
		{
			return DbConnectionStringBuilderUtil.ConvertToInt32(value);
		}

		// Token: 0x06001B87 RID: 7047 RVA: 0x000C1DBC File Offset: 0x000C11BC
		private static bool ConvertToIntegratedSecurity(object value)
		{
			return DbConnectionStringBuilderUtil.ConvertToIntegratedSecurity(value);
		}

		// Token: 0x06001B88 RID: 7048 RVA: 0x000C1DD0 File Offset: 0x000C11D0
		private static string ConvertToString(object value)
		{
			return DbConnectionStringBuilderUtil.ConvertToString(value);
		}

		// Token: 0x06001B89 RID: 7049 RVA: 0x000C1DE4 File Offset: 0x000C11E4
		private static ApplicationIntent ConvertToApplicationIntent(string keyword, object value)
		{
			return DbConnectionStringBuilderUtil.ConvertToApplicationIntent(keyword, value);
		}

		// Token: 0x06001B8A RID: 7050 RVA: 0x000C1DF8 File Offset: 0x000C11F8
		private static SqlAuthenticationMethod ConvertToAuthenticationType(string keyword, object value)
		{
			return DbConnectionStringBuilderUtil.ConvertToAuthenticationType(keyword, value);
		}

		// Token: 0x06001B8B RID: 7051 RVA: 0x000C1E0C File Offset: 0x000C120C
		private static PoolBlockingPeriod ConvertToPoolBlockingPeriod(string keyword, object value)
		{
			return DbConnectionStringBuilderUtil.ConvertToPoolBlockingPeriod(keyword, value);
		}

		// Token: 0x06001B8C RID: 7052 RVA: 0x000C1E20 File Offset: 0x000C1220
		private static SqlConnectionColumnEncryptionSetting ConvertToColumnEncryptionSetting(string keyword, object value)
		{
			return DbConnectionStringBuilderUtil.ConvertToColumnEncryptionSetting(keyword, value);
		}

		// Token: 0x06001B8D RID: 7053 RVA: 0x000C1E34 File Offset: 0x000C1234
		internal override string ConvertValueToString(object value)
		{
			if (value is SqlAuthenticationMethod)
			{
				return DbConnectionStringBuilderUtil.AuthenticationTypeToString((SqlAuthenticationMethod)value);
			}
			return base.ConvertValueToString(value);
		}

		// Token: 0x06001B8E RID: 7054 RVA: 0x000C1E5C File Offset: 0x000C125C
		private object GetAt(SqlConnectionStringBuilder.Keywords index)
		{
			switch (index)
			{
			case SqlConnectionStringBuilder.Keywords.DataSource:
				return this.DataSource;
			case SqlConnectionStringBuilder.Keywords.FailoverPartner:
				return this.FailoverPartner;
			case SqlConnectionStringBuilder.Keywords.AttachDBFilename:
				return this.AttachDBFilename;
			case SqlConnectionStringBuilder.Keywords.InitialCatalog:
				return this.InitialCatalog;
			case SqlConnectionStringBuilder.Keywords.IntegratedSecurity:
				return this.IntegratedSecurity;
			case SqlConnectionStringBuilder.Keywords.PersistSecurityInfo:
				return this.PersistSecurityInfo;
			case SqlConnectionStringBuilder.Keywords.UserID:
				return this.UserID;
			case SqlConnectionStringBuilder.Keywords.Password:
				return this.Password;
			case SqlConnectionStringBuilder.Keywords.Enlist:
				return this.Enlist;
			case SqlConnectionStringBuilder.Keywords.Pooling:
				return this.Pooling;
			case SqlConnectionStringBuilder.Keywords.MinPoolSize:
				return this.MinPoolSize;
			case SqlConnectionStringBuilder.Keywords.MaxPoolSize:
				return this.MaxPoolSize;
			case SqlConnectionStringBuilder.Keywords.PoolBlockingPeriod:
				return this.PoolBlockingPeriod;
			case SqlConnectionStringBuilder.Keywords.AsynchronousProcessing:
				return this.AsynchronousProcessing;
			case SqlConnectionStringBuilder.Keywords.ConnectionReset:
				return this.ConnectionReset;
			case SqlConnectionStringBuilder.Keywords.MultipleActiveResultSets:
				return this.MultipleActiveResultSets;
			case SqlConnectionStringBuilder.Keywords.Replication:
				return this.Replication;
			case SqlConnectionStringBuilder.Keywords.ConnectTimeout:
				return this.ConnectTimeout;
			case SqlConnectionStringBuilder.Keywords.Encrypt:
				return this.Encrypt;
			case SqlConnectionStringBuilder.Keywords.TrustServerCertificate:
				return this.TrustServerCertificate;
			case SqlConnectionStringBuilder.Keywords.LoadBalanceTimeout:
				return this.LoadBalanceTimeout;
			case SqlConnectionStringBuilder.Keywords.NetworkLibrary:
				return this.NetworkLibrary;
			case SqlConnectionStringBuilder.Keywords.PacketSize:
				return this.PacketSize;
			case SqlConnectionStringBuilder.Keywords.TypeSystemVersion:
				return this.TypeSystemVersion;
			case SqlConnectionStringBuilder.Keywords.Authentication:
				return this.Authentication;
			case SqlConnectionStringBuilder.Keywords.ApplicationName:
				return this.ApplicationName;
			case SqlConnectionStringBuilder.Keywords.CurrentLanguage:
				return this.CurrentLanguage;
			case SqlConnectionStringBuilder.Keywords.WorkstationID:
				return this.WorkstationID;
			case SqlConnectionStringBuilder.Keywords.UserInstance:
				return this.UserInstance;
			case SqlConnectionStringBuilder.Keywords.ContextConnection:
				return this.ContextConnection;
			case SqlConnectionStringBuilder.Keywords.TransactionBinding:
				return this.TransactionBinding;
			case SqlConnectionStringBuilder.Keywords.ApplicationIntent:
				return this.ApplicationIntent;
			case SqlConnectionStringBuilder.Keywords.MultiSubnetFailover:
				return this.MultiSubnetFailover;
			case SqlConnectionStringBuilder.Keywords.TransparentNetworkIPResolution:
				return this.TransparentNetworkIPResolution;
			case SqlConnectionStringBuilder.Keywords.ConnectRetryCount:
				return this.ConnectRetryCount;
			case SqlConnectionStringBuilder.Keywords.ConnectRetryInterval:
				return this.ConnectRetryInterval;
			case SqlConnectionStringBuilder.Keywords.ColumnEncryptionSetting:
				return this.ColumnEncryptionSetting;
			case SqlConnectionStringBuilder.Keywords.EnclaveAttestationUrl:
				return this.EnclaveAttestationUrl;
			default:
				throw ADP.KeywordNotSupported(SqlConnectionStringBuilder._validKeywords[(int)index]);
			}
		}

		// Token: 0x06001B8F RID: 7055 RVA: 0x000C20A0 File Offset: 0x000C14A0
		private SqlConnectionStringBuilder.Keywords GetIndex(string keyword)
		{
			ADP.CheckArgumentNull(keyword, "keyword");
			SqlConnectionStringBuilder.Keywords result;
			if (SqlConnectionStringBuilder._keywords.TryGetValue(keyword, out result))
			{
				return result;
			}
			throw ADP.KeywordNotSupported(keyword);
		}

		// Token: 0x06001B90 RID: 7056 RVA: 0x000C20D0 File Offset: 0x000C14D0
		protected override void GetProperties(Hashtable propertyDescriptors)
		{
			foreach (object obj in TypeDescriptor.GetProperties(this, true))
			{
				PropertyDescriptor propertyDescriptor = (PropertyDescriptor)obj;
				bool refreshOnChange = false;
				string displayName = propertyDescriptor.DisplayName;
				bool isReadOnly;
				if ("Integrated Security" == displayName)
				{
					refreshOnChange = true;
					isReadOnly = propertyDescriptor.IsReadOnly;
				}
				else
				{
					if (!("Password" == displayName) && !("User ID" == displayName))
					{
						continue;
					}
					isReadOnly = this.IntegratedSecurity;
				}
				Attribute[] attributesFromCollection = base.GetAttributesFromCollection(propertyDescriptor.Attributes);
				propertyDescriptors[displayName] = new DbConnectionStringBuilderDescriptor(propertyDescriptor.Name, propertyDescriptor.ComponentType, propertyDescriptor.PropertyType, isReadOnly, attributesFromCollection)
				{
					RefreshOnChange = refreshOnChange
				};
			}
			base.GetProperties(propertyDescriptors);
		}

		// Token: 0x06001B91 RID: 7057 RVA: 0x000C21C4 File Offset: 0x000C15C4
		public override bool Remove(string keyword)
		{
			ADP.CheckArgumentNull(keyword, "keyword");
			SqlConnectionStringBuilder.Keywords keywords;
			if (SqlConnectionStringBuilder._keywords.TryGetValue(keyword, out keywords) && base.Remove(SqlConnectionStringBuilder._validKeywords[(int)keywords]))
			{
				this.Reset(keywords);
				return true;
			}
			return false;
		}

		// Token: 0x06001B92 RID: 7058 RVA: 0x000C2204 File Offset: 0x000C1604
		private void Reset(SqlConnectionStringBuilder.Keywords index)
		{
			switch (index)
			{
			case SqlConnectionStringBuilder.Keywords.DataSource:
				this._dataSource = "";
				return;
			case SqlConnectionStringBuilder.Keywords.FailoverPartner:
				this._failoverPartner = "";
				return;
			case SqlConnectionStringBuilder.Keywords.AttachDBFilename:
				this._attachDBFilename = "";
				return;
			case SqlConnectionStringBuilder.Keywords.InitialCatalog:
				this._initialCatalog = "";
				return;
			case SqlConnectionStringBuilder.Keywords.IntegratedSecurity:
				this._integratedSecurity = false;
				return;
			case SqlConnectionStringBuilder.Keywords.PersistSecurityInfo:
				this._persistSecurityInfo = false;
				return;
			case SqlConnectionStringBuilder.Keywords.UserID:
				this._userID = "";
				return;
			case SqlConnectionStringBuilder.Keywords.Password:
				this._password = "";
				return;
			case SqlConnectionStringBuilder.Keywords.Enlist:
				this._enlist = true;
				return;
			case SqlConnectionStringBuilder.Keywords.Pooling:
				this._pooling = true;
				return;
			case SqlConnectionStringBuilder.Keywords.MinPoolSize:
				this._minPoolSize = 0;
				return;
			case SqlConnectionStringBuilder.Keywords.MaxPoolSize:
				this._maxPoolSize = 100;
				return;
			case SqlConnectionStringBuilder.Keywords.PoolBlockingPeriod:
				this._poolBlockingPeriod = PoolBlockingPeriod.Auto;
				return;
			case SqlConnectionStringBuilder.Keywords.AsynchronousProcessing:
				this._asynchronousProcessing = false;
				return;
			case SqlConnectionStringBuilder.Keywords.ConnectionReset:
				this._connectionReset = true;
				return;
			case SqlConnectionStringBuilder.Keywords.MultipleActiveResultSets:
				this._multipleActiveResultSets = false;
				return;
			case SqlConnectionStringBuilder.Keywords.Replication:
				this._replication = false;
				return;
			case SqlConnectionStringBuilder.Keywords.ConnectTimeout:
				this._connectTimeout = 15;
				return;
			case SqlConnectionStringBuilder.Keywords.Encrypt:
				this._encrypt = false;
				return;
			case SqlConnectionStringBuilder.Keywords.TrustServerCertificate:
				this._trustServerCertificate = false;
				return;
			case SqlConnectionStringBuilder.Keywords.LoadBalanceTimeout:
				this._loadBalanceTimeout = 0;
				return;
			case SqlConnectionStringBuilder.Keywords.NetworkLibrary:
				this._networkLibrary = "";
				return;
			case SqlConnectionStringBuilder.Keywords.PacketSize:
				this._packetSize = 8000;
				return;
			case SqlConnectionStringBuilder.Keywords.TypeSystemVersion:
				this._typeSystemVersion = "Latest";
				return;
			case SqlConnectionStringBuilder.Keywords.Authentication:
				this._authentication = DbConnectionStringDefaults.Authentication;
				return;
			case SqlConnectionStringBuilder.Keywords.ApplicationName:
				this._applicationName = ".Net SqlClient Data Provider";
				return;
			case SqlConnectionStringBuilder.Keywords.CurrentLanguage:
				this._currentLanguage = "";
				return;
			case SqlConnectionStringBuilder.Keywords.WorkstationID:
				this._workstationID = "";
				return;
			case SqlConnectionStringBuilder.Keywords.UserInstance:
				this._userInstance = false;
				return;
			case SqlConnectionStringBuilder.Keywords.ContextConnection:
				this._contextConnection = false;
				return;
			case SqlConnectionStringBuilder.Keywords.TransactionBinding:
				this._transactionBinding = "Implicit Unbind";
				return;
			case SqlConnectionStringBuilder.Keywords.ApplicationIntent:
				this._applicationIntent = ApplicationIntent.ReadWrite;
				return;
			case SqlConnectionStringBuilder.Keywords.MultiSubnetFailover:
				this._multiSubnetFailover = false;
				return;
			case SqlConnectionStringBuilder.Keywords.TransparentNetworkIPResolution:
				this._transparentNetworkIPResolution = DbConnectionStringDefaults.TransparentNetworkIPResolution;
				return;
			case SqlConnectionStringBuilder.Keywords.ConnectRetryCount:
				this._connectRetryCount = 1;
				return;
			case SqlConnectionStringBuilder.Keywords.ConnectRetryInterval:
				this._connectRetryInterval = 10;
				return;
			case SqlConnectionStringBuilder.Keywords.ColumnEncryptionSetting:
				this._columnEncryptionSetting = DbConnectionStringDefaults.ColumnEncryptionSetting;
				return;
			case SqlConnectionStringBuilder.Keywords.EnclaveAttestationUrl:
				this._enclaveAttestationUrl = "";
				return;
			default:
				throw ADP.KeywordNotSupported(SqlConnectionStringBuilder._validKeywords[(int)index]);
			}
		}

		// Token: 0x06001B93 RID: 7059 RVA: 0x000C2438 File Offset: 0x000C1838
		private void SetValue(string keyword, bool value)
		{
			base[keyword] = value.ToString(null);
		}

		// Token: 0x06001B94 RID: 7060 RVA: 0x000C2454 File Offset: 0x000C1854
		private void SetValue(string keyword, int value)
		{
			base[keyword] = value.ToString(null);
		}

		// Token: 0x06001B95 RID: 7061 RVA: 0x000C2470 File Offset: 0x000C1870
		private void SetValue(string keyword, string value)
		{
			ADP.CheckArgumentNull(value, keyword);
			base[keyword] = value;
		}

		// Token: 0x06001B96 RID: 7062 RVA: 0x000C248C File Offset: 0x000C188C
		private void SetApplicationIntentValue(ApplicationIntent value)
		{
			base["ApplicationIntent"] = DbConnectionStringBuilderUtil.ApplicationIntentToString(value);
		}

		// Token: 0x06001B97 RID: 7063 RVA: 0x000C24AC File Offset: 0x000C18AC
		private void SetPoolBlockingPeriodValue(PoolBlockingPeriod value)
		{
			base["PoolBlockingPeriod"] = DbConnectionStringBuilderUtil.PoolBlockingPeriodToString(value);
		}

		// Token: 0x06001B98 RID: 7064 RVA: 0x000C24CC File Offset: 0x000C18CC
		private void SetAuthenticationValue(SqlAuthenticationMethod value)
		{
			base["Authentication"] = DbConnectionStringBuilderUtil.AuthenticationTypeToString(value);
		}

		// Token: 0x06001B99 RID: 7065 RVA: 0x000C24EC File Offset: 0x000C18EC
		private void SetColumnEncryptionSettingValue(SqlConnectionColumnEncryptionSetting value)
		{
			base["Column Encryption Setting"] = DbConnectionStringBuilderUtil.ColumnEncryptionSettingToString(value);
		}

		// Token: 0x06001B9A RID: 7066 RVA: 0x000C250C File Offset: 0x000C190C
		public override bool ShouldSerialize(string keyword)
		{
			ADP.CheckArgumentNull(keyword, "keyword");
			SqlConnectionStringBuilder.Keywords keywords;
			return SqlConnectionStringBuilder._keywords.TryGetValue(keyword, out keywords) && base.ShouldSerialize(SqlConnectionStringBuilder._validKeywords[(int)keywords]);
		}

		// Token: 0x06001B9B RID: 7067 RVA: 0x000C2544 File Offset: 0x000C1944
		public override bool TryGetValue(string keyword, out object value)
		{
			SqlConnectionStringBuilder.Keywords index;
			if (SqlConnectionStringBuilder._keywords.TryGetValue(keyword, out index))
			{
				value = this.GetAt(index);
				return true;
			}
			value = null;
			return false;
		}

		// Token: 0x04000FC8 RID: 4040
		internal const int KeywordsCount = 38;

		// Token: 0x04000FC9 RID: 4041
		private static readonly string[] _validKeywords;

		// Token: 0x04000FCA RID: 4042
		private static readonly Dictionary<string, SqlConnectionStringBuilder.Keywords> _keywords;

		// Token: 0x04000FCB RID: 4043
		private ApplicationIntent _applicationIntent;

		// Token: 0x04000FCC RID: 4044
		private string _applicationName = ".Net SqlClient Data Provider";

		// Token: 0x04000FCD RID: 4045
		private string _attachDBFilename = "";

		// Token: 0x04000FCE RID: 4046
		private string _currentLanguage = "";

		// Token: 0x04000FCF RID: 4047
		private string _dataSource = "";

		// Token: 0x04000FD0 RID: 4048
		private string _failoverPartner = "";

		// Token: 0x04000FD1 RID: 4049
		private string _initialCatalog = "";

		// Token: 0x04000FD2 RID: 4050
		private string _networkLibrary = "";

		// Token: 0x04000FD3 RID: 4051
		private string _password = "";

		// Token: 0x04000FD4 RID: 4052
		private string _transactionBinding = "Implicit Unbind";

		// Token: 0x04000FD5 RID: 4053
		private string _typeSystemVersion = "Latest";

		// Token: 0x04000FD6 RID: 4054
		private string _userID = "";

		// Token: 0x04000FD7 RID: 4055
		private string _workstationID = "";

		// Token: 0x04000FD8 RID: 4056
		private int _connectTimeout = 15;

		// Token: 0x04000FD9 RID: 4057
		private int _loadBalanceTimeout;

		// Token: 0x04000FDA RID: 4058
		private int _maxPoolSize = 100;

		// Token: 0x04000FDB RID: 4059
		private int _minPoolSize;

		// Token: 0x04000FDC RID: 4060
		private int _packetSize = 8000;

		// Token: 0x04000FDD RID: 4061
		private int _connectRetryCount = 1;

		// Token: 0x04000FDE RID: 4062
		private int _connectRetryInterval = 10;

		// Token: 0x04000FDF RID: 4063
		private bool _asynchronousProcessing;

		// Token: 0x04000FE0 RID: 4064
		private bool _connectionReset = true;

		// Token: 0x04000FE1 RID: 4065
		private bool _contextConnection;

		// Token: 0x04000FE2 RID: 4066
		private bool _encrypt;

		// Token: 0x04000FE3 RID: 4067
		private bool _trustServerCertificate;

		// Token: 0x04000FE4 RID: 4068
		private bool _enlist = true;

		// Token: 0x04000FE5 RID: 4069
		private bool _integratedSecurity;

		// Token: 0x04000FE6 RID: 4070
		private bool _multipleActiveResultSets;

		// Token: 0x04000FE7 RID: 4071
		private bool _multiSubnetFailover;

		// Token: 0x04000FE8 RID: 4072
		private bool _transparentNetworkIPResolution = DbConnectionStringDefaults.TransparentNetworkIPResolution;

		// Token: 0x04000FE9 RID: 4073
		private bool _persistSecurityInfo;

		// Token: 0x04000FEA RID: 4074
		private bool _pooling = true;

		// Token: 0x04000FEB RID: 4075
		private bool _replication;

		// Token: 0x04000FEC RID: 4076
		private bool _userInstance;

		// Token: 0x04000FED RID: 4077
		private SqlAuthenticationMethod _authentication = DbConnectionStringDefaults.Authentication;

		// Token: 0x04000FEE RID: 4078
		private SqlConnectionColumnEncryptionSetting _columnEncryptionSetting = DbConnectionStringDefaults.ColumnEncryptionSetting;

		// Token: 0x04000FEF RID: 4079
		private string _enclaveAttestationUrl = "";

		// Token: 0x04000FF0 RID: 4080
		private PoolBlockingPeriod _poolBlockingPeriod;

		// Token: 0x020003B1 RID: 945
		private enum Keywords
		{
			// Token: 0x04002050 RID: 8272
			DataSource,
			// Token: 0x04002051 RID: 8273
			FailoverPartner,
			// Token: 0x04002052 RID: 8274
			AttachDBFilename,
			// Token: 0x04002053 RID: 8275
			InitialCatalog,
			// Token: 0x04002054 RID: 8276
			IntegratedSecurity,
			// Token: 0x04002055 RID: 8277
			PersistSecurityInfo,
			// Token: 0x04002056 RID: 8278
			UserID,
			// Token: 0x04002057 RID: 8279
			Password,
			// Token: 0x04002058 RID: 8280
			Enlist,
			// Token: 0x04002059 RID: 8281
			Pooling,
			// Token: 0x0400205A RID: 8282
			MinPoolSize,
			// Token: 0x0400205B RID: 8283
			MaxPoolSize,
			// Token: 0x0400205C RID: 8284
			PoolBlockingPeriod,
			// Token: 0x0400205D RID: 8285
			AsynchronousProcessing,
			// Token: 0x0400205E RID: 8286
			ConnectionReset,
			// Token: 0x0400205F RID: 8287
			MultipleActiveResultSets,
			// Token: 0x04002060 RID: 8288
			Replication,
			// Token: 0x04002061 RID: 8289
			ConnectTimeout,
			// Token: 0x04002062 RID: 8290
			Encrypt,
			// Token: 0x04002063 RID: 8291
			TrustServerCertificate,
			// Token: 0x04002064 RID: 8292
			LoadBalanceTimeout,
			// Token: 0x04002065 RID: 8293
			NetworkLibrary,
			// Token: 0x04002066 RID: 8294
			PacketSize,
			// Token: 0x04002067 RID: 8295
			TypeSystemVersion,
			// Token: 0x04002068 RID: 8296
			Authentication,
			// Token: 0x04002069 RID: 8297
			ApplicationName,
			// Token: 0x0400206A RID: 8298
			CurrentLanguage,
			// Token: 0x0400206B RID: 8299
			WorkstationID,
			// Token: 0x0400206C RID: 8300
			UserInstance,
			// Token: 0x0400206D RID: 8301
			ContextConnection,
			// Token: 0x0400206E RID: 8302
			TransactionBinding,
			// Token: 0x0400206F RID: 8303
			ApplicationIntent,
			// Token: 0x04002070 RID: 8304
			MultiSubnetFailover,
			// Token: 0x04002071 RID: 8305
			TransparentNetworkIPResolution,
			// Token: 0x04002072 RID: 8306
			ConnectRetryCount,
			// Token: 0x04002073 RID: 8307
			ConnectRetryInterval,
			// Token: 0x04002074 RID: 8308
			ColumnEncryptionSetting,
			// Token: 0x04002075 RID: 8309
			EnclaveAttestationUrl,
			// Token: 0x04002076 RID: 8310
			KeywordsCount
		}

		// Token: 0x020003B2 RID: 946
		private sealed class NetworkLibraryConverter : TypeConverter
		{
			// Token: 0x060034E4 RID: 13540 RVA: 0x001440E8 File Offset: 0x001434E8
			public override bool CanConvertFrom(ITypeDescriptorContext context, Type sourceType)
			{
				return typeof(string) == sourceType || base.CanConvertFrom(context, sourceType);
			}

			// Token: 0x060034E5 RID: 13541 RVA: 0x00144114 File Offset: 0x00143514
			public override object ConvertFrom(ITypeDescriptorContext context, CultureInfo culture, object value)
			{
				string text = value as string;
				if (text == null)
				{
					return base.ConvertFrom(context, culture, value);
				}
				text = text.Trim();
				if (StringComparer.OrdinalIgnoreCase.Equals(text, "Named Pipes (DBNMPNTW)"))
				{
					return "dbnmpntw";
				}
				if (StringComparer.OrdinalIgnoreCase.Equals(text, "Shared Memory (DBMSLPCN)"))
				{
					return "dbmslpcn";
				}
				if (StringComparer.OrdinalIgnoreCase.Equals(text, "TCP/IP (DBMSSOCN)"))
				{
					return "dbmssocn";
				}
				if (StringComparer.OrdinalIgnoreCase.Equals(text, "VIA (DBMSGNET)"))
				{
					return "dbmsgnet";
				}
				return text;
			}

			// Token: 0x060034E6 RID: 13542 RVA: 0x001441A0 File Offset: 0x001435A0
			public override bool CanConvertTo(ITypeDescriptorContext context, Type destinationType)
			{
				return typeof(string) == destinationType || base.CanConvertTo(context, destinationType);
			}

			// Token: 0x060034E7 RID: 13543 RVA: 0x001441CC File Offset: 0x001435CC
			public override object ConvertTo(ITypeDescriptorContext context, CultureInfo culture, object value, Type destinationType)
			{
				string text = value as string;
				if (text == null || !(destinationType == typeof(string)))
				{
					return base.ConvertTo(context, culture, value, destinationType);
				}
				string a = text.Trim().ToLower(CultureInfo.InvariantCulture);
				if (a == "dbnmpntw")
				{
					return "Named Pipes (DBNMPNTW)";
				}
				if (a == "dbmslpcn")
				{
					return "Shared Memory (DBMSLPCN)";
				}
				if (a == "dbmssocn")
				{
					return "TCP/IP (DBMSSOCN)";
				}
				if (!(a == "dbmsgnet"))
				{
					return text;
				}
				return "VIA (DBMSGNET)";
			}

			// Token: 0x060034E8 RID: 13544 RVA: 0x00144268 File Offset: 0x00143668
			public override bool GetStandardValuesSupported(ITypeDescriptorContext context)
			{
				return true;
			}

			// Token: 0x060034E9 RID: 13545 RVA: 0x00144278 File Offset: 0x00143678
			public override bool GetStandardValuesExclusive(ITypeDescriptorContext context)
			{
				return false;
			}

			// Token: 0x060034EA RID: 13546 RVA: 0x00144288 File Offset: 0x00143688
			public override TypeConverter.StandardValuesCollection GetStandardValues(ITypeDescriptorContext context)
			{
				if (context != null)
				{
					SqlConnectionStringBuilder sqlConnectionStringBuilder = context.Instance as SqlConnectionStringBuilder;
				}
				TypeConverter.StandardValuesCollection standardValuesCollection = this._standardValues;
				if (standardValuesCollection == null)
				{
					string[] values = new string[]
					{
						"Named Pipes (DBNMPNTW)",
						"Shared Memory (DBMSLPCN)",
						"TCP/IP (DBMSSOCN)",
						"VIA (DBMSGNET)"
					};
					standardValuesCollection = new TypeConverter.StandardValuesCollection(values);
					this._standardValues = standardValuesCollection;
				}
				return standardValuesCollection;
			}

			// Token: 0x04002077 RID: 8311
			private const string NamedPipes = "Named Pipes (DBNMPNTW)";

			// Token: 0x04002078 RID: 8312
			private const string SharedMemory = "Shared Memory (DBMSLPCN)";

			// Token: 0x04002079 RID: 8313
			private const string TCPIP = "TCP/IP (DBMSSOCN)";

			// Token: 0x0400207A RID: 8314
			private const string VIA = "VIA (DBMSGNET)";

			// Token: 0x0400207B RID: 8315
			private TypeConverter.StandardValuesCollection _standardValues;
		}

		// Token: 0x020003B3 RID: 947
		private sealed class SqlDataSourceConverter : StringConverter
		{
			// Token: 0x060034EC RID: 13548 RVA: 0x001442FC File Offset: 0x001436FC
			public override bool GetStandardValuesSupported(ITypeDescriptorContext context)
			{
				return true;
			}

			// Token: 0x060034ED RID: 13549 RVA: 0x0014430C File Offset: 0x0014370C
			public override bool GetStandardValuesExclusive(ITypeDescriptorContext context)
			{
				return false;
			}

			// Token: 0x060034EE RID: 13550 RVA: 0x0014431C File Offset: 0x0014371C
			public override TypeConverter.StandardValuesCollection GetStandardValues(ITypeDescriptorContext context)
			{
				TypeConverter.StandardValuesCollection standardValuesCollection = this._standardValues;
				if (this._standardValues == null)
				{
					DataTable dataSources = SqlClientFactory.Instance.CreateDataSourceEnumerator().GetDataSources();
					DataColumn column = dataSources.Columns["ServerName"];
					DataColumn column2 = dataSources.Columns["InstanceName"];
					DataRowCollection rows = dataSources.Rows;
					string[] array = new string[rows.Count];
					for (int i = 0; i < array.Length; i++)
					{
						string text = rows[i][column] as string;
						string text2 = rows[i][column2] as string;
						if (text2 == null || text2.Length == 0 || "MSSQLSERVER" == text2)
						{
							array[i] = text;
						}
						else
						{
							array[i] = text + "\\" + text2;
						}
					}
					Array.Sort<string>(array);
					standardValuesCollection = new TypeConverter.StandardValuesCollection(array);
					this._standardValues = standardValuesCollection;
				}
				return standardValuesCollection;
			}

			// Token: 0x0400207C RID: 8316
			private TypeConverter.StandardValuesCollection _standardValues;
		}

		// Token: 0x020003B4 RID: 948
		private sealed class SqlInitialCatalogConverter : StringConverter
		{
			// Token: 0x060034F0 RID: 13552 RVA: 0x0014441C File Offset: 0x0014381C
			public override bool GetStandardValuesSupported(ITypeDescriptorContext context)
			{
				return this.GetStandardValuesSupportedInternal(context);
			}

			// Token: 0x060034F1 RID: 13553 RVA: 0x00144430 File Offset: 0x00143830
			private bool GetStandardValuesSupportedInternal(ITypeDescriptorContext context)
			{
				bool result = false;
				if (context != null)
				{
					SqlConnectionStringBuilder sqlConnectionStringBuilder = context.Instance as SqlConnectionStringBuilder;
					if (sqlConnectionStringBuilder != null && 0 < sqlConnectionStringBuilder.DataSource.Length && (sqlConnectionStringBuilder.IntegratedSecurity || 0 < sqlConnectionStringBuilder.UserID.Length))
					{
						result = true;
					}
				}
				return result;
			}

			// Token: 0x060034F2 RID: 13554 RVA: 0x00144478 File Offset: 0x00143878
			public override bool GetStandardValuesExclusive(ITypeDescriptorContext context)
			{
				return false;
			}

			// Token: 0x060034F3 RID: 13555 RVA: 0x00144488 File Offset: 0x00143888
			public override TypeConverter.StandardValuesCollection GetStandardValues(ITypeDescriptorContext context)
			{
				if (this.GetStandardValuesSupportedInternal(context))
				{
					List<string> list = new List<string>();
					try
					{
						SqlConnectionStringBuilder sqlConnectionStringBuilder = (SqlConnectionStringBuilder)context.Instance;
						using (SqlConnection sqlConnection = new SqlConnection())
						{
							sqlConnection.ConnectionString = sqlConnectionStringBuilder.ConnectionString;
							sqlConnection.Open();
							DataTable schema = sqlConnection.GetSchema("DATABASES");
							foreach (object obj in schema.Rows)
							{
								DataRow dataRow = (DataRow)obj;
								string item = (string)dataRow["database_name"];
								list.Add(item);
							}
						}
					}
					catch (SqlException e)
					{
						ADP.TraceExceptionWithoutRethrow(e);
					}
					return new TypeConverter.StandardValuesCollection(list);
				}
				return null;
			}
		}

		// Token: 0x020003B5 RID: 949
		internal sealed class SqlConnectionStringBuilderConverter : ExpandableObjectConverter
		{
			// Token: 0x060034F5 RID: 13557 RVA: 0x001445B0 File Offset: 0x001439B0
			public override bool CanConvertTo(ITypeDescriptorContext context, Type destinationType)
			{
				return typeof(InstanceDescriptor) == destinationType || base.CanConvertTo(context, destinationType);
			}

			// Token: 0x060034F6 RID: 13558 RVA: 0x001445DC File Offset: 0x001439DC
			public override object ConvertTo(ITypeDescriptorContext context, CultureInfo culture, object value, Type destinationType)
			{
				if (destinationType == null)
				{
					throw ADP.ArgumentNull("destinationType");
				}
				if (typeof(InstanceDescriptor) == destinationType)
				{
					SqlConnectionStringBuilder sqlConnectionStringBuilder = value as SqlConnectionStringBuilder;
					if (sqlConnectionStringBuilder != null)
					{
						return this.ConvertToInstanceDescriptor(sqlConnectionStringBuilder);
					}
				}
				return base.ConvertTo(context, culture, value, destinationType);
			}

			// Token: 0x060034F7 RID: 13559 RVA: 0x00144630 File Offset: 0x00143A30
			private InstanceDescriptor ConvertToInstanceDescriptor(SqlConnectionStringBuilder options)
			{
				Type[] types = new Type[]
				{
					typeof(string)
				};
				object[] arguments = new object[]
				{
					options.ConnectionString
				};
				ConstructorInfo constructor = typeof(SqlConnectionStringBuilder).GetConstructor(types);
				return new InstanceDescriptor(constructor, arguments);
			}
		}
	}
}
