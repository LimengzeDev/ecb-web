using System;
using System.Data.Common;
using System.Security;
using System.Security.Permissions;

namespace System.Data.Odbc
{
	// Token: 0x020002A9 RID: 681
	[AttributeUsage(AttributeTargets.Assembly | AttributeTargets.Class | AttributeTargets.Struct | AttributeTargets.Constructor | AttributeTargets.Method, AllowMultiple = true, Inherited = false)]
	[Serializable]
	public sealed class OdbcPermissionAttribute : DBDataPermissionAttribute
	{
		// Token: 0x060029AB RID: 10667 RVA: 0x00115DB0 File Offset: 0x001151B0
		public OdbcPermissionAttribute(SecurityAction action) : base(action)
		{
		}

		// Token: 0x060029AC RID: 10668 RVA: 0x00115DC4 File Offset: 0x001151C4
		public override IPermission CreatePermission()
		{
			return new OdbcPermission(this);
		}
	}
}
