using System;
using System.Collections.Specialized;
using System.Configuration;
using System.Data.Common;
using System.Data.ProviderBase;
using System.IO;
using System.Reflection;

namespace System.Data.Odbc
{
	// Token: 0x02000291 RID: 657
	internal sealed class OdbcConnectionFactory : DbConnectionFactory
	{
		// Token: 0x060027FB RID: 10235 RVA: 0x0010D79C File Offset: 0x0010CB9C
		private OdbcConnectionFactory()
		{
		}

		// Token: 0x17000674 RID: 1652
		// (get) Token: 0x060027FC RID: 10236 RVA: 0x0010D7B0 File Offset: 0x0010CBB0
		public override DbProviderFactory ProviderFactory
		{
			get
			{
				return OdbcFactory.Instance;
			}
		}

		// Token: 0x060027FD RID: 10237 RVA: 0x0010D7C4 File Offset: 0x0010CBC4
		protected override DbConnectionInternal CreateConnection(DbConnectionOptions options, DbConnectionPoolKey poolKey, object poolGroupProviderInfo, DbConnectionPool pool, DbConnection owningObject)
		{
			return new OdbcConnectionOpen(owningObject as OdbcConnection, options as OdbcConnectionString);
		}

		// Token: 0x060027FE RID: 10238 RVA: 0x0010D7E8 File Offset: 0x0010CBE8
		protected override DbConnectionOptions CreateConnectionOptions(string connectionString, DbConnectionOptions previous)
		{
			return new OdbcConnectionString(connectionString, previous != null);
		}

		// Token: 0x060027FF RID: 10239 RVA: 0x0010D804 File Offset: 0x0010CC04
		protected override DbConnectionPoolGroupOptions CreateConnectionPoolGroupOptions(DbConnectionOptions connectionOptions)
		{
			return null;
		}

		// Token: 0x06002800 RID: 10240 RVA: 0x0010D814 File Offset: 0x0010CC14
		internal override DbConnectionPoolGroupProviderInfo CreateConnectionPoolGroupProviderInfo(DbConnectionOptions connectionOptions)
		{
			return new OdbcConnectionPoolGroupProviderInfo();
		}

		// Token: 0x06002801 RID: 10241 RVA: 0x0010D828 File Offset: 0x0010CC28
		protected override DbMetaDataFactory CreateMetaDataFactory(DbConnectionInternal internalConnection, out bool cacheMetaDataFactory)
		{
			cacheMetaDataFactory = false;
			OdbcConnection outerConnection = ((OdbcConnectionOpen)internalConnection).OuterConnection;
			NameValueCollection nameValueCollection = (NameValueCollection)PrivilegedConfigurationManager.GetSection("system.data.odbc");
			Stream stream = null;
			object obj = null;
			string infoStringUnhandled = outerConnection.GetInfoStringUnhandled(ODBC32.SQL_INFO.DRIVER_NAME);
			if (infoStringUnhandled != null)
			{
				obj = infoStringUnhandled;
			}
			if (nameValueCollection != null)
			{
				string[] array = null;
				string text = null;
				if (obj != null)
				{
					text = (string)obj + ":MetaDataXml";
					array = nameValueCollection.GetValues(text);
				}
				if (array == null)
				{
					text = "defaultMetaDataXml";
					array = nameValueCollection.GetValues(text);
				}
				if (array != null)
				{
					stream = ADP.GetXmlStreamFromValues(array, text);
				}
			}
			if (stream == null)
			{
				stream = Assembly.GetExecutingAssembly().GetManifestResourceStream("System.Data.Odbc.OdbcMetaData.xml");
				cacheMetaDataFactory = true;
			}
			string infoStringUnhandled2 = outerConnection.GetInfoStringUnhandled(ODBC32.SQL_INFO.DBMS_VER);
			return new OdbcMetaDataFactory(stream, infoStringUnhandled2, infoStringUnhandled2, outerConnection);
		}

		// Token: 0x06002802 RID: 10242 RVA: 0x0010D8DC File Offset: 0x0010CCDC
		internal override DbConnectionPoolGroup GetConnectionPoolGroup(DbConnection connection)
		{
			OdbcConnection odbcConnection = connection as OdbcConnection;
			if (odbcConnection != null)
			{
				return odbcConnection.PoolGroup;
			}
			return null;
		}

		// Token: 0x06002803 RID: 10243 RVA: 0x0010D8FC File Offset: 0x0010CCFC
		internal override DbConnectionInternal GetInnerConnection(DbConnection connection)
		{
			OdbcConnection odbcConnection = connection as OdbcConnection;
			if (odbcConnection != null)
			{
				return odbcConnection.InnerConnection;
			}
			return null;
		}

		// Token: 0x06002804 RID: 10244 RVA: 0x0010D91C File Offset: 0x0010CD1C
		protected override int GetObjectId(DbConnection connection)
		{
			OdbcConnection odbcConnection = connection as OdbcConnection;
			if (odbcConnection != null)
			{
				return odbcConnection.ObjectID;
			}
			return 0;
		}

		// Token: 0x06002805 RID: 10245 RVA: 0x0010D93C File Offset: 0x0010CD3C
		internal override void PermissionDemand(DbConnection outerConnection)
		{
			OdbcConnection odbcConnection = outerConnection as OdbcConnection;
			if (odbcConnection != null)
			{
				odbcConnection.PermissionDemand();
			}
		}

		// Token: 0x06002806 RID: 10246 RVA: 0x0010D95C File Offset: 0x0010CD5C
		internal override void SetConnectionPoolGroup(DbConnection outerConnection, DbConnectionPoolGroup poolGroup)
		{
			OdbcConnection odbcConnection = outerConnection as OdbcConnection;
			if (odbcConnection != null)
			{
				odbcConnection.PoolGroup = poolGroup;
			}
		}

		// Token: 0x06002807 RID: 10247 RVA: 0x0010D97C File Offset: 0x0010CD7C
		internal override void SetInnerConnectionEvent(DbConnection owningObject, DbConnectionInternal to)
		{
			OdbcConnection odbcConnection = owningObject as OdbcConnection;
			if (odbcConnection != null)
			{
				odbcConnection.SetInnerConnectionEvent(to);
			}
		}

		// Token: 0x06002808 RID: 10248 RVA: 0x0010D99C File Offset: 0x0010CD9C
		internal override bool SetInnerConnectionFrom(DbConnection owningObject, DbConnectionInternal to, DbConnectionInternal from)
		{
			OdbcConnection odbcConnection = owningObject as OdbcConnection;
			return odbcConnection != null && odbcConnection.SetInnerConnectionFrom(to, from);
		}

		// Token: 0x06002809 RID: 10249 RVA: 0x0010D9C0 File Offset: 0x0010CDC0
		internal override void SetInnerConnectionTo(DbConnection owningObject, DbConnectionInternal to)
		{
			OdbcConnection odbcConnection = owningObject as OdbcConnection;
			if (odbcConnection != null)
			{
				odbcConnection.SetInnerConnectionTo(to);
			}
		}

		// Token: 0x04001A61 RID: 6753
		private const string _MetaData = ":MetaDataXml";

		// Token: 0x04001A62 RID: 6754
		private const string _defaultMetaDataXml = "defaultMetaDataXml";

		// Token: 0x04001A63 RID: 6755
		public static readonly OdbcConnectionFactory SingletonInstance = new OdbcConnectionFactory();
	}
}
