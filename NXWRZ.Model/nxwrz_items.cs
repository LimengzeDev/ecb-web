using System;

namespace NXWRZ.Model
{
	// Token: 0x02000009 RID: 9
	[Serializable]
	public class nxwrz_items
	{
		// Token: 0x17000031 RID: 49
		// (get) Token: 0x0600006A RID: 106 RVA: 0x000023C9 File Offset: 0x000005C9
		// (set) Token: 0x06000069 RID: 105 RVA: 0x000023C0 File Offset: 0x000005C0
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

		// Token: 0x17000032 RID: 50
		// (get) Token: 0x0600006C RID: 108 RVA: 0x000023DA File Offset: 0x000005DA
		// (set) Token: 0x0600006B RID: 107 RVA: 0x000023D1 File Offset: 0x000005D1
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

		// Token: 0x17000033 RID: 51
		// (get) Token: 0x0600006E RID: 110 RVA: 0x000023EB File Offset: 0x000005EB
		// (set) Token: 0x0600006D RID: 109 RVA: 0x000023E2 File Offset: 0x000005E2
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

		// Token: 0x17000034 RID: 52
		// (get) Token: 0x06000070 RID: 112 RVA: 0x000023FC File Offset: 0x000005FC
		// (set) Token: 0x0600006F RID: 111 RVA: 0x000023F3 File Offset: 0x000005F3
		public string GradeCode
		{
			get
			{
				return this._gradecode;
			}
			set
			{
				this._gradecode = value;
			}
		}

		// Token: 0x17000035 RID: 53
		// (get) Token: 0x06000072 RID: 114 RVA: 0x0000240D File Offset: 0x0000060D
		// (set) Token: 0x06000071 RID: 113 RVA: 0x00002404 File Offset: 0x00000604
		public string ItemType
		{
			get
			{
				return this._itemtype;
			}
			set
			{
				this._itemtype = value;
			}
		}

		// Token: 0x17000036 RID: 54
		// (get) Token: 0x06000074 RID: 116 RVA: 0x0000241E File Offset: 0x0000061E
		// (set) Token: 0x06000073 RID: 115 RVA: 0x00002415 File Offset: 0x00000615
		public string Description
		{
			get
			{
				return this._description;
			}
			set
			{
				this._description = value;
			}
		}

		// Token: 0x17000037 RID: 55
		// (get) Token: 0x06000076 RID: 118 RVA: 0x0000242F File Offset: 0x0000062F
		// (set) Token: 0x06000075 RID: 117 RVA: 0x00002426 File Offset: 0x00000626
		public string SortType
		{
			get
			{
				return this._sorttype;
			}
			set
			{
				this._sorttype = value;
			}
		}

		// Token: 0x17000038 RID: 56
		// (get) Token: 0x06000078 RID: 120 RVA: 0x00002440 File Offset: 0x00000640
		// (set) Token: 0x06000077 RID: 119 RVA: 0x00002437 File Offset: 0x00000637
		public int? OrderId
		{
			get
			{
				return this._orderid;
			}
			set
			{
				this._orderid = value;
			}
		}

		// Token: 0x17000039 RID: 57
		// (get) Token: 0x06000079 RID: 121 RVA: 0x00002448 File Offset: 0x00000648
		// (set) Token: 0x0600007A RID: 122 RVA: 0x00002450 File Offset: 0x00000650
		public string Category
		{
			get
			{
				return this._category;
			}
			set
			{
				this._category = value;
			}
		}

		// Token: 0x1700003A RID: 58
		// (get) Token: 0x0600007C RID: 124 RVA: 0x00002462 File Offset: 0x00000662
		// (set) Token: 0x0600007B RID: 123 RVA: 0x00002459 File Offset: 0x00000659
		public bool IsSta
		{
			get
			{
				return this._issta;
			}
			set
			{
				this._issta = value;
			}
		}

		// Token: 0x1700003B RID: 59
		// (get) Token: 0x0600007D RID: 125 RVA: 0x0000246A File Offset: 0x0000066A
		// (set) Token: 0x0600007E RID: 126 RVA: 0x00002472 File Offset: 0x00000672
		public int DefaultValue
		{
			get
			{
				return this._defaultvalue;
			}
			set
			{
				this._defaultvalue = value;
			}
		}

		// Token: 0x1700003C RID: 60
		// (get) Token: 0x0600007F RID: 127 RVA: 0x0000247B File Offset: 0x0000067B
		// (set) Token: 0x06000080 RID: 128 RVA: 0x00002483 File Offset: 0x00000683
		public int MinValue
		{
			get
			{
				return this._minvalue;
			}
			set
			{
				this._minvalue = value;
			}
		}

		// Token: 0x1700003D RID: 61
		// (get) Token: 0x06000081 RID: 129 RVA: 0x0000248C File Offset: 0x0000068C
		// (set) Token: 0x06000082 RID: 130 RVA: 0x00002494 File Offset: 0x00000694
		public int MaxValue
		{
			get
			{
				return this._maxvalue;
			}
			set
			{
				this._maxvalue = value;
			}
		}

		// Token: 0x04000031 RID: 49
		private Guid _id;

		// Token: 0x04000032 RID: 50
		private int? _columnid;

		// Token: 0x04000033 RID: 51
		private string _columnpath;

		// Token: 0x04000034 RID: 52
		private string _gradecode;

		// Token: 0x04000035 RID: 53
		private string _itemtype;

		// Token: 0x04000036 RID: 54
		private string _description;

		// Token: 0x04000037 RID: 55
		private string _sorttype;

		// Token: 0x04000038 RID: 56
		private int? _orderid;

		// Token: 0x04000039 RID: 57
		private string _category;

		// Token: 0x0400003A RID: 58
		private bool _issta;

		// Token: 0x0400003B RID: 59
		private int _defaultvalue;

		// Token: 0x0400003C RID: 60
		private int _minvalue;

		// Token: 0x0400003D RID: 61
		private int _maxvalue;
	}
}
