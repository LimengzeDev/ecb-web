using System;

namespace YunEdu.Model
{
	// Token: 0x0200005D RID: 93
	[Serializable]
	public class PKC_Rooms
	{
		// Token: 0x17000500 RID: 1280
		// (get) Token: 0x06000A5C RID: 2652 RVA: 0x00007858 File Offset: 0x00006858
		// (set) Token: 0x06000A5B RID: 2651 RVA: 0x0000784F File Offset: 0x0000684F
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

		// Token: 0x17000501 RID: 1281
		// (get) Token: 0x06000A5E RID: 2654 RVA: 0x00007869 File Offset: 0x00006869
		// (set) Token: 0x06000A5D RID: 2653 RVA: 0x00007860 File Offset: 0x00006860
		public string RoomTitle
		{
			get
			{
				return this._roomtitle;
			}
			set
			{
				this._roomtitle = value;
			}
		}

		// Token: 0x17000502 RID: 1282
		// (get) Token: 0x06000A60 RID: 2656 RVA: 0x0000787A File Offset: 0x0000687A
		// (set) Token: 0x06000A5F RID: 2655 RVA: 0x00007871 File Offset: 0x00006871
		public int? RoomNum
		{
			get
			{
				return this._roomnum;
			}
			set
			{
				this._roomnum = value;
			}
		}

		// Token: 0x17000503 RID: 1283
		// (get) Token: 0x06000A62 RID: 2658 RVA: 0x0000788B File Offset: 0x0000688B
		// (set) Token: 0x06000A61 RID: 2657 RVA: 0x00007882 File Offset: 0x00006882
		public int? SchoolId
		{
			get
			{
				return this._schoolid;
			}
			set
			{
				this._schoolid = value;
			}
		}

		// Token: 0x17000504 RID: 1284
		// (get) Token: 0x06000A64 RID: 2660 RVA: 0x0000789C File Offset: 0x0000689C
		// (set) Token: 0x06000A63 RID: 2659 RVA: 0x00007893 File Offset: 0x00006893
		public string SchoolPath
		{
			get
			{
				return this._schoolpath;
			}
			set
			{
				this._schoolpath = value;
			}
		}

		// Token: 0x17000505 RID: 1285
		// (get) Token: 0x06000A66 RID: 2662 RVA: 0x000078AD File Offset: 0x000068AD
		// (set) Token: 0x06000A65 RID: 2661 RVA: 0x000078A4 File Offset: 0x000068A4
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

		// Token: 0x17000506 RID: 1286
		// (get) Token: 0x06000A68 RID: 2664 RVA: 0x000078BE File Offset: 0x000068BE
		// (set) Token: 0x06000A67 RID: 2663 RVA: 0x000078B5 File Offset: 0x000068B5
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

		// Token: 0x17000507 RID: 1287
		// (get) Token: 0x06000A6A RID: 2666 RVA: 0x000078CF File Offset: 0x000068CF
		// (set) Token: 0x06000A69 RID: 2665 RVA: 0x000078C6 File Offset: 0x000068C6
		public DateTime? PostDate
		{
			get
			{
				return this._postdate;
			}
			set
			{
				this._postdate = value;
			}
		}

		// Token: 0x17000508 RID: 1288
		// (get) Token: 0x06000A6C RID: 2668 RVA: 0x000078E0 File Offset: 0x000068E0
		// (set) Token: 0x06000A6B RID: 2667 RVA: 0x000078D7 File Offset: 0x000068D7
		public DateTime? TestStartdate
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

		// Token: 0x17000509 RID: 1289
		// (get) Token: 0x06000A6E RID: 2670 RVA: 0x000078F1 File Offset: 0x000068F1
		// (set) Token: 0x06000A6D RID: 2669 RVA: 0x000078E8 File Offset: 0x000068E8
		public string TestNum
		{
			get
			{
				return this._testnum;
			}
			set
			{
				this._testnum = value;
			}
		}

		// Token: 0x1700050A RID: 1290
		// (get) Token: 0x06000A70 RID: 2672 RVA: 0x00007902 File Offset: 0x00006902
		// (set) Token: 0x06000A6F RID: 2671 RVA: 0x000078F9 File Offset: 0x000068F9
		public string RoomLocation
		{
			get
			{
				return this._roomlocation;
			}
			set
			{
				this._roomlocation = value;
			}
		}

		// Token: 0x1700050B RID: 1291
		// (get) Token: 0x06000A72 RID: 2674 RVA: 0x00007913 File Offset: 0x00006913
		// (set) Token: 0x06000A71 RID: 2673 RVA: 0x0000790A File Offset: 0x0000690A
		public DateTime? TestEnddate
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

		// Token: 0x1700050C RID: 1292
		// (get) Token: 0x06000A74 RID: 2676 RVA: 0x00007924 File Offset: 0x00006924
		// (set) Token: 0x06000A73 RID: 2675 RVA: 0x0000791B File Offset: 0x0000691B
		public int? AreaId
		{
			get
			{
				return this._areaid;
			}
			set
			{
				this._areaid = value;
			}
		}

		// Token: 0x1700050D RID: 1293
		// (get) Token: 0x06000A76 RID: 2678 RVA: 0x00007935 File Offset: 0x00006935
		// (set) Token: 0x06000A75 RID: 2677 RVA: 0x0000792C File Offset: 0x0000692C
		public int? RoomType
		{
			get
			{
				return this._roomtype;
			}
			set
			{
				this._roomtype = value;
			}
		}

		// Token: 0x1700050E RID: 1294
		// (get) Token: 0x06000A78 RID: 2680 RVA: 0x00007946 File Offset: 0x00006946
		// (set) Token: 0x06000A77 RID: 2679 RVA: 0x0000793D File Offset: 0x0000693D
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

		// Token: 0x1700050F RID: 1295
		// (get) Token: 0x06000A7A RID: 2682 RVA: 0x00007957 File Offset: 0x00006957
		// (set) Token: 0x06000A79 RID: 2681 RVA: 0x0000794E File Offset: 0x0000694E
		public bool IsFull
		{
			get
			{
				return this._isfull;
			}
			set
			{
				this._isfull = value;
			}
		}

		// Token: 0x17000510 RID: 1296
		// (get) Token: 0x06000A7C RID: 2684 RVA: 0x00007968 File Offset: 0x00006968
		// (set) Token: 0x06000A7B RID: 2683 RVA: 0x0000795F File Offset: 0x0000695F
		public string RoomLayout
		{
			get
			{
				return this._roomlayout;
			}
			set
			{
				this._roomlayout = value;
			}
		}

		// Token: 0x17000511 RID: 1297
		// (get) Token: 0x06000A7E RID: 2686 RVA: 0x00007979 File Offset: 0x00006979
		// (set) Token: 0x06000A7D RID: 2685 RVA: 0x00007970 File Offset: 0x00006970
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

		// Token: 0x17000512 RID: 1298
		// (get) Token: 0x06000A80 RID: 2688 RVA: 0x0000798A File Offset: 0x0000698A
		// (set) Token: 0x06000A7F RID: 2687 RVA: 0x00007981 File Offset: 0x00006981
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

		// Token: 0x17000513 RID: 1299
		// (get) Token: 0x06000A82 RID: 2690 RVA: 0x0000799B File Offset: 0x0000699B
		// (set) Token: 0x06000A81 RID: 2689 RVA: 0x00007992 File Offset: 0x00006992
		public int? RoomCapacity
		{
			get
			{
				return this._roomcapacity;
			}
			set
			{
				this._roomcapacity = value;
			}
		}

		// Token: 0x17000514 RID: 1300
		// (get) Token: 0x06000A84 RID: 2692 RVA: 0x000079AC File Offset: 0x000069AC
		// (set) Token: 0x06000A83 RID: 2691 RVA: 0x000079A3 File Offset: 0x000069A3
		public string RoomInstruction
		{
			get
			{
				return this._roominstruction;
			}
			set
			{
				this._roominstruction = value;
			}
		}

		// Token: 0x17000515 RID: 1301
		// (get) Token: 0x06000A86 RID: 2694 RVA: 0x000079BD File Offset: 0x000069BD
		// (set) Token: 0x06000A85 RID: 2693 RVA: 0x000079B4 File Offset: 0x000069B4
		public bool IsUsing
		{
			get
			{
				return this._isusing;
			}
			set
			{
				this._isusing = value;
			}
		}

		// Token: 0x17000516 RID: 1302
		// (get) Token: 0x06000A88 RID: 2696 RVA: 0x000079CE File Offset: 0x000069CE
		// (set) Token: 0x06000A87 RID: 2695 RVA: 0x000079C5 File Offset: 0x000069C5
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

		// Token: 0x17000517 RID: 1303
		// (get) Token: 0x06000A8A RID: 2698 RVA: 0x000079DF File Offset: 0x000069DF
		// (set) Token: 0x06000A89 RID: 2697 RVA: 0x000079D6 File Offset: 0x000069D6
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

		// Token: 0x04000513 RID: 1299
		private Guid _roomid;

		// Token: 0x04000514 RID: 1300
		private string _roomtitle;

		// Token: 0x04000515 RID: 1301
		private int? _roomnum;

		// Token: 0x04000516 RID: 1302
		private int? _schoolid;

		// Token: 0x04000517 RID: 1303
		private string _schoolpath;

		// Token: 0x04000518 RID: 1304
		private Guid _userid;

		// Token: 0x04000519 RID: 1305
		private Guid _baomingid;

		// Token: 0x0400051A RID: 1306
		private DateTime? _postdate;

		// Token: 0x0400051B RID: 1307
		private DateTime? _teststartdate;

		// Token: 0x0400051C RID: 1308
		private string _testnum;

		// Token: 0x0400051D RID: 1309
		private string _roomlocation;

		// Token: 0x0400051E RID: 1310
		private DateTime? _testenddate;

		// Token: 0x0400051F RID: 1311
		private int? _areaid;

		// Token: 0x04000520 RID: 1312
		private int? _roomtype;

		// Token: 0x04000521 RID: 1313
		private bool _isenabled;

		// Token: 0x04000522 RID: 1314
		private bool _isfull;

		// Token: 0x04000523 RID: 1315
		private string _roomlayout;

		// Token: 0x04000524 RID: 1316
		private Guid _testid;

		// Token: 0x04000525 RID: 1317
		private DateTime? _createdate;

		// Token: 0x04000526 RID: 1318
		private int? _roomcapacity;

		// Token: 0x04000527 RID: 1319
		private string _roominstruction;

		// Token: 0x04000528 RID: 1320
		private bool _isusing;

		// Token: 0x04000529 RID: 1321
		private string _schoolyear;

		// Token: 0x0400052A RID: 1322
		private Guid _classid;
	}
}
