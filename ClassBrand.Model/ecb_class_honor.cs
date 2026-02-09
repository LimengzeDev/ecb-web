using System;

namespace ClassBrand.Model
{
	// Token: 0x02000003 RID: 3
	[Serializable]
	public class ecb_class_honor
	{
		// Token: 0x17000007 RID: 7
		// (get) Token: 0x06000010 RID: 16 RVA: 0x0000214C File Offset: 0x0000034C
		// (set) Token: 0x0600000F RID: 15 RVA: 0x0000213F File Offset: 0x0000033F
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

		// Token: 0x17000008 RID: 8
		// (get) Token: 0x06000012 RID: 18 RVA: 0x00002170 File Offset: 0x00000370
		// (set) Token: 0x06000011 RID: 17 RVA: 0x00002164 File Offset: 0x00000364
		public int? ColumnID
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

		// Token: 0x17000009 RID: 9
		// (get) Token: 0x06000014 RID: 20 RVA: 0x00002194 File Offset: 0x00000394
		// (set) Token: 0x06000013 RID: 19 RVA: 0x00002188 File Offset: 0x00000388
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

		// Token: 0x1700000A RID: 10
		// (get) Token: 0x06000016 RID: 22 RVA: 0x000021B8 File Offset: 0x000003B8
		// (set) Token: 0x06000015 RID: 21 RVA: 0x000021AC File Offset: 0x000003AC
		public Guid ClassId
		{
			get
			{
				return this._classid;
			}
			set
			{
				this._classid = value;
			}
		}

		// Token: 0x1700000B RID: 11
		// (get) Token: 0x06000018 RID: 24 RVA: 0x000021DC File Offset: 0x000003DC
		// (set) Token: 0x06000017 RID: 23 RVA: 0x000021D0 File Offset: 0x000003D0
		public string AwardsName
		{
			get
			{
				return this._awardsname;
			}
			set
			{
				this._awardsname = value;
			}
		}

		// Token: 0x1700000C RID: 12
		// (get) Token: 0x0600001A RID: 26 RVA: 0x00002200 File Offset: 0x00000400
		// (set) Token: 0x06000019 RID: 25 RVA: 0x000021F4 File Offset: 0x000003F4
		public string TypeCode
		{
			get
			{
				return this._typecode;
			}
			set
			{
				this._typecode = value;
			}
		}

		// Token: 0x1700000D RID: 13
		// (get) Token: 0x0600001C RID: 28 RVA: 0x00002224 File Offset: 0x00000424
		// (set) Token: 0x0600001B RID: 27 RVA: 0x00002218 File Offset: 0x00000418
		public string LeveCode
		{
			get
			{
				return this._levecode;
			}
			set
			{
				this._levecode = value;
			}
		}

		// Token: 0x1700000E RID: 14
		// (get) Token: 0x0600001E RID: 30 RVA: 0x00002248 File Offset: 0x00000448
		// (set) Token: 0x0600001D RID: 29 RVA: 0x0000223C File Offset: 0x0000043C
		public string RankCode
		{
			get
			{
				return this._rankcode;
			}
			set
			{
				this._rankcode = value;
			}
		}

		// Token: 0x1700000F RID: 15
		// (get) Token: 0x06000020 RID: 32 RVA: 0x0000226C File Offset: 0x0000046C
		// (set) Token: 0x0600001F RID: 31 RVA: 0x00002260 File Offset: 0x00000460
		public DateTime? AwardsDate
		{
			get
			{
				return this._awardsdate;
			}
			set
			{
				this._awardsdate = value;
			}
		}

		// Token: 0x17000010 RID: 16
		// (get) Token: 0x06000022 RID: 34 RVA: 0x00002290 File Offset: 0x00000490
		// (set) Token: 0x06000021 RID: 33 RVA: 0x00002284 File Offset: 0x00000484
		public string AwardsDesc
		{
			get
			{
				return this._awardsdesc;
			}
			set
			{
				this._awardsdesc = value;
			}
		}

		// Token: 0x17000011 RID: 17
		// (get) Token: 0x06000024 RID: 36 RVA: 0x000022B4 File Offset: 0x000004B4
		// (set) Token: 0x06000023 RID: 35 RVA: 0x000022A8 File Offset: 0x000004A8
		public DateTime? CreatDate
		{
			get
			{
				return this._creatdate;
			}
			set
			{
				this._creatdate = value;
			}
		}

		// Token: 0x17000012 RID: 18
		// (get) Token: 0x06000026 RID: 38 RVA: 0x000022D8 File Offset: 0x000004D8
		// (set) Token: 0x06000025 RID: 37 RVA: 0x000022CC File Offset: 0x000004CC
		public DateTime? LastEditDate
		{
			get
			{
				return this._lasteditdate;
			}
			set
			{
				this._lasteditdate = value;
			}
		}

		// Token: 0x17000013 RID: 19
		// (get) Token: 0x06000028 RID: 40 RVA: 0x000022FC File Offset: 0x000004FC
		// (set) Token: 0x06000027 RID: 39 RVA: 0x000022F0 File Offset: 0x000004F0
		public Guid LastEditBy
		{
			get
			{
				return this._lasteditby;
			}
			set
			{
				this._lasteditby = value;
			}
		}

		// Token: 0x17000014 RID: 20
		// (get) Token: 0x0600002A RID: 42 RVA: 0x00002320 File Offset: 0x00000520
		// (set) Token: 0x06000029 RID: 41 RVA: 0x00002314 File Offset: 0x00000514
		public int? is_show
		{
			get
			{
				return this._is_show;
			}
			set
			{
				this._is_show = value;
			}
		}

		// Token: 0x17000015 RID: 21
		// (get) Token: 0x0600002C RID: 44 RVA: 0x00002344 File Offset: 0x00000544
		// (set) Token: 0x0600002B RID: 43 RVA: 0x00002338 File Offset: 0x00000538
		public int? is_top
		{
			get
			{
				return this._is_top;
			}
			set
			{
				this._is_top = value;
			}
		}

		// Token: 0x04000007 RID: 7
		private Guid _id;

		// Token: 0x04000008 RID: 8
		private int? _columnid;

		// Token: 0x04000009 RID: 9
		private string _columnpath;

		// Token: 0x0400000A RID: 10
		private Guid _classid;

		// Token: 0x0400000B RID: 11
		private string _awardsname;

		// Token: 0x0400000C RID: 12
		private string _typecode;

		// Token: 0x0400000D RID: 13
		private string _levecode;

		// Token: 0x0400000E RID: 14
		private string _rankcode;

		// Token: 0x0400000F RID: 15
		private DateTime? _awardsdate;

		// Token: 0x04000010 RID: 16
		private string _awardsdesc;

		// Token: 0x04000011 RID: 17
		private DateTime? _creatdate;

		// Token: 0x04000012 RID: 18
		private DateTime? _lasteditdate;

		// Token: 0x04000013 RID: 19
		private Guid _lasteditby;

		// Token: 0x04000014 RID: 20
		private int? _is_show;

		// Token: 0x04000015 RID: 21
		private int? _is_top;
	}
}
