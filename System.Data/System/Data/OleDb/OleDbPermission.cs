using System;
using System.ComponentModel;
using System.Data.Common;
using System.Security;
using System.Security.Permissions;

namespace System.Data.OleDb
{
	// Token: 0x0200025B RID: 603
	[Serializable]
	public sealed class OleDbPermission : DBDataPermission
	{
		// Token: 0x0600264B RID: 9803 RVA: 0x00104A94 File Offset: 0x00103E94
		[Obsolete("OleDbPermission() has been deprecated.  Use the OleDbPermission(PermissionState.None) constructor.  http://go.microsoft.com/fwlink/?linkid=14202", true)]
		public OleDbPermission() : this(PermissionState.None)
		{
		}

		// Token: 0x0600264C RID: 9804 RVA: 0x00104AA8 File Offset: 0x00103EA8
		public OleDbPermission(PermissionState state) : base(state)
		{
		}

		// Token: 0x0600264D RID: 9805 RVA: 0x00104ABC File Offset: 0x00103EBC
		[Obsolete("OleDbPermission(PermissionState state, Boolean allowBlankPassword) has been deprecated.  Use the OleDbPermission(PermissionState.None) constructor.  http://go.microsoft.com/fwlink/?linkid=14202", true)]
		public OleDbPermission(PermissionState state, bool allowBlankPassword) : this(state)
		{
			base.AllowBlankPassword = allowBlankPassword;
		}

		// Token: 0x0600264E RID: 9806 RVA: 0x00104AD8 File Offset: 0x00103ED8
		private OleDbPermission(OleDbPermission permission) : base(permission)
		{
		}

		// Token: 0x0600264F RID: 9807 RVA: 0x00104AEC File Offset: 0x00103EEC
		internal OleDbPermission(OleDbPermissionAttribute permissionAttribute) : base(permissionAttribute)
		{
		}

		// Token: 0x06002650 RID: 9808 RVA: 0x00104B00 File Offset: 0x00103F00
		internal OleDbPermission(OleDbConnectionString constr) : base(constr)
		{
			if (constr == null || constr.IsEmpty)
			{
				base.Add(ADP.StrEmpty, ADP.StrEmpty, KeyRestrictionBehavior.AllowOnly);
			}
		}

		// Token: 0x17000637 RID: 1591
		// (get) Token: 0x06002651 RID: 9809 RVA: 0x00104B30 File Offset: 0x00103F30
		// (set) Token: 0x06002652 RID: 9810 RVA: 0x00104B80 File Offset: 0x00103F80
		[Browsable(false)]
		[Obsolete("Provider property has been deprecated.  Use the Add method.  http://go.microsoft.com/fwlink/?linkid=14202")]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public string Provider
		{
			get
			{
				string text = this._providers;
				if (text == null)
				{
					string[] providerRestriction = this._providerRestriction;
					if (providerRestriction != null && providerRestriction.Length != 0)
					{
						text = providerRestriction[0];
						for (int i = 1; i < providerRestriction.Length; i++)
						{
							text = text + ";" + providerRestriction[i];
						}
					}
				}
				if (text == null)
				{
					return ADP.StrEmpty;
				}
				return text;
			}
			set
			{
				string[] array = null;
				if (!ADP.IsEmpty(value))
				{
					array = value.Split(new char[]
					{
						';'
					});
					array = DBConnectionString.RemoveDuplicates(array);
				}
				this._providerRestriction = array;
				this._providers = value;
			}
		}

		// Token: 0x06002653 RID: 9811 RVA: 0x00104BC0 File Offset: 0x00103FC0
		public override IPermission Copy()
		{
			return new OleDbPermission(this);
		}

		// Token: 0x04001762 RID: 5986
		private string[] _providerRestriction;

		// Token: 0x04001763 RID: 5987
		private string _providers;
	}
}
