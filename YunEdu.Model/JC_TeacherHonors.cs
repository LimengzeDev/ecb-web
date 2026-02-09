using System;

namespace YunEdu.Model
{
	// Token: 0x02000043 RID: 67
	[Serializable]
	public class JC_TeacherHonors
	{
		// Token: 0x1700039C RID: 924
		// (get) Token: 0x0600077A RID: 1914 RVA: 0x00005FC4 File Offset: 0x00004FC4
		// (set) Token: 0x06000779 RID: 1913 RVA: 0x00005FBB File Offset: 0x00004FBB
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

		// Token: 0x1700039D RID: 925
		// (get) Token: 0x0600077C RID: 1916 RVA: 0x00005FD5 File Offset: 0x00004FD5
		// (set) Token: 0x0600077B RID: 1915 RVA: 0x00005FCC File Offset: 0x00004FCC
		public string TeacherNo
		{
			get
			{
				return this._teacherno;
			}
			set
			{
				this._teacherno = value;
			}
		}

		// Token: 0x1700039E RID: 926
		// (get) Token: 0x0600077E RID: 1918 RVA: 0x00005FE6 File Offset: 0x00004FE6
		// (set) Token: 0x0600077D RID: 1917 RVA: 0x00005FDD File Offset: 0x00004FDD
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

		// Token: 0x1700039F RID: 927
		// (get) Token: 0x06000780 RID: 1920 RVA: 0x00005FF7 File Offset: 0x00004FF7
		// (set) Token: 0x0600077F RID: 1919 RVA: 0x00005FEE File Offset: 0x00004FEE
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

		// Token: 0x170003A0 RID: 928
		// (get) Token: 0x06000782 RID: 1922 RVA: 0x00006008 File Offset: 0x00005008
		// (set) Token: 0x06000781 RID: 1921 RVA: 0x00005FFF File Offset: 0x00004FFF
		public string AwardsName
		{
			get
			{
				return this._awardsname;
			}
			set
			{
				this._awardsname = value;
			}
		}

		// Token: 0x170003A1 RID: 929
		// (get) Token: 0x06000784 RID: 1924 RVA: 0x00006019 File Offset: 0x00005019
		// (set) Token: 0x06000783 RID: 1923 RVA: 0x00006010 File Offset: 0x00005010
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

		// Token: 0x170003A2 RID: 930
		// (get) Token: 0x06000786 RID: 1926 RVA: 0x0000602A File Offset: 0x0000502A
		// (set) Token: 0x06000785 RID: 1925 RVA: 0x00006021 File Offset: 0x00005021
		public string LeveCode
		{
			get
			{
				return this._levecode;
			}
			set
			{
				this._levecode = value;
			}
		}

		// Token: 0x170003A3 RID: 931
		// (get) Token: 0x06000788 RID: 1928 RVA: 0x0000603B File Offset: 0x0000503B
		// (set) Token: 0x06000787 RID: 1927 RVA: 0x00006032 File Offset: 0x00005032
		public string RankCode
		{
			get
			{
				return this._rankcode;
			}
			set
			{
				this._rankcode = value;
			}
		}

		// Token: 0x170003A4 RID: 932
		// (get) Token: 0x0600078A RID: 1930 RVA: 0x0000604C File Offset: 0x0000504C
		// (set) Token: 0x06000789 RID: 1929 RVA: 0x00006043 File Offset: 0x00005043
		public DateTime? AwardsDate
		{
			get
			{
				return this._awardsdate;
			}
			set
			{
				this._awardsdate = value;
			}
		}

		// Token: 0x170003A5 RID: 933
		// (get) Token: 0x0600078C RID: 1932 RVA: 0x0000605D File Offset: 0x0000505D
		// (set) Token: 0x0600078B RID: 1931 RVA: 0x00006054 File Offset: 0x00005054
		public string AwardsDesc
		{
			get
			{
				return this._awardsdesc;
			}
			set
			{
				this._awardsdesc = value;
			}
		}

		// Token: 0x170003A6 RID: 934
		// (get) Token: 0x0600078E RID: 1934 RVA: 0x0000606E File Offset: 0x0000506E
		// (set) Token: 0x0600078D RID: 1933 RVA: 0x00006065 File Offset: 0x00005065
		public string ToAwardsUnit
		{
			get
			{
				return this._toawardsunit;
			}
			set
			{
				this._toawardsunit = value;
			}
		}

		// Token: 0x170003A7 RID: 935
		// (get) Token: 0x06000790 RID: 1936 RVA: 0x0000607F File Offset: 0x0000507F
		// (set) Token: 0x0600078F RID: 1935 RVA: 0x00006076 File Offset: 0x00005076
		public bool IsPassSchool
		{
			get
			{
				return this._ispassschool;
			}
			set
			{
				this._ispassschool = value;
			}
		}

		// Token: 0x170003A8 RID: 936
		// (get) Token: 0x06000792 RID: 1938 RVA: 0x00006090 File Offset: 0x00005090
		// (set) Token: 0x06000791 RID: 1937 RVA: 0x00006087 File Offset: 0x00005087
		public DateTime? SchoolPassTime
		{
			get
			{
				return this._schoolpasstime;
			}
			set
			{
				this._schoolpasstime = value;
			}
		}

		// Token: 0x170003A9 RID: 937
		// (get) Token: 0x06000794 RID: 1940 RVA: 0x000060A1 File Offset: 0x000050A1
		// (set) Token: 0x06000793 RID: 1939 RVA: 0x00006098 File Offset: 0x00005098
		public Guid SchoolPassBy
		{
			get
			{
				return this._schoolpassby;
			}
			set
			{
				this._schoolpassby = value;
			}
		}

		// Token: 0x170003AA RID: 938
		// (get) Token: 0x06000796 RID: 1942 RVA: 0x000060B2 File Offset: 0x000050B2
		// (set) Token: 0x06000795 RID: 1941 RVA: 0x000060A9 File Offset: 0x000050A9
		public bool IsPassCounty
		{
			get
			{
				return this._ispasscounty;
			}
			set
			{
				this._ispasscounty = value;
			}
		}

		// Token: 0x170003AB RID: 939
		// (get) Token: 0x06000798 RID: 1944 RVA: 0x000060C3 File Offset: 0x000050C3
		// (set) Token: 0x06000797 RID: 1943 RVA: 0x000060BA File Offset: 0x000050BA
		public DateTime? CountyPassTime
		{
			get
			{
				return this._countypasstime;
			}
			set
			{
				this._countypasstime = value;
			}
		}

		// Token: 0x170003AC RID: 940
		// (get) Token: 0x0600079A RID: 1946 RVA: 0x000060D4 File Offset: 0x000050D4
		// (set) Token: 0x06000799 RID: 1945 RVA: 0x000060CB File Offset: 0x000050CB
		public Guid CountyPassBy
		{
			get
			{
				return this._countypassby;
			}
			set
			{
				this._countypassby = value;
			}
		}

		// Token: 0x170003AD RID: 941
		// (get) Token: 0x0600079C RID: 1948 RVA: 0x000060E5 File Offset: 0x000050E5
		// (set) Token: 0x0600079B RID: 1947 RVA: 0x000060DC File Offset: 0x000050DC
		public bool IsPassCity
		{
			get
			{
				return this._ispasscity;
			}
			set
			{
				this._ispasscity = value;
			}
		}

		// Token: 0x170003AE RID: 942
		// (get) Token: 0x0600079E RID: 1950 RVA: 0x000060F6 File Offset: 0x000050F6
		// (set) Token: 0x0600079D RID: 1949 RVA: 0x000060ED File Offset: 0x000050ED
		public DateTime? CitylPassTime
		{
			get
			{
				return this._citylpasstime;
			}
			set
			{
				this._citylpasstime = value;
			}
		}

		// Token: 0x170003AF RID: 943
		// (get) Token: 0x060007A0 RID: 1952 RVA: 0x00006107 File Offset: 0x00005107
		// (set) Token: 0x0600079F RID: 1951 RVA: 0x000060FE File Offset: 0x000050FE
		public Guid CityPassBy
		{
			get
			{
				return this._citypassby;
			}
			set
			{
				this._citypassby = value;
			}
		}

		// Token: 0x170003B0 RID: 944
		// (get) Token: 0x060007A2 RID: 1954 RVA: 0x00006118 File Offset: 0x00005118
		// (set) Token: 0x060007A1 RID: 1953 RVA: 0x0000610F File Offset: 0x0000510F
		public bool IsPassProvince
		{
			get
			{
				return this._ispassprovince;
			}
			set
			{
				this._ispassprovince = value;
			}
		}

		// Token: 0x170003B1 RID: 945
		// (get) Token: 0x060007A4 RID: 1956 RVA: 0x00006129 File Offset: 0x00005129
		// (set) Token: 0x060007A3 RID: 1955 RVA: 0x00006120 File Offset: 0x00005120
		public DateTime? ProvincePassTime
		{
			get
			{
				return this._provincepasstime;
			}
			set
			{
				this._provincepasstime = value;
			}
		}

		// Token: 0x170003B2 RID: 946
		// (get) Token: 0x060007A6 RID: 1958 RVA: 0x0000613A File Offset: 0x0000513A
		// (set) Token: 0x060007A5 RID: 1957 RVA: 0x00006131 File Offset: 0x00005131
		public Guid ProvincePassBy
		{
			get
			{
				return this._provincepassby;
			}
			set
			{
				this._provincepassby = value;
			}
		}

		// Token: 0x170003B3 RID: 947
		// (get) Token: 0x060007A8 RID: 1960 RVA: 0x0000614B File Offset: 0x0000514B
		// (set) Token: 0x060007A7 RID: 1959 RVA: 0x00006142 File Offset: 0x00005142
		public DateTime? CreateDate
		{
			get
			{
				return this._createdate;
			}
			set
			{
				this._createdate = value;
			}
		}

		// Token: 0x170003B4 RID: 948
		// (get) Token: 0x060007AA RID: 1962 RVA: 0x0000615C File Offset: 0x0000515C
		// (set) Token: 0x060007A9 RID: 1961 RVA: 0x00006153 File Offset: 0x00005153
		public DateTime? LastEditDate
		{
			get
			{
				return this._lasteditdate;
			}
			set
			{
				this._lasteditdate = value;
			}
		}

		// Token: 0x170003B5 RID: 949
		// (get) Token: 0x060007AC RID: 1964 RVA: 0x0000616D File Offset: 0x0000516D
		// (set) Token: 0x060007AB RID: 1963 RVA: 0x00006164 File Offset: 0x00005164
		public Guid LastEditBy
		{
			get
			{
				return this._lasteditby;
			}
			set
			{
				this._lasteditby = value;
			}
		}

		// Token: 0x040003AF RID: 943
		private Guid _id;

		// Token: 0x040003B0 RID: 944
		private string _teacherno;

		// Token: 0x040003B1 RID: 945
		private int? _columnid;

		// Token: 0x040003B2 RID: 946
		private string _columnpath;

		// Token: 0x040003B3 RID: 947
		private string _awardsname;

		// Token: 0x040003B4 RID: 948
		private string _typecode;

		// Token: 0x040003B5 RID: 949
		private string _levecode;

		// Token: 0x040003B6 RID: 950
		private string _rankcode;

		// Token: 0x040003B7 RID: 951
		private DateTime? _awardsdate;

		// Token: 0x040003B8 RID: 952
		private string _awardsdesc;

		// Token: 0x040003B9 RID: 953
		private string _toawardsunit;

		// Token: 0x040003BA RID: 954
		private bool _ispassschool;

		// Token: 0x040003BB RID: 955
		private DateTime? _schoolpasstime;

		// Token: 0x040003BC RID: 956
		private Guid _schoolpassby;

		// Token: 0x040003BD RID: 957
		private bool _ispasscounty;

		// Token: 0x040003BE RID: 958
		private DateTime? _countypasstime;

		// Token: 0x040003BF RID: 959
		private Guid _countypassby;

		// Token: 0x040003C0 RID: 960
		private bool _ispasscity;

		// Token: 0x040003C1 RID: 961
		private DateTime? _citylpasstime;

		// Token: 0x040003C2 RID: 962
		private Guid _citypassby;

		// Token: 0x040003C3 RID: 963
		private bool _ispassprovince;

		// Token: 0x040003C4 RID: 964
		private DateTime? _provincepasstime;

		// Token: 0x040003C5 RID: 965
		private Guid _provincepassby;

		// Token: 0x040003C6 RID: 966
		private DateTime? _createdate;

		// Token: 0x040003C7 RID: 967
		private DateTime? _lasteditdate;

		// Token: 0x040003C8 RID: 968
		private Guid _lasteditby;
	}
}
