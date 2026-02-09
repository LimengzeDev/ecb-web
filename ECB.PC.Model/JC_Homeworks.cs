using System;

namespace ECB.PC.Model
{
	// Token: 0x02000043 RID: 67
	[Serializable]
	public class JC_Homeworks
	{
		// Token: 0x1700026A RID: 618
		// (get) Token: 0x06000516 RID: 1302 RVA: 0x00007648 File Offset: 0x00005848
		// (set) Token: 0x06000515 RID: 1301 RVA: 0x0000763E File Offset: 0x0000583E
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

		// Token: 0x1700026B RID: 619
		// (get) Token: 0x06000518 RID: 1304 RVA: 0x0000766C File Offset: 0x0000586C
		// (set) Token: 0x06000517 RID: 1303 RVA: 0x00007660 File Offset: 0x00005860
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

		// Token: 0x1700026C RID: 620
		// (get) Token: 0x0600051A RID: 1306 RVA: 0x00007690 File Offset: 0x00005890
		// (set) Token: 0x06000519 RID: 1305 RVA: 0x00007684 File Offset: 0x00005884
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

		// Token: 0x1700026D RID: 621
		// (get) Token: 0x0600051C RID: 1308 RVA: 0x000076B4 File Offset: 0x000058B4
		// (set) Token: 0x0600051B RID: 1307 RVA: 0x000076A8 File Offset: 0x000058A8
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

		// Token: 0x1700026E RID: 622
		// (get) Token: 0x0600051E RID: 1310 RVA: 0x000076D8 File Offset: 0x000058D8
		// (set) Token: 0x0600051D RID: 1309 RVA: 0x000076CC File Offset: 0x000058CC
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

		// Token: 0x1700026F RID: 623
		// (get) Token: 0x06000520 RID: 1312 RVA: 0x000076FC File Offset: 0x000058FC
		// (set) Token: 0x0600051F RID: 1311 RVA: 0x000076F0 File Offset: 0x000058F0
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

		// Token: 0x17000270 RID: 624
		// (get) Token: 0x06000522 RID: 1314 RVA: 0x00007720 File Offset: 0x00005920
		// (set) Token: 0x06000521 RID: 1313 RVA: 0x00007714 File Offset: 0x00005914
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

		// Token: 0x17000271 RID: 625
		// (get) Token: 0x06000524 RID: 1316 RVA: 0x00007744 File Offset: 0x00005944
		// (set) Token: 0x06000523 RID: 1315 RVA: 0x00007738 File Offset: 0x00005938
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

		// Token: 0x17000272 RID: 626
		// (get) Token: 0x06000526 RID: 1318 RVA: 0x00007768 File Offset: 0x00005968
		// (set) Token: 0x06000525 RID: 1317 RVA: 0x0000775C File Offset: 0x0000595C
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

		// Token: 0x17000273 RID: 627
		// (get) Token: 0x06000528 RID: 1320 RVA: 0x0000778C File Offset: 0x0000598C
		// (set) Token: 0x06000527 RID: 1319 RVA: 0x00007780 File Offset: 0x00005980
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

		// Token: 0x17000274 RID: 628
		// (get) Token: 0x0600052A RID: 1322 RVA: 0x000077B0 File Offset: 0x000059B0
		// (set) Token: 0x06000529 RID: 1321 RVA: 0x000077A4 File Offset: 0x000059A4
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

		// Token: 0x17000275 RID: 629
		// (get) Token: 0x0600052C RID: 1324 RVA: 0x000077D4 File Offset: 0x000059D4
		// (set) Token: 0x0600052B RID: 1323 RVA: 0x000077C8 File Offset: 0x000059C8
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

		// Token: 0x17000276 RID: 630
		// (get) Token: 0x0600052E RID: 1326 RVA: 0x000077F8 File Offset: 0x000059F8
		// (set) Token: 0x0600052D RID: 1325 RVA: 0x000077EC File Offset: 0x000059EC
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

		// Token: 0x17000277 RID: 631
		// (get) Token: 0x06000530 RID: 1328 RVA: 0x0000781C File Offset: 0x00005A1C
		// (set) Token: 0x0600052F RID: 1327 RVA: 0x00007810 File Offset: 0x00005A10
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

		// Token: 0x04000275 RID: 629
		private Guid _id;

		// Token: 0x04000276 RID: 630
		private int? _schoolcolumnid;

		// Token: 0x04000277 RID: 631
		private string _schoolcolumnpath;

		// Token: 0x04000278 RID: 632
		private Guid _gradeid;

		// Token: 0x04000279 RID: 633
		private Guid _classid;

		// Token: 0x0400027A RID: 634
		private Guid _termid;

		// Token: 0x0400027B RID: 635
		private string _subjectcode;

		// Token: 0x0400027C RID: 636
		private string _contents;

		// Token: 0x0400027D RID: 637
		private DateTime? _notedate;

		// Token: 0x0400027E RID: 638
		private Guid _userid;

		// Token: 0x0400027F RID: 639
		private DateTime? _finishdate;

		// Token: 0x04000280 RID: 640
		private string _schoolyear;

		// Token: 0x04000281 RID: 641
		private string _pictures;

		// Token: 0x04000282 RID: 642
		private int? _isfinished;
	}
}
