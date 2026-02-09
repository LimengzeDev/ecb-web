using System;

namespace YunEdu.Model
{
	// Token: 0x02000063 RID: 99
	[Serializable]
	public class PKC_TestUsers
	{
		// Token: 0x17000568 RID: 1384
		// (get) Token: 0x06000B32 RID: 2866 RVA: 0x00007F70 File Offset: 0x00006F70
		// (set) Token: 0x06000B31 RID: 2865 RVA: 0x00007F67 File Offset: 0x00006F67
		public Guid TestUserId
		{
			get
			{
				return this._testuserid;
			}
			set
			{
				this._testuserid = value;
			}
		}

		// Token: 0x17000569 RID: 1385
		// (get) Token: 0x06000B34 RID: 2868 RVA: 0x00007F81 File Offset: 0x00006F81
		// (set) Token: 0x06000B33 RID: 2867 RVA: 0x00007F78 File Offset: 0x00006F78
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

		// Token: 0x1700056A RID: 1386
		// (get) Token: 0x06000B36 RID: 2870 RVA: 0x00007F92 File Offset: 0x00006F92
		// (set) Token: 0x06000B35 RID: 2869 RVA: 0x00007F89 File Offset: 0x00006F89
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

		// Token: 0x1700056B RID: 1387
		// (get) Token: 0x06000B38 RID: 2872 RVA: 0x00007FA3 File Offset: 0x00006FA3
		// (set) Token: 0x06000B37 RID: 2871 RVA: 0x00007F9A File Offset: 0x00006F9A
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

		// Token: 0x1700056C RID: 1388
		// (get) Token: 0x06000B3A RID: 2874 RVA: 0x00007FB4 File Offset: 0x00006FB4
		// (set) Token: 0x06000B39 RID: 2873 RVA: 0x00007FAB File Offset: 0x00006FAB
		public string FromIp
		{
			get
			{
				return this._fromip;
			}
			set
			{
				this._fromip = value;
			}
		}

		// Token: 0x1700056D RID: 1389
		// (get) Token: 0x06000B3C RID: 2876 RVA: 0x00007FC5 File Offset: 0x00006FC5
		// (set) Token: 0x06000B3B RID: 2875 RVA: 0x00007FBC File Offset: 0x00006FBC
		public decimal? AbilityValue
		{
			get
			{
				return this._abilityvalue;
			}
			set
			{
				this._abilityvalue = value;
			}
		}

		// Token: 0x1700056E RID: 1390
		// (get) Token: 0x06000B3E RID: 2878 RVA: 0x00007FD6 File Offset: 0x00006FD6
		// (set) Token: 0x06000B3D RID: 2877 RVA: 0x00007FCD File Offset: 0x00006FCD
		public decimal? InformationValue
		{
			get
			{
				return this._informationvalue;
			}
			set
			{
				this._informationvalue = value;
			}
		}

		// Token: 0x1700056F RID: 1391
		// (get) Token: 0x06000B40 RID: 2880 RVA: 0x00007FE7 File Offset: 0x00006FE7
		// (set) Token: 0x06000B3F RID: 2879 RVA: 0x00007FDE File Offset: 0x00006FDE
		public bool IsEnd
		{
			get
			{
				return this._isend;
			}
			set
			{
				this._isend = value;
			}
		}

		// Token: 0x17000570 RID: 1392
		// (get) Token: 0x06000B42 RID: 2882 RVA: 0x00007FF8 File Offset: 0x00006FF8
		// (set) Token: 0x06000B41 RID: 2881 RVA: 0x00007FEF File Offset: 0x00006FEF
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

		// Token: 0x17000571 RID: 1393
		// (get) Token: 0x06000B44 RID: 2884 RVA: 0x00008009 File Offset: 0x00007009
		// (set) Token: 0x06000B43 RID: 2883 RVA: 0x00008000 File Offset: 0x00007000
		public DateTime? StartTime
		{
			get
			{
				return this._starttime;
			}
			set
			{
				this._starttime = value;
			}
		}

		// Token: 0x17000572 RID: 1394
		// (get) Token: 0x06000B46 RID: 2886 RVA: 0x0000801A File Offset: 0x0000701A
		// (set) Token: 0x06000B45 RID: 2885 RVA: 0x00008011 File Offset: 0x00007011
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

		// Token: 0x17000573 RID: 1395
		// (get) Token: 0x06000B48 RID: 2888 RVA: 0x0000802B File Offset: 0x0000702B
		// (set) Token: 0x06000B47 RID: 2887 RVA: 0x00008022 File Offset: 0x00007022
		public DateTime? LeftTimes
		{
			get
			{
				return this._lefttimes;
			}
			set
			{
				this._lefttimes = value;
			}
		}

		// Token: 0x17000574 RID: 1396
		// (get) Token: 0x06000B4A RID: 2890 RVA: 0x0000803C File Offset: 0x0000703C
		// (set) Token: 0x06000B49 RID: 2889 RVA: 0x00008033 File Offset: 0x00007033
		public bool IsView
		{
			get
			{
				return this._isview;
			}
			set
			{
				this._isview = value;
			}
		}

		// Token: 0x17000575 RID: 1397
		// (get) Token: 0x06000B4C RID: 2892 RVA: 0x0000804D File Offset: 0x0000704D
		// (set) Token: 0x06000B4B RID: 2891 RVA: 0x00008044 File Offset: 0x00007044
		public DateTime? IsViewDate
		{
			get
			{
				return this._isviewdate;
			}
			set
			{
				this._isviewdate = value;
			}
		}

		// Token: 0x17000576 RID: 1398
		// (get) Token: 0x06000B4E RID: 2894 RVA: 0x0000805E File Offset: 0x0000705E
		// (set) Token: 0x06000B4D RID: 2893 RVA: 0x00008055 File Offset: 0x00007055
		public bool IsCheat
		{
			get
			{
				return this._ischeat;
			}
			set
			{
				this._ischeat = value;
			}
		}

		// Token: 0x17000577 RID: 1399
		// (get) Token: 0x06000B50 RID: 2896 RVA: 0x0000806F File Offset: 0x0000706F
		// (set) Token: 0x06000B4F RID: 2895 RVA: 0x00008066 File Offset: 0x00007066
		public int? SeatNumber
		{
			get
			{
				return this._seatnumber;
			}
			set
			{
				this._seatnumber = value;
			}
		}

		// Token: 0x17000578 RID: 1400
		// (get) Token: 0x06000B52 RID: 2898 RVA: 0x00008080 File Offset: 0x00007080
		// (set) Token: 0x06000B51 RID: 2897 RVA: 0x00008077 File Offset: 0x00007077
		public Guid RoomId
		{
			get
			{
				return this._roomid;
			}
			set
			{
				this._roomid = value;
			}
		}

		// Token: 0x17000579 RID: 1401
		// (get) Token: 0x06000B54 RID: 2900 RVA: 0x00008091 File Offset: 0x00007091
		// (set) Token: 0x06000B53 RID: 2899 RVA: 0x00008088 File Offset: 0x00007088
		public Guid BaoMingId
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

		// Token: 0x1700057A RID: 1402
		// (get) Token: 0x06000B56 RID: 2902 RVA: 0x000080A2 File Offset: 0x000070A2
		// (set) Token: 0x06000B55 RID: 2901 RVA: 0x00008099 File Offset: 0x00007099
		public DateTime? CreateTime
		{
			get
			{
				return this._createtime;
			}
			set
			{
				this._createtime = value;
			}
		}

		// Token: 0x1700057B RID: 1403
		// (get) Token: 0x06000B58 RID: 2904 RVA: 0x000080B3 File Offset: 0x000070B3
		// (set) Token: 0x06000B57 RID: 2903 RVA: 0x000080AA File Offset: 0x000070AA
		public string TicketNumber
		{
			get
			{
				return this._ticketnumber;
			}
			set
			{
				this._ticketnumber = value;
			}
		}

		// Token: 0x1700057C RID: 1404
		// (get) Token: 0x06000B5A RID: 2906 RVA: 0x000080C4 File Offset: 0x000070C4
		// (set) Token: 0x06000B59 RID: 2905 RVA: 0x000080BB File Offset: 0x000070BB
		public Guid MyClassId
		{
			get
			{
				return this._myclassid;
			}
			set
			{
				this._myclassid = value;
			}
		}

		// Token: 0x1700057D RID: 1405
		// (get) Token: 0x06000B5C RID: 2908 RVA: 0x000080D5 File Offset: 0x000070D5
		// (set) Token: 0x06000B5B RID: 2907 RVA: 0x000080CC File Offset: 0x000070CC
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

		// Token: 0x1700057E RID: 1406
		// (get) Token: 0x06000B5E RID: 2910 RVA: 0x000080E6 File Offset: 0x000070E6
		// (set) Token: 0x06000B5D RID: 2909 RVA: 0x000080DD File Offset: 0x000070DD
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

		// Token: 0x0400057B RID: 1403
		private Guid _testuserid;

		// Token: 0x0400057C RID: 1404
		private Guid _testid;

		// Token: 0x0400057D RID: 1405
		private Guid _userid;

		// Token: 0x0400057E RID: 1406
		private bool _isenabled;

		// Token: 0x0400057F RID: 1407
		private string _fromip;

		// Token: 0x04000580 RID: 1408
		private decimal? _abilityvalue;

		// Token: 0x04000581 RID: 1409
		private decimal? _informationvalue;

		// Token: 0x04000582 RID: 1410
		private bool _isend;

		// Token: 0x04000583 RID: 1411
		private bool _isstart;

		// Token: 0x04000584 RID: 1412
		private DateTime? _starttime;

		// Token: 0x04000585 RID: 1413
		private DateTime? _endtime;

		// Token: 0x04000586 RID: 1414
		private DateTime? _lefttimes;

		// Token: 0x04000587 RID: 1415
		private bool _isview;

		// Token: 0x04000588 RID: 1416
		private DateTime? _isviewdate;

		// Token: 0x04000589 RID: 1417
		private bool _ischeat;

		// Token: 0x0400058A RID: 1418
		private int? _seatnumber;

		// Token: 0x0400058B RID: 1419
		private Guid _roomid;

		// Token: 0x0400058C RID: 1420
		private Guid _baomingid;

		// Token: 0x0400058D RID: 1421
		private DateTime? _createtime;

		// Token: 0x0400058E RID: 1422
		private string _ticketnumber;

		// Token: 0x0400058F RID: 1423
		private Guid _myclassid;

		// Token: 0x04000590 RID: 1424
		private string _propertycode;

		// Token: 0x04000591 RID: 1425
		private string _schoolyear;
	}
}
