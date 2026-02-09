using System;
using System.Data.Common;
using System.Security;
using System.Security.Permissions;

namespace System.Data.Odbc
{
	// Token: 0x0200029E RID: 670
	public sealed class OdbcFactory : DbProviderFactory
	{
		// Token: 0x060028ED RID: 10477 RVA: 0x001120E4 File Offset: 0x001114E4
		private OdbcFactory()
		{
		}

		// Token: 0x060028EE RID: 10478 RVA: 0x001120F8 File Offset: 0x001114F8
		public override DbCommand CreateCommand()
		{
			return new OdbcCommand();
		}

		// Token: 0x060028EF RID: 10479 RVA: 0x0011210C File Offset: 0x0011150C
		public override DbCommandBuilder CreateCommandBuilder()
		{
			return new OdbcCommandBuilder();
		}

		// Token: 0x060028F0 RID: 10480 RVA: 0x00112120 File Offset: 0x00111520
		public override DbConnection CreateConnection()
		{
			return new OdbcConnection();
		}

		// Token: 0x060028F1 RID: 10481 RVA: 0x00112134 File Offset: 0x00111534
		public override DbConnectionStringBuilder CreateConnectionStringBuilder()
		{
			return new OdbcConnectionStringBuilder();
		}

		// Token: 0x060028F2 RID: 10482 RVA: 0x00112148 File Offset: 0x00111548
		public override DbDataAdapter CreateDataAdapter()
		{
			return new OdbcDataAdapter();
		}

		// Token: 0x060028F3 RID: 10483 RVA: 0x0011215C File Offset: 0x0011155C
		public override DbParameter CreateParameter()
		{
			return new OdbcParameter();
		}

		// Token: 0x060028F4 RID: 10484 RVA: 0x00112170 File Offset: 0x00111570
		public override CodeAccessPermission CreatePermission(PermissionState state)
		{
			return new OdbcPermission(state);
		}

		// Token: 0x04001AA1 RID: 6817
		public static readonly OdbcFactory Instance = new OdbcFactory();
	}
}
