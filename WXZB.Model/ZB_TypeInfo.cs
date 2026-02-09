using System;

namespace WXZB.Model
{
	// Token: 0x0200001C RID: 28
	[Serializable]
	public class ZB_TypeInfo
	{
		// Token: 0x1700013E RID: 318
		// (get) Token: 0x06000297 RID: 663 RVA: 0x00004E00 File Offset: 0x00003000
		// (set) Token: 0x06000296 RID: 662 RVA: 0x00004DF3 File Offset: 0x00002FF3
		public int Id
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

		// Token: 0x1700013F RID: 319
		// (get) Token: 0x06000299 RID: 665 RVA: 0x00004E24 File Offset: 0x00003024
		// (set) Token: 0x06000298 RID: 664 RVA: 0x00004E18 File Offset: 0x00003018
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

		// Token: 0x17000140 RID: 320
		// (get) Token: 0x0600029B RID: 667 RVA: 0x00004E48 File Offset: 0x00003048
		// (set) Token: 0x0600029A RID: 666 RVA: 0x00004E3C File Offset: 0x0000303C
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

		// Token: 0x17000141 RID: 321
		// (get) Token: 0x0600029D RID: 669 RVA: 0x00004E6C File Offset: 0x0000306C
		// (set) Token: 0x0600029C RID: 668 RVA: 0x00004E60 File Offset: 0x00003060
		public string GroupCode
		{
			get
			{
				return this._groupcode;
			}
			set
			{
				this._groupcode = value;
			}
		}

		// Token: 0x17000142 RID: 322
		// (get) Token: 0x0600029F RID: 671 RVA: 0x00004E90 File Offset: 0x00003090
		// (set) Token: 0x0600029E RID: 670 RVA: 0x00004E84 File Offset: 0x00003084
		public bool IsPublish
		{
			get
			{
				return this._ispublish;
			}
			set
			{
				this._ispublish = value;
			}
		}

		// Token: 0x17000143 RID: 323
		// (get) Token: 0x060002A1 RID: 673 RVA: 0x00004EB4 File Offset: 0x000030B4
		// (set) Token: 0x060002A0 RID: 672 RVA: 0x00004EA8 File Offset: 0x000030A8
		public int? ParentID
		{
			get
			{
				return this._parentid;
			}
			set
			{
				this._parentid = value;
			}
		}

		// Token: 0x17000144 RID: 324
		// (get) Token: 0x060002A3 RID: 675 RVA: 0x00004ED8 File Offset: 0x000030D8
		// (set) Token: 0x060002A2 RID: 674 RVA: 0x00004ECC File Offset: 0x000030CC
		public string TypePath
		{
			get
			{
				return this._typepath;
			}
			set
			{
				this._typepath = value;
			}
		}

		// Token: 0x17000145 RID: 325
		// (get) Token: 0x060002A5 RID: 677 RVA: 0x00004EFC File Offset: 0x000030FC
		// (set) Token: 0x060002A4 RID: 676 RVA: 0x00004EF0 File Offset: 0x000030F0
		public int? TypeDepth
		{
			get
			{
				return this._typedepth;
			}
			set
			{
				this._typedepth = value;
			}
		}

		// Token: 0x17000146 RID: 326
		// (get) Token: 0x060002A7 RID: 679 RVA: 0x00004F20 File Offset: 0x00003120
		// (set) Token: 0x060002A6 RID: 678 RVA: 0x00004F14 File Offset: 0x00003114
		public int? TypeOrder
		{
			get
			{
				return this._typeorder;
			}
			set
			{
				this._typeorder = value;
			}
		}

		// Token: 0x17000147 RID: 327
		// (get) Token: 0x060002A9 RID: 681 RVA: 0x00004F44 File Offset: 0x00003144
		// (set) Token: 0x060002A8 RID: 680 RVA: 0x00004F38 File Offset: 0x00003138
		public string TypeDesc
		{
			get
			{
				return this._typedesc;
			}
			set
			{
				this._typedesc = value;
			}
		}

		// Token: 0x17000148 RID: 328
		// (get) Token: 0x060002AB RID: 683 RVA: 0x00004F68 File Offset: 0x00003168
		// (set) Token: 0x060002AA RID: 682 RVA: 0x00004F5C File Offset: 0x0000315C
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

		// Token: 0x17000149 RID: 329
		// (get) Token: 0x060002AD RID: 685 RVA: 0x00004F8C File Offset: 0x0000318C
		// (set) Token: 0x060002AC RID: 684 RVA: 0x00004F80 File Offset: 0x00003180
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

		// Token: 0x1700014A RID: 330
		// (get) Token: 0x060002AF RID: 687 RVA: 0x00004FB0 File Offset: 0x000031B0
		// (set) Token: 0x060002AE RID: 686 RVA: 0x00004FA4 File Offset: 0x000031A4
		public string Units
		{
			get
			{
				return this._units;
			}
			set
			{
				this._units = value;
			}
		}

		// Token: 0x1700014B RID: 331
		// (get) Token: 0x060002B1 RID: 689 RVA: 0x00004FD4 File Offset: 0x000031D4
		// (set) Token: 0x060002B0 RID: 688 RVA: 0x00004FC8 File Offset: 0x000031C8
		public decimal? Price
		{
			get
			{
				return this._price;
			}
			set
			{
				this._price = value;
			}
		}

		// Token: 0x1700014C RID: 332
		// (get) Token: 0x060002B3 RID: 691 RVA: 0x00004FF8 File Offset: 0x000031F8
		// (set) Token: 0x060002B2 RID: 690 RVA: 0x00004FEC File Offset: 0x000031EC
		public string EduStageCode
		{
			get
			{
				return this._edustagecode;
			}
			set
			{
				this._edustagecode = value;
			}
		}

		// Token: 0x1700014D RID: 333
		// (get) Token: 0x060002B5 RID: 693 RVA: 0x0000501C File Offset: 0x0000321C
		// (set) Token: 0x060002B4 RID: 692 RVA: 0x00005010 File Offset: 0x00003210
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

		// Token: 0x1700014E RID: 334
		// (get) Token: 0x060002B7 RID: 695 RVA: 0x00005040 File Offset: 0x00003240
		// (set) Token: 0x060002B6 RID: 694 RVA: 0x00005034 File Offset: 0x00003234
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

		// Token: 0x04000141 RID: 321
		private int _id;

		// Token: 0x04000142 RID: 322
		private string _typename;

		// Token: 0x04000143 RID: 323
		private string _typecode;

		// Token: 0x04000144 RID: 324
		private string _groupcode;

		// Token: 0x04000145 RID: 325
		private bool _ispublish;

		// Token: 0x04000146 RID: 326
		private int? _parentid;

		// Token: 0x04000147 RID: 327
		private string _typepath;

		// Token: 0x04000148 RID: 328
		private int? _typedepth;

		// Token: 0x04000149 RID: 329
		private int? _typeorder;

		// Token: 0x0400014A RID: 330
		private string _typedesc;

		// Token: 0x0400014B RID: 331
		private string _columnpath;

		// Token: 0x0400014C RID: 332
		private int? _columnid;

		// Token: 0x0400014D RID: 333
		private string _units;

		// Token: 0x0400014E RID: 334
		private decimal? _price;

		// Token: 0x0400014F RID: 335
		private string _edustagecode;

		// Token: 0x04000150 RID: 336
		private DateTime? _createtime;

		// Token: 0x04000151 RID: 337
		private Guid _createuser;

		// Token: 0x04000152 RID: 338
		public string ModelSize;
	}
}
