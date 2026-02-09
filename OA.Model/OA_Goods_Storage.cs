using System;

namespace OA.Model
{
	// Token: 0x0200002F RID: 47
	[Serializable]
	public class OA_Goods_Storage
	{
		// Token: 0x170001FA RID: 506
		// (get) Token: 0x06000422 RID: 1058 RVA: 0x00004399 File Offset: 0x00002599
		// (set) Token: 0x06000421 RID: 1057 RVA: 0x00004390 File Offset: 0x00002590
		public int StorageID
		{
			get
			{
				return this._storageid;
			}
			set
			{
				this._storageid = value;
			}
		}

		// Token: 0x170001FB RID: 507
		// (get) Token: 0x06000424 RID: 1060 RVA: 0x000043AA File Offset: 0x000025AA
		// (set) Token: 0x06000423 RID: 1059 RVA: 0x000043A1 File Offset: 0x000025A1
		public int? StorageType
		{
			get
			{
				return this._storagetype;
			}
			set
			{
				this._storagetype = value;
			}
		}

		// Token: 0x170001FC RID: 508
		// (get) Token: 0x06000426 RID: 1062 RVA: 0x000043BB File Offset: 0x000025BB
		// (set) Token: 0x06000425 RID: 1061 RVA: 0x000043B2 File Offset: 0x000025B2
		public int? GoodsID
		{
			get
			{
				return this._goodsid;
			}
			set
			{
				this._goodsid = value;
			}
		}

		// Token: 0x170001FD RID: 509
		// (get) Token: 0x06000428 RID: 1064 RVA: 0x000043CC File Offset: 0x000025CC
		// (set) Token: 0x06000427 RID: 1063 RVA: 0x000043C3 File Offset: 0x000025C3
		public int? StorageCount
		{
			get
			{
				return this._storagecount;
			}
			set
			{
				this._storagecount = value;
			}
		}

		// Token: 0x170001FE RID: 510
		// (get) Token: 0x0600042A RID: 1066 RVA: 0x000043DD File Offset: 0x000025DD
		// (set) Token: 0x06000429 RID: 1065 RVA: 0x000043D4 File Offset: 0x000025D4
		public int? BeforeCount
		{
			get
			{
				return this._beforecount;
			}
			set
			{
				this._beforecount = value;
			}
		}

		// Token: 0x170001FF RID: 511
		// (get) Token: 0x0600042C RID: 1068 RVA: 0x000043EE File Offset: 0x000025EE
		// (set) Token: 0x0600042B RID: 1067 RVA: 0x000043E5 File Offset: 0x000025E5
		public int? AfterCount
		{
			get
			{
				return this._aftercount;
			}
			set
			{
				this._aftercount = value;
			}
		}

		// Token: 0x17000200 RID: 512
		// (get) Token: 0x0600042E RID: 1070 RVA: 0x000043FF File Offset: 0x000025FF
		// (set) Token: 0x0600042D RID: 1069 RVA: 0x000043F6 File Offset: 0x000025F6
		public Guid CreateUser
		{
			get
			{
				return this._createuser;
			}
			set
			{
				this._createuser = value;
			}
		}

		// Token: 0x17000201 RID: 513
		// (get) Token: 0x06000430 RID: 1072 RVA: 0x00004410 File Offset: 0x00002610
		// (set) Token: 0x0600042F RID: 1071 RVA: 0x00004407 File Offset: 0x00002607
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

		// Token: 0x17000202 RID: 514
		// (get) Token: 0x06000432 RID: 1074 RVA: 0x00004421 File Offset: 0x00002621
		// (set) Token: 0x06000431 RID: 1073 RVA: 0x00004418 File Offset: 0x00002618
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

		// Token: 0x17000203 RID: 515
		// (get) Token: 0x06000434 RID: 1076 RVA: 0x00004432 File Offset: 0x00002632
		// (set) Token: 0x06000433 RID: 1075 RVA: 0x00004429 File Offset: 0x00002629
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

		// Token: 0x17000204 RID: 516
		// (get) Token: 0x06000436 RID: 1078 RVA: 0x00004443 File Offset: 0x00002643
		// (set) Token: 0x06000435 RID: 1077 RVA: 0x0000443A File Offset: 0x0000263A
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

		// Token: 0x17000205 RID: 517
		// (get) Token: 0x06000438 RID: 1080 RVA: 0x00004454 File Offset: 0x00002654
		// (set) Token: 0x06000437 RID: 1079 RVA: 0x0000444B File Offset: 0x0000264B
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

		// Token: 0x040001FA RID: 506
		private int _storageid;

		// Token: 0x040001FB RID: 507
		private int? _storagetype;

		// Token: 0x040001FC RID: 508
		private int? _goodsid;

		// Token: 0x040001FD RID: 509
		private int? _storagecount;

		// Token: 0x040001FE RID: 510
		private int? _beforecount;

		// Token: 0x040001FF RID: 511
		private int? _aftercount;

		// Token: 0x04000200 RID: 512
		private Guid _createuser;

		// Token: 0x04000201 RID: 513
		private DateTime? _createtime;

		// Token: 0x04000202 RID: 514
		private bool _ischecked;

		// Token: 0x04000203 RID: 515
		private Guid _checkuser;

		// Token: 0x04000204 RID: 516
		private DateTime? _checktime;

		// Token: 0x04000205 RID: 517
		private bool _isover;
	}
}
