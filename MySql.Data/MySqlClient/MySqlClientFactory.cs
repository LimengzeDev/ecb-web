using System;
using System.Data.Common;

namespace MySql.Data.MySqlClient
{
	// Token: 0x02000036 RID: 54
	public sealed class MySqlClientFactory : DbProviderFactory
	{
		// Token: 0x060002DB RID: 731 RVA: 0x0001167D File Offset: 0x0001067D
		public override DbCommandBuilder CreateCommandBuilder()
		{
			return new MySqlCommandBuilder();
		}

		// Token: 0x060002DC RID: 732 RVA: 0x00011684 File Offset: 0x00010684
		public override DbCommand CreateCommand()
		{
			return new MySqlCommand();
		}

		// Token: 0x060002DD RID: 733 RVA: 0x0001168B File Offset: 0x0001068B
		public override DbConnection CreateConnection()
		{
			return new MySqlConnection();
		}

		// Token: 0x060002DE RID: 734 RVA: 0x00011692 File Offset: 0x00010692
		public override DbDataAdapter CreateDataAdapter()
		{
			return new MySqlDataAdapter();
		}

		// Token: 0x060002DF RID: 735 RVA: 0x00011699 File Offset: 0x00010699
		public override DbParameter CreateParameter()
		{
			return new MySqlParameter();
		}

		// Token: 0x060002E0 RID: 736 RVA: 0x000116A0 File Offset: 0x000106A0
		public override DbConnectionStringBuilder CreateConnectionStringBuilder()
		{
			return new MySqlConnectionStringBuilder();
		}

		// Token: 0x17000105 RID: 261
		// (get) Token: 0x060002E1 RID: 737 RVA: 0x000116A7 File Offset: 0x000106A7
		public override bool CanCreateDataSourceEnumerator
		{
			get
			{
				return false;
			}
		}

		// Token: 0x04000202 RID: 514
		public static readonly MySqlClientFactory Instance = new MySqlClientFactory();
	}
}
