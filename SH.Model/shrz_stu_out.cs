using System;

namespace SH.Model
{
	// Token: 0x02000004 RID: 4
	[Serializable]
	public class shrz_stu_out
	{
		// Token: 0x17000016 RID: 22
		// (get) Token: 0x0600002F RID: 47 RVA: 0x00002374 File Offset: 0x00000574
		// (set) Token: 0x0600002E RID: 46 RVA: 0x00002367 File Offset: 0x00000567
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

		// Token: 0x17000017 RID: 23
		// (get) Token: 0x06000031 RID: 49 RVA: 0x00002398 File Offset: 0x00000598
		// (set) Token: 0x06000030 RID: 48 RVA: 0x0000238C File Offset: 0x0000058C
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

		// Token: 0x17000018 RID: 24
		// (get) Token: 0x06000033 RID: 51 RVA: 0x000023BC File Offset: 0x000005BC
		// (set) Token: 0x06000032 RID: 50 RVA: 0x000023B0 File Offset: 0x000005B0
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

		// Token: 0x17000019 RID: 25
		// (get) Token: 0x06000035 RID: 53 RVA: 0x000023E0 File Offset: 0x000005E0
		// (set) Token: 0x06000034 RID: 52 RVA: 0x000023D4 File Offset: 0x000005D4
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

		// Token: 0x1700001A RID: 26
		// (get) Token: 0x06000037 RID: 55 RVA: 0x00002404 File Offset: 0x00000604
		// (set) Token: 0x06000036 RID: 54 RVA: 0x000023F8 File Offset: 0x000005F8
		public DateTime? OutDate
		{
			get
			{
				return this._outdate;
			}
			set
			{
				this._outdate = value;
			}
		}

		// Token: 0x1700001B RID: 27
		// (get) Token: 0x06000039 RID: 57 RVA: 0x00002428 File Offset: 0x00000628
		// (set) Token: 0x06000038 RID: 56 RVA: 0x0000241C File Offset: 0x0000061C
		public string Reason
		{
			get
			{
				return this._reason;
			}
			set
			{
				this._reason = value;
			}
		}

		// Token: 0x1700001C RID: 28
		// (get) Token: 0x0600003B RID: 59 RVA: 0x0000244C File Offset: 0x0000064C
		// (set) Token: 0x0600003A RID: 58 RVA: 0x00002440 File Offset: 0x00000640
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

		// Token: 0x1700001D RID: 29
		// (get) Token: 0x0600003D RID: 61 RVA: 0x00002470 File Offset: 0x00000670
		// (set) Token: 0x0600003C RID: 60 RVA: 0x00002464 File Offset: 0x00000664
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

		// Token: 0x04000016 RID: 22
		private Guid _id;

		// Token: 0x04000017 RID: 23
		private Guid _userid;

		// Token: 0x04000018 RID: 24
		private Guid _classid;

		// Token: 0x04000019 RID: 25
		private Guid _roomid;

		// Token: 0x0400001A RID: 26
		private DateTime? _outdate;

		// Token: 0x0400001B RID: 27
		private string _reason;

		// Token: 0x0400001C RID: 28
		private DateTime? _createtime;

		// Token: 0x0400001D RID: 29
		private Guid _createuserid;
	}
}
