using System;
using System.Data.Common;
using System.Security;
using System.Security.Permissions;

namespace System.Data.OleDb
{
	// Token: 0x02000251 RID: 593
	public sealed class OleDbFactory : DbProviderFactory
	{
		// Token: 0x060025B5 RID: 9653 RVA: 0x00101FFC File Offset: 0x001013FC
		private OleDbFactory()
		{
		}

		// Token: 0x060025B6 RID: 9654 RVA: 0x00102010 File Offset: 0x00101410
		public override DbCommand CreateCommand()
		{
			return new OleDbCommand();
		}

		// Token: 0x060025B7 RID: 9655 RVA: 0x00102024 File Offset: 0x00101424
		public override DbCommandBuilder CreateCommandBuilder()
		{
			return new OleDbCommandBuilder();
		}

		// Token: 0x060025B8 RID: 9656 RVA: 0x00102038 File Offset: 0x00101438
		public override DbConnection CreateConnection()
		{
			return new OleDbConnection();
		}

		// Token: 0x060025B9 RID: 9657 RVA: 0x0010204C File Offset: 0x0010144C
		public override DbConnectionStringBuilder CreateConnectionStringBuilder()
		{
			return new OleDbConnectionStringBuilder();
		}

		// Token: 0x060025BA RID: 9658 RVA: 0x00102060 File Offset: 0x00101460
		public override DbDataAdapter CreateDataAdapter()
		{
			return new OleDbDataAdapter();
		}

		// Token: 0x060025BB RID: 9659 RVA: 0x00102074 File Offset: 0x00101474
		public override DbParameter CreateParameter()
		{
			return new OleDbParameter();
		}

		// Token: 0x060025BC RID: 9660 RVA: 0x00102088 File Offset: 0x00101488
		public override CodeAccessPermission CreatePermission(PermissionState state)
		{
			return new OleDbPermission(state);
		}

		// Token: 0x04001603 RID: 5635
		public static readonly OleDbFactory Instance = new OleDbFactory();
	}
}
