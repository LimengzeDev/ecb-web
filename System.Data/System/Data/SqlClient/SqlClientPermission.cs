using System;
using System.Data.Common;
using System.Security;
using System.Security.Permissions;

namespace System.Data.SqlClient
{
	// Token: 0x020001B0 RID: 432
	[Serializable]
	public sealed class SqlClientPermission : DBDataPermission
	{
		// Token: 0x0600193D RID: 6461 RVA: 0x000B3424 File Offset: 0x000B2824
		[Obsolete("SqlClientPermission() has been deprecated.  Use the SqlClientPermission(PermissionState.None) constructor.  http://go.microsoft.com/fwlink/?linkid=14202", true)]
		public SqlClientPermission() : this(PermissionState.None)
		{
		}

		// Token: 0x0600193E RID: 6462 RVA: 0x000B3438 File Offset: 0x000B2838
		public SqlClientPermission(PermissionState state) : base(state)
		{
		}

		// Token: 0x0600193F RID: 6463 RVA: 0x000B344C File Offset: 0x000B284C
		[Obsolete("SqlClientPermission(PermissionState state, Boolean allowBlankPassword) has been deprecated.  Use the SqlClientPermission(PermissionState.None) constructor.  http://go.microsoft.com/fwlink/?linkid=14202", true)]
		public SqlClientPermission(PermissionState state, bool allowBlankPassword) : this(state)
		{
			base.AllowBlankPassword = allowBlankPassword;
		}

		// Token: 0x06001940 RID: 6464 RVA: 0x000B3468 File Offset: 0x000B2868
		private SqlClientPermission(SqlClientPermission permission) : base(permission)
		{
		}

		// Token: 0x06001941 RID: 6465 RVA: 0x000B347C File Offset: 0x000B287C
		internal SqlClientPermission(SqlClientPermissionAttribute permissionAttribute) : base(permissionAttribute)
		{
		}

		// Token: 0x06001942 RID: 6466 RVA: 0x000B3490 File Offset: 0x000B2890
		internal SqlClientPermission(SqlConnectionString constr) : base(constr)
		{
			if (constr == null || constr.IsEmpty)
			{
				base.Add(ADP.StrEmpty, ADP.StrEmpty, KeyRestrictionBehavior.AllowOnly);
			}
		}

		// Token: 0x06001943 RID: 6467 RVA: 0x000B34C0 File Offset: 0x000B28C0
		public override void Add(string connectionString, string restrictions, KeyRestrictionBehavior behavior)
		{
			DBConnectionString entry = new DBConnectionString(connectionString, restrictions, behavior, SqlConnectionString.GetParseSynonyms(), false);
			base.AddPermissionEntry(entry);
		}

		// Token: 0x06001944 RID: 6468 RVA: 0x000B34E4 File Offset: 0x000B28E4
		public override IPermission Copy()
		{
			return new SqlClientPermission(this);
		}
	}
}
