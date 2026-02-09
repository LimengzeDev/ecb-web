using System;
using System.ComponentModel;
using System.Data.Common;
using System.Security;
using System.Security.Permissions;

namespace System.Data.OleDb
{
	// Token: 0x0200025C RID: 604
	[AttributeUsage(AttributeTargets.Assembly | AttributeTargets.Class | AttributeTargets.Struct | AttributeTargets.Constructor | AttributeTargets.Method, AllowMultiple = true, Inherited = false)]
	[Serializable]
	public sealed class OleDbPermissionAttribute : DBDataPermissionAttribute
	{
		// Token: 0x06002654 RID: 9812 RVA: 0x00104BD4 File Offset: 0x00103FD4
		public OleDbPermissionAttribute(SecurityAction action) : base(action)
		{
		}

		// Token: 0x17000638 RID: 1592
		// (get) Token: 0x06002655 RID: 9813 RVA: 0x00104BE8 File Offset: 0x00103FE8
		// (set) Token: 0x06002656 RID: 9814 RVA: 0x00104C08 File Offset: 0x00104008
		[Obsolete("Provider property has been deprecated.  Use the Add method.  http://go.microsoft.com/fwlink/?linkid=14202")]
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public string Provider
		{
			get
			{
				string providers = this._providers;
				if (providers == null)
				{
					return ADP.StrEmpty;
				}
				return providers;
			}
			set
			{
				this._providers = value;
			}
		}

		// Token: 0x06002657 RID: 9815 RVA: 0x00104C1C File Offset: 0x0010401C
		public override IPermission CreatePermission()
		{
			return new OleDbPermission(this);
		}

		// Token: 0x04001764 RID: 5988
		private string _providers;
	}
}
