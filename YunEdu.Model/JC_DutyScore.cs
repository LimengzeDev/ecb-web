using System;

namespace YunEdu.Model
{
	// Token: 0x0200001C RID: 28
	[Serializable]
	public class JC_DutyScore
	{
		// Token: 0x17000178 RID: 376
		// (get) Token: 0x0600030B RID: 779 RVA: 0x00003A28 File Offset: 0x00002A28
		// (set) Token: 0x0600030A RID: 778 RVA: 0x00003A1F File Offset: 0x00002A1F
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

		// Token: 0x17000179 RID: 377
		// (get) Token: 0x0600030D RID: 781 RVA: 0x00003A39 File Offset: 0x00002A39
		// (set) Token: 0x0600030C RID: 780 RVA: 0x00003A30 File Offset: 0x00002A30
		public Guid DutyId
		{
			get
			{
				return this._dutyid;
			}
			set
			{
				this._dutyid = value;
			}
		}

		// Token: 0x1700017A RID: 378
		// (get) Token: 0x0600030F RID: 783 RVA: 0x00003A4A File Offset: 0x00002A4A
		// (set) Token: 0x0600030E RID: 782 RVA: 0x00003A41 File Offset: 0x00002A41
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

		// Token: 0x1700017B RID: 379
		// (get) Token: 0x06000311 RID: 785 RVA: 0x00003A5B File Offset: 0x00002A5B
		// (set) Token: 0x06000310 RID: 784 RVA: 0x00003A52 File Offset: 0x00002A52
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

		// Token: 0x1700017C RID: 380
		// (get) Token: 0x06000313 RID: 787 RVA: 0x00003A6C File Offset: 0x00002A6C
		// (set) Token: 0x06000312 RID: 786 RVA: 0x00003A63 File Offset: 0x00002A63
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

		// Token: 0x1700017D RID: 381
		// (get) Token: 0x06000315 RID: 789 RVA: 0x00003A7D File Offset: 0x00002A7D
		// (set) Token: 0x06000314 RID: 788 RVA: 0x00003A74 File Offset: 0x00002A74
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

		// Token: 0x1700017E RID: 382
		// (get) Token: 0x06000317 RID: 791 RVA: 0x00003A8E File Offset: 0x00002A8E
		// (set) Token: 0x06000316 RID: 790 RVA: 0x00003A85 File Offset: 0x00002A85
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

		// Token: 0x1700017F RID: 383
		// (get) Token: 0x06000319 RID: 793 RVA: 0x00003A9F File Offset: 0x00002A9F
		// (set) Token: 0x06000318 RID: 792 RVA: 0x00003A96 File Offset: 0x00002A96
		public int? Score
		{
			get
			{
				return this._score;
			}
			set
			{
				this._score = value;
			}
		}

		// Token: 0x17000180 RID: 384
		// (get) Token: 0x0600031B RID: 795 RVA: 0x00003AB0 File Offset: 0x00002AB0
		// (set) Token: 0x0600031A RID: 794 RVA: 0x00003AA7 File Offset: 0x00002AA7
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

		// Token: 0x17000181 RID: 385
		// (get) Token: 0x0600031D RID: 797 RVA: 0x00003AC1 File Offset: 0x00002AC1
		// (set) Token: 0x0600031C RID: 796 RVA: 0x00003AB8 File Offset: 0x00002AB8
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

		// Token: 0x0400017A RID: 378
		private Guid _id;

		// Token: 0x0400017B RID: 379
		private Guid _dutyid;

		// Token: 0x0400017C RID: 380
		private int? _schoolcolumnid;

		// Token: 0x0400017D RID: 381
		private string _schoolcolumnpath;

		// Token: 0x0400017E RID: 382
		private Guid _termid;

		// Token: 0x0400017F RID: 383
		private Guid _gradeid;

		// Token: 0x04000180 RID: 384
		private Guid _classid;

		// Token: 0x04000181 RID: 385
		private int? _score;

		// Token: 0x04000182 RID: 386
		private DateTime? _lasteditdate;

		// Token: 0x04000183 RID: 387
		private Guid _lasteditby;

		// Token: 0x04000184 RID: 388
		public string SchoolYear;
	}
}
