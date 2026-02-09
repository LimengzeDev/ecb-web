using System;

namespace OA.Model
{
	// Token: 0x0200000E RID: 14
	[Serializable]
	public class aspnet_UsersInRoles
	{
		// Token: 0x1700005D RID: 93
		// (get) Token: 0x060000C7 RID: 199 RVA: 0x00002714 File Offset: 0x00000914
		// (set) Token: 0x060000C6 RID: 198 RVA: 0x0000270B File Offset: 0x0000090B
		public Guid UserId
		{
			get
			{
				return this._userid;
			}
			set
			{
				this._userid = value;
			}
		}

		// Token: 0x1700005E RID: 94
		// (get) Token: 0x060000C9 RID: 201 RVA: 0x00002725 File Offset: 0x00000925
		// (set) Token: 0x060000C8 RID: 200 RVA: 0x0000271C File Offset: 0x0000091C
		public Guid RoleId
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

		// Token: 0x0400005D RID: 93
		private Guid _userid;

		// Token: 0x0400005E RID: 94
		private Guid _roleid;
	}
}
