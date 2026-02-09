using System;

namespace ECB.PC.Model
{
	// Token: 0x0200002F RID: 47
	[Serializable]
	public class ecb_SchoolStars
	{
		// Token: 0x170001B1 RID: 433
		// (get) Token: 0x06000390 RID: 912 RVA: 0x00005C68 File Offset: 0x00003E68
		// (set) Token: 0x0600038F RID: 911 RVA: 0x00005C5C File Offset: 0x00003E5C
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

		// Token: 0x170001B2 RID: 434
		// (get) Token: 0x06000392 RID: 914 RVA: 0x00005C8C File Offset: 0x00003E8C
		// (set) Token: 0x06000391 RID: 913 RVA: 0x00005C80 File Offset: 0x00003E80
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

		// Token: 0x170001B3 RID: 435
		// (get) Token: 0x06000394 RID: 916 RVA: 0x00005CB0 File Offset: 0x00003EB0
		// (set) Token: 0x06000393 RID: 915 RVA: 0x00005CA4 File Offset: 0x00003EA4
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

		// Token: 0x170001B4 RID: 436
		// (get) Token: 0x06000396 RID: 918 RVA: 0x00005CD4 File Offset: 0x00003ED4
		// (set) Token: 0x06000395 RID: 917 RVA: 0x00005CC8 File Offset: 0x00003EC8
		public Guid TypeId
		{
			get
			{
				return this._typeid;
			}
			set
			{
				this._typeid = value;
			}
		}

		// Token: 0x170001B5 RID: 437
		// (get) Token: 0x06000398 RID: 920 RVA: 0x00005CF8 File Offset: 0x00003EF8
		// (set) Token: 0x06000397 RID: 919 RVA: 0x00005CEC File Offset: 0x00003EEC
		public Guid StudentId
		{
			get
			{
				return this._studentid;
			}
			set
			{
				this._studentid = value;
			}
		}

		// Token: 0x170001B6 RID: 438
		// (get) Token: 0x0600039A RID: 922 RVA: 0x00005D1C File Offset: 0x00003F1C
		// (set) Token: 0x06000399 RID: 921 RVA: 0x00005D10 File Offset: 0x00003F10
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

		// Token: 0x170001B7 RID: 439
		// (get) Token: 0x0600039C RID: 924 RVA: 0x00005D40 File Offset: 0x00003F40
		// (set) Token: 0x0600039B RID: 923 RVA: 0x00005D34 File Offset: 0x00003F34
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

		// Token: 0x170001B8 RID: 440
		// (get) Token: 0x0600039E RID: 926 RVA: 0x00005D64 File Offset: 0x00003F64
		// (set) Token: 0x0600039D RID: 925 RVA: 0x00005D58 File Offset: 0x00003F58
		public string PraiseDesc
		{
			get
			{
				return this._praisedesc;
			}
			set
			{
				this._praisedesc = value;
			}
		}

		// Token: 0x170001B9 RID: 441
		// (get) Token: 0x060003A0 RID: 928 RVA: 0x00005D88 File Offset: 0x00003F88
		// (set) Token: 0x0600039F RID: 927 RVA: 0x00005D7C File Offset: 0x00003F7C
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

		// Token: 0x170001BA RID: 442
		// (get) Token: 0x060003A2 RID: 930 RVA: 0x00005DAC File Offset: 0x00003FAC
		// (set) Token: 0x060003A1 RID: 929 RVA: 0x00005DA0 File Offset: 0x00003FA0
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

		// Token: 0x170001BB RID: 443
		// (get) Token: 0x060003A4 RID: 932 RVA: 0x00005DD0 File Offset: 0x00003FD0
		// (set) Token: 0x060003A3 RID: 931 RVA: 0x00005DC4 File Offset: 0x00003FC4
		public Guid TermId
		{
			get
			{
				return this._termid;
			}
			set
			{
				this._termid = value;
			}
		}

		// Token: 0x040001B9 RID: 441
		private Guid _id;

		// Token: 0x040001BA RID: 442
		private int _columnid;

		// Token: 0x040001BB RID: 443
		private string _columnpath;

		// Token: 0x040001BC RID: 444
		private Guid _typeid;

		// Token: 0x040001BD RID: 445
		private Guid _studentid;

		// Token: 0x040001BE RID: 446
		private Guid _createuserid;

		// Token: 0x040001BF RID: 447
		private DateTime _createtime;

		// Token: 0x040001C0 RID: 448
		private string _praisedesc;

		// Token: 0x040001C1 RID: 449
		private Guid _classid;

		// Token: 0x040001C2 RID: 450
		private Guid _gradeid;

		// Token: 0x040001C3 RID: 451
		private Guid _termid;
	}
}
