using System;

namespace ECB.PC.Model
{
	// Token: 0x02000022 RID: 34
	[Serializable]
	public class ecb_place
	{
		// Token: 0x17000145 RID: 325
		// (get) Token: 0x060002AB RID: 683 RVA: 0x00004D38 File Offset: 0x00002F38
		// (set) Token: 0x060002AA RID: 682 RVA: 0x00004D2C File Offset: 0x00002F2C
		public Guid Id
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

		// Token: 0x17000146 RID: 326
		// (get) Token: 0x060002AD RID: 685 RVA: 0x00004D5C File Offset: 0x00002F5C
		// (set) Token: 0x060002AC RID: 684 RVA: 0x00004D50 File Offset: 0x00002F50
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

		// Token: 0x17000147 RID: 327
		// (get) Token: 0x060002AF RID: 687 RVA: 0x00004D80 File Offset: 0x00002F80
		// (set) Token: 0x060002AE RID: 686 RVA: 0x00004D74 File Offset: 0x00002F74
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

		// Token: 0x17000148 RID: 328
		// (get) Token: 0x060002B1 RID: 689 RVA: 0x00004DA4 File Offset: 0x00002FA4
		// (set) Token: 0x060002B0 RID: 688 RVA: 0x00004D98 File Offset: 0x00002F98
		public string Code
		{
			get
			{
				return this._code;
			}
			set
			{
				this._code = value;
			}
		}

		// Token: 0x17000149 RID: 329
		// (get) Token: 0x060002B3 RID: 691 RVA: 0x00004DC8 File Offset: 0x00002FC8
		// (set) Token: 0x060002B2 RID: 690 RVA: 0x00004DBC File Offset: 0x00002FBC
		public string Name
		{
			get
			{
				return this._name;
			}
			set
			{
				this._name = value;
			}
		}

		// Token: 0x1700014A RID: 330
		// (get) Token: 0x060002B5 RID: 693 RVA: 0x00004DEC File Offset: 0x00002FEC
		// (set) Token: 0x060002B4 RID: 692 RVA: 0x00004DE0 File Offset: 0x00002FE0
		public string ShortName
		{
			get
			{
				return this._shortname;
			}
			set
			{
				this._shortname = value;
			}
		}

		// Token: 0x1700014B RID: 331
		// (get) Token: 0x060002B7 RID: 695 RVA: 0x00004E10 File Offset: 0x00003010
		// (set) Token: 0x060002B6 RID: 694 RVA: 0x00004E04 File Offset: 0x00003004
		public string Location
		{
			get
			{
				return this._location;
			}
			set
			{
				this._location = value;
			}
		}

		// Token: 0x1700014C RID: 332
		// (get) Token: 0x060002B9 RID: 697 RVA: 0x00004E34 File Offset: 0x00003034
		// (set) Token: 0x060002B8 RID: 696 RVA: 0x00004E28 File Offset: 0x00003028
		public string CategoryCode
		{
			get
			{
				return this._categorycode;
			}
			set
			{
				this._categorycode = value;
			}
		}

		// Token: 0x1700014D RID: 333
		// (get) Token: 0x060002BB RID: 699 RVA: 0x00004E58 File Offset: 0x00003058
		// (set) Token: 0x060002BA RID: 698 RVA: 0x00004E4C File Offset: 0x0000304C
		public int? MaxNum
		{
			get
			{
				return this._maxnum;
			}
			set
			{
				this._maxnum = value;
			}
		}

		// Token: 0x1700014E RID: 334
		// (get) Token: 0x060002BD RID: 701 RVA: 0x00004E7C File Offset: 0x0000307C
		// (set) Token: 0x060002BC RID: 700 RVA: 0x00004E70 File Offset: 0x00003070
		public int SortID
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

		// Token: 0x1700014F RID: 335
		// (get) Token: 0x060002BF RID: 703 RVA: 0x00004EA0 File Offset: 0x000030A0
		// (set) Token: 0x060002BE RID: 702 RVA: 0x00004E94 File Offset: 0x00003094
		public Guid ManageUserId
		{
			get
			{
				return this._manageuserid;
			}
			set
			{
				this._manageuserid = value;
			}
		}

		// Token: 0x17000150 RID: 336
		// (get) Token: 0x060002C1 RID: 705 RVA: 0x00004EC4 File Offset: 0x000030C4
		// (set) Token: 0x060002C0 RID: 704 RVA: 0x00004EB8 File Offset: 0x000030B8
		public string PlaceDesc
		{
			get
			{
				return this._placedesc;
			}
			set
			{
				this._placedesc = value;
			}
		}

		// Token: 0x17000151 RID: 337
		// (get) Token: 0x060002C3 RID: 707 RVA: 0x00004EE8 File Offset: 0x000030E8
		// (set) Token: 0x060002C2 RID: 706 RVA: 0x00004EDC File Offset: 0x000030DC
		public string ImgUrls
		{
			get
			{
				return this._imgurls;
			}
			set
			{
				this._imgurls = value;
			}
		}

		// Token: 0x0400014B RID: 331
		private Guid _id;

		// Token: 0x0400014C RID: 332
		private int? _columnid;

		// Token: 0x0400014D RID: 333
		private string _columnpath;

		// Token: 0x0400014E RID: 334
		private string _code;

		// Token: 0x0400014F RID: 335
		private string _name;

		// Token: 0x04000150 RID: 336
		private string _shortname;

		// Token: 0x04000151 RID: 337
		private string _location;

		// Token: 0x04000152 RID: 338
		private string _categorycode;

		// Token: 0x04000153 RID: 339
		private int? _maxnum;

		// Token: 0x04000154 RID: 340
		private int _sortid;

		// Token: 0x04000155 RID: 341
		private Guid _manageuserid;

		// Token: 0x04000156 RID: 342
		private string _placedesc;

		// Token: 0x04000157 RID: 343
		private string _imgurls;
	}
}
