using System;

namespace OA.Model
{
	// Token: 0x0200002E RID: 46
	[Serializable]
	public class OA_Goods_RepairType
	{
		// Token: 0x170001F1 RID: 497
		// (get) Token: 0x0600040F RID: 1039 RVA: 0x000042F8 File Offset: 0x000024F8
		// (set) Token: 0x0600040E RID: 1038 RVA: 0x000042EF File Offset: 0x000024EF
		public int TypeID
		{
			get
			{
				return this._typeid;
			}
			set
			{
				this._typeid = value;
			}
		}

		// Token: 0x170001F2 RID: 498
		// (get) Token: 0x06000411 RID: 1041 RVA: 0x00004309 File Offset: 0x00002509
		// (set) Token: 0x06000410 RID: 1040 RVA: 0x00004300 File Offset: 0x00002500
		public string TypeNo
		{
			get
			{
				return this._typeno;
			}
			set
			{
				this._typeno = value;
			}
		}

		// Token: 0x170001F3 RID: 499
		// (get) Token: 0x06000413 RID: 1043 RVA: 0x0000431A File Offset: 0x0000251A
		// (set) Token: 0x06000412 RID: 1042 RVA: 0x00004311 File Offset: 0x00002511
		public string TypeName
		{
			get
			{
				return this._typename;
			}
			set
			{
				this._typename = value;
			}
		}

		// Token: 0x170001F4 RID: 500
		// (get) Token: 0x06000415 RID: 1045 RVA: 0x0000432B File Offset: 0x0000252B
		// (set) Token: 0x06000414 RID: 1044 RVA: 0x00004322 File Offset: 0x00002522
		public int? StyleID
		{
			get
			{
				return this._styleid;
			}
			set
			{
				this._styleid = value;
			}
		}

		// Token: 0x170001F5 RID: 501
		// (get) Token: 0x06000417 RID: 1047 RVA: 0x0000433C File Offset: 0x0000253C
		// (set) Token: 0x06000416 RID: 1046 RVA: 0x00004333 File Offset: 0x00002533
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

		// Token: 0x170001F6 RID: 502
		// (get) Token: 0x06000419 RID: 1049 RVA: 0x0000434D File Offset: 0x0000254D
		// (set) Token: 0x06000418 RID: 1048 RVA: 0x00004344 File Offset: 0x00002544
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

		// Token: 0x170001F7 RID: 503
		// (get) Token: 0x0600041B RID: 1051 RVA: 0x0000435E File Offset: 0x0000255E
		// (set) Token: 0x0600041A RID: 1050 RVA: 0x00004355 File Offset: 0x00002555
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

		// Token: 0x170001F8 RID: 504
		// (get) Token: 0x0600041D RID: 1053 RVA: 0x0000436F File Offset: 0x0000256F
		// (set) Token: 0x0600041C RID: 1052 RVA: 0x00004366 File Offset: 0x00002566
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

		// Token: 0x170001F9 RID: 505
		// (get) Token: 0x0600041F RID: 1055 RVA: 0x00004380 File Offset: 0x00002580
		// (set) Token: 0x0600041E RID: 1054 RVA: 0x00004377 File Offset: 0x00002577
		public int? SortID
		{
			get
			{
				return this._sortid;
			}
			set
			{
				this._sortid = value;
			}
		}

		// Token: 0x040001F1 RID: 497
		private int _typeid;

		// Token: 0x040001F2 RID: 498
		private string _typeno;

		// Token: 0x040001F3 RID: 499
		private string _typename;

		// Token: 0x040001F4 RID: 500
		private int? _styleid;

		// Token: 0x040001F5 RID: 501
		private Guid _createuser;

		// Token: 0x040001F6 RID: 502
		private DateTime? _createtime;

		// Token: 0x040001F7 RID: 503
		private int? _columnid;

		// Token: 0x040001F8 RID: 504
		private string _columnpath;

		// Token: 0x040001F9 RID: 505
		private int? _sortid;
	}
}
