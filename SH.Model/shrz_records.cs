using System;

namespace SH.Model
{
	// Token: 0x02000003 RID: 3
	[Serializable]
	public class shrz_records
	{
		// Token: 0x17000008 RID: 8
		// (get) Token: 0x06000012 RID: 18 RVA: 0x00002170 File Offset: 0x00000370
		// (set) Token: 0x06000011 RID: 17 RVA: 0x00002163 File Offset: 0x00000363
		public Guid Id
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

		// Token: 0x17000009 RID: 9
		// (get) Token: 0x06000014 RID: 20 RVA: 0x00002194 File Offset: 0x00000394
		// (set) Token: 0x06000013 RID: 19 RVA: 0x00002188 File Offset: 0x00000388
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

		// Token: 0x1700000A RID: 10
		// (get) Token: 0x06000016 RID: 22 RVA: 0x000021B8 File Offset: 0x000003B8
		// (set) Token: 0x06000015 RID: 21 RVA: 0x000021AC File Offset: 0x000003AC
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

		// Token: 0x1700000B RID: 11
		// (get) Token: 0x06000018 RID: 24 RVA: 0x000021DC File Offset: 0x000003DC
		// (set) Token: 0x06000017 RID: 23 RVA: 0x000021D0 File Offset: 0x000003D0
		public Guid GradeId
		{
			get
			{
				return this._gradeid;
			}
			set
			{
				this._gradeid = value;
			}
		}

		// Token: 0x1700000C RID: 12
		// (get) Token: 0x0600001A RID: 26 RVA: 0x00002200 File Offset: 0x00000400
		// (set) Token: 0x06000019 RID: 25 RVA: 0x000021F4 File Offset: 0x000003F4
		public Guid RoomId
		{
			get
			{
				return this._roomid;
			}
			set
			{
				this._roomid = value;
			}
		}

		// Token: 0x1700000D RID: 13
		// (get) Token: 0x0600001C RID: 28 RVA: 0x00002224 File Offset: 0x00000424
		// (set) Token: 0x0600001B RID: 27 RVA: 0x00002218 File Offset: 0x00000418
		public Guid ItemId
		{
			get
			{
				return this._itemid;
			}
			set
			{
				this._itemid = value;
			}
		}

		// Token: 0x1700000E RID: 14
		// (get) Token: 0x0600001E RID: 30 RVA: 0x00002248 File Offset: 0x00000448
		// (set) Token: 0x0600001D RID: 29 RVA: 0x0000223C File Offset: 0x0000043C
		public int? Week
		{
			get
			{
				return this._week;
			}
			set
			{
				this._week = value;
			}
		}

		// Token: 0x1700000F RID: 15
		// (get) Token: 0x06000020 RID: 32 RVA: 0x0000226C File Offset: 0x0000046C
		// (set) Token: 0x0600001F RID: 31 RVA: 0x00002260 File Offset: 0x00000460
		public Guid DutyId
		{
			get
			{
				return this._dutyid;
			}
			set
			{
				this._dutyid = value;
			}
		}

		// Token: 0x17000010 RID: 16
		// (get) Token: 0x06000022 RID: 34 RVA: 0x00002290 File Offset: 0x00000490
		// (set) Token: 0x06000021 RID: 33 RVA: 0x00002284 File Offset: 0x00000484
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

		// Token: 0x17000011 RID: 17
		// (get) Token: 0x06000024 RID: 36 RVA: 0x000022B4 File Offset: 0x000004B4
		// (set) Token: 0x06000023 RID: 35 RVA: 0x000022A8 File Offset: 0x000004A8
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

		// Token: 0x17000012 RID: 18
		// (get) Token: 0x06000026 RID: 38 RVA: 0x000022D8 File Offset: 0x000004D8
		// (set) Token: 0x06000025 RID: 37 RVA: 0x000022CC File Offset: 0x000004CC
		public string ItemValue
		{
			get
			{
				return this._itemvalue;
			}
			set
			{
				this._itemvalue = value;
			}
		}

		// Token: 0x17000013 RID: 19
		// (get) Token: 0x06000028 RID: 40 RVA: 0x000022FC File Offset: 0x000004FC
		// (set) Token: 0x06000027 RID: 39 RVA: 0x000022F0 File Offset: 0x000004F0
		public decimal ItemScore
		{
			get
			{
				return this._itemscore;
			}
			set
			{
				this._itemscore = value;
			}
		}

		// Token: 0x17000014 RID: 20
		// (get) Token: 0x0600002A RID: 42 RVA: 0x00002320 File Offset: 0x00000520
		// (set) Token: 0x06000029 RID: 41 RVA: 0x00002314 File Offset: 0x00000514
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

		// Token: 0x17000015 RID: 21
		// (get) Token: 0x0600002C RID: 44 RVA: 0x00002344 File Offset: 0x00000544
		// (set) Token: 0x0600002B RID: 43 RVA: 0x00002338 File Offset: 0x00000538
		public int StuNum
		{
			get
			{
				return this._stunum;
			}
			set
			{
				this._stunum = value;
			}
		}

		// Token: 0x04000008 RID: 8
		private Guid _id;

		// Token: 0x04000009 RID: 9
		private int? _columnid;

		// Token: 0x0400000A RID: 10
		private string _columnpath;

		// Token: 0x0400000B RID: 11
		private Guid _gradeid;

		// Token: 0x0400000C RID: 12
		private Guid _roomid;

		// Token: 0x0400000D RID: 13
		private Guid _itemid;

		// Token: 0x0400000E RID: 14
		private int? _week;

		// Token: 0x0400000F RID: 15
		private Guid _dutyid;

		// Token: 0x04000010 RID: 16
		private Guid _userid;

		// Token: 0x04000011 RID: 17
		private DateTime? _createtime;

		// Token: 0x04000012 RID: 18
		private string _itemvalue;

		// Token: 0x04000013 RID: 19
		private decimal _itemscore;

		// Token: 0x04000014 RID: 20
		private Guid _classid;

		// Token: 0x04000015 RID: 21
		private int _stunum;
	}
}
