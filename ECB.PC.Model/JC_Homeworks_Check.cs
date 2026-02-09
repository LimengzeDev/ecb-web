using System;

namespace ECB.PC.Model
{
	// Token: 0x02000044 RID: 68
	[Serializable]
	public class JC_Homeworks_Check
	{
		// Token: 0x17000278 RID: 632
		// (get) Token: 0x06000533 RID: 1331 RVA: 0x00007840 File Offset: 0x00005A40
		// (set) Token: 0x06000532 RID: 1330 RVA: 0x00007834 File Offset: 0x00005A34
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

		// Token: 0x17000279 RID: 633
		// (get) Token: 0x06000535 RID: 1333 RVA: 0x00007864 File Offset: 0x00005A64
		// (set) Token: 0x06000534 RID: 1332 RVA: 0x00007858 File Offset: 0x00005A58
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

		// Token: 0x1700027A RID: 634
		// (get) Token: 0x06000537 RID: 1335 RVA: 0x00007888 File Offset: 0x00005A88
		// (set) Token: 0x06000536 RID: 1334 RVA: 0x0000787C File Offset: 0x00005A7C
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

		// Token: 0x1700027B RID: 635
		// (get) Token: 0x06000539 RID: 1337 RVA: 0x000078AC File Offset: 0x00005AAC
		// (set) Token: 0x06000538 RID: 1336 RVA: 0x000078A0 File Offset: 0x00005AA0
		public Guid GradeID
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

		// Token: 0x1700027C RID: 636
		// (get) Token: 0x0600053B RID: 1339 RVA: 0x000078D0 File Offset: 0x00005AD0
		// (set) Token: 0x0600053A RID: 1338 RVA: 0x000078C4 File Offset: 0x00005AC4
		public Guid ClassID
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

		// Token: 0x1700027D RID: 637
		// (get) Token: 0x0600053D RID: 1341 RVA: 0x000078F4 File Offset: 0x00005AF4
		// (set) Token: 0x0600053C RID: 1340 RVA: 0x000078E8 File Offset: 0x00005AE8
		public Guid TermID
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

		// Token: 0x1700027E RID: 638
		// (get) Token: 0x0600053F RID: 1343 RVA: 0x00007918 File Offset: 0x00005B18
		// (set) Token: 0x0600053E RID: 1342 RVA: 0x0000790C File Offset: 0x00005B0C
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

		// Token: 0x1700027F RID: 639
		// (get) Token: 0x06000541 RID: 1345 RVA: 0x0000793C File Offset: 0x00005B3C
		// (set) Token: 0x06000540 RID: 1344 RVA: 0x00007930 File Offset: 0x00005B30
		public string Contents
		{
			get
			{
				return this._contents;
			}
			set
			{
				this._contents = value;
			}
		}

		// Token: 0x17000280 RID: 640
		// (get) Token: 0x06000543 RID: 1347 RVA: 0x00007960 File Offset: 0x00005B60
		// (set) Token: 0x06000542 RID: 1346 RVA: 0x00007954 File Offset: 0x00005B54
		public DateTime? NoteDate
		{
			get
			{
				return this._notedate;
			}
			set
			{
				this._notedate = value;
			}
		}

		// Token: 0x17000281 RID: 641
		// (get) Token: 0x06000545 RID: 1349 RVA: 0x00007984 File Offset: 0x00005B84
		// (set) Token: 0x06000544 RID: 1348 RVA: 0x00007978 File Offset: 0x00005B78
		public Guid UserID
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

		// Token: 0x17000282 RID: 642
		// (get) Token: 0x06000547 RID: 1351 RVA: 0x000079A8 File Offset: 0x00005BA8
		// (set) Token: 0x06000546 RID: 1350 RVA: 0x0000799C File Offset: 0x00005B9C
		public DateTime? FinishDate
		{
			get
			{
				return this._finishdate;
			}
			set
			{
				this._finishdate = value;
			}
		}

		// Token: 0x17000283 RID: 643
		// (get) Token: 0x06000549 RID: 1353 RVA: 0x000079CC File Offset: 0x00005BCC
		// (set) Token: 0x06000548 RID: 1352 RVA: 0x000079C0 File Offset: 0x00005BC0
		public string SchoolYear
		{
			get
			{
				return this._schoolyear;
			}
			set
			{
				this._schoolyear = value;
			}
		}

		// Token: 0x17000284 RID: 644
		// (get) Token: 0x0600054B RID: 1355 RVA: 0x000079F0 File Offset: 0x00005BF0
		// (set) Token: 0x0600054A RID: 1354 RVA: 0x000079E4 File Offset: 0x00005BE4
		public string Pictures
		{
			get
			{
				return this._pictures;
			}
			set
			{
				this._pictures = value;
			}
		}

		// Token: 0x17000285 RID: 645
		// (get) Token: 0x0600054D RID: 1357 RVA: 0x00007A14 File Offset: 0x00005C14
		// (set) Token: 0x0600054C RID: 1356 RVA: 0x00007A08 File Offset: 0x00005C08
		public int? IsFinished
		{
			get
			{
				return this._isfinished;
			}
			set
			{
				this._isfinished = value;
			}
		}

		// Token: 0x04000283 RID: 643
		private Guid _id;

		// Token: 0x04000284 RID: 644
		private int? _schoolcolumnid;

		// Token: 0x04000285 RID: 645
		private string _schoolcolumnpath;

		// Token: 0x04000286 RID: 646
		private Guid _gradeid;

		// Token: 0x04000287 RID: 647
		private Guid _classid;

		// Token: 0x04000288 RID: 648
		private Guid _termid;

		// Token: 0x04000289 RID: 649
		private string _subjectcode;

		// Token: 0x0400028A RID: 650
		private string _contents;

		// Token: 0x0400028B RID: 651
		private DateTime? _notedate;

		// Token: 0x0400028C RID: 652
		private Guid _userid;

		// Token: 0x0400028D RID: 653
		private DateTime? _finishdate;

		// Token: 0x0400028E RID: 654
		private string _schoolyear;

		// Token: 0x0400028F RID: 655
		private string _pictures;

		// Token: 0x04000290 RID: 656
		private int? _isfinished;
	}
}
