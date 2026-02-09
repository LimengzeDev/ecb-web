using System;

namespace OA.Model
{
	// Token: 0x02000025 RID: 37
	[Serializable]
	public class OA_GongWen_Outer_View
	{
		// Token: 0x17000163 RID: 355
		// (get) Token: 0x060002EA RID: 746 RVA: 0x00003932 File Offset: 0x00001B32
		// (set) Token: 0x060002E9 RID: 745 RVA: 0x00003929 File Offset: 0x00001B29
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

		// Token: 0x17000164 RID: 356
		// (get) Token: 0x060002EC RID: 748 RVA: 0x00003943 File Offset: 0x00001B43
		// (set) Token: 0x060002EB RID: 747 RVA: 0x0000393A File Offset: 0x00001B3A
		public int ColumnId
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

		// Token: 0x17000165 RID: 357
		// (get) Token: 0x060002EE RID: 750 RVA: 0x00003954 File Offset: 0x00001B54
		// (set) Token: 0x060002ED RID: 749 RVA: 0x0000394B File Offset: 0x00001B4B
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

		// Token: 0x17000166 RID: 358
		// (get) Token: 0x060002F0 RID: 752 RVA: 0x00003965 File Offset: 0x00001B65
		// (set) Token: 0x060002EF RID: 751 RVA: 0x0000395C File Offset: 0x00001B5C
		public Guid GongWenId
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

		// Token: 0x17000167 RID: 359
		// (get) Token: 0x060002F2 RID: 754 RVA: 0x00003976 File Offset: 0x00001B76
		// (set) Token: 0x060002F1 RID: 753 RVA: 0x0000396D File Offset: 0x00001B6D
		public Guid Viewer
		{
			get
			{
				return this._viewer;
			}
			set
			{
				this._viewer = value;
			}
		}

		// Token: 0x17000168 RID: 360
		// (get) Token: 0x060002F4 RID: 756 RVA: 0x00003987 File Offset: 0x00001B87
		// (set) Token: 0x060002F3 RID: 755 RVA: 0x0000397E File Offset: 0x00001B7E
		public string ViewerType
		{
			get
			{
				return this._viewertype;
			}
			set
			{
				this._viewertype = value;
			}
		}

		// Token: 0x17000169 RID: 361
		// (get) Token: 0x060002F6 RID: 758 RVA: 0x00003998 File Offset: 0x00001B98
		// (set) Token: 0x060002F5 RID: 757 RVA: 0x0000398F File Offset: 0x00001B8F
		public string Mark
		{
			get
			{
				return this._mark;
			}
			set
			{
				this._mark = value;
			}
		}

		// Token: 0x1700016A RID: 362
		// (get) Token: 0x060002F8 RID: 760 RVA: 0x000039A9 File Offset: 0x00001BA9
		// (set) Token: 0x060002F7 RID: 759 RVA: 0x000039A0 File Offset: 0x00001BA0
		public string JZMark
		{
			get
			{
				return this._jzmark;
			}
			set
			{
				this._jzmark = value;
			}
		}

		// Token: 0x1700016B RID: 363
		// (get) Token: 0x060002FA RID: 762 RVA: 0x000039BA File Offset: 0x00001BBA
		// (set) Token: 0x060002F9 RID: 761 RVA: 0x000039B1 File Offset: 0x00001BB1
		public string FJZMark
		{
			get
			{
				return this._fjzmark;
			}
			set
			{
				this._fjzmark = value;
			}
		}

		// Token: 0x1700016C RID: 364
		// (get) Token: 0x060002FC RID: 764 RVA: 0x000039CB File Offset: 0x00001BCB
		// (set) Token: 0x060002FB RID: 763 RVA: 0x000039C2 File Offset: 0x00001BC2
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

		// Token: 0x1700016D RID: 365
		// (get) Token: 0x060002FE RID: 766 RVA: 0x000039DC File Offset: 0x00001BDC
		// (set) Token: 0x060002FD RID: 765 RVA: 0x000039D3 File Offset: 0x00001BD3
		public DateTime CreatTime
		{
			get
			{
				return this._creattime;
			}
			set
			{
				this._creattime = value;
			}
		}

		// Token: 0x1700016E RID: 366
		// (get) Token: 0x06000300 RID: 768 RVA: 0x000039ED File Offset: 0x00001BED
		// (set) Token: 0x060002FF RID: 767 RVA: 0x000039E4 File Offset: 0x00001BE4
		public Guid Creator
		{
			get
			{
				return this._creator;
			}
			set
			{
				this._creator = value;
			}
		}

		// Token: 0x1700016F RID: 367
		// (get) Token: 0x06000302 RID: 770 RVA: 0x000039FE File Offset: 0x00001BFE
		// (set) Token: 0x06000301 RID: 769 RVA: 0x000039F5 File Offset: 0x00001BF5
		public int IsRead
		{
			get
			{
				return this._isread;
			}
			set
			{
				this._isread = value;
			}
		}

		// Token: 0x17000170 RID: 368
		// (get) Token: 0x06000304 RID: 772 RVA: 0x00003A0F File Offset: 0x00001C0F
		// (set) Token: 0x06000303 RID: 771 RVA: 0x00003A06 File Offset: 0x00001C06
		public DateTime? ReadTime
		{
			get
			{
				return this._readtime;
			}
			set
			{
				this._readtime = value;
			}
		}

		// Token: 0x17000171 RID: 369
		// (get) Token: 0x06000306 RID: 774 RVA: 0x00003A20 File Offset: 0x00001C20
		// (set) Token: 0x06000305 RID: 773 RVA: 0x00003A17 File Offset: 0x00001C17
		public int Node
		{
			get
			{
				return this._node;
			}
			set
			{
				this._node = value;
			}
		}

		// Token: 0x04000163 RID: 355
		private Guid _id;

		// Token: 0x04000164 RID: 356
		private int _columnid;

		// Token: 0x04000165 RID: 357
		private string _columnpath;

		// Token: 0x04000166 RID: 358
		private Guid _gongwenid;

		// Token: 0x04000167 RID: 359
		private Guid _viewer;

		// Token: 0x04000168 RID: 360
		private string _viewertype;

		// Token: 0x04000169 RID: 361
		private string _mark;

		// Token: 0x0400016A RID: 362
		private string _jzmark;

		// Token: 0x0400016B RID: 363
		private string _fjzmark;

		// Token: 0x0400016C RID: 364
		private DateTime? _updatetime;

		// Token: 0x0400016D RID: 365
		private DateTime _creattime;

		// Token: 0x0400016E RID: 366
		private Guid _creator;

		// Token: 0x0400016F RID: 367
		private int _isread;

		// Token: 0x04000170 RID: 368
		private DateTime? _readtime;

		// Token: 0x04000171 RID: 369
		private int _node;
	}
}
