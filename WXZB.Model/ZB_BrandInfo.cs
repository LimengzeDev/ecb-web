using System;

namespace WXZB.Model
{
	// Token: 0x02000006 RID: 6
	[Serializable]
	public class ZB_BrandInfo
	{
		// Token: 0x17000018 RID: 24
		// (get) Token: 0x06000035 RID: 53 RVA: 0x000023B8 File Offset: 0x000005B8
		// (set) Token: 0x06000034 RID: 52 RVA: 0x000023AB File Offset: 0x000005AB
		public int Id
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

		// Token: 0x17000019 RID: 25
		// (get) Token: 0x06000037 RID: 55 RVA: 0x000023DC File Offset: 0x000005DC
		// (set) Token: 0x06000036 RID: 54 RVA: 0x000023D0 File Offset: 0x000005D0
		public string BrandName
		{
			get
			{
				return this._brandname;
			}
			set
			{
				this._brandname = value;
			}
		}

		// Token: 0x1700001A RID: 26
		// (get) Token: 0x06000039 RID: 57 RVA: 0x00002400 File Offset: 0x00000600
		// (set) Token: 0x06000038 RID: 56 RVA: 0x000023F4 File Offset: 0x000005F4
		public int? ParentID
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

		// Token: 0x1700001B RID: 27
		// (get) Token: 0x0600003B RID: 59 RVA: 0x00002424 File Offset: 0x00000624
		// (set) Token: 0x0600003A RID: 58 RVA: 0x00002418 File Offset: 0x00000618
		public string BrandPath
		{
			get
			{
				return this._brandpath;
			}
			set
			{
				this._brandpath = value;
			}
		}

		// Token: 0x1700001C RID: 28
		// (get) Token: 0x0600003D RID: 61 RVA: 0x00002448 File Offset: 0x00000648
		// (set) Token: 0x0600003C RID: 60 RVA: 0x0000243C File Offset: 0x0000063C
		public int? BrandDepth
		{
			get
			{
				return this._branddepth;
			}
			set
			{
				this._branddepth = value;
			}
		}

		// Token: 0x1700001D RID: 29
		// (get) Token: 0x0600003F RID: 63 RVA: 0x0000246C File Offset: 0x0000066C
		// (set) Token: 0x0600003E RID: 62 RVA: 0x00002460 File Offset: 0x00000660
		public int? Order
		{
			get
			{
				return this._order;
			}
			set
			{
				this._order = value;
			}
		}

		// Token: 0x1700001E RID: 30
		// (get) Token: 0x06000041 RID: 65 RVA: 0x00002490 File Offset: 0x00000690
		// (set) Token: 0x06000040 RID: 64 RVA: 0x00002484 File Offset: 0x00000684
		public string Desc
		{
			get
			{
				return this._desc;
			}
			set
			{
				this._desc = value;
			}
		}

		// Token: 0x1700001F RID: 31
		// (get) Token: 0x06000043 RID: 67 RVA: 0x000024B4 File Offset: 0x000006B4
		// (set) Token: 0x06000042 RID: 66 RVA: 0x000024A8 File Offset: 0x000006A8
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

		// Token: 0x17000020 RID: 32
		// (get) Token: 0x06000045 RID: 69 RVA: 0x000024D8 File Offset: 0x000006D8
		// (set) Token: 0x06000044 RID: 68 RVA: 0x000024CC File Offset: 0x000006CC
		public int? ColumnId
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

		// Token: 0x17000021 RID: 33
		// (get) Token: 0x06000047 RID: 71 RVA: 0x000024FC File Offset: 0x000006FC
		// (set) Token: 0x06000046 RID: 70 RVA: 0x000024F0 File Offset: 0x000006F0
		public DateTime? CreateTime
		{
			get
			{
				return this._createtime;
			}
			set
			{
				this._createtime = value;
			}
		}

		// Token: 0x17000022 RID: 34
		// (get) Token: 0x06000049 RID: 73 RVA: 0x00002520 File Offset: 0x00000720
		// (set) Token: 0x06000048 RID: 72 RVA: 0x00002514 File Offset: 0x00000714
		public Guid CreateUser
		{
			get
			{
				return this._createuser;
			}
			set
			{
				this._createuser = value;
			}
		}

		// Token: 0x04000018 RID: 24
		private int _id;

		// Token: 0x04000019 RID: 25
		private string _brandname;

		// Token: 0x0400001A RID: 26
		private int? _parentid;

		// Token: 0x0400001B RID: 27
		private string _brandpath;

		// Token: 0x0400001C RID: 28
		private int? _branddepth;

		// Token: 0x0400001D RID: 29
		private int? _order;

		// Token: 0x0400001E RID: 30
		private string _desc;

		// Token: 0x0400001F RID: 31
		private string _columnpath;

		// Token: 0x04000020 RID: 32
		private int? _columnid;

		// Token: 0x04000021 RID: 33
		private DateTime? _createtime;

		// Token: 0x04000022 RID: 34
		private Guid _createuser;
	}
}
