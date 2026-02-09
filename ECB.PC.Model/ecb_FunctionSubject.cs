using System;

namespace ECB.PC.Model
{
	// Token: 0x02000017 RID: 23
	[Serializable]
	public class ecb_FunctionSubject
	{
		// Token: 0x170000E7 RID: 231
		// (get) Token: 0x060001E4 RID: 484 RVA: 0x00004000 File Offset: 0x00002200
		// (set) Token: 0x060001E3 RID: 483 RVA: 0x00003FF4 File Offset: 0x000021F4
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

		// Token: 0x170000E8 RID: 232
		// (get) Token: 0x060001E6 RID: 486 RVA: 0x00004024 File Offset: 0x00002224
		// (set) Token: 0x060001E5 RID: 485 RVA: 0x00004018 File Offset: 0x00002218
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

		// Token: 0x170000E9 RID: 233
		// (get) Token: 0x060001E8 RID: 488 RVA: 0x00004048 File Offset: 0x00002248
		// (set) Token: 0x060001E7 RID: 487 RVA: 0x0000403C File Offset: 0x0000223C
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

		// Token: 0x170000EA RID: 234
		// (get) Token: 0x060001EA RID: 490 RVA: 0x0000406C File Offset: 0x0000226C
		// (set) Token: 0x060001E9 RID: 489 RVA: 0x00004060 File Offset: 0x00002260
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

		// Token: 0x170000EB RID: 235
		// (get) Token: 0x060001EC RID: 492 RVA: 0x00004090 File Offset: 0x00002290
		// (set) Token: 0x060001EB RID: 491 RVA: 0x00004084 File Offset: 0x00002284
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

		// Token: 0x170000EC RID: 236
		// (get) Token: 0x060001EE RID: 494 RVA: 0x000040B4 File Offset: 0x000022B4
		// (set) Token: 0x060001ED RID: 493 RVA: 0x000040A8 File Offset: 0x000022A8
		public string SubjectCode
		{
			get
			{
				return this._subjectcode;
			}
			set
			{
				this._subjectcode = value;
			}
		}

		// Token: 0x170000ED RID: 237
		// (get) Token: 0x060001F0 RID: 496 RVA: 0x000040D8 File Offset: 0x000022D8
		// (set) Token: 0x060001EF RID: 495 RVA: 0x000040CC File Offset: 0x000022CC
		public DateTime StaTime
		{
			get
			{
				return this._statime;
			}
			set
			{
				this._statime = value;
			}
		}

		// Token: 0x170000EE RID: 238
		// (get) Token: 0x060001F2 RID: 498 RVA: 0x000040FC File Offset: 0x000022FC
		// (set) Token: 0x060001F1 RID: 497 RVA: 0x000040F0 File Offset: 0x000022F0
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

		// Token: 0x170000EF RID: 239
		// (get) Token: 0x060001F4 RID: 500 RVA: 0x00004120 File Offset: 0x00002320
		// (set) Token: 0x060001F3 RID: 499 RVA: 0x00004114 File Offset: 0x00002314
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

		// Token: 0x170000F0 RID: 240
		// (get) Token: 0x060001F6 RID: 502 RVA: 0x00004144 File Offset: 0x00002344
		// (set) Token: 0x060001F5 RID: 501 RVA: 0x00004138 File Offset: 0x00002338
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

		// Token: 0x170000F1 RID: 241
		// (get) Token: 0x060001F8 RID: 504 RVA: 0x00004168 File Offset: 0x00002368
		// (set) Token: 0x060001F7 RID: 503 RVA: 0x0000415C File Offset: 0x0000235C
		public int WeekDay
		{
			get
			{
				return this._weekday;
			}
			set
			{
				this._weekday = value;
			}
		}

		// Token: 0x170000F2 RID: 242
		// (get) Token: 0x060001FA RID: 506 RVA: 0x0000418C File Offset: 0x0000238C
		// (set) Token: 0x060001F9 RID: 505 RVA: 0x00004180 File Offset: 0x00002380
		public int Number
		{
			get
			{
				return this._weekday;
			}
			set
			{
				this._number = value;
			}
		}

		// Token: 0x040000ED RID: 237
		private Guid _id;

		// Token: 0x040000EE RID: 238
		private int _columnid;

		// Token: 0x040000EF RID: 239
		private string _columnpath;

		// Token: 0x040000F0 RID: 240
		private Guid _roomid;

		// Token: 0x040000F1 RID: 241
		private Guid _classid;

		// Token: 0x040000F2 RID: 242
		private string _subjectcode;

		// Token: 0x040000F3 RID: 243
		private DateTime _statime;

		// Token: 0x040000F4 RID: 244
		private DateTime _endtime;

		// Token: 0x040000F5 RID: 245
		private Guid _createuserid;

		// Token: 0x040000F6 RID: 246
		private DateTime _createtime;

		// Token: 0x040000F7 RID: 247
		private int _weekday;

		// Token: 0x040000F8 RID: 248
		private int _number;
	}
}
