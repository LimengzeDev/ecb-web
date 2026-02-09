using System;

namespace System.Security.Permissions
{
	// Token: 0x02000487 RID: 1159
	[AttributeUsage(AttributeTargets.Assembly | AttributeTargets.Class | AttributeTargets.Struct | AttributeTargets.Constructor | AttributeTargets.Method, AllowMultiple = true, Inherited = false)]
	[Serializable]
	public sealed class TypeDescriptorPermissionAttribute : CodeAccessSecurityAttribute
	{
		// Token: 0x06002AF7 RID: 10999 RVA: 0x000C3563 File Offset: 0x000C1763
		public TypeDescriptorPermissionAttribute(SecurityAction action) : base(action)
		{
		}

		// Token: 0x17000A62 RID: 2658
		// (get) Token: 0x06002AF8 RID: 11000 RVA: 0x000C356C File Offset: 0x000C176C
		// (set) Token: 0x06002AF9 RID: 11001 RVA: 0x000C3574 File Offset: 0x000C1774
		public TypeDescriptorPermissionFlags Flags
		{
			get
			{
				return this.m_flags;
			}
			set
			{
				TypeDescriptorPermission.VerifyFlags(value);
				this.m_flags = value;
			}
		}

		// Token: 0x17000A63 RID: 2659
		// (get) Token: 0x06002AFA RID: 11002 RVA: 0x000C3583 File Offset: 0x000C1783
		// (set) Token: 0x06002AFB RID: 11003 RVA: 0x000C3590 File Offset: 0x000C1790
		public bool RestrictedRegistrationAccess
		{
			get
			{
				return (this.m_flags & TypeDescriptorPermissionFlags.RestrictedRegistrationAccess) > TypeDescriptorPermissionFlags.NoFlags;
			}
			set
			{
				this.m_flags = (value ? (this.m_flags | TypeDescriptorPermissionFlags.RestrictedRegistrationAccess) : (this.m_flags & ~TypeDescriptorPermissionFlags.RestrictedRegistrationAccess));
			}
		}

		// Token: 0x06002AFC RID: 11004 RVA: 0x000C35AE File Offset: 0x000C17AE
		public override IPermission CreatePermission()
		{
			if (base.Unrestricted)
			{
				return new TypeDescriptorPermission(PermissionState.Unrestricted);
			}
			return new TypeDescriptorPermission(this.m_flags);
		}

		// Token: 0x0400264C RID: 9804
		private TypeDescriptorPermissionFlags m_flags;
	}
}
