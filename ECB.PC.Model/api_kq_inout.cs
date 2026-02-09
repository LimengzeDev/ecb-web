using System;

namespace ECB.PC.Model
{
	// Token: 0x02000002 RID: 2
	[Serializable]
	public class api_kq_inout
	{
		// Token: 0x17000001 RID: 1
		// (get) Token: 0x06000002 RID: 2 RVA: 0x0000205A File Offset: 0x0000025A
		// (set) Token: 0x06000003 RID: 3 RVA: 0x00002062 File Offset: 0x00000262
		public int AttendanceStatus { get; set; }

		// Token: 0x17000002 RID: 2
		// (get) Token: 0x06000004 RID: 4 RVA: 0x0000206B File Offset: 0x0000026B
		// (set) Token: 0x06000005 RID: 5 RVA: 0x00002073 File Offset: 0x00000273
		public int AttendStage { get; set; }

		// Token: 0x17000003 RID: 3
		// (get) Token: 0x06000007 RID: 7 RVA: 0x00002088 File Offset: 0x00000288
		// (set) Token: 0x06000006 RID: 6 RVA: 0x0000207C File Offset: 0x0000027C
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

		// Token: 0x17000004 RID: 4
		// (get) Token: 0x06000009 RID: 9 RVA: 0x000020AC File Offset: 0x000002AC
		// (set) Token: 0x06000008 RID: 8 RVA: 0x000020A0 File Offset: 0x000002A0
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

		// Token: 0x17000005 RID: 5
		// (get) Token: 0x0600000B RID: 11 RVA: 0x000020D0 File Offset: 0x000002D0
		// (set) Token: 0x0600000A RID: 10 RVA: 0x000020C4 File Offset: 0x000002C4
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

		// Token: 0x17000006 RID: 6
		// (get) Token: 0x0600000D RID: 13 RVA: 0x000020F4 File Offset: 0x000002F4
		// (set) Token: 0x0600000C RID: 12 RVA: 0x000020E8 File Offset: 0x000002E8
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

		// Token: 0x17000007 RID: 7
		// (get) Token: 0x0600000F RID: 15 RVA: 0x00002118 File Offset: 0x00000318
		// (set) Token: 0x0600000E RID: 14 RVA: 0x0000210C File Offset: 0x0000030C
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

		// Token: 0x17000008 RID: 8
		// (get) Token: 0x06000011 RID: 17 RVA: 0x0000213C File Offset: 0x0000033C
		// (set) Token: 0x06000010 RID: 16 RVA: 0x00002130 File Offset: 0x00000330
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

		// Token: 0x17000009 RID: 9
		// (get) Token: 0x06000013 RID: 19 RVA: 0x00002160 File Offset: 0x00000360
		// (set) Token: 0x06000012 RID: 18 RVA: 0x00002154 File Offset: 0x00000354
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

		// Token: 0x1700000A RID: 10
		// (get) Token: 0x06000015 RID: 21 RVA: 0x00002184 File Offset: 0x00000384
		// (set) Token: 0x06000014 RID: 20 RVA: 0x00002178 File Offset: 0x00000378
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

		// Token: 0x1700000B RID: 11
		// (get) Token: 0x06000017 RID: 23 RVA: 0x000021A8 File Offset: 0x000003A8
		// (set) Token: 0x06000016 RID: 22 RVA: 0x0000219C File Offset: 0x0000039C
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

		// Token: 0x1700000C RID: 12
		// (get) Token: 0x06000019 RID: 25 RVA: 0x000021CC File Offset: 0x000003CC
		// (set) Token: 0x06000018 RID: 24 RVA: 0x000021C0 File Offset: 0x000003C0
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

		// Token: 0x1700000D RID: 13
		// (get) Token: 0x0600001B RID: 27 RVA: 0x000021F0 File Offset: 0x000003F0
		// (set) Token: 0x0600001A RID: 26 RVA: 0x000021E4 File Offset: 0x000003E4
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

		// Token: 0x1700000E RID: 14
		// (get) Token: 0x0600001D RID: 29 RVA: 0x00002214 File Offset: 0x00000414
		// (set) Token: 0x0600001C RID: 28 RVA: 0x00002208 File Offset: 0x00000408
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
		// (get) Token: 0x0600001F RID: 31 RVA: 0x00002238 File Offset: 0x00000438
		// (set) Token: 0x0600001E RID: 30 RVA: 0x0000222C File Offset: 0x0000042C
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

		// Token: 0x17000010 RID: 16
		// (get) Token: 0x06000021 RID: 33 RVA: 0x0000225C File Offset: 0x0000045C
		// (set) Token: 0x06000020 RID: 32 RVA: 0x00002250 File Offset: 0x00000450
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

		// Token: 0x04000001 RID: 1
		private Guid _id;

		// Token: 0x04000002 RID: 2
		private string _cardno;

		// Token: 0x04000003 RID: 3
		private Guid _userid;

		// Token: 0x04000004 RID: 4
		private string _name;

		// Token: 0x04000005 RID: 5
		private string _idcardno;

		// Token: 0x04000006 RID: 6
		private string _attendancetype;

		// Token: 0x04000007 RID: 7
		private string _deviceno;

		// Token: 0x04000008 RID: 8
		private string _place;

		// Token: 0x04000009 RID: 9
		private int? _placetype;

		// Token: 0x0400000A RID: 10
		private DateTime? _readdatetime;

		// Token: 0x0400000B RID: 11
		private DateTime? _senddatetime;

		// Token: 0x0400000C RID: 12
		private int? _columnid;

		// Token: 0x0400000D RID: 13
		private int? _ispush;

		// Token: 0x0400000E RID: 14
		private string _company;

		// Token: 0x0400000F RID: 15
		public string ColumnPath;

		// Token: 0x04000010 RID: 16
		public Guid ClassId;

		// Token: 0x04000011 RID: 17
		public Guid GradeId;

		// Token: 0x04000012 RID: 18
		public string ClassName;

		// Token: 0x04000013 RID: 19
		public string SendResault;

		// Token: 0x04000014 RID: 20
		public string TeacherNo;
	}
}
