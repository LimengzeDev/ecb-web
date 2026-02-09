using System;

namespace ECB.PC.Model
{
	// Token: 0x02000031 RID: 49
	[Serializable]
	public class ecb_SchoolVideo
	{
		// Token: 0x170001C1 RID: 449
		// (get) Token: 0x060003B2 RID: 946 RVA: 0x00005EA8 File Offset: 0x000040A8
		// (set) Token: 0x060003B1 RID: 945 RVA: 0x00005E9C File Offset: 0x0000409C
		public Guid ID
		{
			get
			{
				return this._id;
			}
			set
			{
				this._id = value;
			}
		}

		// Token: 0x170001C2 RID: 450
		// (get) Token: 0x060003B4 RID: 948 RVA: 0x00005ECC File Offset: 0x000040CC
		// (set) Token: 0x060003B3 RID: 947 RVA: 0x00005EC0 File Offset: 0x000040C0
		public int ColumnId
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

		// Token: 0x170001C3 RID: 451
		// (get) Token: 0x060003B6 RID: 950 RVA: 0x00005EF0 File Offset: 0x000040F0
		// (set) Token: 0x060003B5 RID: 949 RVA: 0x00005EE4 File Offset: 0x000040E4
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

		// Token: 0x170001C4 RID: 452
		// (get) Token: 0x060003B8 RID: 952 RVA: 0x00005F14 File Offset: 0x00004114
		// (set) Token: 0x060003B7 RID: 951 RVA: 0x00005F08 File Offset: 0x00004108
		public string Name
		{
			get
			{
				return this._name;
			}
			set
			{
				this._name = value;
			}
		}

		// Token: 0x170001C5 RID: 453
		// (get) Token: 0x060003BA RID: 954 RVA: 0x00005F38 File Offset: 0x00004138
		// (set) Token: 0x060003B9 RID: 953 RVA: 0x00005F2C File Offset: 0x0000412C
		public string Path
		{
			get
			{
				return this._path;
			}
			set
			{
				this._path = value;
			}
		}

		// Token: 0x170001C6 RID: 454
		// (get) Token: 0x060003BC RID: 956 RVA: 0x00005F5C File Offset: 0x0000415C
		// (set) Token: 0x060003BB RID: 955 RVA: 0x00005F50 File Offset: 0x00004150
		public int IsTop
		{
			get
			{
				return this._istop;
			}
			set
			{
				this._istop = value;
			}
		}

		// Token: 0x170001C7 RID: 455
		// (get) Token: 0x060003BE RID: 958 RVA: 0x00005F80 File Offset: 0x00004180
		// (set) Token: 0x060003BD RID: 957 RVA: 0x00005F74 File Offset: 0x00004174
		public DateTime CreateDate
		{
			get
			{
				return this._createdate;
			}
			set
			{
				this._createdate = value;
			}
		}

		// Token: 0x170001C8 RID: 456
		// (get) Token: 0x060003C0 RID: 960 RVA: 0x00005FA4 File Offset: 0x000041A4
		// (set) Token: 0x060003BF RID: 959 RVA: 0x00005F98 File Offset: 0x00004198
		public Guid CreateUserId
		{
			get
			{
				return this._createuserid;
			}
			set
			{
				this._createuserid = value;
			}
		}

		// Token: 0x170001C9 RID: 457
		// (get) Token: 0x060003C2 RID: 962 RVA: 0x00005FC8 File Offset: 0x000041C8
		// (set) Token: 0x060003C1 RID: 961 RVA: 0x00005FBC File Offset: 0x000041BC
		public int? Sort
		{
			get
			{
				return this._sort;
			}
			set
			{
				this._sort = value;
			}
		}

		// Token: 0x170001CA RID: 458
		// (get) Token: 0x060003C4 RID: 964 RVA: 0x00005FEC File Offset: 0x000041EC
		// (set) Token: 0x060003C3 RID: 963 RVA: 0x00005FE0 File Offset: 0x000041E0
		public int? Type
		{
			get
			{
				return this._type;
			}
			set
			{
				this._type = value;
			}
		}

		// Token: 0x040001C9 RID: 457
		private Guid _id;

		// Token: 0x040001CA RID: 458
		private int _columnid;

		// Token: 0x040001CB RID: 459
		private string _columnpath;

		// Token: 0x040001CC RID: 460
		private string _name;

		// Token: 0x040001CD RID: 461
		private string _path;

		// Token: 0x040001CE RID: 462
		private int _istop;

		// Token: 0x040001CF RID: 463
		private DateTime _createdate;

		// Token: 0x040001D0 RID: 464
		private Guid _createuserid;

		// Token: 0x040001D1 RID: 465
		private int? _sort;

		// Token: 0x040001D2 RID: 466
		private int? _type;
	}
}
