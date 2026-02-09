using System;

namespace DBSX.Model
{
	// Token: 0x02000003 RID: 3
	[Serializable]
	public class DBSX_Records
	{
		// Token: 0x1700000D RID: 13
		// (get) Token: 0x0600001C RID: 28 RVA: 0x00002135 File Offset: 0x00000335
		// (set) Token: 0x0600001B RID: 27 RVA: 0x0000212C File Offset: 0x0000032C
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

		// Token: 0x1700000E RID: 14
		// (get) Token: 0x0600001E RID: 30 RVA: 0x00002146 File Offset: 0x00000346
		// (set) Token: 0x0600001D RID: 29 RVA: 0x0000213D File Offset: 0x0000033D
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

		// Token: 0x1700000F RID: 15
		// (get) Token: 0x06000020 RID: 32 RVA: 0x00002157 File Offset: 0x00000357
		// (set) Token: 0x0600001F RID: 31 RVA: 0x0000214E File Offset: 0x0000034E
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

		// Token: 0x17000010 RID: 16
		// (get) Token: 0x06000022 RID: 34 RVA: 0x00002168 File Offset: 0x00000368
		// (set) Token: 0x06000021 RID: 33 RVA: 0x0000215F File Offset: 0x0000035F
		public string Category
		{
			get
			{
				return this._category;
			}
			set
			{
				this._category = value;
			}
		}

		// Token: 0x17000011 RID: 17
		// (get) Token: 0x06000024 RID: 36 RVA: 0x00002179 File Offset: 0x00000379
		// (set) Token: 0x06000023 RID: 35 RVA: 0x00002170 File Offset: 0x00000370
		public string Content
		{
			get
			{
				return this._content;
			}
			set
			{
				this._content = value;
			}
		}

		// Token: 0x17000012 RID: 18
		// (get) Token: 0x06000026 RID: 38 RVA: 0x0000218A File Offset: 0x0000038A
		// (set) Token: 0x06000025 RID: 37 RVA: 0x00002181 File Offset: 0x00000381
		public DateTime? StartTime
		{
			get
			{
				return this._starttime;
			}
			set
			{
				this._starttime = value;
			}
		}

		// Token: 0x17000013 RID: 19
		// (get) Token: 0x06000028 RID: 40 RVA: 0x0000219B File Offset: 0x0000039B
		// (set) Token: 0x06000027 RID: 39 RVA: 0x00002192 File Offset: 0x00000392
		public DateTime? EndTime
		{
			get
			{
				return this._endtime;
			}
			set
			{
				this._endtime = value;
			}
		}

		// Token: 0x17000014 RID: 20
		// (get) Token: 0x0600002A RID: 42 RVA: 0x000021AC File Offset: 0x000003AC
		// (set) Token: 0x06000029 RID: 41 RVA: 0x000021A3 File Offset: 0x000003A3
		public bool IsNeedRemind
		{
			get
			{
				return this._isneedremind;
			}
			set
			{
				this._isneedremind = value;
			}
		}

		// Token: 0x17000015 RID: 21
		// (get) Token: 0x0600002C RID: 44 RVA: 0x000021BD File Offset: 0x000003BD
		// (set) Token: 0x0600002B RID: 43 RVA: 0x000021B4 File Offset: 0x000003B4
		public bool IsRemindedZN
		{
			get
			{
				return this._isremindedzn;
			}
			set
			{
				this._isremindedzn = value;
			}
		}

		// Token: 0x17000016 RID: 22
		// (get) Token: 0x0600002E RID: 46 RVA: 0x000021CE File Offset: 0x000003CE
		// (set) Token: 0x0600002D RID: 45 RVA: 0x000021C5 File Offset: 0x000003C5
		public bool IsRemindedWX
		{
			get
			{
				return this._isremindedwx;
			}
			set
			{
				this._isremindedwx = value;
			}
		}

		// Token: 0x17000017 RID: 23
		// (get) Token: 0x06000030 RID: 48 RVA: 0x000021DF File Offset: 0x000003DF
		// (set) Token: 0x0600002F RID: 47 RVA: 0x000021D6 File Offset: 0x000003D6
		public string Level
		{
			get
			{
				return this._level;
			}
			set
			{
				this._level = value;
			}
		}

		// Token: 0x17000018 RID: 24
		// (get) Token: 0x06000032 RID: 50 RVA: 0x000021F0 File Offset: 0x000003F0
		// (set) Token: 0x06000031 RID: 49 RVA: 0x000021E7 File Offset: 0x000003E7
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

		// Token: 0x17000019 RID: 25
		// (get) Token: 0x06000034 RID: 52 RVA: 0x00002201 File Offset: 0x00000401
		// (set) Token: 0x06000033 RID: 51 RVA: 0x000021F8 File Offset: 0x000003F8
		public Guid Creator
		{
			get
			{
				return this._creator;
			}
			set
			{
				this._creator = value;
			}
		}

		// Token: 0x1700001A RID: 26
		// (get) Token: 0x06000036 RID: 54 RVA: 0x00002212 File Offset: 0x00000412
		// (set) Token: 0x06000035 RID: 53 RVA: 0x00002209 File Offset: 0x00000409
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

		// Token: 0x0400000D RID: 13
		private Guid _id;

		// Token: 0x0400000E RID: 14
		private int? _columnid;

		// Token: 0x0400000F RID: 15
		private string _columnpath;

		// Token: 0x04000010 RID: 16
		private string _category;

		// Token: 0x04000011 RID: 17
		private string _content;

		// Token: 0x04000012 RID: 18
		private DateTime? _starttime;

		// Token: 0x04000013 RID: 19
		private DateTime? _endtime;

		// Token: 0x04000014 RID: 20
		private bool _isneedremind;

		// Token: 0x04000015 RID: 21
		private bool _isremindedzn;

		// Token: 0x04000016 RID: 22
		private bool _isremindedwx;

		// Token: 0x04000017 RID: 23
		private string _level;

		// Token: 0x04000018 RID: 24
		private Guid _userid;

		// Token: 0x04000019 RID: 25
		private Guid _creator;

		// Token: 0x0400001A RID: 26
		private DateTime? _createtime;
	}
}
