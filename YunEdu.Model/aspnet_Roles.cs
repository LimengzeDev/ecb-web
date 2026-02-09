using System;

namespace YunEdu.Model
{
	// Token: 0x0200007C RID: 124
	[Serializable]
	public class aspnet_Roles
	{
		// Token: 0x170006A4 RID: 1700
		// (get) Token: 0x06000DC3 RID: 3523 RVA: 0x00009560 File Offset: 0x00008560
		// (set) Token: 0x06000DC2 RID: 3522 RVA: 0x00009557 File Offset: 0x00008557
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

		// Token: 0x170006A5 RID: 1701
		// (get) Token: 0x06000DC5 RID: 3525 RVA: 0x00009571 File Offset: 0x00008571
		// (set) Token: 0x06000DC4 RID: 3524 RVA: 0x00009568 File Offset: 0x00008568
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

		// Token: 0x170006A6 RID: 1702
		// (get) Token: 0x06000DC7 RID: 3527 RVA: 0x00009582 File Offset: 0x00008582
		// (set) Token: 0x06000DC6 RID: 3526 RVA: 0x00009579 File Offset: 0x00008579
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

		// Token: 0x170006A7 RID: 1703
		// (get) Token: 0x06000DC9 RID: 3529 RVA: 0x00009593 File Offset: 0x00008593
		// (set) Token: 0x06000DC8 RID: 3528 RVA: 0x0000958A File Offset: 0x0000858A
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

		// Token: 0x170006A8 RID: 1704
		// (get) Token: 0x06000DCB RID: 3531 RVA: 0x000095A4 File Offset: 0x000085A4
		// (set) Token: 0x06000DCA RID: 3530 RVA: 0x0000959B File Offset: 0x0000859B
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

		// Token: 0x170006A9 RID: 1705
		// (get) Token: 0x06000DCD RID: 3533 RVA: 0x000095B5 File Offset: 0x000085B5
		// (set) Token: 0x06000DCC RID: 3532 RVA: 0x000095AC File Offset: 0x000085AC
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

		// Token: 0x170006AA RID: 1706
		// (get) Token: 0x06000DCF RID: 3535 RVA: 0x000095C6 File Offset: 0x000085C6
		// (set) Token: 0x06000DCE RID: 3534 RVA: 0x000095BD File Offset: 0x000085BD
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

		// Token: 0x170006AB RID: 1707
		// (get) Token: 0x06000DD1 RID: 3537 RVA: 0x000095D7 File Offset: 0x000085D7
		// (set) Token: 0x06000DD0 RID: 3536 RVA: 0x000095CE File Offset: 0x000085CE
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

		// Token: 0x170006AC RID: 1708
		// (get) Token: 0x06000DD3 RID: 3539 RVA: 0x000095E8 File Offset: 0x000085E8
		// (set) Token: 0x06000DD2 RID: 3538 RVA: 0x000095DF File Offset: 0x000085DF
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

		// Token: 0x040006B8 RID: 1720
		private Guid _applicationid;

		// Token: 0x040006B9 RID: 1721
		private Guid _roleid = Guid.NewGuid();

		// Token: 0x040006BA RID: 1722
		private string _rolename;

		// Token: 0x040006BB RID: 1723
		private string _loweredrolename;

		// Token: 0x040006BC RID: 1724
		private string _description;

		// Token: 0x040006BD RID: 1725
		private int _ColumnID;

		// Token: 0x040006BE RID: 1726
		private string _ColumnPath;

		// Token: 0x040006BF RID: 1727
		private int _ColumnDepth;

		// Token: 0x040006C0 RID: 1728
		private bool _IsSub;
	}
}
