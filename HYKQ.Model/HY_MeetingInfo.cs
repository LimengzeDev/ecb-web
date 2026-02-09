using System;

namespace HYKQ.Model
{
	// Token: 0x02000003 RID: 3
	[Serializable]
	public class HY_MeetingInfo
	{
		// Token: 0x17000006 RID: 6
		// (get) Token: 0x0600000E RID: 14 RVA: 0x00002128 File Offset: 0x00000328
		// (set) Token: 0x0600000D RID: 13 RVA: 0x0000211B File Offset: 0x0000031B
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

		// Token: 0x17000007 RID: 7
		// (get) Token: 0x06000010 RID: 16 RVA: 0x0000214C File Offset: 0x0000034C
		// (set) Token: 0x0600000F RID: 15 RVA: 0x00002140 File Offset: 0x00000340
		public string NO
		{
			get
			{
				return this._no;
			}
			set
			{
				this._no = value;
			}
		}

		// Token: 0x17000008 RID: 8
		// (get) Token: 0x06000012 RID: 18 RVA: 0x00002170 File Offset: 0x00000370
		// (set) Token: 0x06000011 RID: 17 RVA: 0x00002164 File Offset: 0x00000364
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

		// Token: 0x17000009 RID: 9
		// (get) Token: 0x06000014 RID: 20 RVA: 0x00002194 File Offset: 0x00000394
		// (set) Token: 0x06000013 RID: 19 RVA: 0x00002188 File Offset: 0x00000388
		public string Depth
		{
			get
			{
				return this._depth;
			}
			set
			{
				this._depth = value;
			}
		}

		// Token: 0x1700000A RID: 10
		// (get) Token: 0x06000016 RID: 22 RVA: 0x000021B8 File Offset: 0x000003B8
		// (set) Token: 0x06000015 RID: 21 RVA: 0x000021AC File Offset: 0x000003AC
		public Guid Master
		{
			get
			{
				return this._master;
			}
			set
			{
				this._master = value;
			}
		}

		// Token: 0x1700000B RID: 11
		// (get) Token: 0x06000018 RID: 24 RVA: 0x000021DC File Offset: 0x000003DC
		// (set) Token: 0x06000017 RID: 23 RVA: 0x000021D0 File Offset: 0x000003D0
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

		// Token: 0x1700000C RID: 12
		// (get) Token: 0x0600001A RID: 26 RVA: 0x00002200 File Offset: 0x00000400
		// (set) Token: 0x06000019 RID: 25 RVA: 0x000021F4 File Offset: 0x000003F4
		public DateTime StartTime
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

		// Token: 0x1700000D RID: 13
		// (get) Token: 0x0600001C RID: 28 RVA: 0x00002224 File Offset: 0x00000424
		// (set) Token: 0x0600001B RID: 27 RVA: 0x00002218 File Offset: 0x00000418
		public DateTime EndTime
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

		// Token: 0x1700000E RID: 14
		// (get) Token: 0x0600001E RID: 30 RVA: 0x00002248 File Offset: 0x00000448
		// (set) Token: 0x0600001D RID: 29 RVA: 0x0000223C File Offset: 0x0000043C
		public int Remind
		{
			get
			{
				return this._remind;
			}
			set
			{
				this._remind = value;
			}
		}

		// Token: 0x1700000F RID: 15
		// (get) Token: 0x06000020 RID: 32 RVA: 0x0000226C File Offset: 0x0000046C
		// (set) Token: 0x0600001F RID: 31 RVA: 0x00002260 File Offset: 0x00000460
		public string RemindType
		{
			get
			{
				return this._remindtype;
			}
			set
			{
				this._remindtype = value;
			}
		}

		// Token: 0x17000010 RID: 16
		// (get) Token: 0x06000022 RID: 34 RVA: 0x00002290 File Offset: 0x00000490
		// (set) Token: 0x06000021 RID: 33 RVA: 0x00002284 File Offset: 0x00000484
		public DateTime RemindTime
		{
			get
			{
				return this._remindtime;
			}
			set
			{
				this._remindtime = value;
			}
		}

		// Token: 0x17000011 RID: 17
		// (get) Token: 0x06000024 RID: 36 RVA: 0x000022B4 File Offset: 0x000004B4
		// (set) Token: 0x06000023 RID: 35 RVA: 0x000022A8 File Offset: 0x000004A8
		public int SignIn
		{
			get
			{
				return this._signin;
			}
			set
			{
				this._signin = value;
			}
		}

		// Token: 0x17000012 RID: 18
		// (get) Token: 0x06000026 RID: 38 RVA: 0x000022D8 File Offset: 0x000004D8
		// (set) Token: 0x06000025 RID: 37 RVA: 0x000022CC File Offset: 0x000004CC
		public DateTime SignInTime
		{
			get
			{
				return this._signintime;
			}
			set
			{
				this._signintime = value;
			}
		}

		// Token: 0x17000013 RID: 19
		// (get) Token: 0x06000028 RID: 40 RVA: 0x000022FC File Offset: 0x000004FC
		// (set) Token: 0x06000027 RID: 39 RVA: 0x000022F0 File Offset: 0x000004F0
		public int SignOut
		{
			get
			{
				return this._signout;
			}
			set
			{
				this._signout = value;
			}
		}

		// Token: 0x17000014 RID: 20
		// (get) Token: 0x0600002A RID: 42 RVA: 0x00002320 File Offset: 0x00000520
		// (set) Token: 0x06000029 RID: 41 RVA: 0x00002314 File Offset: 0x00000514
		public DateTime SignOutTime
		{
			get
			{
				return this._signouttime;
			}
			set
			{
				this._signouttime = value;
			}
		}

		// Token: 0x17000015 RID: 21
		// (get) Token: 0x0600002C RID: 44 RVA: 0x00002344 File Offset: 0x00000544
		// (set) Token: 0x0600002B RID: 43 RVA: 0x00002338 File Offset: 0x00000538
		public int Publish
		{
			get
			{
				return this._publish;
			}
			set
			{
				this._publish = value;
			}
		}

		// Token: 0x17000016 RID: 22
		// (get) Token: 0x0600002E RID: 46 RVA: 0x00002368 File Offset: 0x00000568
		// (set) Token: 0x0600002D RID: 45 RVA: 0x0000235C File Offset: 0x0000055C
		public DateTime PublishTime
		{
			get
			{
				return this._publishtime;
			}
			set
			{
				this._publishtime = value;
			}
		}

		// Token: 0x17000017 RID: 23
		// (get) Token: 0x06000030 RID: 48 RVA: 0x0000238C File Offset: 0x0000058C
		// (set) Token: 0x0600002F RID: 47 RVA: 0x00002380 File Offset: 0x00000580
		public Guid PublishBy
		{
			get
			{
				return this._publishby;
			}
			set
			{
				this._publishby = value;
			}
		}

		// Token: 0x17000018 RID: 24
		// (get) Token: 0x06000032 RID: 50 RVA: 0x000023B0 File Offset: 0x000005B0
		// (set) Token: 0x06000031 RID: 49 RVA: 0x000023A4 File Offset: 0x000005A4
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

		// Token: 0x17000019 RID: 25
		// (get) Token: 0x06000034 RID: 52 RVA: 0x000023D4 File Offset: 0x000005D4
		// (set) Token: 0x06000033 RID: 51 RVA: 0x000023C8 File Offset: 0x000005C8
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

		// Token: 0x1700001A RID: 26
		// (get) Token: 0x06000036 RID: 54 RVA: 0x000023F8 File Offset: 0x000005F8
		// (set) Token: 0x06000035 RID: 53 RVA: 0x000023EC File Offset: 0x000005EC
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

		// Token: 0x1700001B RID: 27
		// (get) Token: 0x06000038 RID: 56 RVA: 0x0000241C File Offset: 0x0000061C
		// (set) Token: 0x06000037 RID: 55 RVA: 0x00002410 File Offset: 0x00000610
		public DateTime LastEditTime
		{
			get
			{
				return this._lastedittime;
			}
			set
			{
				this._lastedittime = value;
			}
		}

		// Token: 0x1700001C RID: 28
		// (get) Token: 0x0600003A RID: 58 RVA: 0x00002440 File Offset: 0x00000640
		// (set) Token: 0x06000039 RID: 57 RVA: 0x00002434 File Offset: 0x00000634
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

		// Token: 0x1700001D RID: 29
		// (get) Token: 0x0600003C RID: 60 RVA: 0x00002464 File Offset: 0x00000664
		// (set) Token: 0x0600003B RID: 59 RVA: 0x00002458 File Offset: 0x00000658
		public DateTime CreateTime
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

		// Token: 0x04000006 RID: 6
		private Guid _id;

		// Token: 0x04000007 RID: 7
		private string _no;

		// Token: 0x04000008 RID: 8
		private string _name;

		// Token: 0x04000009 RID: 9
		private string _depth;

		// Token: 0x0400000A RID: 10
		private Guid _master;

		// Token: 0x0400000B RID: 11
		private Guid _roomid;

		// Token: 0x0400000C RID: 12
		private DateTime _starttime;

		// Token: 0x0400000D RID: 13
		private DateTime _endtime;

		// Token: 0x0400000E RID: 14
		private int _remind;

		// Token: 0x0400000F RID: 15
		private string _remindtype;

		// Token: 0x04000010 RID: 16
		private DateTime _remindtime;

		// Token: 0x04000011 RID: 17
		private int _signin;

		// Token: 0x04000012 RID: 18
		private DateTime _signintime;

		// Token: 0x04000013 RID: 19
		private int _signout;

		// Token: 0x04000014 RID: 20
		private DateTime _signouttime;

		// Token: 0x04000015 RID: 21
		private int _publish;

		// Token: 0x04000016 RID: 22
		private DateTime _publishtime;

		// Token: 0x04000017 RID: 23
		private Guid _publishby;

		// Token: 0x04000018 RID: 24
		private int _columnid;

		// Token: 0x04000019 RID: 25
		private string _columnpath;

		// Token: 0x0400001A RID: 26
		private Guid _lasteditby;

		// Token: 0x0400001B RID: 27
		private DateTime _lastedittime;

		// Token: 0x0400001C RID: 28
		private Guid _creator;

		// Token: 0x0400001D RID: 29
		private DateTime _createtime;

		// Token: 0x0400001E RID: 30
		public string Where;
	}
}
