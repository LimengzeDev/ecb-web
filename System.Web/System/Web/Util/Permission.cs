using System;
using System.Data.SqlClient;
using System.Security;
using System.Security.Permissions;

namespace System.Web.Util
{
	// Token: 0x02000213 RID: 531
	internal static class Permission
	{
		// Token: 0x060019B5 RID: 6581 RVA: 0x000505A4 File Offset: 0x0004E7A4
		internal static bool HasSqlClientPermission()
		{
			NamedPermissionSet namedPermissionSet = HttpRuntime.NamedPermissionSet;
			if (namedPermissionSet == null)
			{
				return true;
			}
			IPermission permission = namedPermissionSet.GetPermission(typeof(SqlClientPermission));
			if (permission == null)
			{
				return false;
			}
			IPermission permission2 = null;
			try
			{
				permission2 = new SqlClientPermission(PermissionState.Unrestricted);
			}
			catch
			{
				return false;
			}
			return permission2.IsSubsetOf(permission);
		}
	}
}
