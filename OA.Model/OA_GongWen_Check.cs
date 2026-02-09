using System;

namespace OA.Model
{
	// Token: 0x0200003C RID: 60
	[Serializable]
	public class OA_GongWen_Check
	{
		// Token: 0x1700028F RID: 655
		// (get) Token: 0x06000558 RID: 1368 RVA: 0x00004E31 File Offset: 0x00003031
		// (set) Token: 0x06000559 RID: 1369 RVA: 0x00004E39 File Offset: 0x00003039
		public bool IsCheck
		{
			get
			{
				return this._isCheck;
			}
			set
			{
				this._isCheck = value;
			}
		}

		// Token: 0x17000290 RID: 656
		// (get) Token: 0x0600055B RID: 1371 RVA: 0x00004E4B File Offset: 0x0000304B
		// (set) Token: 0x0600055A RID: 1370 RVA: 0x00004E42 File Offset: 0x00003042
		public int CheckID
		{
			get
			{
				return this._checkid;
			}
			set
			{
				this._checkid = value;
			}
		}

		// Token: 0x17000291 RID: 657
		// (get) Token: 0x0600055D RID: 1373 RVA: 0x00004E5C File Offset: 0x0000305C
		// (set) Token: 0x0600055C RID: 1372 RVA: 0x00004E53 File Offset: 0x00003053
		public int? GongWenID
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

		// Token: 0x17000292 RID: 658
		// (get) Token: 0x0600055F RID: 1375 RVA: 0x00004E6D File Offset: 0x0000306D
		// (set) Token: 0x0600055E RID: 1374 RVA: 0x00004E64 File Offset: 0x00003064
		public Guid CheckUser
		{
			get
			{
				return this._checkuser;
			}
			set
			{
				this._checkuser = value;
			}
		}

		// Token: 0x17000293 RID: 659
		// (get) Token: 0x06000561 RID: 1377 RVA: 0x00004E7E File Offset: 0x0000307E
		// (set) Token: 0x06000560 RID: 1376 RVA: 0x00004E75 File Offset: 0x00003075
		public string CheckName
		{
			get
			{
				return this._checkname;
			}
			set
			{
				this._checkname = value;
			}
		}

		// Token: 0x17000294 RID: 660
		// (get) Token: 0x06000563 RID: 1379 RVA: 0x00004E8F File Offset: 0x0000308F
		// (set) Token: 0x06000562 RID: 1378 RVA: 0x00004E86 File Offset: 0x00003086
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

		// Token: 0x17000295 RID: 661
		// (get) Token: 0x06000565 RID: 1381 RVA: 0x00004EA0 File Offset: 0x000030A0
		// (set) Token: 0x06000564 RID: 1380 RVA: 0x00004E97 File Offset: 0x00003097
		public int? SchoolID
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

		// Token: 0x17000296 RID: 662
		// (get) Token: 0x06000567 RID: 1383 RVA: 0x00004EB1 File Offset: 0x000030B1
		// (set) Token: 0x06000566 RID: 1382 RVA: 0x00004EA8 File Offset: 0x000030A8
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

		// Token: 0x17000297 RID: 663
		// (get) Token: 0x06000569 RID: 1385 RVA: 0x00004EC2 File Offset: 0x000030C2
		// (set) Token: 0x06000568 RID: 1384 RVA: 0x00004EB9 File Offset: 0x000030B9
		public string SchoolName
		{
			get
			{
				return this._schoolname;
			}
			set
			{
				this._schoolname = value;
			}
		}

		// Token: 0x17000298 RID: 664
		// (get) Token: 0x0600056B RID: 1387 RVA: 0x00004ED3 File Offset: 0x000030D3
		// (set) Token: 0x0600056A RID: 1386 RVA: 0x00004ECA File Offset: 0x000030CA
		public DateTime? CheckTime
		{
			get
			{
				return this._checktime;
			}
			set
			{
				this._checktime = value;
			}
		}

		// Token: 0x17000299 RID: 665
		// (get) Token: 0x0600056D RID: 1389 RVA: 0x00004EE4 File Offset: 0x000030E4
		// (set) Token: 0x0600056C RID: 1388 RVA: 0x00004EDB File Offset: 0x000030DB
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

		// Token: 0x1700029A RID: 666
		// (get) Token: 0x0600056F RID: 1391 RVA: 0x00004EF5 File Offset: 0x000030F5
		// (set) Token: 0x0600056E RID: 1390 RVA: 0x00004EEC File Offset: 0x000030EC
		public string Remark
		{
			get
			{
				return this._remark;
			}
			set
			{
				this._remark = value;
			}
		}

		// Token: 0x1700029B RID: 667
		// (get) Token: 0x06000571 RID: 1393 RVA: 0x00004F06 File Offset: 0x00003106
		// (set) Token: 0x06000570 RID: 1392 RVA: 0x00004EFD File Offset: 0x000030FD
		public string UpLoadFile
		{
			get
			{
				return this._uploadfile;
			}
			set
			{
				this._uploadfile = value;
			}
		}

		// Token: 0x1700029C RID: 668
		// (get) Token: 0x06000573 RID: 1395 RVA: 0x00004F17 File Offset: 0x00003117
		// (set) Token: 0x06000572 RID: 1394 RVA: 0x00004F0E File Offset: 0x0000310E
		public bool IsToOther
		{
			get
			{
				return this._istoother;
			}
			set
			{
				this._istoother = value;
			}
		}

		// Token: 0x1700029D RID: 669
		// (get) Token: 0x06000575 RID: 1397 RVA: 0x00004F28 File Offset: 0x00003128
		// (set) Token: 0x06000574 RID: 1396 RVA: 0x00004F1F File Offset: 0x0000311F
		public string OtherID
		{
			get
			{
				return this._otherid;
			}
			set
			{
				this._otherid = value;
			}
		}

		// Token: 0x0400028F RID: 655
		private int _checkid;

		// Token: 0x04000290 RID: 656
		private int? _gongwenid;

		// Token: 0x04000291 RID: 657
		private Guid _checkuser;

		// Token: 0x04000292 RID: 658
		private string _checkname;

		// Token: 0x04000293 RID: 659
		private int? _liuchengid = new int?(0);

		// Token: 0x04000294 RID: 660
		private int? _schoolid;

		// Token: 0x04000295 RID: 661
		private string _schoolpath;

		// Token: 0x04000296 RID: 662
		private string _schoolname;

		// Token: 0x04000297 RID: 663
		private DateTime? _checktime;

		// Token: 0x04000298 RID: 664
		private bool _ispassed;

		// Token: 0x04000299 RID: 665
		private string _remark;

		// Token: 0x0400029A RID: 666
		private string _uploadfile;

		// Token: 0x0400029B RID: 667
		private bool _istoother;

		// Token: 0x0400029C RID: 668
		private string _otherid;

		// Token: 0x0400029D RID: 669
		private bool _isCheck;
	}
}
