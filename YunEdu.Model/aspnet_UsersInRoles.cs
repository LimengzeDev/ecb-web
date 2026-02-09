using System;

namespace YunEdu.Model
{
	// Token: 0x0200007F RID: 127
	[Serializable]
	public class aspnet_UsersInRoles
	{
		// Token: 0x170006B7 RID: 1719
		// (get) Token: 0x06000DEC RID: 3564 RVA: 0x000096C6 File Offset: 0x000086C6
		// (set) Token: 0x06000DEB RID: 3563 RVA: 0x000096BD File Offset: 0x000086BD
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

		// Token: 0x170006B8 RID: 1720
		// (get) Token: 0x06000DEE RID: 3566 RVA: 0x000096D7 File Offset: 0x000086D7
		// (set) Token: 0x06000DED RID: 3565 RVA: 0x000096CE File Offset: 0x000086CE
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

		// Token: 0x170006B9 RID: 1721
		// (get) Token: 0x06000DF0 RID: 3568 RVA: 0x000096E8 File Offset: 0x000086E8
		// (set) Token: 0x06000DEF RID: 3567 RVA: 0x000096DF File Offset: 0x000086DF
		public int ColumnID
		{
			get
			{
				return this._columnid;
			}
			set
			{
				this._columnid = value;
			}
		}

		// Token: 0x170006BA RID: 1722
		// (get) Token: 0x06000DF2 RID: 3570 RVA: 0x000096F9 File Offset: 0x000086F9
		// (set) Token: 0x06000DF1 RID: 3569 RVA: 0x000096F0 File Offset: 0x000086F0
		public string ColumnPath
		{
			get
			{
				return this._columnpath;
			}
			set
			{
				this._columnpath = value;
			}
		}

		// Token: 0x170006BB RID: 1723
		// (get) Token: 0x06000DF4 RID: 3572 RVA: 0x0000970A File Offset: 0x0000870A
		// (set) Token: 0x06000DF3 RID: 3571 RVA: 0x00009701 File Offset: 0x00008701
		public int ColumnDepth
		{
			get
			{
				return this._columndepth;
			}
			set
			{
				this._columndepth = value;
			}
		}

		// Token: 0x040006CB RID: 1739
		private Guid _userid;

		// Token: 0x040006CC RID: 1740
		private Guid _roleid;

		// Token: 0x040006CD RID: 1741
		private int _columnid;

		// Token: 0x040006CE RID: 1742
		private string _columnpath;

		// Token: 0x040006CF RID: 1743
		private int _columndepth;
	}
}
