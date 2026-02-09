using System;
using System.Data.Common;
using System.Security;
using System.Security.Permissions;

namespace System.Data.Odbc
{
	// Token: 0x020002A8 RID: 680
	[Serializable]
	public sealed class OdbcPermission : DBDataPermission
	{
		// Token: 0x060029A3 RID: 10659 RVA: 0x00115CE0 File Offset: 0x001150E0
		[Obsolete("OdbcPermission() has been deprecated.  Use the OdbcPermission(PermissionState.None) constructor.  http://go.microsoft.com/fwlink/?linkid=14202", true)]
		public OdbcPermission() : this(PermissionState.None)
		{
		}

		// Token: 0x060029A4 RID: 10660 RVA: 0x00115CF4 File Offset: 0x001150F4
		public OdbcPermission(PermissionState state) : base(state)
		{
		}

		// Token: 0x060029A5 RID: 10661 RVA: 0x00115D08 File Offset: 0x00115108
		[Obsolete("OdbcPermission(PermissionState state, Boolean allowBlankPassword) has been deprecated.  Use the OdbcPermission(PermissionState.None) constructor.  http://go.microsoft.com/fwlink/?linkid=14202", true)]
		public OdbcPermission(PermissionState state, bool allowBlankPassword) : this(state)
		{
			base.AllowBlankPassword = allowBlankPassword;
		}

		// Token: 0x060029A6 RID: 10662 RVA: 0x00115D24 File Offset: 0x00115124
		private OdbcPermission(OdbcPermission permission) : base(permission)
		{
		}

		// Token: 0x060029A7 RID: 10663 RVA: 0x00115D38 File Offset: 0x00115138
		internal OdbcPermission(OdbcPermissionAttribute permissionAttribute) : base(permissionAttribute)
		{
		}

		// Token: 0x060029A8 RID: 10664 RVA: 0x00115D4C File Offset: 0x0011514C
		internal OdbcPermission(OdbcConnectionString constr) : base(constr)
		{
			if (constr == null || constr.IsEmpty)
			{
				base.Add(ADP.StrEmpty, ADP.StrEmpty, KeyRestrictionBehavior.AllowOnly);
			}
		}

		// Token: 0x060029A9 RID: 10665 RVA: 0x00115D7C File Offset: 0x0011517C
		public override void Add(string connectionString, string restrictions, KeyRestrictionBehavior behavior)
		{
			DBConnectionString entry = new DBConnectionString(connectionString, restrictions, behavior, null, true);
			base.AddPermissionEntry(entry);
		}

		// Token: 0x060029AA RID: 10666 RVA: 0x00115D9C File Offset: 0x0011519C
		public override IPermission Copy()
		{
			return new OdbcPermission(this);
		}
	}
}
