using System;

namespace YunEdu.Model
{
	// Token: 0x02000003 RID: 3
	[Serializable]
	public class api_kq_inout
	{
		// Token: 0x17000004 RID: 4
		// (get) Token: 0x0600000A RID: 10 RVA: 0x0000209C File Offset: 0x0000109C
		// (set) Token: 0x06000009 RID: 9 RVA: 0x00002093 File Offset: 0x00001093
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

		// Token: 0x17000005 RID: 5
		// (get) Token: 0x0600000C RID: 12 RVA: 0x000020AD File Offset: 0x000010AD
		// (set) Token: 0x0600000B RID: 11 RVA: 0x000020A4 File Offset: 0x000010A4
		public string CardNo
		{
			get
			{
				return this._cardno;
			}
			set
			{
				this._cardno = value;
			}
		}

		// Token: 0x17000006 RID: 6
		// (get) Token: 0x0600000E RID: 14 RVA: 0x000020BE File Offset: 0x000010BE
		// (set) Token: 0x0600000D RID: 13 RVA: 0x000020B5 File Offset: 0x000010B5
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

		// Token: 0x17000007 RID: 7
		// (get) Token: 0x06000010 RID: 16 RVA: 0x000020CF File Offset: 0x000010CF
		// (set) Token: 0x0600000F RID: 15 RVA: 0x000020C6 File Offset: 0x000010C6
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

		// Token: 0x17000008 RID: 8
		// (get) Token: 0x06000012 RID: 18 RVA: 0x000020E0 File Offset: 0x000010E0
		// (set) Token: 0x06000011 RID: 17 RVA: 0x000020D7 File Offset: 0x000010D7
		public string IdCardNo
		{
			get
			{
				return this._idcardno;
			}
			set
			{
				this._idcardno = value;
			}
		}

		// Token: 0x17000009 RID: 9
		// (get) Token: 0x06000014 RID: 20 RVA: 0x000020F1 File Offset: 0x000010F1
		// (set) Token: 0x06000013 RID: 19 RVA: 0x000020E8 File Offset: 0x000010E8
		public string AttendanceType
		{
			get
			{
				return this._attendancetype;
			}
			set
			{
				this._attendancetype = value;
			}
		}

		// Token: 0x1700000A RID: 10
		// (get) Token: 0x06000016 RID: 22 RVA: 0x00002102 File Offset: 0x00001102
		// (set) Token: 0x06000015 RID: 21 RVA: 0x000020F9 File Offset: 0x000010F9
		public string DeviceNo
		{
			get
			{
				return this._deviceno;
			}
			set
			{
				this._deviceno = value;
			}
		}

		// Token: 0x1700000B RID: 11
		// (get) Token: 0x06000018 RID: 24 RVA: 0x00002113 File Offset: 0x00001113
		// (set) Token: 0x06000017 RID: 23 RVA: 0x0000210A File Offset: 0x0000110A
		public string Place
		{
			get
			{
				return this._place;
			}
			set
			{
				this._place = value;
			}
		}

		// Token: 0x1700000C RID: 12
		// (get) Token: 0x0600001A RID: 26 RVA: 0x00002124 File Offset: 0x00001124
		// (set) Token: 0x06000019 RID: 25 RVA: 0x0000211B File Offset: 0x0000111B
		public int? PlaceType
		{
			get
			{
				return this._placetype;
			}
			set
			{
				this._placetype = value;
			}
		}

		// Token: 0x1700000D RID: 13
		// (get) Token: 0x0600001C RID: 28 RVA: 0x00002135 File Offset: 0x00001135
		// (set) Token: 0x0600001B RID: 27 RVA: 0x0000212C File Offset: 0x0000112C
		public DateTime? ReadDateTime
		{
			get
			{
				return this._readdatetime;
			}
			set
			{
				this._readdatetime = value;
			}
		}

		// Token: 0x1700000E RID: 14
		// (get) Token: 0x0600001E RID: 30 RVA: 0x00002146 File Offset: 0x00001146
		// (set) Token: 0x0600001D RID: 29 RVA: 0x0000213D File Offset: 0x0000113D
		public DateTime? SendDateTime
		{
			get
			{
				return this._senddatetime;
			}
			set
			{
				this._senddatetime = value;
			}
		}

		// Token: 0x1700000F RID: 15
		// (get) Token: 0x06000020 RID: 32 RVA: 0x00002157 File Offset: 0x00001157
		// (set) Token: 0x0600001F RID: 31 RVA: 0x0000214E File Offset: 0x0000114E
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

		// Token: 0x17000010 RID: 16
		// (get) Token: 0x06000022 RID: 34 RVA: 0x00002168 File Offset: 0x00001168
		// (set) Token: 0x06000021 RID: 33 RVA: 0x0000215F File Offset: 0x0000115F
		public int? IsPush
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

		// Token: 0x17000011 RID: 17
		// (get) Token: 0x06000024 RID: 36 RVA: 0x00002179 File Offset: 0x00001179
		// (set) Token: 0x06000023 RID: 35 RVA: 0x00002170 File Offset: 0x00001170
		public string Company
		{
			get
			{
				return this._company;
			}
			set
			{
				this._company = value;
			}
		}

		// Token: 0x17000012 RID: 18
		// (get) Token: 0x06000026 RID: 38 RVA: 0x0000218A File Offset: 0x0000118A
		// (set) Token: 0x06000025 RID: 37 RVA: 0x00002181 File Offset: 0x00001181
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

		// Token: 0x17000013 RID: 19
		// (get) Token: 0x06000028 RID: 40 RVA: 0x0000219B File Offset: 0x0000119B
		// (set) Token: 0x06000027 RID: 39 RVA: 0x00002192 File Offset: 0x00001192
		public string TeacherNo
		{
			get
			{
				return this._teacherno;
			}
			set
			{
				this._teacherno = value;
			}
		}

		// Token: 0x17000014 RID: 20
		// (get) Token: 0x0600002A RID: 42 RVA: 0x000021AC File Offset: 0x000011AC
		// (set) Token: 0x06000029 RID: 41 RVA: 0x000021A3 File Offset: 0x000011A3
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
		// (get) Token: 0x0600002C RID: 44 RVA: 0x000021BD File Offset: 0x000011BD
		// (set) Token: 0x0600002B RID: 43 RVA: 0x000021B4 File Offset: 0x000011B4
		public string ClassName
		{
			get
			{
				return this._classname;
			}
			set
			{
				this._classname = value;
			}
		}

		// Token: 0x17000016 RID: 22
		// (get) Token: 0x0600002E RID: 46 RVA: 0x000021CE File Offset: 0x000011CE
		// (set) Token: 0x0600002D RID: 45 RVA: 0x000021C5 File Offset: 0x000011C5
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

		// Token: 0x17000017 RID: 23
		// (get) Token: 0x06000030 RID: 48 RVA: 0x000021DF File Offset: 0x000011DF
		// (set) Token: 0x0600002F RID: 47 RVA: 0x000021D6 File Offset: 0x000011D6
		public string SendResault
		{
			get
			{
				return this._sendresault;
			}
			set
			{
				this._sendresault = value;
			}
		}

		// Token: 0x17000018 RID: 24
		// (get) Token: 0x06000032 RID: 50 RVA: 0x000021F0 File Offset: 0x000011F0
		// (set) Token: 0x06000031 RID: 49 RVA: 0x000021E7 File Offset: 0x000011E7
		public int? AttendanceStatus
		{
			get
			{
				return this._attendancestatus;
			}
			set
			{
				this._attendancestatus = value;
			}
		}

		// Token: 0x17000019 RID: 25
		// (get) Token: 0x06000034 RID: 52 RVA: 0x00002201 File Offset: 0x00001201
		// (set) Token: 0x06000033 RID: 51 RVA: 0x000021F8 File Offset: 0x000011F8
		public int? AttendStage
		{
			get
			{
				return this._attendstage;
			}
			set
			{
				this._attendstage = value;
			}
		}

		// Token: 0x04000004 RID: 4
		private Guid _id;

		// Token: 0x04000005 RID: 5
		private string _cardno;

		// Token: 0x04000006 RID: 6
		private Guid _userid;

		// Token: 0x04000007 RID: 7
		private string _name;

		// Token: 0x04000008 RID: 8
		private string _idcardno;

		// Token: 0x04000009 RID: 9
		private string _attendancetype;

		// Token: 0x0400000A RID: 10
		private string _deviceno;

		// Token: 0x0400000B RID: 11
		private string _place;

		// Token: 0x0400000C RID: 12
		private int? _placetype;

		// Token: 0x0400000D RID: 13
		private DateTime? _readdatetime;

		// Token: 0x0400000E RID: 14
		private DateTime? _senddatetime;

		// Token: 0x0400000F RID: 15
		private int? _columnid;

		// Token: 0x04000010 RID: 16
		private int? _ispush;

		// Token: 0x04000011 RID: 17
		private string _company;

		// Token: 0x04000012 RID: 18
		private string _columnpath;

		// Token: 0x04000013 RID: 19
		private string _teacherno;

		// Token: 0x04000014 RID: 20
		private Guid _classid;

		// Token: 0x04000015 RID: 21
		private string _classname;

		// Token: 0x04000016 RID: 22
		private Guid _gradeid;

		// Token: 0x04000017 RID: 23
		private string _sendresault;

		// Token: 0x04000018 RID: 24
		private int? _attendancestatus;

		// Token: 0x04000019 RID: 25
		private int? _attendstage;
	}
}
