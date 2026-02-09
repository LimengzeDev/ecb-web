using System;
using System.Collections;
using System.Configuration;
using System.Data;
using System.Globalization;
using System.IO;
using log4net.Core;
using log4net.Util;

namespace log4net.Appender
{
	// Token: 0x02000007 RID: 7
	public class AdoNetAppender : BufferingAppenderSkeleton
	{
		// Token: 0x06000037 RID: 55 RVA: 0x00002CF6 File Offset: 0x00001CF6
		public AdoNetAppender()
		{
			this.m_connectionType = "System.Data.OleDb.OleDbConnection, System.Data, Version=1.0.3300.0, Culture=neutral, PublicKeyToken=b77a5c561934e089";
			this.m_useTransactions = true;
			this.m_commandType = CommandType.Text;
			this.m_parameters = new ArrayList();
			this.m_reconnectOnError = false;
		}

		// Token: 0x1700000E RID: 14
		// (get) Token: 0x06000038 RID: 56 RVA: 0x00002D2C File Offset: 0x00001D2C
		// (set) Token: 0x06000039 RID: 57 RVA: 0x00002D44 File Offset: 0x00001D44
		public string ConnectionString
		{
			get
			{
				return this.m_connectionString;
			}
			set
			{
				this.m_connectionString = value;
			}
		}

		// Token: 0x1700000F RID: 15
		// (get) Token: 0x0600003A RID: 58 RVA: 0x00002D50 File Offset: 0x00001D50
		// (set) Token: 0x0600003B RID: 59 RVA: 0x00002D68 File Offset: 0x00001D68
		public string AppSettingsKey
		{
			get
			{
				return this.m_appSettingsKey;
			}
			set
			{
				this.m_appSettingsKey = value;
			}
		}

		// Token: 0x17000010 RID: 16
		// (get) Token: 0x0600003C RID: 60 RVA: 0x00002D74 File Offset: 0x00001D74
		// (set) Token: 0x0600003D RID: 61 RVA: 0x00002D8C File Offset: 0x00001D8C
		public string ConnectionStringName
		{
			get
			{
				return this.m_connectionStringName;
			}
			set
			{
				this.m_connectionStringName = value;
			}
		}

		// Token: 0x17000011 RID: 17
		// (get) Token: 0x0600003E RID: 62 RVA: 0x00002D98 File Offset: 0x00001D98
		// (set) Token: 0x0600003F RID: 63 RVA: 0x00002DB0 File Offset: 0x00001DB0
		public string ConnectionType
		{
			get
			{
				return this.m_connectionType;
			}
			set
			{
				this.m_connectionType = value;
			}
		}

		// Token: 0x17000012 RID: 18
		// (get) Token: 0x06000040 RID: 64 RVA: 0x00002DBC File Offset: 0x00001DBC
		// (set) Token: 0x06000041 RID: 65 RVA: 0x00002DD4 File Offset: 0x00001DD4
		public string CommandText
		{
			get
			{
				return this.m_commandText;
			}
			set
			{
				this.m_commandText = value;
			}
		}

		// Token: 0x17000013 RID: 19
		// (get) Token: 0x06000042 RID: 66 RVA: 0x00002DE0 File Offset: 0x00001DE0
		// (set) Token: 0x06000043 RID: 67 RVA: 0x00002DF8 File Offset: 0x00001DF8
		public CommandType CommandType
		{
			get
			{
				return this.m_commandType;
			}
			set
			{
				this.m_commandType = value;
			}
		}

		// Token: 0x17000014 RID: 20
		// (get) Token: 0x06000044 RID: 68 RVA: 0x00002E04 File Offset: 0x00001E04
		// (set) Token: 0x06000045 RID: 69 RVA: 0x00002E1C File Offset: 0x00001E1C
		public bool UseTransactions
		{
			get
			{
				return this.m_useTransactions;
			}
			set
			{
				this.m_useTransactions = value;
			}
		}

		// Token: 0x17000015 RID: 21
		// (get) Token: 0x06000046 RID: 70 RVA: 0x00002E28 File Offset: 0x00001E28
		// (set) Token: 0x06000047 RID: 71 RVA: 0x00002E40 File Offset: 0x00001E40
		public SecurityContext SecurityContext
		{
			get
			{
				return this.m_securityContext;
			}
			set
			{
				this.m_securityContext = value;
			}
		}

		// Token: 0x17000016 RID: 22
		// (get) Token: 0x06000048 RID: 72 RVA: 0x00002E4C File Offset: 0x00001E4C
		// (set) Token: 0x06000049 RID: 73 RVA: 0x00002E64 File Offset: 0x00001E64
		public bool ReconnectOnError
		{
			get
			{
				return this.m_reconnectOnError;
			}
			set
			{
				this.m_reconnectOnError = value;
			}
		}

		// Token: 0x17000017 RID: 23
		// (get) Token: 0x0600004A RID: 74 RVA: 0x00002E70 File Offset: 0x00001E70
		// (set) Token: 0x0600004B RID: 75 RVA: 0x00002E88 File Offset: 0x00001E88
		protected IDbConnection Connection
		{
			get
			{
				return this.m_dbConnection;
			}
			set
			{
				this.m_dbConnection = value;
			}
		}

		// Token: 0x0600004C RID: 76 RVA: 0x00002E94 File Offset: 0x00001E94
		public override void ActivateOptions()
		{
			base.ActivateOptions();
			this.m_usePreparedCommand = (this.m_commandText != null && this.m_commandText.Length > 0);
			if (this.m_securityContext == null)
			{
				this.m_securityContext = SecurityContextProvider.DefaultProvider.CreateSecurityContext(this);
			}
			this.InitializeDatabaseConnection();
			this.InitializeDatabaseCommand();
		}

		// Token: 0x0600004D RID: 77 RVA: 0x00002EFA File Offset: 0x00001EFA
		protected override void OnClose()
		{
			base.OnClose();
			this.DisposeCommand(false);
			this.DiposeConnection();
		}

		// Token: 0x0600004E RID: 78 RVA: 0x00002F14 File Offset: 0x00001F14
		protected override void SendBuffer(LoggingEvent[] events)
		{
			if (this.m_reconnectOnError && (this.m_dbConnection == null || this.m_dbConnection.State != ConnectionState.Open))
			{
				LogLog.Debug(AdoNetAppender.declaringType, "Attempting to reconnect to database. Current Connection State: " + ((this.m_dbConnection == null) ? SystemInfo.NullText : this.m_dbConnection.State.ToString()));
				this.InitializeDatabaseConnection();
				this.InitializeDatabaseCommand();
			}
			if (this.m_dbConnection != null && this.m_dbConnection.State == ConnectionState.Open)
			{
				if (this.m_useTransactions)
				{
					IDbTransaction dbTransaction = null;
					try
					{
						dbTransaction = this.m_dbConnection.BeginTransaction();
						this.SendBuffer(dbTransaction, events);
						dbTransaction.Commit();
					}
					catch (Exception e)
					{
						if (dbTransaction != null)
						{
							try
							{
								dbTransaction.Rollback();
							}
							catch (Exception)
							{
							}
						}
						this.ErrorHandler.Error("Exception while writing to database", e);
					}
				}
				else
				{
					this.SendBuffer(null, events);
				}
			}
		}

		// Token: 0x0600004F RID: 79 RVA: 0x00003048 File Offset: 0x00002048
		public void AddParameter(AdoNetAppenderParameter parameter)
		{
			this.m_parameters.Add(parameter);
		}

		// Token: 0x06000050 RID: 80 RVA: 0x00003058 File Offset: 0x00002058
		protected virtual void SendBuffer(IDbTransaction dbTran, LoggingEvent[] events)
		{
			if (this.m_usePreparedCommand)
			{
				if (this.m_dbCommand != null)
				{
					if (dbTran != null)
					{
						this.m_dbCommand.Transaction = dbTran;
					}
					foreach (LoggingEvent loggingEvent in events)
					{
						foreach (object obj in this.m_parameters)
						{
							AdoNetAppenderParameter adoNetAppenderParameter = (AdoNetAppenderParameter)obj;
							adoNetAppenderParameter.FormatValue(this.m_dbCommand, loggingEvent);
						}
						this.m_dbCommand.ExecuteNonQuery();
					}
				}
			}
			else
			{
				using (IDbCommand dbCommand = this.m_dbConnection.CreateCommand())
				{
					if (dbTran != null)
					{
						dbCommand.Transaction = dbTran;
					}
					foreach (LoggingEvent loggingEvent in events)
					{
						string logStatement = this.GetLogStatement(loggingEvent);
						LogLog.Debug(AdoNetAppender.declaringType, "LogStatement [" + logStatement + "]");
						dbCommand.CommandText = logStatement;
						dbCommand.ExecuteNonQuery();
					}
				}
			}
		}

		// Token: 0x06000051 RID: 81 RVA: 0x000031E8 File Offset: 0x000021E8
		protected virtual string GetLogStatement(LoggingEvent logEvent)
		{
			string result;
			if (this.Layout == null)
			{
				this.ErrorHandler.Error("AdoNetAppender: No Layout specified.");
				result = "";
			}
			else
			{
				StringWriter stringWriter = new StringWriter(CultureInfo.InvariantCulture);
				this.Layout.Format(stringWriter, logEvent);
				result = stringWriter.ToString();
			}
			return result;
		}

		// Token: 0x06000052 RID: 82 RVA: 0x00003244 File Offset: 0x00002244
		protected virtual IDbConnection CreateConnection(Type connectionType, string connectionString)
		{
			IDbConnection dbConnection = (IDbConnection)Activator.CreateInstance(connectionType);
			dbConnection.ConnectionString = connectionString;
			return dbConnection;
		}

		// Token: 0x06000053 RID: 83 RVA: 0x0000326C File Offset: 0x0000226C
		protected virtual string ResolveConnectionString(out string connectionStringContext)
		{
			string result;
			if (this.m_connectionString != null && this.m_connectionString.Length > 0)
			{
				connectionStringContext = "ConnectionString";
				result = this.m_connectionString;
			}
			else if (!string.IsNullOrEmpty(this.m_connectionStringName))
			{
				ConnectionStringSettings connectionStringSettings = ConfigurationManager.ConnectionStrings[this.m_connectionStringName];
				if (connectionStringSettings == null)
				{
					throw new LogException("Unable to find [" + this.m_connectionStringName + "] ConfigurationManager.ConnectionStrings item");
				}
				connectionStringContext = "ConnectionStringName";
				result = connectionStringSettings.ConnectionString;
			}
			else if (this.m_appSettingsKey != null && this.m_appSettingsKey.Length > 0)
			{
				connectionStringContext = "AppSettingsKey";
				string appSetting = SystemInfo.GetAppSetting(this.m_appSettingsKey);
				if (appSetting == null || appSetting.Length == 0)
				{
					throw new LogException("Unable to find [" + this.m_appSettingsKey + "] AppSettings key.");
				}
				result = appSetting;
			}
			else
			{
				connectionStringContext = "Unable to resolve connection string from ConnectionString, ConnectionStrings, or AppSettings.";
				result = string.Empty;
			}
			return result;
		}

		// Token: 0x06000054 RID: 84 RVA: 0x00003384 File Offset: 0x00002384
		protected virtual Type ResolveConnectionType()
		{
			Type typeFromString;
			try
			{
				typeFromString = SystemInfo.GetTypeFromString(this.m_connectionType, true, false);
			}
			catch (Exception e)
			{
				this.ErrorHandler.Error("Failed to load connection type [" + this.m_connectionType + "]", e);
				throw;
			}
			return typeFromString;
		}

		// Token: 0x06000055 RID: 85 RVA: 0x000033DC File Offset: 0x000023DC
		private void InitializeDatabaseCommand()
		{
			if (this.m_dbConnection != null && this.m_usePreparedCommand)
			{
				try
				{
					this.DisposeCommand(false);
					this.m_dbCommand = this.m_dbConnection.CreateCommand();
					this.m_dbCommand.CommandText = this.m_commandText;
					this.m_dbCommand.CommandType = this.m_commandType;
				}
				catch (Exception e)
				{
					this.ErrorHandler.Error("Could not create database command [" + this.m_commandText + "]", e);
					this.DisposeCommand(true);
				}
				if (this.m_dbCommand != null)
				{
					try
					{
						foreach (object obj in this.m_parameters)
						{
							AdoNetAppenderParameter adoNetAppenderParameter = (AdoNetAppenderParameter)obj;
							try
							{
								adoNetAppenderParameter.Prepare(this.m_dbCommand);
							}
							catch (Exception e)
							{
								this.ErrorHandler.Error("Could not add database command parameter [" + adoNetAppenderParameter.ParameterName + "]", e);
								throw;
							}
						}
					}
					catch
					{
						this.DisposeCommand(true);
					}
				}
				if (this.m_dbCommand != null)
				{
					try
					{
						this.m_dbCommand.Prepare();
					}
					catch (Exception e)
					{
						this.ErrorHandler.Error("Could not prepare database command [" + this.m_commandText + "]", e);
						this.DisposeCommand(true);
					}
				}
			}
		}

		// Token: 0x06000056 RID: 86 RVA: 0x000035A8 File Offset: 0x000025A8
		private void InitializeDatabaseConnection()
		{
			string text = "Unable to determine connection string context.";
			string text2 = string.Empty;
			try
			{
				this.DisposeCommand(true);
				this.DiposeConnection();
				text2 = this.ResolveConnectionString(out text);
				this.m_dbConnection = this.CreateConnection(this.ResolveConnectionType(), text2);
				using (this.SecurityContext.Impersonate(this))
				{
					this.m_dbConnection.Open();
				}
			}
			catch (Exception e)
			{
				this.ErrorHandler.Error(string.Concat(new string[]
				{
					"Could not open database connection [",
					text2,
					"]. Connection string context [",
					text,
					"]."
				}), e);
				this.m_dbConnection = null;
			}
		}

		// Token: 0x06000057 RID: 87 RVA: 0x0000368C File Offset: 0x0000268C
		private void DisposeCommand(bool ignoreException)
		{
			if (this.m_dbCommand != null)
			{
				try
				{
					this.m_dbCommand.Dispose();
				}
				catch (Exception exception)
				{
					if (!ignoreException)
					{
						LogLog.Warn(AdoNetAppender.declaringType, "Exception while disposing cached command object", exception);
					}
				}
				this.m_dbCommand = null;
			}
		}

		// Token: 0x06000058 RID: 88 RVA: 0x000036F0 File Offset: 0x000026F0
		private void DiposeConnection()
		{
			if (this.m_dbConnection != null)
			{
				try
				{
					this.m_dbConnection.Close();
				}
				catch (Exception exception)
				{
					LogLog.Warn(AdoNetAppender.declaringType, "Exception while disposing cached connection object", exception);
				}
				this.m_dbConnection = null;
			}
		}

		// Token: 0x04000015 RID: 21
		protected bool m_usePreparedCommand;

		// Token: 0x04000016 RID: 22
		protected ArrayList m_parameters;

		// Token: 0x04000017 RID: 23
		private SecurityContext m_securityContext;

		// Token: 0x04000018 RID: 24
		private IDbConnection m_dbConnection;

		// Token: 0x04000019 RID: 25
		private IDbCommand m_dbCommand;

		// Token: 0x0400001A RID: 26
		private string m_connectionString;

		// Token: 0x0400001B RID: 27
		private string m_appSettingsKey;

		// Token: 0x0400001C RID: 28
		private string m_connectionStringName;

		// Token: 0x0400001D RID: 29
		private string m_connectionType;

		// Token: 0x0400001E RID: 30
		private string m_commandText;

		// Token: 0x0400001F RID: 31
		private CommandType m_commandType;

		// Token: 0x04000020 RID: 32
		private bool m_useTransactions;

		// Token: 0x04000021 RID: 33
		private bool m_reconnectOnError;

		// Token: 0x04000022 RID: 34
		private static readonly Type declaringType = typeof(AdoNetAppender);
	}
}
