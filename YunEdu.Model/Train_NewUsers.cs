using System;

namespace YunEdu.Model
{
	// Token: 0x02000071 RID: 113
	[Serializable]
	public class Train_NewUsers
	{
		// Token: 0x1700060B RID: 1547
		// (get) Token: 0x06000C86 RID: 3206 RVA: 0x00008AB3 File Offset: 0x00007AB3
		// (set) Token: 0x06000C85 RID: 3205 RVA: 0x00008AAA File Offset: 0x00007AAA
		public Guid TrainUserID
		{
			get
			{
				return this._trainuserid;
			}
			set
			{
				this._trainuserid = value;
			}
		}

		// Token: 0x1700060C RID: 1548
		// (get) Token: 0x06000C88 RID: 3208 RVA: 0x00008AC4 File Offset: 0x00007AC4
		// (set) Token: 0x06000C87 RID: 3207 RVA: 0x00008ABB File Offset: 0x00007ABB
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

		// Token: 0x1700060D RID: 1549
		// (get) Token: 0x06000C8A RID: 3210 RVA: 0x00008AD5 File Offset: 0x00007AD5
		// (set) Token: 0x06000C89 RID: 3209 RVA: 0x00008ACC File Offset: 0x00007ACC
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

		// Token: 0x1700060E RID: 1550
		// (get) Token: 0x06000C8C RID: 3212 RVA: 0x00008AE6 File Offset: 0x00007AE6
		// (set) Token: 0x06000C8B RID: 3211 RVA: 0x00008ADD File Offset: 0x00007ADD
		public DateTime? CreateDate
		{
			get
			{
				return this._createdate;
			}
			set
			{
				this._createdate = value;
			}
		}

		// Token: 0x1700060F RID: 1551
		// (get) Token: 0x06000C8E RID: 3214 RVA: 0x00008AF7 File Offset: 0x00007AF7
		// (set) Token: 0x06000C8D RID: 3213 RVA: 0x00008AEE File Offset: 0x00007AEE
		public string Achievement
		{
			get
			{
				return this._achievement;
			}
			set
			{
				this._achievement = value;
			}
		}

		// Token: 0x17000610 RID: 1552
		// (get) Token: 0x06000C90 RID: 3216 RVA: 0x00008B08 File Offset: 0x00007B08
		// (set) Token: 0x06000C8F RID: 3215 RVA: 0x00008AFF File Offset: 0x00007AFF
		public bool IsOnline
		{
			get
			{
				return this._isonline;
			}
			set
			{
				this._isonline = value;
			}
		}

		// Token: 0x17000611 RID: 1553
		// (get) Token: 0x06000C92 RID: 3218 RVA: 0x00008B19 File Offset: 0x00007B19
		// (set) Token: 0x06000C91 RID: 3217 RVA: 0x00008B10 File Offset: 0x00007B10
		public bool IsPassed
		{
			get
			{
				return this._ispassed;
			}
			set
			{
				this._ispassed = value;
			}
		}

		// Token: 0x17000612 RID: 1554
		// (get) Token: 0x06000C94 RID: 3220 RVA: 0x00008B2A File Offset: 0x00007B2A
		// (set) Token: 0x06000C93 RID: 3219 RVA: 0x00008B21 File Offset: 0x00007B21
		public Guid PassedBy
		{
			get
			{
				return this._passedby;
			}
			set
			{
				this._passedby = value;
			}
		}

		// Token: 0x17000613 RID: 1555
		// (get) Token: 0x06000C96 RID: 3222 RVA: 0x00008B3B File Offset: 0x00007B3B
		// (set) Token: 0x06000C95 RID: 3221 RVA: 0x00008B32 File Offset: 0x00007B32
		public DateTime? PassTime
		{
			get
			{
				return this._passtime;
			}
			set
			{
				this._passtime = value;
			}
		}

		// Token: 0x17000614 RID: 1556
		// (get) Token: 0x06000C98 RID: 3224 RVA: 0x00008B4C File Offset: 0x00007B4C
		// (set) Token: 0x06000C97 RID: 3223 RVA: 0x00008B43 File Offset: 0x00007B43
		public bool IsDeny
		{
			get
			{
				return this._isdeny;
			}
			set
			{
				this._isdeny = value;
			}
		}

		// Token: 0x17000615 RID: 1557
		// (get) Token: 0x06000C9A RID: 3226 RVA: 0x00008B5D File Offset: 0x00007B5D
		// (set) Token: 0x06000C99 RID: 3225 RVA: 0x00008B54 File Offset: 0x00007B54
		public string DenyReason
		{
			get
			{
				return this._denyreason;
			}
			set
			{
				this._denyreason = value;
			}
		}

		// Token: 0x17000616 RID: 1558
		// (get) Token: 0x06000C9C RID: 3228 RVA: 0x00008B6E File Offset: 0x00007B6E
		// (set) Token: 0x06000C9B RID: 3227 RVA: 0x00008B65 File Offset: 0x00007B65
		public DateTime? OperatTime
		{
			get
			{
				return this._operattime;
			}
			set
			{
				this._operattime = value;
			}
		}

		// Token: 0x17000617 RID: 1559
		// (get) Token: 0x06000C9E RID: 3230 RVA: 0x00008B7F File Offset: 0x00007B7F
		// (set) Token: 0x06000C9D RID: 3229 RVA: 0x00008B76 File Offset: 0x00007B76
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

		// Token: 0x17000618 RID: 1560
		// (get) Token: 0x06000CA0 RID: 3232 RVA: 0x00008B90 File Offset: 0x00007B90
		// (set) Token: 0x06000C9F RID: 3231 RVA: 0x00008B87 File Offset: 0x00007B87
		public string CertId
		{
			get
			{
				return this._certid;
			}
			set
			{
				this._certid = value;
			}
		}

		// Token: 0x17000619 RID: 1561
		// (get) Token: 0x06000CA2 RID: 3234 RVA: 0x00008BA1 File Offset: 0x00007BA1
		// (set) Token: 0x06000CA1 RID: 3233 RVA: 0x00008B98 File Offset: 0x00007B98
		public Guid ProjectId
		{
			get
			{
				return this._projectid;
			}
			set
			{
				this._projectid = value;
			}
		}

		// Token: 0x1700061A RID: 1562
		// (get) Token: 0x06000CA4 RID: 3236 RVA: 0x00008BB2 File Offset: 0x00007BB2
		// (set) Token: 0x06000CA3 RID: 3235 RVA: 0x00008BA9 File Offset: 0x00007BA9
		public string CertIdPreFix
		{
			get
			{
				return this._certidprefix;
			}
			set
			{
				this._certidprefix = value;
			}
		}

		// Token: 0x1700061B RID: 1563
		// (get) Token: 0x06000CA6 RID: 3238 RVA: 0x00008BC3 File Offset: 0x00007BC3
		// (set) Token: 0x06000CA5 RID: 3237 RVA: 0x00008BBA File Offset: 0x00007BBA
		public int? CertIdPreFixNo
		{
			get
			{
				return this._certidprefixno;
			}
			set
			{
				this._certidprefixno = value;
			}
		}

		// Token: 0x1700061C RID: 1564
		// (get) Token: 0x06000CA8 RID: 3240 RVA: 0x00008BD4 File Offset: 0x00007BD4
		// (set) Token: 0x06000CA7 RID: 3239 RVA: 0x00008BCB File Offset: 0x00007BCB
		public bool IsChecked
		{
			get
			{
				return this._ischecked;
			}
			set
			{
				this._ischecked = value;
			}
		}

		// Token: 0x1700061D RID: 1565
		// (get) Token: 0x06000CAA RID: 3242 RVA: 0x00008BE5 File Offset: 0x00007BE5
		// (set) Token: 0x06000CA9 RID: 3241 RVA: 0x00008BDC File Offset: 0x00007BDC
		public Guid IsCheckedBy
		{
			get
			{
				return this._ischeckedby;
			}
			set
			{
				this._ischeckedby = value;
			}
		}

		// Token: 0x1700061E RID: 1566
		// (get) Token: 0x06000CAC RID: 3244 RVA: 0x00008BF6 File Offset: 0x00007BF6
		// (set) Token: 0x06000CAB RID: 3243 RVA: 0x00008BED File Offset: 0x00007BED
		public DateTime? IsCheckedTime
		{
			get
			{
				return this._ischeckedtime;
			}
			set
			{
				this._ischeckedtime = value;
			}
		}

		// Token: 0x1700061F RID: 1567
		// (get) Token: 0x06000CAE RID: 3246 RVA: 0x00008C07 File Offset: 0x00007C07
		// (set) Token: 0x06000CAD RID: 3245 RVA: 0x00008BFE File Offset: 0x00007BFE
		public bool IsCountyPassed
		{
			get
			{
				return this._iscountypassed;
			}
			set
			{
				this._iscountypassed = value;
			}
		}

		// Token: 0x17000620 RID: 1568
		// (get) Token: 0x06000CB0 RID: 3248 RVA: 0x00008C18 File Offset: 0x00007C18
		// (set) Token: 0x06000CAF RID: 3247 RVA: 0x00008C0F File Offset: 0x00007C0F
		public DateTime? IsCountyPassedTime
		{
			get
			{
				return this._iscountypassedtime;
			}
			set
			{
				this._iscountypassedtime = value;
			}
		}

		// Token: 0x17000621 RID: 1569
		// (get) Token: 0x06000CB2 RID: 3250 RVA: 0x00008C29 File Offset: 0x00007C29
		// (set) Token: 0x06000CB1 RID: 3249 RVA: 0x00008C20 File Offset: 0x00007C20
		public bool IsCityPassed
		{
			get
			{
				return this._iscitypassed;
			}
			set
			{
				this._iscitypassed = value;
			}
		}

		// Token: 0x17000622 RID: 1570
		// (get) Token: 0x06000CB4 RID: 3252 RVA: 0x00008C3A File Offset: 0x00007C3A
		// (set) Token: 0x06000CB3 RID: 3251 RVA: 0x00008C31 File Offset: 0x00007C31
		public DateTime? IsCityPassedTime
		{
			get
			{
				return this._iscitypassedtime;
			}
			set
			{
				this._iscitypassedtime = value;
			}
		}

		// Token: 0x17000623 RID: 1571
		// (get) Token: 0x06000CB6 RID: 3254 RVA: 0x00008C4B File Offset: 0x00007C4B
		// (set) Token: 0x06000CB5 RID: 3253 RVA: 0x00008C42 File Offset: 0x00007C42
		public bool IsOK
		{
			get
			{
				return this._isok;
			}
			set
			{
				this._isok = value;
			}
		}

		// Token: 0x17000624 RID: 1572
		// (get) Token: 0x06000CB8 RID: 3256 RVA: 0x00008C5C File Offset: 0x00007C5C
		// (set) Token: 0x06000CB7 RID: 3255 RVA: 0x00008C53 File Offset: 0x00007C53
		public DateTime? IsOKTime
		{
			get
			{
				return this._isoktime;
			}
			set
			{
				this._isoktime = value;
			}
		}

		// Token: 0x17000625 RID: 1573
		// (get) Token: 0x06000CBA RID: 3258 RVA: 0x00008C6D File Offset: 0x00007C6D
		// (set) Token: 0x06000CB9 RID: 3257 RVA: 0x00008C64 File Offset: 0x00007C64
		public string TrainSubject
		{
			get
			{
				return this._trainsubject;
			}
			set
			{
				this._trainsubject = value;
			}
		}

		// Token: 0x17000626 RID: 1574
		// (get) Token: 0x06000CBC RID: 3260 RVA: 0x00008C7E File Offset: 0x00007C7E
		// (set) Token: 0x06000CBB RID: 3259 RVA: 0x00008C75 File Offset: 0x00007C75
		public int? UserTypeId
		{
			get
			{
				return this._usertypeid;
			}
			set
			{
				this._usertypeid = value;
			}
		}

		// Token: 0x17000627 RID: 1575
		// (get) Token: 0x06000CBE RID: 3262 RVA: 0x00008C8F File Offset: 0x00007C8F
		// (set) Token: 0x06000CBD RID: 3261 RVA: 0x00008C86 File Offset: 0x00007C86
		public int? ModelId
		{
			get
			{
				return this._modelid;
			}
			set
			{
				this._modelid = value;
			}
		}

		// Token: 0x17000628 RID: 1576
		// (get) Token: 0x06000CC0 RID: 3264 RVA: 0x00008CA0 File Offset: 0x00007CA0
		// (set) Token: 0x06000CBF RID: 3263 RVA: 0x00008C97 File Offset: 0x00007C97
		public string XueDuan
		{
			get
			{
				return this._xueduan;
			}
			set
			{
				this._xueduan = value;
			}
		}

		// Token: 0x0400061E RID: 1566
		private Guid _trainuserid;

		// Token: 0x0400061F RID: 1567
		private Guid _userid;

		// Token: 0x04000620 RID: 1568
		private int? _columnid;

		// Token: 0x04000621 RID: 1569
		private DateTime? _createdate;

		// Token: 0x04000622 RID: 1570
		private string _achievement;

		// Token: 0x04000623 RID: 1571
		private bool _isonline;

		// Token: 0x04000624 RID: 1572
		private bool _ispassed;

		// Token: 0x04000625 RID: 1573
		private Guid _passedby;

		// Token: 0x04000626 RID: 1574
		private DateTime? _passtime;

		// Token: 0x04000627 RID: 1575
		private bool _isdeny;

		// Token: 0x04000628 RID: 1576
		private string _denyreason;

		// Token: 0x04000629 RID: 1577
		private DateTime? _operattime;

		// Token: 0x0400062A RID: 1578
		private string _columnpath;

		// Token: 0x0400062B RID: 1579
		private string _certid;

		// Token: 0x0400062C RID: 1580
		private Guid _projectid;

		// Token: 0x0400062D RID: 1581
		private string _certidprefix;

		// Token: 0x0400062E RID: 1582
		private int? _certidprefixno;

		// Token: 0x0400062F RID: 1583
		private bool _ischecked;

		// Token: 0x04000630 RID: 1584
		private Guid _ischeckedby;

		// Token: 0x04000631 RID: 1585
		private DateTime? _ischeckedtime;

		// Token: 0x04000632 RID: 1586
		private bool _iscountypassed;

		// Token: 0x04000633 RID: 1587
		private DateTime? _iscountypassedtime;

		// Token: 0x04000634 RID: 1588
		private bool _iscitypassed;

		// Token: 0x04000635 RID: 1589
		private DateTime? _iscitypassedtime;

		// Token: 0x04000636 RID: 1590
		private bool _isok;

		// Token: 0x04000637 RID: 1591
		private DateTime? _isoktime;

		// Token: 0x04000638 RID: 1592
		private string _trainsubject;

		// Token: 0x04000639 RID: 1593
		private string _xueduan;

		// Token: 0x0400063A RID: 1594
		private int? _usertypeid;

		// Token: 0x0400063B RID: 1595
		private int? _modelid;
	}
}
