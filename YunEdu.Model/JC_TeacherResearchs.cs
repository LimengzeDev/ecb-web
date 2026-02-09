using System;

namespace YunEdu.Model
{
	// Token: 0x02000045 RID: 69
	[Serializable]
	public class JC_TeacherResearchs
	{
		// Token: 0x170003C7 RID: 967
		// (get) Token: 0x060007D2 RID: 2002 RVA: 0x000062AF File Offset: 0x000052AF
		// (set) Token: 0x060007D1 RID: 2001 RVA: 0x000062A6 File Offset: 0x000052A6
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

		// Token: 0x170003C8 RID: 968
		// (get) Token: 0x060007D4 RID: 2004 RVA: 0x000062C0 File Offset: 0x000052C0
		// (set) Token: 0x060007D3 RID: 2003 RVA: 0x000062B7 File Offset: 0x000052B7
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

		// Token: 0x170003C9 RID: 969
		// (get) Token: 0x060007D6 RID: 2006 RVA: 0x000062D1 File Offset: 0x000052D1
		// (set) Token: 0x060007D5 RID: 2005 RVA: 0x000062C8 File Offset: 0x000052C8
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

		// Token: 0x170003CA RID: 970
		// (get) Token: 0x060007D8 RID: 2008 RVA: 0x000062E2 File Offset: 0x000052E2
		// (set) Token: 0x060007D7 RID: 2007 RVA: 0x000062D9 File Offset: 0x000052D9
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

		// Token: 0x170003CB RID: 971
		// (get) Token: 0x060007DA RID: 2010 RVA: 0x000062F3 File Offset: 0x000052F3
		// (set) Token: 0x060007D9 RID: 2009 RVA: 0x000062EA File Offset: 0x000052EA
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

		// Token: 0x170003CC RID: 972
		// (get) Token: 0x060007DC RID: 2012 RVA: 0x00006304 File Offset: 0x00005304
		// (set) Token: 0x060007DB RID: 2011 RVA: 0x000062FB File Offset: 0x000052FB
		public string ResearchName
		{
			get
			{
				return this._researchname;
			}
			set
			{
				this._researchname = value;
			}
		}

		// Token: 0x170003CD RID: 973
		// (get) Token: 0x060007DE RID: 2014 RVA: 0x00006315 File Offset: 0x00005315
		// (set) Token: 0x060007DD RID: 2013 RVA: 0x0000630C File Offset: 0x0000530C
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

		// Token: 0x170003CE RID: 974
		// (get) Token: 0x060007E0 RID: 2016 RVA: 0x00006326 File Offset: 0x00005326
		// (set) Token: 0x060007DF RID: 2015 RVA: 0x0000631D File Offset: 0x0000531D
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

		// Token: 0x170003CF RID: 975
		// (get) Token: 0x060007E2 RID: 2018 RVA: 0x00006337 File Offset: 0x00005337
		// (set) Token: 0x060007E1 RID: 2017 RVA: 0x0000632E File Offset: 0x0000532E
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

		// Token: 0x170003D0 RID: 976
		// (get) Token: 0x060007E4 RID: 2020 RVA: 0x00006348 File Offset: 0x00005348
		// (set) Token: 0x060007E3 RID: 2019 RVA: 0x0000633F File Offset: 0x0000533F
		public string PublishUnit
		{
			get
			{
				return this._publishunit;
			}
			set
			{
				this._publishunit = value;
			}
		}

		// Token: 0x170003D1 RID: 977
		// (get) Token: 0x060007E6 RID: 2022 RVA: 0x00006359 File Offset: 0x00005359
		// (set) Token: 0x060007E5 RID: 2021 RVA: 0x00006350 File Offset: 0x00005350
		public DateTime? PublishDate
		{
			get
			{
				return this._publishdate;
			}
			set
			{
				this._publishdate = value;
			}
		}

		// Token: 0x170003D2 RID: 978
		// (get) Token: 0x060007E8 RID: 2024 RVA: 0x0000636A File Offset: 0x0000536A
		// (set) Token: 0x060007E7 RID: 2023 RVA: 0x00006361 File Offset: 0x00005361
		public bool IsFirstAuthor
		{
			get
			{
				return this._isfirstauthor;
			}
			set
			{
				this._isfirstauthor = value;
			}
		}

		// Token: 0x170003D3 RID: 979
		// (get) Token: 0x060007EA RID: 2026 RVA: 0x0000637B File Offset: 0x0000537B
		// (set) Token: 0x060007E9 RID: 2025 RVA: 0x00006372 File Offset: 0x00005372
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

		// Token: 0x170003D4 RID: 980
		// (get) Token: 0x060007EC RID: 2028 RVA: 0x0000638C File Offset: 0x0000538C
		// (set) Token: 0x060007EB RID: 2027 RVA: 0x00006383 File Offset: 0x00005383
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

		// Token: 0x170003D5 RID: 981
		// (get) Token: 0x060007EE RID: 2030 RVA: 0x0000639D File Offset: 0x0000539D
		// (set) Token: 0x060007ED RID: 2029 RVA: 0x00006394 File Offset: 0x00005394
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

		// Token: 0x170003D6 RID: 982
		// (get) Token: 0x060007F0 RID: 2032 RVA: 0x000063AE File Offset: 0x000053AE
		// (set) Token: 0x060007EF RID: 2031 RVA: 0x000063A5 File Offset: 0x000053A5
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

		// Token: 0x170003D7 RID: 983
		// (get) Token: 0x060007F2 RID: 2034 RVA: 0x000063BF File Offset: 0x000053BF
		// (set) Token: 0x060007F1 RID: 2033 RVA: 0x000063B6 File Offset: 0x000053B6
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

		// Token: 0x170003D8 RID: 984
		// (get) Token: 0x060007F4 RID: 2036 RVA: 0x000063D0 File Offset: 0x000053D0
		// (set) Token: 0x060007F3 RID: 2035 RVA: 0x000063C7 File Offset: 0x000053C7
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

		// Token: 0x170003D9 RID: 985
		// (get) Token: 0x060007F6 RID: 2038 RVA: 0x000063E1 File Offset: 0x000053E1
		// (set) Token: 0x060007F5 RID: 2037 RVA: 0x000063D8 File Offset: 0x000053D8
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

		// Token: 0x170003DA RID: 986
		// (get) Token: 0x060007F8 RID: 2040 RVA: 0x000063F2 File Offset: 0x000053F2
		// (set) Token: 0x060007F7 RID: 2039 RVA: 0x000063E9 File Offset: 0x000053E9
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

		// Token: 0x170003DB RID: 987
		// (get) Token: 0x060007FA RID: 2042 RVA: 0x00006403 File Offset: 0x00005403
		// (set) Token: 0x060007F9 RID: 2041 RVA: 0x000063FA File Offset: 0x000053FA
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

		// Token: 0x170003DC RID: 988
		// (get) Token: 0x060007FC RID: 2044 RVA: 0x00006414 File Offset: 0x00005414
		// (set) Token: 0x060007FB RID: 2043 RVA: 0x0000640B File Offset: 0x0000540B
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

		// Token: 0x170003DD RID: 989
		// (get) Token: 0x060007FE RID: 2046 RVA: 0x00006425 File Offset: 0x00005425
		// (set) Token: 0x060007FD RID: 2045 RVA: 0x0000641C File Offset: 0x0000541C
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

		// Token: 0x170003DE RID: 990
		// (get) Token: 0x06000800 RID: 2048 RVA: 0x00006436 File Offset: 0x00005436
		// (set) Token: 0x060007FF RID: 2047 RVA: 0x0000642D File Offset: 0x0000542D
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

		// Token: 0x170003DF RID: 991
		// (get) Token: 0x06000802 RID: 2050 RVA: 0x00006447 File Offset: 0x00005447
		// (set) Token: 0x06000801 RID: 2049 RVA: 0x0000643E File Offset: 0x0000543E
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

		// Token: 0x170003E0 RID: 992
		// (get) Token: 0x06000804 RID: 2052 RVA: 0x00006458 File Offset: 0x00005458
		// (set) Token: 0x06000803 RID: 2051 RVA: 0x0000644F File Offset: 0x0000544F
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

		// Token: 0x170003E1 RID: 993
		// (get) Token: 0x06000806 RID: 2054 RVA: 0x00006469 File Offset: 0x00005469
		// (set) Token: 0x06000805 RID: 2053 RVA: 0x00006460 File Offset: 0x00005460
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

		// Token: 0x170003E2 RID: 994
		// (get) Token: 0x06000808 RID: 2056 RVA: 0x0000647A File Offset: 0x0000547A
		// (set) Token: 0x06000807 RID: 2055 RVA: 0x00006471 File Offset: 0x00005471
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

		// Token: 0x170003E3 RID: 995
		// (get) Token: 0x0600080A RID: 2058 RVA: 0x0000648B File Offset: 0x0000548B
		// (set) Token: 0x06000809 RID: 2057 RVA: 0x00006482 File Offset: 0x00005482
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

		// Token: 0x170003E4 RID: 996
		// (get) Token: 0x0600080C RID: 2060 RVA: 0x0000649C File Offset: 0x0000549C
		// (set) Token: 0x0600080B RID: 2059 RVA: 0x00006493 File Offset: 0x00005493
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

		// Token: 0x040003DA RID: 986
		private Guid _id;

		// Token: 0x040003DB RID: 987
		private string _teacherno;

		// Token: 0x040003DC RID: 988
		private int? _columnid;

		// Token: 0x040003DD RID: 989
		private string _columnpath;

		// Token: 0x040003DE RID: 990
		private string _awardsname;

		// Token: 0x040003DF RID: 991
		private string _researchname;

		// Token: 0x040003E0 RID: 992
		private string _typecode;

		// Token: 0x040003E1 RID: 993
		private string _levecode;

		// Token: 0x040003E2 RID: 994
		private string _rankcode;

		// Token: 0x040003E3 RID: 995
		private string _publishunit;

		// Token: 0x040003E4 RID: 996
		private DateTime? _publishdate;

		// Token: 0x040003E5 RID: 997
		private bool _isfirstauthor;

		// Token: 0x040003E6 RID: 998
		private DateTime? _awardsdate;

		// Token: 0x040003E7 RID: 999
		private string _awardsdesc;

		// Token: 0x040003E8 RID: 1000
		private string _toawardsunit;

		// Token: 0x040003E9 RID: 1001
		private bool _ispassschool;

		// Token: 0x040003EA RID: 1002
		private DateTime? _schoolpasstime;

		// Token: 0x040003EB RID: 1003
		private Guid _schoolpassby;

		// Token: 0x040003EC RID: 1004
		private bool _ispasscounty;

		// Token: 0x040003ED RID: 1005
		private DateTime? _countypasstime;

		// Token: 0x040003EE RID: 1006
		private Guid _countypassby;

		// Token: 0x040003EF RID: 1007
		private bool _ispasscity;

		// Token: 0x040003F0 RID: 1008
		private DateTime? _citylpasstime;

		// Token: 0x040003F1 RID: 1009
		private Guid _citypassby;

		// Token: 0x040003F2 RID: 1010
		private bool _ispassprovince;

		// Token: 0x040003F3 RID: 1011
		private DateTime? _provincepasstime;

		// Token: 0x040003F4 RID: 1012
		private Guid _provincepassby;

		// Token: 0x040003F5 RID: 1013
		private DateTime? _createdate;

		// Token: 0x040003F6 RID: 1014
		private DateTime? _lasteditdate;

		// Token: 0x040003F7 RID: 1015
		private Guid _lasteditby;
	}
}
