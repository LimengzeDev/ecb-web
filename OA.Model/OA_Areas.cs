using System;

namespace OA.Model
{
	// Token: 0x02000055 RID: 85
	[Serializable]
	public class OA_Areas
	{
		// Token: 0x1700038D RID: 909
		// (get) Token: 0x0600076D RID: 1901 RVA: 0x00005FD7 File Offset: 0x000041D7
		// (set) Token: 0x0600076E RID: 1902 RVA: 0x00005FDF File Offset: 0x000041DF
		public bool IsMB { get; set; }

		// Token: 0x1700038E RID: 910
		// (get) Token: 0x0600076F RID: 1903 RVA: 0x00005FE8 File Offset: 0x000041E8
		// (set) Token: 0x06000770 RID: 1904 RVA: 0x00005FF0 File Offset: 0x000041F0
		public int ColumnOrderId { get; set; }

		// Token: 0x1700038F RID: 911
		// (get) Token: 0x06000772 RID: 1906 RVA: 0x00006002 File Offset: 0x00004202
		// (set) Token: 0x06000771 RID: 1905 RVA: 0x00005FF9 File Offset: 0x000041F9
		public int ColumnID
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

		// Token: 0x17000390 RID: 912
		// (get) Token: 0x06000774 RID: 1908 RVA: 0x00006013 File Offset: 0x00004213
		// (set) Token: 0x06000773 RID: 1907 RVA: 0x0000600A File Offset: 0x0000420A
		public string AreaId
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

		// Token: 0x17000391 RID: 913
		// (get) Token: 0x06000776 RID: 1910 RVA: 0x00006024 File Offset: 0x00004224
		// (set) Token: 0x06000775 RID: 1909 RVA: 0x0000601B File Offset: 0x0000421B
		public string AreaName
		{
			get
			{
				return this._areaname;
			}
			set
			{
				this._areaname = value;
			}
		}

		// Token: 0x17000392 RID: 914
		// (get) Token: 0x06000778 RID: 1912 RVA: 0x00006035 File Offset: 0x00004235
		// (set) Token: 0x06000777 RID: 1911 RVA: 0x0000602C File Offset: 0x0000422C
		public string UserName
		{
			get
			{
				return this._username;
			}
			set
			{
				this._username = value;
			}
		}

		// Token: 0x17000393 RID: 915
		// (get) Token: 0x0600077A RID: 1914 RVA: 0x00006046 File Offset: 0x00004246
		// (set) Token: 0x06000779 RID: 1913 RVA: 0x0000603D File Offset: 0x0000423D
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

		// Token: 0x17000394 RID: 916
		// (get) Token: 0x0600077C RID: 1916 RVA: 0x00006057 File Offset: 0x00004257
		// (set) Token: 0x0600077B RID: 1915 RVA: 0x0000604E File Offset: 0x0000424E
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

		// Token: 0x17000395 RID: 917
		// (get) Token: 0x0600077E RID: 1918 RVA: 0x00006068 File Offset: 0x00004268
		// (set) Token: 0x0600077D RID: 1917 RVA: 0x0000605F File Offset: 0x0000425F
		public int? ColumnDepth
		{
			get
			{
				return this._columndepth;
			}
			set
			{
				this._columndepth = value;
			}
		}

		// Token: 0x17000396 RID: 918
		// (get) Token: 0x06000780 RID: 1920 RVA: 0x00006079 File Offset: 0x00004279
		// (set) Token: 0x0600077F RID: 1919 RVA: 0x00006070 File Offset: 0x00004270
		public int? ColumnOrder
		{
			get
			{
				return this._columnorder;
			}
			set
			{
				this._columnorder = value;
			}
		}

		// Token: 0x17000397 RID: 919
		// (get) Token: 0x06000782 RID: 1922 RVA: 0x0000608A File Offset: 0x0000428A
		// (set) Token: 0x06000781 RID: 1921 RVA: 0x00006081 File Offset: 0x00004281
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

		// Token: 0x17000398 RID: 920
		// (get) Token: 0x06000784 RID: 1924 RVA: 0x0000609B File Offset: 0x0000429B
		// (set) Token: 0x06000783 RID: 1923 RVA: 0x00006092 File Offset: 0x00004292
		public string AreaComment
		{
			get
			{
				return this._areacomment;
			}
			set
			{
				this._areacomment = value;
			}
		}

		// Token: 0x17000399 RID: 921
		// (get) Token: 0x06000786 RID: 1926 RVA: 0x000060AC File Offset: 0x000042AC
		// (set) Token: 0x06000785 RID: 1925 RVA: 0x000060A3 File Offset: 0x000042A3
		public string AreaPwd
		{
			get
			{
				return this._areapwd;
			}
			set
			{
				this._areapwd = value;
			}
		}

		// Token: 0x1700039A RID: 922
		// (get) Token: 0x06000788 RID: 1928 RVA: 0x000060BD File Offset: 0x000042BD
		// (set) Token: 0x06000787 RID: 1927 RVA: 0x000060B4 File Offset: 0x000042B4
		public bool IsSchool
		{
			get
			{
				return this._isschool;
			}
			set
			{
				this._isschool = value;
			}
		}

		// Token: 0x1700039B RID: 923
		// (get) Token: 0x0600078A RID: 1930 RVA: 0x000060CE File Offset: 0x000042CE
		// (set) Token: 0x06000789 RID: 1929 RVA: 0x000060C5 File Offset: 0x000042C5
		public string HigherDepartments
		{
			get
			{
				return this._higherdepartments;
			}
			set
			{
				this._higherdepartments = value;
			}
		}

		// Token: 0x1700039C RID: 924
		// (get) Token: 0x0600078C RID: 1932 RVA: 0x000060DF File Offset: 0x000042DF
		// (set) Token: 0x0600078B RID: 1931 RVA: 0x000060D6 File Offset: 0x000042D6
		public bool IsDirectlyUnder
		{
			get
			{
				return this._isdirectlyunder;
			}
			set
			{
				this._isdirectlyunder = value;
			}
		}

		// Token: 0x1700039D RID: 925
		// (get) Token: 0x0600078E RID: 1934 RVA: 0x000060F0 File Offset: 0x000042F0
		// (set) Token: 0x0600078D RID: 1933 RVA: 0x000060E7 File Offset: 0x000042E7
		public string SchoolProperties
		{
			get
			{
				return this._schoolproperties;
			}
			set
			{
				this._schoolproperties = value;
			}
		}

		// Token: 0x1700039E RID: 926
		// (get) Token: 0x06000790 RID: 1936 RVA: 0x00006101 File Offset: 0x00004301
		// (set) Token: 0x0600078F RID: 1935 RVA: 0x000060F8 File Offset: 0x000042F8
		public string SchoolPeriod
		{
			get
			{
				return this._schoolperiod;
			}
			set
			{
				this._schoolperiod = value;
			}
		}

		// Token: 0x1700039F RID: 927
		// (get) Token: 0x06000792 RID: 1938 RVA: 0x00006112 File Offset: 0x00004312
		// (set) Token: 0x06000791 RID: 1937 RVA: 0x00006109 File Offset: 0x00004309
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

		// Token: 0x170003A0 RID: 928
		// (get) Token: 0x06000794 RID: 1940 RVA: 0x00006123 File Offset: 0x00004323
		// (set) Token: 0x06000793 RID: 1939 RVA: 0x0000611A File Offset: 0x0000431A
		public string Address
		{
			get
			{
				return this._address;
			}
			set
			{
				this._address = value;
			}
		}

		// Token: 0x170003A1 RID: 929
		// (get) Token: 0x06000796 RID: 1942 RVA: 0x00006134 File Offset: 0x00004334
		// (set) Token: 0x06000795 RID: 1941 RVA: 0x0000612B File Offset: 0x0000432B
		public string Postcode
		{
			get
			{
				return this._postcode;
			}
			set
			{
				this._postcode = value;
			}
		}

		// Token: 0x170003A2 RID: 930
		// (get) Token: 0x06000798 RID: 1944 RVA: 0x00006145 File Offset: 0x00004345
		// (set) Token: 0x06000797 RID: 1943 RVA: 0x0000613C File Offset: 0x0000433C
		public string Phone
		{
			get
			{
				return this._phone;
			}
			set
			{
				this._phone = value;
			}
		}

		// Token: 0x170003A3 RID: 931
		// (get) Token: 0x0600079A RID: 1946 RVA: 0x00006156 File Offset: 0x00004356
		// (set) Token: 0x06000799 RID: 1945 RVA: 0x0000614D File Offset: 0x0000434D
		public int PropeCode
		{
			get
			{
				return this._propecode;
			}
			set
			{
				this._propecode = value;
			}
		}

		// Token: 0x170003A4 RID: 932
		// (get) Token: 0x0600079C RID: 1948 RVA: 0x00006167 File Offset: 0x00004367
		// (set) Token: 0x0600079B RID: 1947 RVA: 0x0000615E File Offset: 0x0000435E
		public bool IsDelete
		{
			get
			{
				return this._isdelete;
			}
			set
			{
				this._isdelete = value;
			}
		}

		// Token: 0x0400038D RID: 909
		private int _columnid;

		// Token: 0x0400038E RID: 910
		private string _areaid;

		// Token: 0x0400038F RID: 911
		private string _areaname;

		// Token: 0x04000390 RID: 912
		private string _username;

		// Token: 0x04000391 RID: 913
		private int? _parentid;

		// Token: 0x04000392 RID: 914
		private string _columnpath;

		// Token: 0x04000393 RID: 915
		private int? _columndepth;

		// Token: 0x04000394 RID: 916
		private int? _columnorder;

		// Token: 0x04000395 RID: 917
		private int? _childnum;

		// Token: 0x04000396 RID: 918
		private string _areacomment;

		// Token: 0x04000397 RID: 919
		private string _areapwd;

		// Token: 0x04000398 RID: 920
		private bool _isschool;

		// Token: 0x04000399 RID: 921
		private string _higherdepartments;

		// Token: 0x0400039A RID: 922
		private bool _isdirectlyunder;

		// Token: 0x0400039B RID: 923
		private string _schoolproperties;

		// Token: 0x0400039C RID: 924
		private string _schoolperiod;

		// Token: 0x0400039D RID: 925
		private string _location;

		// Token: 0x0400039E RID: 926
		private string _address;

		// Token: 0x0400039F RID: 927
		private string _postcode;

		// Token: 0x040003A0 RID: 928
		private string _phone;

		// Token: 0x040003A1 RID: 929
		private int _propecode;

		// Token: 0x040003A2 RID: 930
		private bool _isdelete;
	}
}
