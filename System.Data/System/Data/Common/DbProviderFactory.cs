using System;
using System.Security;
using System.Security.Permissions;

namespace System.Data.Common
{
	// Token: 0x020002FA RID: 762
	public abstract class DbProviderFactory
	{
		// Token: 0x170007E8 RID: 2024
		// (get) Token: 0x0600308D RID: 12429 RVA: 0x00130178 File Offset: 0x0012F578
		public virtual bool CanCreateDataSourceEnumerator
		{
			get
			{
				return false;
			}
		}

		// Token: 0x0600308E RID: 12430 RVA: 0x00130188 File Offset: 0x0012F588
		public virtual DbCommand CreateCommand()
		{
			return null;
		}

		// Token: 0x0600308F RID: 12431 RVA: 0x00130198 File Offset: 0x0012F598
		public virtual DbCommandBuilder CreateCommandBuilder()
		{
			return null;
		}

		// Token: 0x06003090 RID: 12432 RVA: 0x001301A8 File Offset: 0x0012F5A8
		public virtual DbConnection CreateConnection()
		{
			return null;
		}

		// Token: 0x06003091 RID: 12433 RVA: 0x001301B8 File Offset: 0x0012F5B8
		public virtual DbConnectionStringBuilder CreateConnectionStringBuilder()
		{
			return null;
		}

		// Token: 0x06003092 RID: 12434 RVA: 0x001301C8 File Offset: 0x0012F5C8
		public virtual DbDataAdapter CreateDataAdapter()
		{
			return null;
		}

		// Token: 0x06003093 RID: 12435 RVA: 0x001301D8 File Offset: 0x0012F5D8
		public virtual DbParameter CreateParameter()
		{
			return null;
		}

		// Token: 0x06003094 RID: 12436 RVA: 0x001301E8 File Offset: 0x0012F5E8
		public virtual CodeAccessPermission CreatePermission(PermissionState state)
		{
			return null;
		}

		// Token: 0x06003095 RID: 12437 RVA: 0x001301F8 File Offset: 0x0012F5F8
		public virtual DbDataSourceEnumerator CreateDataSourceEnumerator()
		{
			return null;
		}
	}
}
