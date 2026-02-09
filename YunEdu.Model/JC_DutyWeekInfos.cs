using System;

namespace YunEdu.Model
{
	// Token: 0x0200001D RID: 29
	[Serializable]
	public class JC_DutyWeekInfos
	{
		// Token: 0x17000182 RID: 386
		// (get) Token: 0x06000320 RID: 800 RVA: 0x00003ADA File Offset: 0x00002ADA
		// (set) Token: 0x0600031F RID: 799 RVA: 0x00003AD1 File Offset: 0x00002AD1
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

		// Token: 0x17000183 RID: 387
		// (get) Token: 0x06000322 RID: 802 RVA: 0x00003AEB File Offset: 0x00002AEB
		// (set) Token: 0x06000321 RID: 801 RVA: 0x00003AE2 File Offset: 0x00002AE2
		public int? SchoolColumnID
		{
			get
			{
				return this._schoolcolumnid;
			}
			set
			{
				this._schoolcolumnid = value;
			}
		}

		// Token: 0x17000184 RID: 388
		// (get) Token: 0x06000324 RID: 804 RVA: 0x00003AFC File Offset: 0x00002AFC
		// (set) Token: 0x06000323 RID: 803 RVA: 0x00003AF3 File Offset: 0x00002AF3
		public string SchoolColumnPath
		{
			get
			{
				return this._schoolcolumnpath;
			}
			set
			{
				this._schoolcolumnpath = value;
			}
		}

		// Token: 0x17000185 RID: 389
		// (get) Token: 0x06000326 RID: 806 RVA: 0x00003B0D File Offset: 0x00002B0D
		// (set) Token: 0x06000325 RID: 805 RVA: 0x00003B04 File Offset: 0x00002B04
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

		// Token: 0x17000186 RID: 390
		// (get) Token: 0x06000328 RID: 808 RVA: 0x00003B1E File Offset: 0x00002B1E
		// (set) Token: 0x06000327 RID: 807 RVA: 0x00003B15 File Offset: 0x00002B15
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

		// Token: 0x17000187 RID: 391
		// (get) Token: 0x0600032A RID: 810 RVA: 0x00003B2F File Offset: 0x00002B2F
		// (set) Token: 0x06000329 RID: 809 RVA: 0x00003B26 File Offset: 0x00002B26
		public DateTime? WeekBeginDate
		{
			get
			{
				return this._weekbegindate;
			}
			set
			{
				this._weekbegindate = value;
			}
		}

		// Token: 0x17000188 RID: 392
		// (get) Token: 0x0600032C RID: 812 RVA: 0x00003B40 File Offset: 0x00002B40
		// (set) Token: 0x0600032B RID: 811 RVA: 0x00003B37 File Offset: 0x00002B37
		public DateTime? WeekEndDate
		{
			get
			{
				return this._weekenddate;
			}
			set
			{
				this._weekenddate = value;
			}
		}

		// Token: 0x17000189 RID: 393
		// (get) Token: 0x0600032E RID: 814 RVA: 0x00003B51 File Offset: 0x00002B51
		// (set) Token: 0x0600032D RID: 813 RVA: 0x00003B48 File Offset: 0x00002B48
		public string TeacherNos
		{
			get
			{
				return this._teachernos;
			}
			set
			{
				this._teachernos = value;
			}
		}

		// Token: 0x1700018A RID: 394
		// (get) Token: 0x06000330 RID: 816 RVA: 0x00003B62 File Offset: 0x00002B62
		// (set) Token: 0x0600032F RID: 815 RVA: 0x00003B59 File Offset: 0x00002B59
		public string TNames
		{
			get
			{
				return this._tnames;
			}
			set
			{
				this._tnames = value;
			}
		}

		// Token: 0x1700018B RID: 395
		// (get) Token: 0x06000332 RID: 818 RVA: 0x00003B73 File Offset: 0x00002B73
		// (set) Token: 0x06000331 RID: 817 RVA: 0x00003B6A File Offset: 0x00002B6A
		public DateTime? LastEditDate
		{
			get
			{
				return this._lasteditdate;
			}
			set
			{
				this._lasteditdate = value;
			}
		}

		// Token: 0x1700018C RID: 396
		// (get) Token: 0x06000334 RID: 820 RVA: 0x00003B84 File Offset: 0x00002B84
		// (set) Token: 0x06000333 RID: 819 RVA: 0x00003B7B File Offset: 0x00002B7B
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

		// Token: 0x04000185 RID: 389
		private Guid _id;

		// Token: 0x04000186 RID: 390
		private int? _schoolcolumnid;

		// Token: 0x04000187 RID: 391
		private string _schoolcolumnpath;

		// Token: 0x04000188 RID: 392
		private Guid _termid;

		// Token: 0x04000189 RID: 393
		private int? _week;

		// Token: 0x0400018A RID: 394
		private DateTime? _weekbegindate;

		// Token: 0x0400018B RID: 395
		private DateTime? _weekenddate;

		// Token: 0x0400018C RID: 396
		private string _teachernos;

		// Token: 0x0400018D RID: 397
		private string _tnames;

		// Token: 0x0400018E RID: 398
		private DateTime? _lasteditdate;

		// Token: 0x0400018F RID: 399
		private Guid _lasteditby;

		// Token: 0x04000190 RID: 400
		public string SchoolYear;
	}
}
