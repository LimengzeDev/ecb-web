using System;
using System.Data.Common;
using System.Security;
using System.Security.Permissions;

namespace System.Data.SqlClient
{
	// Token: 0x020001B1 RID: 433
	[AttributeUsage(AttributeTargets.Assembly | AttributeTargets.Class | AttributeTargets.Struct | AttributeTargets.Constructor | AttributeTargets.Method, AllowMultiple = true, Inherited = false)]
	[Serializable]
	public sealed class SqlClientPermissionAttribute : DBDataPermissionAttribute
	{
		// Token: 0x06001945 RID: 6469 RVA: 0x000B34F8 File Offset: 0x000B28F8
		public SqlClientPermissionAttribute(SecurityAction action) : base(action)
		{
		}

		// Token: 0x06001946 RID: 6470 RVA: 0x000B350C File Offset: 0x000B290C
		public override IPermission CreatePermission()
		{
			return new SqlClientPermission(this);
		}
	}
}
