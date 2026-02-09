using System;
using System.ComponentModel;
using System.Security.Permissions;

namespace System.Data.Common
{
	// Token: 0x020002EE RID: 750
	[AttributeUsage(AttributeTargets.Assembly | AttributeTargets.Class | AttributeTargets.Struct | AttributeTargets.Constructor | AttributeTargets.Method, AllowMultiple = true, Inherited = false)]
	[Serializable]
	public abstract class DBDataPermissionAttribute : CodeAccessSecurityAttribute
	{
		// Token: 0x06002FC1 RID: 12225 RVA: 0x0012EDDC File Offset: 0x0012E1DC
		protected DBDataPermissionAttribute(SecurityAction action) : base(action)
		{
		}

		// Token: 0x170007BE RID: 1982
		// (get) Token: 0x06002FC2 RID: 12226 RVA: 0x0012EDF0 File Offset: 0x0012E1F0
		// (set) Token: 0x06002FC3 RID: 12227 RVA: 0x0012EE04 File Offset: 0x0012E204
		public bool AllowBlankPassword
		{
			get
			{
				return this._allowBlankPassword;
			}
			set
			{
				this._allowBlankPassword = value;
			}
		}

		// Token: 0x170007BF RID: 1983
		// (get) Token: 0x06002FC4 RID: 12228 RVA: 0x0012EE18 File Offset: 0x0012E218
		// (set) Token: 0x06002FC5 RID: 12229 RVA: 0x0012EE38 File Offset: 0x0012E238
		public string ConnectionString
		{
			get
			{
				string connectionString = this._connectionString;
				if (connectionString == null)
				{
					return string.Empty;
				}
				return connectionString;
			}
			set
			{
				this._connectionString = value;
			}
		}

		// Token: 0x170007C0 RID: 1984
		// (get) Token: 0x06002FC6 RID: 12230 RVA: 0x0012EE4C File Offset: 0x0012E24C
		// (set) Token: 0x06002FC7 RID: 12231 RVA: 0x0012EE60 File Offset: 0x0012E260
		public KeyRestrictionBehavior KeyRestrictionBehavior
		{
			get
			{
				return this._behavior;
			}
			set
			{
				if (value <= KeyRestrictionBehavior.PreventUsage)
				{
					this._behavior = value;
					return;
				}
				throw ADP.InvalidKeyRestrictionBehavior(value);
			}
		}

		// Token: 0x170007C1 RID: 1985
		// (get) Token: 0x06002FC8 RID: 12232 RVA: 0x0012EE80 File Offset: 0x0012E280
		// (set) Token: 0x06002FC9 RID: 12233 RVA: 0x0012EEA0 File Offset: 0x0012E2A0
		public string KeyRestrictions
		{
			get
			{
				string restrictions = this._restrictions;
				if (restrictions == null)
				{
					return ADP.StrEmpty;
				}
				return restrictions;
			}
			set
			{
				this._restrictions = value;
			}
		}

		// Token: 0x06002FCA RID: 12234 RVA: 0x0012EEB4 File Offset: 0x0012E2B4
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeConnectionString()
		{
			return this._connectionString != null;
		}

		// Token: 0x06002FCB RID: 12235 RVA: 0x0012EECC File Offset: 0x0012E2CC
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeKeyRestrictions()
		{
			return this._restrictions != null;
		}

		// Token: 0x04001D21 RID: 7457
		private bool _allowBlankPassword;

		// Token: 0x04001D22 RID: 7458
		private string _connectionString;

		// Token: 0x04001D23 RID: 7459
		private string _restrictions;

		// Token: 0x04001D24 RID: 7460
		private KeyRestrictionBehavior _behavior;
	}
}
