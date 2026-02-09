using System;

namespace YunEdu.Model
{
	// Token: 0x0200001B RID: 27
	[Serializable]
	public class JC_Department
	{
		// Token: 0x1700016D RID: 365
		// (get) Token: 0x060002F3 RID: 755 RVA: 0x0000395C File Offset: 0x0000295C
		// (set) Token: 0x060002F4 RID: 756 RVA: 0x00003964 File Offset: 0x00002964
		public string DeptPath
		{
			get
			{
				return this._deptpath;
			}
			set
			{
				this._deptpath = value;
			}
		}

		// Token: 0x1700016E RID: 366
		// (get) Token: 0x060002F6 RID: 758 RVA: 0x00003976 File Offset: 0x00002976
		// (set) Token: 0x060002F5 RID: 757 RVA: 0x0000396D File Offset: 0x0000296D
		public int ID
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

		// Token: 0x1700016F RID: 367
		// (get) Token: 0x060002F8 RID: 760 RVA: 0x00003987 File Offset: 0x00002987
		// (set) Token: 0x060002F7 RID: 759 RVA: 0x0000397E File Offset: 0x0000297E
		public string DeptName
		{
			get
			{
				return this._deptname;
			}
			set
			{
				this._deptname = value;
			}
		}

		// Token: 0x17000170 RID: 368
		// (get) Token: 0x060002FA RID: 762 RVA: 0x00003998 File Offset: 0x00002998
		// (set) Token: 0x060002F9 RID: 761 RVA: 0x0000398F File Offset: 0x0000298F
		public int? ParentId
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

		// Token: 0x17000171 RID: 369
		// (get) Token: 0x060002FC RID: 764 RVA: 0x000039A9 File Offset: 0x000029A9
		// (set) Token: 0x060002FB RID: 763 RVA: 0x000039A0 File Offset: 0x000029A0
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

		// Token: 0x17000172 RID: 370
		// (get) Token: 0x060002FE RID: 766 RVA: 0x000039BA File Offset: 0x000029BA
		// (set) Token: 0x060002FD RID: 765 RVA: 0x000039B1 File Offset: 0x000029B1
		public string Columnpath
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

		// Token: 0x17000173 RID: 371
		// (get) Token: 0x06000300 RID: 768 RVA: 0x000039CB File Offset: 0x000029CB
		// (set) Token: 0x060002FF RID: 767 RVA: 0x000039C2 File Offset: 0x000029C2
		public string DeptPhone
		{
			get
			{
				return this._deptphone;
			}
			set
			{
				this._deptphone = value;
			}
		}

		// Token: 0x17000174 RID: 372
		// (get) Token: 0x06000302 RID: 770 RVA: 0x000039DC File Offset: 0x000029DC
		// (set) Token: 0x06000301 RID: 769 RVA: 0x000039D3 File Offset: 0x000029D3
		public string DeptDesc
		{
			get
			{
				return this._deptdesc;
			}
			set
			{
				this._deptdesc = value;
			}
		}

		// Token: 0x17000175 RID: 373
		// (get) Token: 0x06000304 RID: 772 RVA: 0x000039ED File Offset: 0x000029ED
		// (set) Token: 0x06000303 RID: 771 RVA: 0x000039E4 File Offset: 0x000029E4
		public int? ChildsNum
		{
			get
			{
				return this._childsnum;
			}
			set
			{
				this._childsnum = value;
			}
		}

		// Token: 0x17000176 RID: 374
		// (get) Token: 0x06000306 RID: 774 RVA: 0x000039FE File Offset: 0x000029FE
		// (set) Token: 0x06000305 RID: 773 RVA: 0x000039F5 File Offset: 0x000029F5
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

		// Token: 0x17000177 RID: 375
		// (get) Token: 0x06000308 RID: 776 RVA: 0x00003A0F File Offset: 0x00002A0F
		// (set) Token: 0x06000307 RID: 775 RVA: 0x00003A06 File Offset: 0x00002A06
		public int? DeptDepth
		{
			get
			{
				return this._deptdepth;
			}
			set
			{
				this._deptdepth = value;
			}
		}

		// Token: 0x0400016F RID: 367
		private int _id;

		// Token: 0x04000170 RID: 368
		private string _deptname;

		// Token: 0x04000171 RID: 369
		private int? _parentid;

		// Token: 0x04000172 RID: 370
		private int? _columnid;

		// Token: 0x04000173 RID: 371
		private string _columnpath;

		// Token: 0x04000174 RID: 372
		private string _deptphone;

		// Token: 0x04000175 RID: 373
		private string _deptdesc;

		// Token: 0x04000176 RID: 374
		private int? _childsnum;

		// Token: 0x04000177 RID: 375
		private int? _orderid;

		// Token: 0x04000178 RID: 376
		private int? _deptdepth;

		// Token: 0x04000179 RID: 377
		private string _deptpath;
	}
}
