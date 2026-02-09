using System;

namespace YunEdu.Model
{
	// Token: 0x02000060 RID: 96
	[Serializable]
	public class PKC_Tests
	{
		// Token: 0x1700052A RID: 1322
		// (get) Token: 0x06000AB3 RID: 2739 RVA: 0x00007B3A File Offset: 0x00006B3A
		// (set) Token: 0x06000AB2 RID: 2738 RVA: 0x00007B31 File Offset: 0x00006B31
		public Guid TestId
		{
			get
			{
				return this._testid;
			}
			set
			{
				this._testid = value;
			}
		}

		// Token: 0x1700052B RID: 1323
		// (get) Token: 0x06000AB5 RID: 2741 RVA: 0x00007B4B File Offset: 0x00006B4B
		// (set) Token: 0x06000AB4 RID: 2740 RVA: 0x00007B42 File Offset: 0x00006B42
		public string TestTitle
		{
			get
			{
				return this._testtitle;
			}
			set
			{
				this._testtitle = value;
			}
		}

		// Token: 0x1700052C RID: 1324
		// (get) Token: 0x06000AB7 RID: 2743 RVA: 0x00007B5C File Offset: 0x00006B5C
		// (set) Token: 0x06000AB6 RID: 2742 RVA: 0x00007B53 File Offset: 0x00006B53
		public DateTime? TestAddDate
		{
			get
			{
				return this._testadddate;
			}
			set
			{
				this._testadddate = value;
			}
		}

		// Token: 0x1700052D RID: 1325
		// (get) Token: 0x06000AB9 RID: 2745 RVA: 0x00007B6D File Offset: 0x00006B6D
		// (set) Token: 0x06000AB8 RID: 2744 RVA: 0x00007B64 File Offset: 0x00006B64
		public bool IsEnabled
		{
			get
			{
				return this._isenabled;
			}
			set
			{
				this._isenabled = value;
			}
		}

		// Token: 0x1700052E RID: 1326
		// (get) Token: 0x06000ABB RID: 2747 RVA: 0x00007B7E File Offset: 0x00006B7E
		// (set) Token: 0x06000ABA RID: 2746 RVA: 0x00007B75 File Offset: 0x00006B75
		public bool IsStart
		{
			get
			{
				return this._isstart;
			}
			set
			{
				this._isstart = value;
			}
		}

		// Token: 0x1700052F RID: 1327
		// (get) Token: 0x06000ABD RID: 2749 RVA: 0x00007B8F File Offset: 0x00006B8F
		// (set) Token: 0x06000ABC RID: 2748 RVA: 0x00007B86 File Offset: 0x00006B86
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

		// Token: 0x17000530 RID: 1328
		// (get) Token: 0x06000ABF RID: 2751 RVA: 0x00007BA0 File Offset: 0x00006BA0
		// (set) Token: 0x06000ABE RID: 2750 RVA: 0x00007B97 File Offset: 0x00006B97
		public DateTime? TestStartDate
		{
			get
			{
				return this._teststartdate;
			}
			set
			{
				this._teststartdate = value;
			}
		}

		// Token: 0x17000531 RID: 1329
		// (get) Token: 0x06000AC1 RID: 2753 RVA: 0x00007BB1 File Offset: 0x00006BB1
		// (set) Token: 0x06000AC0 RID: 2752 RVA: 0x00007BA8 File Offset: 0x00006BA8
		public DateTime? TestEndDate
		{
			get
			{
				return this._testenddate;
			}
			set
			{
				this._testenddate = value;
			}
		}

		// Token: 0x17000532 RID: 1330
		// (get) Token: 0x06000AC3 RID: 2755 RVA: 0x00007BC2 File Offset: 0x00006BC2
		// (set) Token: 0x06000AC2 RID: 2754 RVA: 0x00007BB9 File Offset: 0x00006BB9
		public string TestInstruction
		{
			get
			{
				return this._testinstruction;
			}
			set
			{
				this._testinstruction = value;
			}
		}

		// Token: 0x17000533 RID: 1331
		// (get) Token: 0x06000AC5 RID: 2757 RVA: 0x00007BD3 File Offset: 0x00006BD3
		// (set) Token: 0x06000AC4 RID: 2756 RVA: 0x00007BCA File Offset: 0x00006BCA
		public bool IsOlnyIp
		{
			get
			{
				return this._isolnyip;
			}
			set
			{
				this._isolnyip = value;
			}
		}

		// Token: 0x17000534 RID: 1332
		// (get) Token: 0x06000AC7 RID: 2759 RVA: 0x00007BE4 File Offset: 0x00006BE4
		// (set) Token: 0x06000AC6 RID: 2758 RVA: 0x00007BDB File Offset: 0x00006BDB
		public bool IsShowFen
		{
			get
			{
				return this._isshowfen;
			}
			set
			{
				this._isshowfen = value;
			}
		}

		// Token: 0x17000535 RID: 1333
		// (get) Token: 0x06000AC9 RID: 2761 RVA: 0x00007BF5 File Offset: 0x00006BF5
		// (set) Token: 0x06000AC8 RID: 2760 RVA: 0x00007BEC File Offset: 0x00006BEC
		public bool IsJiShi
		{
			get
			{
				return this._isjishi;
			}
			set
			{
				this._isjishi = value;
			}
		}

		// Token: 0x17000536 RID: 1334
		// (get) Token: 0x06000ACB RID: 2763 RVA: 0x00007C06 File Offset: 0x00006C06
		// (set) Token: 0x06000ACA RID: 2762 RVA: 0x00007BFD File Offset: 0x00006BFD
		public int? DisplayStyle
		{
			get
			{
				return this._displaystyle;
			}
			set
			{
				this._displaystyle = value;
			}
		}

		// Token: 0x17000537 RID: 1335
		// (get) Token: 0x06000ACD RID: 2765 RVA: 0x00007C17 File Offset: 0x00006C17
		// (set) Token: 0x06000ACC RID: 2764 RVA: 0x00007C0E File Offset: 0x00006C0E
		public int? CourseId
		{
			get
			{
				return this._courseid;
			}
			set
			{
				this._courseid = value;
			}
		}

		// Token: 0x17000538 RID: 1336
		// (get) Token: 0x06000ACF RID: 2767 RVA: 0x00007C28 File Offset: 0x00006C28
		// (set) Token: 0x06000ACE RID: 2766 RVA: 0x00007C1F File Offset: 0x00006C1F
		public int? QualificationId
		{
			get
			{
				return this._qualificationid;
			}
			set
			{
				this._qualificationid = value;
			}
		}

		// Token: 0x17000539 RID: 1337
		// (get) Token: 0x06000AD1 RID: 2769 RVA: 0x00007C39 File Offset: 0x00006C39
		// (set) Token: 0x06000AD0 RID: 2768 RVA: 0x00007C30 File Offset: 0x00006C30
		public bool IsCrack
		{
			get
			{
				return this._iscrack;
			}
			set
			{
				this._iscrack = value;
			}
		}

		// Token: 0x1700053A RID: 1338
		// (get) Token: 0x06000AD3 RID: 2771 RVA: 0x00007C4A File Offset: 0x00006C4A
		// (set) Token: 0x06000AD2 RID: 2770 RVA: 0x00007C41 File Offset: 0x00006C41
		public DateTime? CrackTime
		{
			get
			{
				return this._cracktime;
			}
			set
			{
				this._cracktime = value;
			}
		}

		// Token: 0x1700053B RID: 1339
		// (get) Token: 0x06000AD5 RID: 2773 RVA: 0x00007C5B File Offset: 0x00006C5B
		// (set) Token: 0x06000AD4 RID: 2772 RVA: 0x00007C52 File Offset: 0x00006C52
		public Guid OnceTestId
		{
			get
			{
				return this._oncetestid;
			}
			set
			{
				this._oncetestid = value;
			}
		}

		// Token: 0x1700053C RID: 1340
		// (get) Token: 0x06000AD7 RID: 2775 RVA: 0x00007C6C File Offset: 0x00006C6C
		// (set) Token: 0x06000AD6 RID: 2774 RVA: 0x00007C63 File Offset: 0x00006C63
		public int? ColumnId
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

		// Token: 0x1700053D RID: 1341
		// (get) Token: 0x06000AD9 RID: 2777 RVA: 0x00007C7D File Offset: 0x00006C7D
		// (set) Token: 0x06000AD8 RID: 2776 RVA: 0x00007C74 File Offset: 0x00006C74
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

		// Token: 0x1700053E RID: 1342
		// (get) Token: 0x06000ADB RID: 2779 RVA: 0x00007C8E File Offset: 0x00006C8E
		// (set) Token: 0x06000ADA RID: 2778 RVA: 0x00007C85 File Offset: 0x00006C85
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

		// Token: 0x1700053F RID: 1343
		// (get) Token: 0x06000ADD RID: 2781 RVA: 0x00007C9F File Offset: 0x00006C9F
		// (set) Token: 0x06000ADC RID: 2780 RVA: 0x00007C96 File Offset: 0x00006C96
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

		// Token: 0x17000540 RID: 1344
		// (get) Token: 0x06000ADF RID: 2783 RVA: 0x00007CB0 File Offset: 0x00006CB0
		// (set) Token: 0x06000ADE RID: 2782 RVA: 0x00007CA7 File Offset: 0x00006CA7
		public Guid BaomingId
		{
			get
			{
				return this._baomingid;
			}
			set
			{
				this._baomingid = value;
			}
		}

		// Token: 0x17000541 RID: 1345
		// (get) Token: 0x06000AE1 RID: 2785 RVA: 0x00007CC1 File Offset: 0x00006CC1
		// (set) Token: 0x06000AE0 RID: 2784 RVA: 0x00007CB8 File Offset: 0x00006CB8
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

		// Token: 0x17000542 RID: 1346
		// (get) Token: 0x06000AE3 RID: 2787 RVA: 0x00007CD2 File Offset: 0x00006CD2
		// (set) Token: 0x06000AE2 RID: 2786 RVA: 0x00007CC9 File Offset: 0x00006CC9
		public string PropertyCode
		{
			get
			{
				return this._propertycode;
			}
			set
			{
				this._propertycode = value;
			}
		}

		// Token: 0x17000543 RID: 1347
		// (get) Token: 0x06000AE5 RID: 2789 RVA: 0x00007CE3 File Offset: 0x00006CE3
		// (set) Token: 0x06000AE4 RID: 2788 RVA: 0x00007CDA File Offset: 0x00006CDA
		public int? InvigilatorNum
		{
			get
			{
				return this._invigilatornum;
			}
			set
			{
				this._invigilatornum = value;
			}
		}

		// Token: 0x17000544 RID: 1348
		// (get) Token: 0x06000AE7 RID: 2791 RVA: 0x00007CF4 File Offset: 0x00006CF4
		// (set) Token: 0x06000AE6 RID: 2790 RVA: 0x00007CEB File Offset: 0x00006CEB
		public string TestSubjectCode
		{
			get
			{
				return this._testsubjectcode;
			}
			set
			{
				this._testsubjectcode = value;
			}
		}

		// Token: 0x17000545 RID: 1349
		// (get) Token: 0x06000AE9 RID: 2793 RVA: 0x00007D05 File Offset: 0x00006D05
		// (set) Token: 0x06000AE8 RID: 2792 RVA: 0x00007CFC File Offset: 0x00006CFC
		public string TypeCode
		{
			get
			{
				return this._typecode;
			}
			set
			{
				this._typecode = value;
			}
		}

		// Token: 0x17000546 RID: 1350
		// (get) Token: 0x06000AEB RID: 2795 RVA: 0x00007D16 File Offset: 0x00006D16
		// (set) Token: 0x06000AEA RID: 2794 RVA: 0x00007D0D File Offset: 0x00006D0D
		public bool IsJoinEnrollment
		{
			get
			{
				return this._isjoinenrollment;
			}
			set
			{
				this._isjoinenrollment = value;
			}
		}

		// Token: 0x17000547 RID: 1351
		// (get) Token: 0x06000AED RID: 2797 RVA: 0x00007D27 File Offset: 0x00006D27
		// (set) Token: 0x06000AEC RID: 2796 RVA: 0x00007D1E File Offset: 0x00006D1E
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

		// Token: 0x0400053D RID: 1341
		private Guid _testid;

		// Token: 0x0400053E RID: 1342
		private string _testtitle;

		// Token: 0x0400053F RID: 1343
		private DateTime? _testadddate;

		// Token: 0x04000540 RID: 1344
		private bool _isenabled;

		// Token: 0x04000541 RID: 1345
		private bool _isstart;

		// Token: 0x04000542 RID: 1346
		private Guid _userid;

		// Token: 0x04000543 RID: 1347
		private DateTime? _teststartdate;

		// Token: 0x04000544 RID: 1348
		private DateTime? _testenddate;

		// Token: 0x04000545 RID: 1349
		private string _testinstruction;

		// Token: 0x04000546 RID: 1350
		private bool _isolnyip;

		// Token: 0x04000547 RID: 1351
		private bool _isshowfen;

		// Token: 0x04000548 RID: 1352
		private bool _isjishi;

		// Token: 0x04000549 RID: 1353
		private int? _displaystyle;

		// Token: 0x0400054A RID: 1354
		private int? _courseid;

		// Token: 0x0400054B RID: 1355
		private int? _qualificationid;

		// Token: 0x0400054C RID: 1356
		private bool _iscrack;

		// Token: 0x0400054D RID: 1357
		private DateTime? _cracktime;

		// Token: 0x0400054E RID: 1358
		private Guid _oncetestid;

		// Token: 0x0400054F RID: 1359
		private int? _columnid;

		// Token: 0x04000550 RID: 1360
		private string _columnpath;

		// Token: 0x04000551 RID: 1361
		private Guid _classid;

		// Token: 0x04000552 RID: 1362
		private Guid _gradeid;

		// Token: 0x04000553 RID: 1363
		private Guid _baomingid;

		// Token: 0x04000554 RID: 1364
		private Guid _termid;

		// Token: 0x04000555 RID: 1365
		private string _propertycode;

		// Token: 0x04000556 RID: 1366
		private int? _invigilatornum;

		// Token: 0x04000557 RID: 1367
		private string _testsubjectcode;

		// Token: 0x04000558 RID: 1368
		private string _typecode;

		// Token: 0x04000559 RID: 1369
		private bool _isjoinenrollment;

		// Token: 0x0400055A RID: 1370
		private string _schoolyear;
	}
}
