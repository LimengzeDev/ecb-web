using System;

namespace OA.Model
{
	// Token: 0x02000056 RID: 86
	[Serializable]
	public class OA_Department
	{
		// Token: 0x170003A5 RID: 933
		// (get) Token: 0x0600079F RID: 1951 RVA: 0x00006180 File Offset: 0x00004380
		// (set) Token: 0x0600079E RID: 1950 RVA: 0x00006177 File Offset: 0x00004377
		public int DeptID
		{
			get
			{
				return this._deptid;
			}
			set
			{
				this._deptid = value;
			}
		}

		// Token: 0x170003A6 RID: 934
		// (get) Token: 0x060007A1 RID: 1953 RVA: 0x00006191 File Offset: 0x00004391
		// (set) Token: 0x060007A0 RID: 1952 RVA: 0x00006188 File Offset: 0x00004388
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

		// Token: 0x170003A7 RID: 935
		// (get) Token: 0x060007A3 RID: 1955 RVA: 0x000061A2 File Offset: 0x000043A2
		// (set) Token: 0x060007A2 RID: 1954 RVA: 0x00006199 File Offset: 0x00004399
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

		// Token: 0x170003A8 RID: 936
		// (get) Token: 0x060007A5 RID: 1957 RVA: 0x000061B3 File Offset: 0x000043B3
		// (set) Token: 0x060007A4 RID: 1956 RVA: 0x000061AA File Offset: 0x000043AA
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

		// Token: 0x170003A9 RID: 937
		// (get) Token: 0x060007A7 RID: 1959 RVA: 0x000061C4 File Offset: 0x000043C4
		// (set) Token: 0x060007A6 RID: 1958 RVA: 0x000061BB File Offset: 0x000043BB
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

		// Token: 0x170003AA RID: 938
		// (get) Token: 0x060007A9 RID: 1961 RVA: 0x000061D5 File Offset: 0x000043D5
		// (set) Token: 0x060007A8 RID: 1960 RVA: 0x000061CC File Offset: 0x000043CC
		public int? DeptOrder
		{
			get
			{
				return this._deptorder;
			}
			set
			{
				this._deptorder = value;
			}
		}

		// Token: 0x170003AB RID: 939
		// (get) Token: 0x060007AB RID: 1963 RVA: 0x000061E6 File Offset: 0x000043E6
		// (set) Token: 0x060007AA RID: 1962 RVA: 0x000061DD File Offset: 0x000043DD
		public string DeptIntro
		{
			get
			{
				return this._deptintro;
			}
			set
			{
				this._deptintro = value;
			}
		}

		// Token: 0x170003AC RID: 940
		// (get) Token: 0x060007AD RID: 1965 RVA: 0x000061F7 File Offset: 0x000043F7
		// (set) Token: 0x060007AC RID: 1964 RVA: 0x000061EE File Offset: 0x000043EE
		public Guid ApplicationId
		{
			get
			{
				return this._applicationid;
			}
			set
			{
				this._applicationid = value;
			}
		}

		// Token: 0x170003AD RID: 941
		// (get) Token: 0x060007AF RID: 1967 RVA: 0x00006208 File Offset: 0x00004408
		// (set) Token: 0x060007AE RID: 1966 RVA: 0x000061FF File Offset: 0x000043FF
		public int? AreaID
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

		// Token: 0x170003AE RID: 942
		// (get) Token: 0x060007B1 RID: 1969 RVA: 0x00006219 File Offset: 0x00004419
		// (set) Token: 0x060007B0 RID: 1968 RVA: 0x00006210 File Offset: 0x00004410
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

		// Token: 0x170003AF RID: 943
		// (get) Token: 0x060007B3 RID: 1971 RVA: 0x0000622A File Offset: 0x0000442A
		// (set) Token: 0x060007B2 RID: 1970 RVA: 0x00006221 File Offset: 0x00004421
		public string DeptPic
		{
			get
			{
				return this._deptpic;
			}
			set
			{
				this._deptpic = value;
			}
		}

		// Token: 0x170003B0 RID: 944
		// (get) Token: 0x060007B5 RID: 1973 RVA: 0x0000623B File Offset: 0x0000443B
		// (set) Token: 0x060007B4 RID: 1972 RVA: 0x00006232 File Offset: 0x00004432
		public int? ChildNum
		{
			get
			{
				return this._childnum;
			}
			set
			{
				this._childnum = value;
			}
		}

		// Token: 0x170003B1 RID: 945
		// (get) Token: 0x060007B7 RID: 1975 RVA: 0x0000624C File Offset: 0x0000444C
		// (set) Token: 0x060007B6 RID: 1974 RVA: 0x00006243 File Offset: 0x00004443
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

		// Token: 0x170003B2 RID: 946
		// (get) Token: 0x060007B9 RID: 1977 RVA: 0x0000625D File Offset: 0x0000445D
		// (set) Token: 0x060007B8 RID: 1976 RVA: 0x00006254 File Offset: 0x00004454
		public string DeptFax
		{
			get
			{
				return this._deptfax;
			}
			set
			{
				this._deptfax = value;
			}
		}

		// Token: 0x170003B3 RID: 947
		// (get) Token: 0x060007BB RID: 1979 RVA: 0x0000626E File Offset: 0x0000446E
		// (set) Token: 0x060007BA RID: 1978 RVA: 0x00006265 File Offset: 0x00004465
		public string LeaderName
		{
			get
			{
				return this._leadername;
			}
			set
			{
				this._leadername = value;
			}
		}

		// Token: 0x170003B4 RID: 948
		// (get) Token: 0x060007BD RID: 1981 RVA: 0x0000627F File Offset: 0x0000447F
		// (set) Token: 0x060007BC RID: 1980 RVA: 0x00006276 File Offset: 0x00004476
		public Guid LeaderID
		{
			get
			{
				return this._leaderid;
			}
			set
			{
				this._leaderid = value;
			}
		}

		// Token: 0x170003B5 RID: 949
		// (get) Token: 0x060007BF RID: 1983 RVA: 0x00006290 File Offset: 0x00004490
		// (set) Token: 0x060007BE RID: 1982 RVA: 0x00006287 File Offset: 0x00004487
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

		// Token: 0x040003A5 RID: 933
		private int _deptid;

		// Token: 0x040003A6 RID: 934
		private string _deptname;

		// Token: 0x040003A7 RID: 935
		private int? _parentid;

		// Token: 0x040003A8 RID: 936
		private string _deptpath;

		// Token: 0x040003A9 RID: 937
		private int? _deptdepth;

		// Token: 0x040003AA RID: 938
		private int? _deptorder;

		// Token: 0x040003AB RID: 939
		private string _deptintro;

		// Token: 0x040003AC RID: 940
		private Guid _applicationid;

		// Token: 0x040003AD RID: 941
		private int? _areaid;

		// Token: 0x040003AE RID: 942
		private string _areapath;

		// Token: 0x040003AF RID: 943
		private string _deptpic;

		// Token: 0x040003B0 RID: 944
		private int? _childnum;

		// Token: 0x040003B1 RID: 945
		private string _deptphone;

		// Token: 0x040003B2 RID: 946
		private string _deptfax;

		// Token: 0x040003B3 RID: 947
		private string _leadername;

		// Token: 0x040003B4 RID: 948
		private Guid _leaderid;

		// Token: 0x040003B5 RID: 949
		private string _description;
	}
}
