using System;

namespace OA.Model
{
	// Token: 0x0200005D RID: 93
	[Serializable]
	public class OA_RoleInMenu
	{
		// Token: 0x170003E6 RID: 998
		// (get) Token: 0x06000828 RID: 2088 RVA: 0x00006609 File Offset: 0x00004809
		// (set) Token: 0x06000827 RID: 2087 RVA: 0x00006600 File Offset: 0x00004800
		public int RoleMenuID
		{
			get
			{
				return this._rolemenuid;
			}
			set
			{
				this._rolemenuid = value;
			}
		}

		// Token: 0x170003E7 RID: 999
		// (get) Token: 0x0600082A RID: 2090 RVA: 0x0000661A File Offset: 0x0000481A
		// (set) Token: 0x06000829 RID: 2089 RVA: 0x00006611 File Offset: 0x00004811
		public Guid RoleID
		{
			get
			{
				return this._roleid;
			}
			set
			{
				this._roleid = value;
			}
		}

		// Token: 0x170003E8 RID: 1000
		// (get) Token: 0x0600082C RID: 2092 RVA: 0x0000662B File Offset: 0x0000482B
		// (set) Token: 0x0600082B RID: 2091 RVA: 0x00006622 File Offset: 0x00004822
		public int? MenuID
		{
			get
			{
				return this._menuid;
			}
			set
			{
				this._menuid = value;
			}
		}

		// Token: 0x040003E6 RID: 998
		private int _rolemenuid;

		// Token: 0x040003E7 RID: 999
		private Guid _roleid;

		// Token: 0x040003E8 RID: 1000
		private int? _menuid;
	}
}
