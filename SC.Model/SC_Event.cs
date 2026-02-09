using System;

namespace SC.Model
{
	// Token: 0x02000002 RID: 2
	[Serializable]
	public class SC_Event
	{
		// Token: 0x17000001 RID: 1
		// (get) Token: 0x06000003 RID: 3 RVA: 0x00002068 File Offset: 0x00000268
		// (set) Token: 0x06000002 RID: 2 RVA: 0x0000205B File Offset: 0x0000025B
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

		// Token: 0x17000002 RID: 2
		// (get) Token: 0x06000005 RID: 5 RVA: 0x0000208C File Offset: 0x0000028C
		// (set) Token: 0x06000004 RID: 4 RVA: 0x00002080 File Offset: 0x00000280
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

		// Token: 0x17000003 RID: 3
		// (get) Token: 0x06000007 RID: 7 RVA: 0x000020B0 File Offset: 0x000002B0
		// (set) Token: 0x06000006 RID: 6 RVA: 0x000020A4 File Offset: 0x000002A4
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

		// Token: 0x17000004 RID: 4
		// (get) Token: 0x06000009 RID: 9 RVA: 0x000020D4 File Offset: 0x000002D4
		// (set) Token: 0x06000008 RID: 8 RVA: 0x000020C8 File Offset: 0x000002C8
		public Guid RecordId
		{
			get
			{
				return this._recordid;
			}
			set
			{
				this._recordid = value;
			}
		}

		// Token: 0x17000005 RID: 5
		// (get) Token: 0x0600000B RID: 11 RVA: 0x000020F8 File Offset: 0x000002F8
		// (set) Token: 0x0600000A RID: 10 RVA: 0x000020EC File Offset: 0x000002EC
		public DateTime? BeginDate
		{
			get
			{
				return this._begindate;
			}
			set
			{
				this._begindate = value;
			}
		}

		// Token: 0x17000006 RID: 6
		// (get) Token: 0x0600000D RID: 13 RVA: 0x0000211C File Offset: 0x0000031C
		// (set) Token: 0x0600000C RID: 12 RVA: 0x00002110 File Offset: 0x00000310
		public DateTime? EndDate
		{
			get
			{
				return this._enddate;
			}
			set
			{
				this._enddate = value;
			}
		}

		// Token: 0x17000007 RID: 7
		// (get) Token: 0x0600000F RID: 15 RVA: 0x00002140 File Offset: 0x00000340
		// (set) Token: 0x0600000E RID: 14 RVA: 0x00002134 File Offset: 0x00000334
		public string Remark
		{
			get
			{
				return this._remark;
			}
			set
			{
				this._remark = value;
			}
		}

		// Token: 0x17000008 RID: 8
		// (get) Token: 0x06000011 RID: 17 RVA: 0x00002164 File Offset: 0x00000364
		// (set) Token: 0x06000010 RID: 16 RVA: 0x00002158 File Offset: 0x00000358
		public int IsHoliday
		{
			get
			{
				return this._isholiday;
			}
			set
			{
				this._isholiday = value;
			}
		}

		// Token: 0x17000009 RID: 9
		// (get) Token: 0x06000013 RID: 19 RVA: 0x00002188 File Offset: 0x00000388
		// (set) Token: 0x06000012 RID: 18 RVA: 0x0000217C File Offset: 0x0000037C
		public int IsNeedRemind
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

		// Token: 0x1700000A RID: 10
		// (get) Token: 0x06000015 RID: 21 RVA: 0x000021AC File Offset: 0x000003AC
		// (set) Token: 0x06000014 RID: 20 RVA: 0x000021A0 File Offset: 0x000003A0
		public string RemindTitle
		{
			get
			{
				return this._remindtitle;
			}
			set
			{
				this._remindtitle = value;
			}
		}

		// Token: 0x1700000B RID: 11
		// (get) Token: 0x06000017 RID: 23 RVA: 0x000021D0 File Offset: 0x000003D0
		// (set) Token: 0x06000016 RID: 22 RVA: 0x000021C4 File Offset: 0x000003C4
		public int? AdvanceTimeSpan
		{
			get
			{
				return this._advancetimespan;
			}
			set
			{
				this._advancetimespan = value;
			}
		}

		// Token: 0x1700000C RID: 12
		// (get) Token: 0x06000019 RID: 25 RVA: 0x000021F4 File Offset: 0x000003F4
		// (set) Token: 0x06000018 RID: 24 RVA: 0x000021E8 File Offset: 0x000003E8
		public int? CustomAdvanceTimeSpan
		{
			get
			{
				return this._customadvancetimespan;
			}
			set
			{
				this._customadvancetimespan = value;
			}
		}

		// Token: 0x1700000D RID: 13
		// (get) Token: 0x0600001B RID: 27 RVA: 0x00002218 File Offset: 0x00000418
		// (set) Token: 0x0600001A RID: 26 RVA: 0x0000220C File Offset: 0x0000040C
		public string SendContents
		{
			get
			{
				return this._sendcontents;
			}
			set
			{
				this._sendcontents = value;
			}
		}

		// Token: 0x1700000E RID: 14
		// (get) Token: 0x0600001C RID: 28 RVA: 0x00002230 File Offset: 0x00000430
		// (set) Token: 0x0600001D RID: 29 RVA: 0x00002248 File Offset: 0x00000448
		public int IsPush
		{
			get
			{
				return this._ispush;
			}
			set
			{
				this._ispush = value;
			}
		}

		// Token: 0x04000001 RID: 1
		private Guid _id;

		// Token: 0x04000002 RID: 2
		private int _columnid;

		// Token: 0x04000003 RID: 3
		private string _columnpath;

		// Token: 0x04000004 RID: 4
		private Guid _recordid;

		// Token: 0x04000005 RID: 5
		private DateTime? _begindate;

		// Token: 0x04000006 RID: 6
		private DateTime? _enddate;

		// Token: 0x04000007 RID: 7
		private string _remark;

		// Token: 0x04000008 RID: 8
		private int _isholiday;

		// Token: 0x04000009 RID: 9
		private int _isneedremind;

		// Token: 0x0400000A RID: 10
		private string _remindtitle;

		// Token: 0x0400000B RID: 11
		private int? _advancetimespan;

		// Token: 0x0400000C RID: 12
		private int? _customadvancetimespan;

		// Token: 0x0400000D RID: 13
		private string _sendcontents;

		// Token: 0x0400000E RID: 14
		private int _ispush;
	}
}
