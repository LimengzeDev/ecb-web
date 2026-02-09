using System;

namespace ECB.PC.Model
{
	// Token: 0x02000021 RID: 33
	[Serializable]
	public class ecb_New_Duty
	{
		// Token: 0x1700013A RID: 314
		// (get) Token: 0x06000294 RID: 660 RVA: 0x00004BAC File Offset: 0x00002DAC
		// (set) Token: 0x06000293 RID: 659 RVA: 0x00004BA0 File Offset: 0x00002DA0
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

		// Token: 0x1700013B RID: 315
		// (get) Token: 0x06000296 RID: 662 RVA: 0x00004BD0 File Offset: 0x00002DD0
		// (set) Token: 0x06000295 RID: 661 RVA: 0x00004BC4 File Offset: 0x00002DC4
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

		// Token: 0x1700013C RID: 316
		// (get) Token: 0x06000298 RID: 664 RVA: 0x00004BF4 File Offset: 0x00002DF4
		// (set) Token: 0x06000297 RID: 663 RVA: 0x00004BE8 File Offset: 0x00002DE8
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

		// Token: 0x1700013D RID: 317
		// (get) Token: 0x0600029A RID: 666 RVA: 0x00004C18 File Offset: 0x00002E18
		// (set) Token: 0x06000299 RID: 665 RVA: 0x00004C0C File Offset: 0x00002E0C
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

		// Token: 0x1700013E RID: 318
		// (get) Token: 0x0600029C RID: 668 RVA: 0x00004C3C File Offset: 0x00002E3C
		// (set) Token: 0x0600029B RID: 667 RVA: 0x00004C30 File Offset: 0x00002E30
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

		// Token: 0x1700013F RID: 319
		// (get) Token: 0x0600029E RID: 670 RVA: 0x00004C60 File Offset: 0x00002E60
		// (set) Token: 0x0600029D RID: 669 RVA: 0x00004C54 File Offset: 0x00002E54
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

		// Token: 0x17000140 RID: 320
		// (get) Token: 0x060002A0 RID: 672 RVA: 0x00004C84 File Offset: 0x00002E84
		// (set) Token: 0x0600029F RID: 671 RVA: 0x00004C78 File Offset: 0x00002E78
		public int StudentStatus
		{
			get
			{
				return this._studentstatus;
			}
			set
			{
				this._studentstatus = value;
			}
		}

		// Token: 0x17000141 RID: 321
		// (get) Token: 0x060002A2 RID: 674 RVA: 0x00004CA8 File Offset: 0x00002EA8
		// (set) Token: 0x060002A1 RID: 673 RVA: 0x00004C9C File Offset: 0x00002E9C
		public string StudentRemarks
		{
			get
			{
				return this._studentremarks;
			}
			set
			{
				this._studentremarks = value;
			}
		}

		// Token: 0x17000142 RID: 322
		// (get) Token: 0x060002A4 RID: 676 RVA: 0x00004CCC File Offset: 0x00002ECC
		// (set) Token: 0x060002A3 RID: 675 RVA: 0x00004CC0 File Offset: 0x00002EC0
		public string DutyDate
		{
			get
			{
				return this._dutydate;
			}
			set
			{
				this._dutydate = value;
			}
		}

		// Token: 0x17000143 RID: 323
		// (get) Token: 0x060002A6 RID: 678 RVA: 0x00004CF0 File Offset: 0x00002EF0
		// (set) Token: 0x060002A5 RID: 677 RVA: 0x00004CE4 File Offset: 0x00002EE4
		public Guid Arrange
		{
			get
			{
				return this._arrange;
			}
			set
			{
				this._arrange = value;
			}
		}

		// Token: 0x17000144 RID: 324
		// (get) Token: 0x060002A8 RID: 680 RVA: 0x00004D14 File Offset: 0x00002F14
		// (set) Token: 0x060002A7 RID: 679 RVA: 0x00004D08 File Offset: 0x00002F08
		public DateTime ArrangeTime
		{
			get
			{
				return this._arrangetime;
			}
			set
			{
				this._arrangetime = value;
			}
		}

		// Token: 0x04000140 RID: 320
		private Guid _id;

		// Token: 0x04000141 RID: 321
		private int _columnid;

		// Token: 0x04000142 RID: 322
		private string _columnpath;

		// Token: 0x04000143 RID: 323
		private Guid _gradeid;

		// Token: 0x04000144 RID: 324
		private Guid _classid;

		// Token: 0x04000145 RID: 325
		private Guid _studentid;

		// Token: 0x04000146 RID: 326
		private int _studentstatus;

		// Token: 0x04000147 RID: 327
		private string _studentremarks;

		// Token: 0x04000148 RID: 328
		private string _dutydate;

		// Token: 0x04000149 RID: 329
		private Guid _arrange;

		// Token: 0x0400014A RID: 330
		private DateTime _arrangetime;
	}
}
