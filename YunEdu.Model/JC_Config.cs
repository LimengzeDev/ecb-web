using System;

namespace YunEdu.Model
{
	// Token: 0x0200001A RID: 26
	[Serializable]
	public class JC_Config
	{
		// Token: 0x1700015C RID: 348
		// (get) Token: 0x060002D0 RID: 720 RVA: 0x00003833 File Offset: 0x00002833
		// (set) Token: 0x060002D1 RID: 721 RVA: 0x0000383B File Offset: 0x0000283B
		public string ApiUrl { get; set; }

		// Token: 0x1700015D RID: 349
		// (get) Token: 0x060002D3 RID: 723 RVA: 0x0000384D File Offset: 0x0000284D
		// (set) Token: 0x060002D2 RID: 722 RVA: 0x00003844 File Offset: 0x00002844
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

		// Token: 0x1700015E RID: 350
		// (get) Token: 0x060002D5 RID: 725 RVA: 0x0000385E File Offset: 0x0000285E
		// (set) Token: 0x060002D4 RID: 724 RVA: 0x00003855 File Offset: 0x00002855
		public int AreaId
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

		// Token: 0x1700015F RID: 351
		// (get) Token: 0x060002D7 RID: 727 RVA: 0x0000386F File Offset: 0x0000286F
		// (set) Token: 0x060002D6 RID: 726 RVA: 0x00003866 File Offset: 0x00002866
		public string DomainName
		{
			get
			{
				return this._domainname;
			}
			set
			{
				this._domainname = value;
			}
		}

		// Token: 0x17000160 RID: 352
		// (get) Token: 0x060002D9 RID: 729 RVA: 0x00003880 File Offset: 0x00002880
		// (set) Token: 0x060002D8 RID: 728 RVA: 0x00003877 File Offset: 0x00002877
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

		// Token: 0x17000161 RID: 353
		// (get) Token: 0x060002DB RID: 731 RVA: 0x00003891 File Offset: 0x00002891
		// (set) Token: 0x060002DA RID: 730 RVA: 0x00003888 File Offset: 0x00002888
		public string RegisterCode
		{
			get
			{
				return this._registercode;
			}
			set
			{
				this._registercode = value;
			}
		}

		// Token: 0x17000162 RID: 354
		// (get) Token: 0x060002DD RID: 733 RVA: 0x000038A2 File Offset: 0x000028A2
		// (set) Token: 0x060002DC RID: 732 RVA: 0x00003899 File Offset: 0x00002899
		public string Indate
		{
			get
			{
				return this._indate;
			}
			set
			{
				this._indate = value;
			}
		}

		// Token: 0x17000163 RID: 355
		// (get) Token: 0x060002DF RID: 735 RVA: 0x000038B3 File Offset: 0x000028B3
		// (set) Token: 0x060002DE RID: 734 RVA: 0x000038AA File Offset: 0x000028AA
		public bool IsEnabledModifyPwd
		{
			get
			{
				return this._isenabledmodifypwd;
			}
			set
			{
				this._isenabledmodifypwd = value;
			}
		}

		// Token: 0x17000164 RID: 356
		// (get) Token: 0x060002E1 RID: 737 RVA: 0x000038C4 File Offset: 0x000028C4
		// (set) Token: 0x060002E0 RID: 736 RVA: 0x000038BB File Offset: 0x000028BB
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

		// Token: 0x17000165 RID: 357
		// (get) Token: 0x060002E3 RID: 739 RVA: 0x000038D5 File Offset: 0x000028D5
		// (set) Token: 0x060002E2 RID: 738 RVA: 0x000038CC File Offset: 0x000028CC
		public string SystemName
		{
			get
			{
				return this._SystemName;
			}
			set
			{
				this._SystemName = value;
			}
		}

		// Token: 0x17000166 RID: 358
		// (get) Token: 0x060002E5 RID: 741 RVA: 0x000038E6 File Offset: 0x000028E6
		// (set) Token: 0x060002E4 RID: 740 RVA: 0x000038DD File Offset: 0x000028DD
		public bool IsEnableWelcome
		{
			get
			{
				return this._isEnableWelcome;
			}
			set
			{
				this._isEnableWelcome = value;
			}
		}

		// Token: 0x17000167 RID: 359
		// (get) Token: 0x060002E7 RID: 743 RVA: 0x000038F7 File Offset: 0x000028F7
		// (set) Token: 0x060002E6 RID: 742 RVA: 0x000038EE File Offset: 0x000028EE
		public string UseVersion
		{
			get
			{
				return this._UseVersion;
			}
			set
			{
				this._UseVersion = value;
			}
		}

		// Token: 0x17000168 RID: 360
		// (get) Token: 0x060002E9 RID: 745 RVA: 0x00003908 File Offset: 0x00002908
		// (set) Token: 0x060002E8 RID: 744 RVA: 0x000038FF File Offset: 0x000028FF
		public string AuthResult
		{
			get
			{
				return this._AuthResult;
			}
			set
			{
				this._AuthResult = value;
			}
		}

		// Token: 0x17000169 RID: 361
		// (get) Token: 0x060002EA RID: 746 RVA: 0x00003910 File Offset: 0x00002910
		// (set) Token: 0x060002EB RID: 747 RVA: 0x00003918 File Offset: 0x00002918
		public string SchoolIds
		{
			get
			{
				return this._schoolIds;
			}
			set
			{
				this._schoolIds = value;
			}
		}

		// Token: 0x1700016A RID: 362
		// (get) Token: 0x060002EC RID: 748 RVA: 0x00003921 File Offset: 0x00002921
		// (set) Token: 0x060002ED RID: 749 RVA: 0x00003929 File Offset: 0x00002929
		public int FaceModule
		{
			get
			{
				return this._faceModule;
			}
			set
			{
				this._faceModule = value;
			}
		}

		// Token: 0x1700016B RID: 363
		// (get) Token: 0x060002EE RID: 750 RVA: 0x00003932 File Offset: 0x00002932
		// (set) Token: 0x060002EF RID: 751 RVA: 0x0000393A File Offset: 0x0000293A
		public string HKFace
		{
			get
			{
				return this._hkFace;
			}
			set
			{
				this._hkFace = value;
			}
		}

		// Token: 0x1700016C RID: 364
		// (get) Token: 0x060002F0 RID: 752 RVA: 0x00003943 File Offset: 0x00002943
		// (set) Token: 0x060002F1 RID: 753 RVA: 0x0000394B File Offset: 0x0000294B
		public string BaiduFace
		{
			get
			{
				return this._baiduFace;
			}
			set
			{
				this._baiduFace = value;
			}
		}

		// Token: 0x0400015E RID: 350
		private Guid _id;

		// Token: 0x0400015F RID: 351
		private int _areaid;

		// Token: 0x04000160 RID: 352
		private string _domainname;

		// Token: 0x04000161 RID: 353
		private bool _isenabled;

		// Token: 0x04000162 RID: 354
		private string _registercode;

		// Token: 0x04000163 RID: 355
		private string _indate;

		// Token: 0x04000164 RID: 356
		private bool _isenabledmodifypwd;

		// Token: 0x04000165 RID: 357
		private string _areapath;

		// Token: 0x04000166 RID: 358
		private string _SystemName;

		// Token: 0x04000167 RID: 359
		private bool _isEnableWelcome;

		// Token: 0x04000168 RID: 360
		private string _UseVersion;

		// Token: 0x04000169 RID: 361
		private string _AuthResult;

		// Token: 0x0400016A RID: 362
		private string _schoolIds;

		// Token: 0x0400016B RID: 363
		private int _faceModule;

		// Token: 0x0400016C RID: 364
		private string _hkFace;

		// Token: 0x0400016D RID: 365
		private string _baiduFace;
	}
}
