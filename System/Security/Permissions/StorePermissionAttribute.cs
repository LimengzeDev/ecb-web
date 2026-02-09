using System;

namespace System.Security.Permissions
{
	// Token: 0x02000483 RID: 1155
	[AttributeUsage(AttributeTargets.Assembly | AttributeTargets.Class | AttributeTargets.Struct | AttributeTargets.Constructor | AttributeTargets.Method, AllowMultiple = true, Inherited = false)]
	[Serializable]
	public sealed class StorePermissionAttribute : CodeAccessSecurityAttribute
	{
		// Token: 0x06002AD6 RID: 10966 RVA: 0x000C3026 File Offset: 0x000C1226
		public StorePermissionAttribute(SecurityAction action) : base(action)
		{
		}

		// Token: 0x17000A59 RID: 2649
		// (get) Token: 0x06002AD7 RID: 10967 RVA: 0x000C302F File Offset: 0x000C122F
		// (set) Token: 0x06002AD8 RID: 10968 RVA: 0x000C3037 File Offset: 0x000C1237
		public StorePermissionFlags Flags
		{
			get
			{
				return this.m_flags;
			}
			set
			{
				StorePermission.VerifyFlags(value);
				this.m_flags = value;
			}
		}

		// Token: 0x17000A5A RID: 2650
		// (get) Token: 0x06002AD9 RID: 10969 RVA: 0x000C3046 File Offset: 0x000C1246
		// (set) Token: 0x06002ADA RID: 10970 RVA: 0x000C3053 File Offset: 0x000C1253
		public bool CreateStore
		{
			get
			{
				return (this.m_flags & StorePermissionFlags.CreateStore) > StorePermissionFlags.NoFlags;
			}
			set
			{
				this.m_flags = (value ? (this.m_flags | StorePermissionFlags.CreateStore) : (this.m_flags & ~StorePermissionFlags.CreateStore));
			}
		}

		// Token: 0x17000A5B RID: 2651
		// (get) Token: 0x06002ADB RID: 10971 RVA: 0x000C3071 File Offset: 0x000C1271
		// (set) Token: 0x06002ADC RID: 10972 RVA: 0x000C307E File Offset: 0x000C127E
		public bool DeleteStore
		{
			get
			{
				return (this.m_flags & StorePermissionFlags.DeleteStore) > StorePermissionFlags.NoFlags;
			}
			set
			{
				this.m_flags = (value ? (this.m_flags | StorePermissionFlags.DeleteStore) : (this.m_flags & ~StorePermissionFlags.DeleteStore));
			}
		}

		// Token: 0x17000A5C RID: 2652
		// (get) Token: 0x06002ADD RID: 10973 RVA: 0x000C309C File Offset: 0x000C129C
		// (set) Token: 0x06002ADE RID: 10974 RVA: 0x000C30A9 File Offset: 0x000C12A9
		public bool EnumerateStores
		{
			get
			{
				return (this.m_flags & StorePermissionFlags.EnumerateStores) > StorePermissionFlags.NoFlags;
			}
			set
			{
				this.m_flags = (value ? (this.m_flags | StorePermissionFlags.EnumerateStores) : (this.m_flags & ~StorePermissionFlags.EnumerateStores));
			}
		}

		// Token: 0x17000A5D RID: 2653
		// (get) Token: 0x06002ADF RID: 10975 RVA: 0x000C30C7 File Offset: 0x000C12C7
		// (set) Token: 0x06002AE0 RID: 10976 RVA: 0x000C30D5 File Offset: 0x000C12D5
		public bool OpenStore
		{
			get
			{
				return (this.m_flags & StorePermissionFlags.OpenStore) > StorePermissionFlags.NoFlags;
			}
			set
			{
				this.m_flags = (value ? (this.m_flags | StorePermissionFlags.OpenStore) : (this.m_flags & ~StorePermissionFlags.OpenStore));
			}
		}

		// Token: 0x17000A5E RID: 2654
		// (get) Token: 0x06002AE1 RID: 10977 RVA: 0x000C30F4 File Offset: 0x000C12F4
		// (set) Token: 0x06002AE2 RID: 10978 RVA: 0x000C3102 File Offset: 0x000C1302
		public bool AddToStore
		{
			get
			{
				return (this.m_flags & StorePermissionFlags.AddToStore) > StorePermissionFlags.NoFlags;
			}
			set
			{
				this.m_flags = (value ? (this.m_flags | StorePermissionFlags.AddToStore) : (this.m_flags & ~StorePermissionFlags.AddToStore));
			}
		}

		// Token: 0x17000A5F RID: 2655
		// (get) Token: 0x06002AE3 RID: 10979 RVA: 0x000C3121 File Offset: 0x000C1321
		// (set) Token: 0x06002AE4 RID: 10980 RVA: 0x000C312F File Offset: 0x000C132F
		public bool RemoveFromStore
		{
			get
			{
				return (this.m_flags & StorePermissionFlags.RemoveFromStore) > StorePermissionFlags.NoFlags;
			}
			set
			{
				this.m_flags = (value ? (this.m_flags | StorePermissionFlags.RemoveFromStore) : (this.m_flags & ~StorePermissionFlags.RemoveFromStore));
			}
		}

		// Token: 0x17000A60 RID: 2656
		// (get) Token: 0x06002AE5 RID: 10981 RVA: 0x000C314E File Offset: 0x000C134E
		// (set) Token: 0x06002AE6 RID: 10982 RVA: 0x000C315F File Offset: 0x000C135F
		public bool EnumerateCertificates
		{
			get
			{
				return (this.m_flags & StorePermissionFlags.EnumerateCertificates) > StorePermissionFlags.NoFlags;
			}
			set
			{
				this.m_flags = (value ? (this.m_flags | StorePermissionFlags.EnumerateCertificates) : (this.m_flags & ~StorePermissionFlags.EnumerateCertificates));
			}
		}

		// Token: 0x06002AE7 RID: 10983 RVA: 0x000C3184 File Offset: 0x000C1384
		public override IPermission CreatePermission()
		{
			if (base.Unrestricted)
			{
				return new StorePermission(PermissionState.Unrestricted);
			}
			return new StorePermission(this.m_flags);
		}

		// Token: 0x0400263D RID: 9789
		private StorePermissionFlags m_flags;
	}
}
