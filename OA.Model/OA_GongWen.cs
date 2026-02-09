using System;

namespace OA.Model
{
	// Token: 0x0200003B RID: 59
	[Serializable]
	public class OA_GongWen
	{
		// Token: 0x1700027C RID: 636
		// (get) Token: 0x06000532 RID: 1330 RVA: 0x00004CE3 File Offset: 0x00002EE3
		// (set) Token: 0x06000531 RID: 1329 RVA: 0x00004CDA File Offset: 0x00002EDA
		public int GongWenID
		{
			get
			{
				return this._gongwenid;
			}
			set
			{
				this._gongwenid = value;
			}
		}

		// Token: 0x1700027D RID: 637
		// (get) Token: 0x06000534 RID: 1332 RVA: 0x00004CF4 File Offset: 0x00002EF4
		// (set) Token: 0x06000533 RID: 1331 RVA: 0x00004CEB File Offset: 0x00002EEB
		public string GongWenTitle
		{
			get
			{
				return this._gongwentitle;
			}
			set
			{
				this._gongwentitle = value;
			}
		}

		// Token: 0x1700027E RID: 638
		// (get) Token: 0x06000536 RID: 1334 RVA: 0x00004D05 File Offset: 0x00002F05
		// (set) Token: 0x06000535 RID: 1333 RVA: 0x00004CFC File Offset: 0x00002EFC
		public string GongWenNO
		{
			get
			{
				return this._gongwenno;
			}
			set
			{
				this._gongwenno = value;
			}
		}

		// Token: 0x1700027F RID: 639
		// (get) Token: 0x06000538 RID: 1336 RVA: 0x00004D16 File Offset: 0x00002F16
		// (set) Token: 0x06000537 RID: 1335 RVA: 0x00004D0D File Offset: 0x00002F0D
		public string GongWenDept
		{
			get
			{
				return this._gongwendept;
			}
			set
			{
				this._gongwendept = value;
			}
		}

		// Token: 0x17000280 RID: 640
		// (get) Token: 0x0600053A RID: 1338 RVA: 0x00004D27 File Offset: 0x00002F27
		// (set) Token: 0x06000539 RID: 1337 RVA: 0x00004D1E File Offset: 0x00002F1E
		public string GongWenContent
		{
			get
			{
				return this._gongwencontent;
			}
			set
			{
				this._gongwencontent = value;
			}
		}

		// Token: 0x17000281 RID: 641
		// (get) Token: 0x0600053C RID: 1340 RVA: 0x00004D38 File Offset: 0x00002F38
		// (set) Token: 0x0600053B RID: 1339 RVA: 0x00004D2F File Offset: 0x00002F2F
		public int? Views
		{
			get
			{
				return this._views;
			}
			set
			{
				this._views = value;
			}
		}

		// Token: 0x17000282 RID: 642
		// (get) Token: 0x0600053E RID: 1342 RVA: 0x00004D49 File Offset: 0x00002F49
		// (set) Token: 0x0600053D RID: 1341 RVA: 0x00004D40 File Offset: 0x00002F40
		public bool IsGlobal
		{
			get
			{
				return this._isglobal;
			}
			set
			{
				this._isglobal = value;
			}
		}

		// Token: 0x17000283 RID: 643
		// (get) Token: 0x06000540 RID: 1344 RVA: 0x00004D5A File Offset: 0x00002F5A
		// (set) Token: 0x0600053F RID: 1343 RVA: 0x00004D51 File Offset: 0x00002F51
		public int? LiuChengID
		{
			get
			{
				return this._liuchengid;
			}
			set
			{
				this._liuchengid = value;
			}
		}

		// Token: 0x17000284 RID: 644
		// (get) Token: 0x06000542 RID: 1346 RVA: 0x00004D6B File Offset: 0x00002F6B
		// (set) Token: 0x06000541 RID: 1345 RVA: 0x00004D62 File Offset: 0x00002F62
		public string ReceiveUsers
		{
			get
			{
				return this._receiveusers;
			}
			set
			{
				this._receiveusers = value;
			}
		}

		// Token: 0x17000285 RID: 645
		// (get) Token: 0x06000544 RID: 1348 RVA: 0x00004D7C File Offset: 0x00002F7C
		// (set) Token: 0x06000543 RID: 1347 RVA: 0x00004D73 File Offset: 0x00002F73
		public Guid SendUserID
		{
			get
			{
				return this._senduserid;
			}
			set
			{
				this._senduserid = value;
			}
		}

		// Token: 0x17000286 RID: 646
		// (get) Token: 0x06000546 RID: 1350 RVA: 0x00004D8D File Offset: 0x00002F8D
		// (set) Token: 0x06000545 RID: 1349 RVA: 0x00004D84 File Offset: 0x00002F84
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

		// Token: 0x17000287 RID: 647
		// (get) Token: 0x06000548 RID: 1352 RVA: 0x00004D9E File Offset: 0x00002F9E
		// (set) Token: 0x06000547 RID: 1351 RVA: 0x00004D95 File Offset: 0x00002F95
		public DateTime? UpdateTime
		{
			get
			{
				return this._updatetime;
			}
			set
			{
				this._updatetime = value;
			}
		}

		// Token: 0x17000288 RID: 648
		// (get) Token: 0x0600054A RID: 1354 RVA: 0x00004DAF File Offset: 0x00002FAF
		// (set) Token: 0x06000549 RID: 1353 RVA: 0x00004DA6 File Offset: 0x00002FA6
		public bool CanForward
		{
			get
			{
				return this._canforward;
			}
			set
			{
				this._canforward = value;
			}
		}

		// Token: 0x17000289 RID: 649
		// (get) Token: 0x0600054C RID: 1356 RVA: 0x00004DC0 File Offset: 0x00002FC0
		// (set) Token: 0x0600054B RID: 1355 RVA: 0x00004DB7 File Offset: 0x00002FB7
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

		// Token: 0x1700028A RID: 650
		// (get) Token: 0x0600054E RID: 1358 RVA: 0x00004DD1 File Offset: 0x00002FD1
		// (set) Token: 0x0600054D RID: 1357 RVA: 0x00004DC8 File Offset: 0x00002FC8
		public int? GongWenStatus
		{
			get
			{
				return this._gongwenstatus;
			}
			set
			{
				this._gongwenstatus = value;
			}
		}

		// Token: 0x1700028B RID: 651
		// (get) Token: 0x06000550 RID: 1360 RVA: 0x00004DE2 File Offset: 0x00002FE2
		// (set) Token: 0x0600054F RID: 1359 RVA: 0x00004DD9 File Offset: 0x00002FD9
		public int? NowNode
		{
			get
			{
				return this._nownode;
			}
			set
			{
				this._nownode = value;
			}
		}

		// Token: 0x1700028C RID: 652
		// (get) Token: 0x06000552 RID: 1362 RVA: 0x00004DF3 File Offset: 0x00002FF3
		// (set) Token: 0x06000551 RID: 1361 RVA: 0x00004DEA File Offset: 0x00002FEA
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

		// Token: 0x1700028D RID: 653
		// (get) Token: 0x06000554 RID: 1364 RVA: 0x00004E04 File Offset: 0x00003004
		// (set) Token: 0x06000553 RID: 1363 RVA: 0x00004DFB File Offset: 0x00002FFB
		public string AreaPath
		{
			get
			{
				return this._areapath;
			}
			set
			{
				this._areapath = value;
			}
		}

		// Token: 0x1700028E RID: 654
		// (get) Token: 0x06000556 RID: 1366 RVA: 0x00004E15 File Offset: 0x00003015
		// (set) Token: 0x06000555 RID: 1365 RVA: 0x00004E0C File Offset: 0x0000300C
		public bool IsOver
		{
			get
			{
				return this._isover;
			}
			set
			{
				this._isover = value;
			}
		}

		// Token: 0x0400027C RID: 636
		private int _gongwenid;

		// Token: 0x0400027D RID: 637
		private string _gongwentitle;

		// Token: 0x0400027E RID: 638
		private string _gongwenno;

		// Token: 0x0400027F RID: 639
		private string _gongwendept;

		// Token: 0x04000280 RID: 640
		private string _gongwencontent;

		// Token: 0x04000281 RID: 641
		private int? _views = new int?(0);

		// Token: 0x04000282 RID: 642
		private bool _isglobal;

		// Token: 0x04000283 RID: 643
		private int? _liuchengid = new int?(0);

		// Token: 0x04000284 RID: 644
		private string _receiveusers;

		// Token: 0x04000285 RID: 645
		private Guid _senduserid;

		// Token: 0x04000286 RID: 646
		private DateTime? _sendtime;

		// Token: 0x04000287 RID: 647
		private DateTime? _updatetime;

		// Token: 0x04000288 RID: 648
		private bool _canforward;

		// Token: 0x04000289 RID: 649
		private bool _isreceipt;

		// Token: 0x0400028A RID: 650
		private int? _gongwenstatus;

		// Token: 0x0400028B RID: 651
		private int? _nownode = new int?(0);

		// Token: 0x0400028C RID: 652
		private int? _areaid;

		// Token: 0x0400028D RID: 653
		private string _areapath;

		// Token: 0x0400028E RID: 654
		private bool _isover;
	}
}
