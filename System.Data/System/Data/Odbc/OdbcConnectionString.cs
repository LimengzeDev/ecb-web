using System;
using System.Data.Common;
using System.Security;
using System.Security.Permissions;

namespace System.Data.Odbc
{
	// Token: 0x02000295 RID: 661
	internal sealed class OdbcConnectionString : DbConnectionOptions
	{
		// Token: 0x06002844 RID: 10308 RVA: 0x0010E1E0 File Offset: 0x0010D5E0
		internal OdbcConnectionString(string connectionString, bool validate) : base(connectionString, null, true)
		{
			if (!validate)
			{
				string text = null;
				int num = 0;
				this._expandedConnectionString = base.ExpandDataDirectories(ref text, ref num);
			}
			if ((validate || this._expandedConnectionString == null) && connectionString != null && 1024 < connectionString.Length)
			{
				throw ODBC.ConnectionStringTooLong();
			}
		}

		// Token: 0x06002845 RID: 10309 RVA: 0x0010E230 File Offset: 0x0010D630
		protected internal override PermissionSet CreatePermissionSet()
		{
			PermissionSet permissionSet;
			if (base.ContainsKey("savefile"))
			{
				permissionSet = new NamedPermissionSet("FullTrust");
			}
			else
			{
				permissionSet = new PermissionSet(PermissionState.None);
				permissionSet.AddPermission(new OdbcPermission(this));
			}
			return permissionSet;
		}

		// Token: 0x06002846 RID: 10310 RVA: 0x0010E26C File Offset: 0x0010D66C
		protected internal override string Expand()
		{
			if (this._expandedConnectionString != null)
			{
				return this._expandedConnectionString;
			}
			return base.Expand();
		}

		// Token: 0x04001A76 RID: 6774
		private readonly string _expandedConnectionString;
	}
}
