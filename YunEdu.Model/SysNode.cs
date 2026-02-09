using System;

namespace YunEdu.Model
{
	// Token: 0x02000075 RID: 117
	[Serializable]
	public class SysNode
	{
		// Token: 0x17000656 RID: 1622
		// (get) Token: 0x06000D20 RID: 3360 RVA: 0x00008FCE File Offset: 0x00007FCE
		// (set) Token: 0x06000D1F RID: 3359 RVA: 0x00008FC5 File Offset: 0x00007FC5
		public int NodeID
		{
			get
			{
				return this._nodeid;
			}
			set
			{
				this._nodeid = value;
			}
		}

		// Token: 0x17000657 RID: 1623
		// (get) Token: 0x06000D22 RID: 3362 RVA: 0x00008FDF File Offset: 0x00007FDF
		// (set) Token: 0x06000D21 RID: 3361 RVA: 0x00008FD6 File Offset: 0x00007FD6
		public string Text
		{
			get
			{
				return this._text;
			}
			set
			{
				this._text = value;
			}
		}

		// Token: 0x17000658 RID: 1624
		// (get) Token: 0x06000D24 RID: 3364 RVA: 0x00008FF0 File Offset: 0x00007FF0
		// (set) Token: 0x06000D23 RID: 3363 RVA: 0x00008FE7 File Offset: 0x00007FE7
		public int ParentID
		{
			get
			{
				return this._parentid;
			}
			set
			{
				this._parentid = value;
			}
		}

		// Token: 0x17000659 RID: 1625
		// (get) Token: 0x06000D26 RID: 3366 RVA: 0x00009001 File Offset: 0x00008001
		// (set) Token: 0x06000D25 RID: 3365 RVA: 0x00008FF8 File Offset: 0x00007FF8
		public string Location
		{
			get
			{
				return this._location;
			}
			set
			{
				this._location = value;
			}
		}

		// Token: 0x1700065A RID: 1626
		// (get) Token: 0x06000D28 RID: 3368 RVA: 0x00009012 File Offset: 0x00008012
		// (set) Token: 0x06000D27 RID: 3367 RVA: 0x00009009 File Offset: 0x00008009
		public int OrderID
		{
			get
			{
				return this._orderid;
			}
			set
			{
				this._orderid = value;
			}
		}

		// Token: 0x1700065B RID: 1627
		// (get) Token: 0x06000D2A RID: 3370 RVA: 0x00009023 File Offset: 0x00008023
		// (set) Token: 0x06000D29 RID: 3369 RVA: 0x0000901A File Offset: 0x0000801A
		public string Comment
		{
			get
			{
				return this._comment;
			}
			set
			{
				this._comment = value;
			}
		}

		// Token: 0x1700065C RID: 1628
		// (get) Token: 0x06000D2C RID: 3372 RVA: 0x00009034 File Offset: 0x00008034
		// (set) Token: 0x06000D2B RID: 3371 RVA: 0x0000902B File Offset: 0x0000802B
		public string Url
		{
			get
			{
				return this._url;
			}
			set
			{
				this._url = value;
			}
		}

		// Token: 0x1700065D RID: 1629
		// (get) Token: 0x06000D2E RID: 3374 RVA: 0x00009045 File Offset: 0x00008045
		// (set) Token: 0x06000D2D RID: 3373 RVA: 0x0000903C File Offset: 0x0000803C
		public int PermissionID
		{
			get
			{
				return this._permissionid;
			}
			set
			{
				this._permissionid = value;
			}
		}

		// Token: 0x1700065E RID: 1630
		// (get) Token: 0x06000D30 RID: 3376 RVA: 0x00009056 File Offset: 0x00008056
		// (set) Token: 0x06000D2F RID: 3375 RVA: 0x0000904D File Offset: 0x0000804D
		public string ImageUrl
		{
			get
			{
				return this._imageurl;
			}
			set
			{
				this._imageurl = value;
			}
		}

		// Token: 0x1700065F RID: 1631
		// (get) Token: 0x06000D32 RID: 3378 RVA: 0x00009067 File Offset: 0x00008067
		// (set) Token: 0x06000D31 RID: 3377 RVA: 0x0000905E File Offset: 0x0000805E
		public int ModuleID
		{
			get
			{
				return this._moduleid;
			}
			set
			{
				this._moduleid = value;
			}
		}

		// Token: 0x17000660 RID: 1632
		// (get) Token: 0x06000D34 RID: 3380 RVA: 0x00009078 File Offset: 0x00008078
		// (set) Token: 0x06000D33 RID: 3379 RVA: 0x0000906F File Offset: 0x0000806F
		public int KeShiDM
		{
			get
			{
				return this._keshidm;
			}
			set
			{
				this._keshidm = value;
			}
		}

		// Token: 0x17000661 RID: 1633
		// (get) Token: 0x06000D36 RID: 3382 RVA: 0x00009089 File Offset: 0x00008089
		// (set) Token: 0x06000D35 RID: 3381 RVA: 0x00009080 File Offset: 0x00008080
		public string KeshiPublic
		{
			get
			{
				return this._keshipublic;
			}
			set
			{
				this._keshipublic = value;
			}
		}

		// Token: 0x04000669 RID: 1641
		private int _nodeid;

		// Token: 0x0400066A RID: 1642
		private string _text;

		// Token: 0x0400066B RID: 1643
		private int _parentid;

		// Token: 0x0400066C RID: 1644
		private string _location;

		// Token: 0x0400066D RID: 1645
		private int _orderid;

		// Token: 0x0400066E RID: 1646
		private string _comment;

		// Token: 0x0400066F RID: 1647
		private string _url;

		// Token: 0x04000670 RID: 1648
		private int _permissionid;

		// Token: 0x04000671 RID: 1649
		private string _imageurl;

		// Token: 0x04000672 RID: 1650
		private int _moduleid;

		// Token: 0x04000673 RID: 1651
		private int _keshidm;

		// Token: 0x04000674 RID: 1652
		private string _keshipublic;
	}
}
