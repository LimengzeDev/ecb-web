using System;

namespace ECB.PC.Model
{
	// Token: 0x02000047 RID: 71
	[Serializable]
	public class JC_Leaves
	{
		// Token: 0x17000299 RID: 665
		// (get) Token: 0x06000578 RID: 1400 RVA: 0x00007CE4 File Offset: 0x00005EE4
		// (set) Token: 0x06000577 RID: 1399 RVA: 0x00007CD8 File Offset: 0x00005ED8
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

		// Token: 0x1700029A RID: 666
		// (get) Token: 0x0600057A RID: 1402 RVA: 0x00007D08 File Offset: 0x00005F08
		// (set) Token: 0x06000579 RID: 1401 RVA: 0x00007CFC File Offset: 0x00005EFC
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

		// Token: 0x1700029B RID: 667
		// (get) Token: 0x0600057C RID: 1404 RVA: 0x00007D2C File Offset: 0x00005F2C
		// (set) Token: 0x0600057B RID: 1403 RVA: 0x00007D20 File Offset: 0x00005F20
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

		// Token: 0x1700029C RID: 668
		// (get) Token: 0x0600057E RID: 1406 RVA: 0x00007D50 File Offset: 0x00005F50
		// (set) Token: 0x0600057D RID: 1405 RVA: 0x00007D44 File Offset: 0x00005F44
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

		// Token: 0x1700029D RID: 669
		// (get) Token: 0x06000580 RID: 1408 RVA: 0x00007D74 File Offset: 0x00005F74
		// (set) Token: 0x0600057F RID: 1407 RVA: 0x00007D68 File Offset: 0x00005F68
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

		// Token: 0x1700029E RID: 670
		// (get) Token: 0x06000582 RID: 1410 RVA: 0x00007D98 File Offset: 0x00005F98
		// (set) Token: 0x06000581 RID: 1409 RVA: 0x00007D8C File Offset: 0x00005F8C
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

		// Token: 0x1700029F RID: 671
		// (get) Token: 0x06000584 RID: 1412 RVA: 0x00007DBC File Offset: 0x00005FBC
		// (set) Token: 0x06000583 RID: 1411 RVA: 0x00007DB0 File Offset: 0x00005FB0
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

		// Token: 0x170002A0 RID: 672
		// (get) Token: 0x06000586 RID: 1414 RVA: 0x00007DE0 File Offset: 0x00005FE0
		// (set) Token: 0x06000585 RID: 1413 RVA: 0x00007DD4 File Offset: 0x00005FD4
		public string UserTypeCode
		{
			get
			{
				return this._usertypecode;
			}
			set
			{
				this._usertypecode = value;
			}
		}

		// Token: 0x170002A1 RID: 673
		// (get) Token: 0x06000588 RID: 1416 RVA: 0x00007E04 File Offset: 0x00006004
		// (set) Token: 0x06000587 RID: 1415 RVA: 0x00007DF8 File Offset: 0x00005FF8
		public string LeaveTypeCode
		{
			get
			{
				return this._leavetypecode;
			}
			set
			{
				this._leavetypecode = value;
			}
		}

		// Token: 0x170002A2 RID: 674
		// (get) Token: 0x0600058A RID: 1418 RVA: 0x00007E28 File Offset: 0x00006028
		// (set) Token: 0x06000589 RID: 1417 RVA: 0x00007E1C File Offset: 0x0000601C
		public string LeaveReason
		{
			get
			{
				return this._leavereason;
			}
			set
			{
				this._leavereason = value;
			}
		}

		// Token: 0x170002A3 RID: 675
		// (get) Token: 0x0600058C RID: 1420 RVA: 0x00007E4C File Offset: 0x0000604C
		// (set) Token: 0x0600058B RID: 1419 RVA: 0x00007E40 File Offset: 0x00006040
		public DateTime? BeginTime
		{
			get
			{
				return this._begintime;
			}
			set
			{
				this._begintime = value;
			}
		}

		// Token: 0x170002A4 RID: 676
		// (get) Token: 0x0600058E RID: 1422 RVA: 0x00007E70 File Offset: 0x00006070
		// (set) Token: 0x0600058D RID: 1421 RVA: 0x00007E64 File Offset: 0x00006064
		public DateTime? EndTime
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

		// Token: 0x170002A5 RID: 677
		// (get) Token: 0x06000590 RID: 1424 RVA: 0x00007E94 File Offset: 0x00006094
		// (set) Token: 0x0600058F RID: 1423 RVA: 0x00007E88 File Offset: 0x00006088
		public bool IsPass
		{
			get
			{
				return this._ispass;
			}
			set
			{
				this._ispass = value;
			}
		}

		// Token: 0x170002A6 RID: 678
		// (get) Token: 0x06000592 RID: 1426 RVA: 0x00007EB8 File Offset: 0x000060B8
		// (set) Token: 0x06000591 RID: 1425 RVA: 0x00007EAC File Offset: 0x000060AC
		public Guid IsPassBy
		{
			get
			{
				return this._ispassby;
			}
			set
			{
				this._ispassby = value;
			}
		}

		// Token: 0x170002A7 RID: 679
		// (get) Token: 0x06000594 RID: 1428 RVA: 0x00007EDC File Offset: 0x000060DC
		// (set) Token: 0x06000593 RID: 1427 RVA: 0x00007ED0 File Offset: 0x000060D0
		public DateTime? IsPassDate
		{
			get
			{
				return this._ispassdate;
			}
			set
			{
				this._ispassdate = value;
			}
		}

		// Token: 0x170002A8 RID: 680
		// (get) Token: 0x06000596 RID: 1430 RVA: 0x00007F00 File Offset: 0x00006100
		// (set) Token: 0x06000595 RID: 1429 RVA: 0x00007EF4 File Offset: 0x000060F4
		public bool IsSmsNote
		{
			get
			{
				return this._issmsnote;
			}
			set
			{
				this._issmsnote = value;
			}
		}

		// Token: 0x170002A9 RID: 681
		// (get) Token: 0x06000598 RID: 1432 RVA: 0x00007F24 File Offset: 0x00006124
		// (set) Token: 0x06000597 RID: 1431 RVA: 0x00007F18 File Offset: 0x00006118
		public bool IsInnerNote
		{
			get
			{
				return this._isinnernote;
			}
			set
			{
				this._isinnernote = value;
			}
		}

		// Token: 0x170002AA RID: 682
		// (get) Token: 0x0600059A RID: 1434 RVA: 0x00007F48 File Offset: 0x00006148
		// (set) Token: 0x06000599 RID: 1433 RVA: 0x00007F3C File Offset: 0x0000613C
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

		// Token: 0x040002A4 RID: 676
		private Guid _id;

		// Token: 0x040002A5 RID: 677
		private int? _schoolcolumnid;

		// Token: 0x040002A6 RID: 678
		private string _schoolcolumnpath;

		// Token: 0x040002A7 RID: 679
		private Guid _gradeid;

		// Token: 0x040002A8 RID: 680
		private Guid _classid;

		// Token: 0x040002A9 RID: 681
		private Guid _termid;

		// Token: 0x040002AA RID: 682
		private Guid _userid;

		// Token: 0x040002AB RID: 683
		private string _usertypecode;

		// Token: 0x040002AC RID: 684
		private string _leavetypecode;

		// Token: 0x040002AD RID: 685
		private string _leavereason;

		// Token: 0x040002AE RID: 686
		private DateTime? _begintime;

		// Token: 0x040002AF RID: 687
		private DateTime? _endtime;

		// Token: 0x040002B0 RID: 688
		private bool _ispass;

		// Token: 0x040002B1 RID: 689
		private Guid _ispassby;

		// Token: 0x040002B2 RID: 690
		private DateTime? _ispassdate;

		// Token: 0x040002B3 RID: 691
		private bool _issmsnote;

		// Token: 0x040002B4 RID: 692
		private bool _isinnernote;

		// Token: 0x040002B5 RID: 693
		private string _schoolyear;
	}
}
