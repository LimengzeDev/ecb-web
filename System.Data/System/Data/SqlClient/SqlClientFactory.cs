using System;
using System.Data.Common;
using System.Data.Sql;
using System.Security;
using System.Security.Permissions;

namespace System.Data.SqlClient
{
	// Token: 0x020001AE RID: 430
	public sealed class SqlClientFactory : DbProviderFactory, IServiceProvider
	{
		// Token: 0x06001930 RID: 6448 RVA: 0x000B3294 File Offset: 0x000B2694
		private SqlClientFactory()
		{
		}

		// Token: 0x1700038A RID: 906
		// (get) Token: 0x06001931 RID: 6449 RVA: 0x000B32A8 File Offset: 0x000B26A8
		public override bool CanCreateDataSourceEnumerator
		{
			get
			{
				return true;
			}
		}

		// Token: 0x06001932 RID: 6450 RVA: 0x000B32B8 File Offset: 0x000B26B8
		public override DbCommand CreateCommand()
		{
			return new SqlCommand();
		}

		// Token: 0x06001933 RID: 6451 RVA: 0x000B32CC File Offset: 0x000B26CC
		public override DbCommandBuilder CreateCommandBuilder()
		{
			return new SqlCommandBuilder();
		}

		// Token: 0x06001934 RID: 6452 RVA: 0x000B32E0 File Offset: 0x000B26E0
		public override DbConnection CreateConnection()
		{
			return new SqlConnection();
		}

		// Token: 0x06001935 RID: 6453 RVA: 0x000B32F4 File Offset: 0x000B26F4
		public override DbConnectionStringBuilder CreateConnectionStringBuilder()
		{
			return new SqlConnectionStringBuilder();
		}

		// Token: 0x06001936 RID: 6454 RVA: 0x000B3308 File Offset: 0x000B2708
		public override DbDataAdapter CreateDataAdapter()
		{
			return new SqlDataAdapter();
		}

		// Token: 0x06001937 RID: 6455 RVA: 0x000B331C File Offset: 0x000B271C
		public override DbParameter CreateParameter()
		{
			return new SqlParameter();
		}

		// Token: 0x06001938 RID: 6456 RVA: 0x000B3330 File Offset: 0x000B2730
		public override CodeAccessPermission CreatePermission(PermissionState state)
		{
			return new SqlClientPermission(state);
		}

		// Token: 0x06001939 RID: 6457 RVA: 0x000B3344 File Offset: 0x000B2744
		public override DbDataSourceEnumerator CreateDataSourceEnumerator()
		{
			return SqlDataSourceEnumerator.Instance;
		}

		// Token: 0x0600193A RID: 6458 RVA: 0x000B3358 File Offset: 0x000B2758
		object IServiceProvider.GetService(Type serviceType)
		{
			object result = null;
			if (serviceType == GreenMethods.SystemDataCommonDbProviderServices_Type)
			{
				result = GreenMethods.SystemDataSqlClientSqlProviderServices_Instance();
			}
			return result;
		}

		// Token: 0x04000EFC RID: 3836
		public static readonly SqlClientFactory Instance = new SqlClientFactory();
	}
}
