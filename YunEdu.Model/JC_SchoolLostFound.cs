using System;

namespace YunEdu.Model
{
	// Token: 0x02000032 RID: 50
	[Serializable]
	public class JC_SchoolLostFound
	{
		// Token: 0x17000287 RID: 647
		// (get) Token: 0x0600053F RID: 1343 RVA: 0x00004CD7 File Offset: 0x00003CD7
		// (set) Token: 0x0600053E RID: 1342 RVA: 0x00004CCE File Offset: 0x00003CCE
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

		// Token: 0x17000288 RID: 648
		// (get) Token: 0x06000541 RID: 1345 RVA: 0x00004CE8 File Offset: 0x00003CE8
		// (set) Token: 0x06000540 RID: 1344 RVA: 0x00004CDF File Offset: 0x00003CDF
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

		// Token: 0x17000289 RID: 649
		// (get) Token: 0x06000543 RID: 1347 RVA: 0x00004CF9 File Offset: 0x00003CF9
		// (set) Token: 0x06000542 RID: 1346 RVA: 0x00004CF0 File Offset: 0x00003CF0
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

		// Token: 0x1700028A RID: 650
		// (get) Token: 0x06000545 RID: 1349 RVA: 0x00004D0A File Offset: 0x00003D0A
		// (set) Token: 0x06000544 RID: 1348 RVA: 0x00004D01 File Offset: 0x00003D01
		public string LostName
		{
			get
			{
				return this._lostname;
			}
			set
			{
				this._lostname = value;
			}
		}

		// Token: 0x1700028B RID: 651
		// (get) Token: 0x06000547 RID: 1351 RVA: 0x00004D1B File Offset: 0x00003D1B
		// (set) Token: 0x06000546 RID: 1350 RVA: 0x00004D12 File Offset: 0x00003D12
		public string LostDesc
		{
			get
			{
				return this._lostdesc;
			}
			set
			{
				this._lostdesc = value;
			}
		}

		// Token: 0x1700028C RID: 652
		// (get) Token: 0x06000549 RID: 1353 RVA: 0x00004D2C File Offset: 0x00003D2C
		// (set) Token: 0x06000548 RID: 1352 RVA: 0x00004D23 File Offset: 0x00003D23
		public string Finder
		{
			get
			{
				return this._finder;
			}
			set
			{
				this._finder = value;
			}
		}

		// Token: 0x1700028D RID: 653
		// (get) Token: 0x0600054B RID: 1355 RVA: 0x00004D3D File Offset: 0x00003D3D
		// (set) Token: 0x0600054A RID: 1354 RVA: 0x00004D34 File Offset: 0x00003D34
		public string FinderContacts
		{
			get
			{
				return this._findercontacts;
			}
			set
			{
				this._findercontacts = value;
			}
		}

		// Token: 0x1700028E RID: 654
		// (get) Token: 0x0600054D RID: 1357 RVA: 0x00004D4E File Offset: 0x00003D4E
		// (set) Token: 0x0600054C RID: 1356 RVA: 0x00004D45 File Offset: 0x00003D45
		public DateTime? PickDate
		{
			get
			{
				return this._pickdate;
			}
			set
			{
				this._pickdate = value;
			}
		}

		// Token: 0x1700028F RID: 655
		// (get) Token: 0x0600054F RID: 1359 RVA: 0x00004D5F File Offset: 0x00003D5F
		// (set) Token: 0x0600054E RID: 1358 RVA: 0x00004D56 File Offset: 0x00003D56
		public string PickPlace
		{
			get
			{
				return this._pickplace;
			}
			set
			{
				this._pickplace = value;
			}
		}

		// Token: 0x17000290 RID: 656
		// (get) Token: 0x06000551 RID: 1361 RVA: 0x00004D70 File Offset: 0x00003D70
		// (set) Token: 0x06000550 RID: 1360 RVA: 0x00004D67 File Offset: 0x00003D67
		public int? FoundStatus
		{
			get
			{
				return this._foundstatus;
			}
			set
			{
				this._foundstatus = value;
			}
		}

		// Token: 0x17000291 RID: 657
		// (get) Token: 0x06000553 RID: 1363 RVA: 0x00004D81 File Offset: 0x00003D81
		// (set) Token: 0x06000552 RID: 1362 RVA: 0x00004D78 File Offset: 0x00003D78
		public DateTime? ReceiveDate
		{
			get
			{
				return this._receivedate;
			}
			set
			{
				this._receivedate = value;
			}
		}

		// Token: 0x17000292 RID: 658
		// (get) Token: 0x06000555 RID: 1365 RVA: 0x00004D92 File Offset: 0x00003D92
		// (set) Token: 0x06000554 RID: 1364 RVA: 0x00004D89 File Offset: 0x00003D89
		public string Loser
		{
			get
			{
				return this._loser;
			}
			set
			{
				this._loser = value;
			}
		}

		// Token: 0x17000293 RID: 659
		// (get) Token: 0x06000557 RID: 1367 RVA: 0x00004DA3 File Offset: 0x00003DA3
		// (set) Token: 0x06000556 RID: 1366 RVA: 0x00004D9A File Offset: 0x00003D9A
		public string LoserContacts
		{
			get
			{
				return this._losercontacts;
			}
			set
			{
				this._losercontacts = value;
			}
		}

		// Token: 0x17000294 RID: 660
		// (get) Token: 0x06000559 RID: 1369 RVA: 0x00004DB4 File Offset: 0x00003DB4
		// (set) Token: 0x06000558 RID: 1368 RVA: 0x00004DAB File Offset: 0x00003DAB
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

		// Token: 0x17000295 RID: 661
		// (get) Token: 0x0600055B RID: 1371 RVA: 0x00004DC5 File Offset: 0x00003DC5
		// (set) Token: 0x0600055A RID: 1370 RVA: 0x00004DBC File Offset: 0x00003DBC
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

		// Token: 0x0400028F RID: 655
		private Guid _id;

		// Token: 0x04000290 RID: 656
		private int? _schoolcolumnid;

		// Token: 0x04000291 RID: 657
		private string _schoolcolumnpath;

		// Token: 0x04000292 RID: 658
		private string _lostname;

		// Token: 0x04000293 RID: 659
		private string _lostdesc;

		// Token: 0x04000294 RID: 660
		private string _finder;

		// Token: 0x04000295 RID: 661
		private string _findercontacts;

		// Token: 0x04000296 RID: 662
		private DateTime? _pickdate;

		// Token: 0x04000297 RID: 663
		private string _pickplace;

		// Token: 0x04000298 RID: 664
		private int? _foundstatus;

		// Token: 0x04000299 RID: 665
		private DateTime? _receivedate;

		// Token: 0x0400029A RID: 666
		private string _loser;

		// Token: 0x0400029B RID: 667
		private string _losercontacts;

		// Token: 0x0400029C RID: 668
		private DateTime? _lasteditdate;

		// Token: 0x0400029D RID: 669
		private Guid _lasteditby;

		// Token: 0x0400029E RID: 670
		public string SchoolYear;

		// Token: 0x0400029F RID: 671
		public Guid TermID;
	}
}
