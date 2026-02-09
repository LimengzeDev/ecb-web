using System;

namespace OA.Model
{
	// Token: 0x02000009 RID: 9
	[Serializable]
	public class aspnet_Roles
	{
		// Token: 0x17000040 RID: 64
		// (get) Token: 0x06000088 RID: 136 RVA: 0x000024F4 File Offset: 0x000006F4
		// (set) Token: 0x06000087 RID: 135 RVA: 0x000024EB File Offset: 0x000006EB
		public Guid ApplicationId
		{
			get
			{
				return this._applicationid;
			}
			set
			{
				this._applicationid = value;
			}
		}

		// Token: 0x17000041 RID: 65
		// (get) Token: 0x0600008A RID: 138 RVA: 0x00002505 File Offset: 0x00000705
		// (set) Token: 0x06000089 RID: 137 RVA: 0x000024FC File Offset: 0x000006FC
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

		// Token: 0x17000042 RID: 66
		// (get) Token: 0x0600008C RID: 140 RVA: 0x00002516 File Offset: 0x00000716
		// (set) Token: 0x0600008B RID: 139 RVA: 0x0000250D File Offset: 0x0000070D
		public string RoleName
		{
			get
			{
				return this._rolename;
			}
			set
			{
				this._rolename = value;
			}
		}

		// Token: 0x17000043 RID: 67
		// (get) Token: 0x0600008E RID: 142 RVA: 0x00002527 File Offset: 0x00000727
		// (set) Token: 0x0600008D RID: 141 RVA: 0x0000251E File Offset: 0x0000071E
		public string LoweredRoleName
		{
			get
			{
				return this._loweredrolename;
			}
			set
			{
				this._loweredrolename = value;
			}
		}

		// Token: 0x17000044 RID: 68
		// (get) Token: 0x06000090 RID: 144 RVA: 0x00002538 File Offset: 0x00000738
		// (set) Token: 0x0600008F RID: 143 RVA: 0x0000252F File Offset: 0x0000072F
		public string Description
		{
			get
			{
				return this._description;
			}
			set
			{
				this._description = value;
			}
		}

		// Token: 0x17000045 RID: 69
		// (get) Token: 0x06000092 RID: 146 RVA: 0x00002549 File Offset: 0x00000749
		// (set) Token: 0x06000091 RID: 145 RVA: 0x00002540 File Offset: 0x00000740
		public int ColumnID
		{
			get
			{
				return this._ColumnID;
			}
			set
			{
				this._ColumnID = value;
			}
		}

		// Token: 0x17000046 RID: 70
		// (get) Token: 0x06000094 RID: 148 RVA: 0x0000255A File Offset: 0x0000075A
		// (set) Token: 0x06000093 RID: 147 RVA: 0x00002551 File Offset: 0x00000751
		public string ColumnPath
		{
			get
			{
				return this._ColumnPath;
			}
			set
			{
				this._ColumnPath = value;
			}
		}

		// Token: 0x17000047 RID: 71
		// (get) Token: 0x06000096 RID: 150 RVA: 0x0000256B File Offset: 0x0000076B
		// (set) Token: 0x06000095 RID: 149 RVA: 0x00002562 File Offset: 0x00000762
		public int ColumnDepth
		{
			get
			{
				return this._ColumnDepth;
			}
			set
			{
				this._ColumnDepth = value;
			}
		}

		// Token: 0x17000048 RID: 72
		// (get) Token: 0x06000098 RID: 152 RVA: 0x0000257C File Offset: 0x0000077C
		// (set) Token: 0x06000097 RID: 151 RVA: 0x00002573 File Offset: 0x00000773
		public bool IsSub
		{
			get
			{
				return this._IsSub;
			}
			set
			{
				this._IsSub = value;
			}
		}

		// Token: 0x04000040 RID: 64
		private Guid _applicationid;

		// Token: 0x04000041 RID: 65
		private Guid _roleid = Guid.NewGuid();

		// Token: 0x04000042 RID: 66
		private string _rolename;

		// Token: 0x04000043 RID: 67
		private string _loweredrolename;

		// Token: 0x04000044 RID: 68
		private string _description;

		// Token: 0x04000045 RID: 69
		private int _ColumnID;

		// Token: 0x04000046 RID: 70
		private string _ColumnPath;

		// Token: 0x04000047 RID: 71
		private int _ColumnDepth;

		// Token: 0x04000048 RID: 72
		private bool _IsSub;
	}
}
