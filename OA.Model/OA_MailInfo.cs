using System;

namespace OA.Model
{
	// Token: 0x02000049 RID: 73
	[Serializable]
	public class OA_MailInfo
	{
		// Token: 0x17000307 RID: 775
		// (get) Token: 0x06000656 RID: 1622 RVA: 0x0000569A File Offset: 0x0000389A
		// (set) Token: 0x06000655 RID: 1621 RVA: 0x00005691 File Offset: 0x00003891
		public Guid MailID
		{
			get
			{
				return this._mailid;
			}
			set
			{
				this._mailid = value;
			}
		}

		// Token: 0x17000308 RID: 776
		// (get) Token: 0x06000658 RID: 1624 RVA: 0x000056AB File Offset: 0x000038AB
		// (set) Token: 0x06000657 RID: 1623 RVA: 0x000056A2 File Offset: 0x000038A2
		public int? ColumnID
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

		// Token: 0x17000309 RID: 777
		// (get) Token: 0x0600065A RID: 1626 RVA: 0x000056BC File Offset: 0x000038BC
		// (set) Token: 0x06000659 RID: 1625 RVA: 0x000056B3 File Offset: 0x000038B3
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

		// Token: 0x1700030A RID: 778
		// (get) Token: 0x0600065C RID: 1628 RVA: 0x000056CD File Offset: 0x000038CD
		// (set) Token: 0x0600065B RID: 1627 RVA: 0x000056C4 File Offset: 0x000038C4
		public Guid SenderID
		{
			get
			{
				return this._senderid;
			}
			set
			{
				this._senderid = value;
			}
		}

		// Token: 0x1700030B RID: 779
		// (get) Token: 0x0600065E RID: 1630 RVA: 0x000056DE File Offset: 0x000038DE
		// (set) Token: 0x0600065D RID: 1629 RVA: 0x000056D5 File Offset: 0x000038D5
		public DateTime? SendTime
		{
			get
			{
				return this._sendtime;
			}
			set
			{
				this._sendtime = value;
			}
		}

		// Token: 0x1700030C RID: 780
		// (get) Token: 0x06000660 RID: 1632 RVA: 0x000056EF File Offset: 0x000038EF
		// (set) Token: 0x0600065F RID: 1631 RVA: 0x000056E6 File Offset: 0x000038E6
		public int? States
		{
			get
			{
				return this._states;
			}
			set
			{
				this._states = value;
			}
		}

		// Token: 0x1700030D RID: 781
		// (get) Token: 0x06000662 RID: 1634 RVA: 0x00005700 File Offset: 0x00003900
		// (set) Token: 0x06000661 RID: 1633 RVA: 0x000056F7 File Offset: 0x000038F7
		public int? DeptID
		{
			get
			{
				return this._deptid;
			}
			set
			{
				this._deptid = value;
			}
		}

		// Token: 0x1700030E RID: 782
		// (get) Token: 0x06000664 RID: 1636 RVA: 0x00005711 File Offset: 0x00003911
		// (set) Token: 0x06000663 RID: 1635 RVA: 0x00005708 File Offset: 0x00003908
		public string MailTitle
		{
			get
			{
				return this._mailtitle;
			}
			set
			{
				this._mailtitle = value;
			}
		}

		// Token: 0x1700030F RID: 783
		// (get) Token: 0x06000666 RID: 1638 RVA: 0x00005722 File Offset: 0x00003922
		// (set) Token: 0x06000665 RID: 1637 RVA: 0x00005719 File Offset: 0x00003919
		public string MailContent
		{
			get
			{
				return this._mailcontent;
			}
			set
			{
				this._mailcontent = value;
			}
		}

		// Token: 0x17000310 RID: 784
		// (get) Token: 0x06000668 RID: 1640 RVA: 0x00005733 File Offset: 0x00003933
		// (set) Token: 0x06000667 RID: 1639 RVA: 0x0000572A File Offset: 0x0000392A
		public int? MailRank
		{
			get
			{
				return this._mailrank;
			}
			set
			{
				this._mailrank = value;
			}
		}

		// Token: 0x17000311 RID: 785
		// (get) Token: 0x0600066A RID: 1642 RVA: 0x00005744 File Offset: 0x00003944
		// (set) Token: 0x06000669 RID: 1641 RVA: 0x0000573B File Offset: 0x0000393B
		public bool IsFiles
		{
			get
			{
				return this._isfiles;
			}
			set
			{
				this._isfiles = value;
			}
		}

		// Token: 0x17000312 RID: 786
		// (get) Token: 0x0600066C RID: 1644 RVA: 0x00005755 File Offset: 0x00003955
		// (set) Token: 0x0600066B RID: 1643 RVA: 0x0000574C File Offset: 0x0000394C
		public bool IsDelete
		{
			get
			{
				return this._isdelete;
			}
			set
			{
				this._isdelete = value;
			}
		}

		// Token: 0x17000313 RID: 787
		// (get) Token: 0x0600066E RID: 1646 RVA: 0x00005766 File Offset: 0x00003966
		// (set) Token: 0x0600066D RID: 1645 RVA: 0x0000575D File Offset: 0x0000395D
		public bool IsDustbin
		{
			get
			{
				return this._isdustbin;
			}
			set
			{
				this._isdustbin = value;
			}
		}

		// Token: 0x17000314 RID: 788
		// (get) Token: 0x06000670 RID: 1648 RVA: 0x00005777 File Offset: 0x00003977
		// (set) Token: 0x0600066F RID: 1647 RVA: 0x0000576E File Offset: 0x0000396E
		public string AllReceiverID
		{
			get
			{
				return this._allreceiverid;
			}
			set
			{
				this._allreceiverid = value;
			}
		}

		// Token: 0x17000315 RID: 789
		// (get) Token: 0x06000672 RID: 1650 RVA: 0x00005788 File Offset: 0x00003988
		// (set) Token: 0x06000671 RID: 1649 RVA: 0x0000577F File Offset: 0x0000397F
		public bool IsReceipt
		{
			get
			{
				return this._isreceipt;
			}
			set
			{
				this._isreceipt = value;
			}
		}

		// Token: 0x04000307 RID: 775
		private Guid _mailid;

		// Token: 0x04000308 RID: 776
		private int? _columnid;

		// Token: 0x04000309 RID: 777
		private string _columnpath;

		// Token: 0x0400030A RID: 778
		private Guid _senderid;

		// Token: 0x0400030B RID: 779
		private DateTime? _sendtime;

		// Token: 0x0400030C RID: 780
		private int? _states;

		// Token: 0x0400030D RID: 781
		private int? _deptid;

		// Token: 0x0400030E RID: 782
		private string _mailtitle;

		// Token: 0x0400030F RID: 783
		private string _mailcontent;

		// Token: 0x04000310 RID: 784
		private int? _mailrank;

		// Token: 0x04000311 RID: 785
		private bool _isfiles;

		// Token: 0x04000312 RID: 786
		private bool _isdelete;

		// Token: 0x04000313 RID: 787
		private bool _isdustbin;

		// Token: 0x04000314 RID: 788
		private string _allreceiverid;

		// Token: 0x04000315 RID: 789
		private bool _isreceipt;
	}
}
