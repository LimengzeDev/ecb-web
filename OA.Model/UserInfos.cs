using System;

namespace OA.Model
{
	// Token: 0x02000062 RID: 98
	[Serializable]
	public class UserInfos
	{
		// Token: 0x1700042F RID: 1071
		// (get) Token: 0x060008BE RID: 2238 RVA: 0x00006B85 File Offset: 0x00004D85
		// (set) Token: 0x060008BF RID: 2239 RVA: 0x00006B8D File Offset: 0x00004D8D
		public int ColumnId { get; set; }

		// Token: 0x17000430 RID: 1072
		// (get) Token: 0x060008C0 RID: 2240 RVA: 0x00006B96 File Offset: 0x00004D96
		// (set) Token: 0x060008C1 RID: 2241 RVA: 0x00006B9E File Offset: 0x00004D9E
		public string NewCardId { get; set; }

		// Token: 0x17000431 RID: 1073
		// (get) Token: 0x060008C2 RID: 2242 RVA: 0x00006BA7 File Offset: 0x00004DA7
		// (set) Token: 0x060008C3 RID: 2243 RVA: 0x00006BAF File Offset: 0x00004DAF
		public bool IsMinBan { get; set; }

		// Token: 0x17000432 RID: 1074
		// (get) Token: 0x060008C4 RID: 2244 RVA: 0x00006BB8 File Offset: 0x00004DB8
		// (set) Token: 0x060008C5 RID: 2245 RVA: 0x00006BC0 File Offset: 0x00004DC0
		public bool IsDeleted { get; set; }

		// Token: 0x17000433 RID: 1075
		// (get) Token: 0x060008C6 RID: 2246 RVA: 0x00006BC9 File Offset: 0x00004DC9
		// (set) Token: 0x060008C7 RID: 2247 RVA: 0x00006BD1 File Offset: 0x00004DD1
		public string UserQQ { get; set; }

		// Token: 0x17000434 RID: 1076
		// (get) Token: 0x060008C9 RID: 2249 RVA: 0x00006BE3 File Offset: 0x00004DE3
		// (set) Token: 0x060008C8 RID: 2248 RVA: 0x00006BDA File Offset: 0x00004DDA
		public Guid UserInfoID
		{
			get
			{
				return this._userinfoid;
			}
			set
			{
				this._userinfoid = value;
			}
		}

		// Token: 0x17000435 RID: 1077
		// (get) Token: 0x060008CB RID: 2251 RVA: 0x00006BF4 File Offset: 0x00004DF4
		// (set) Token: 0x060008CA RID: 2250 RVA: 0x00006BEB File Offset: 0x00004DEB
		public Guid UserID
		{
			get
			{
				return this._userid;
			}
			set
			{
				this._userid = value;
			}
		}

		// Token: 0x17000436 RID: 1078
		// (get) Token: 0x060008CD RID: 2253 RVA: 0x00006C05 File Offset: 0x00004E05
		// (set) Token: 0x060008CC RID: 2252 RVA: 0x00006BFC File Offset: 0x00004DFC
		public string UserNo
		{
			get
			{
				return this._userno;
			}
			set
			{
				this._userno = value;
			}
		}

		// Token: 0x17000437 RID: 1079
		// (get) Token: 0x060008CF RID: 2255 RVA: 0x00006C16 File Offset: 0x00004E16
		// (set) Token: 0x060008CE RID: 2254 RVA: 0x00006C0D File Offset: 0x00004E0D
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

		// Token: 0x17000438 RID: 1080
		// (get) Token: 0x060008D1 RID: 2257 RVA: 0x00006C27 File Offset: 0x00004E27
		// (set) Token: 0x060008D0 RID: 2256 RVA: 0x00006C1E File Offset: 0x00004E1E
		public string TName
		{
			get
			{
				return this._tname;
			}
			set
			{
				this._tname = value;
			}
		}

		// Token: 0x17000439 RID: 1081
		// (get) Token: 0x060008D3 RID: 2259 RVA: 0x00006C38 File Offset: 0x00004E38
		// (set) Token: 0x060008D2 RID: 2258 RVA: 0x00006C2F File Offset: 0x00004E2F
		public string CengYongMing
		{
			get
			{
				return this._cengyongming;
			}
			set
			{
				this._cengyongming = value;
			}
		}

		// Token: 0x1700043A RID: 1082
		// (get) Token: 0x060008D5 RID: 2261 RVA: 0x00006C49 File Offset: 0x00004E49
		// (set) Token: 0x060008D4 RID: 2260 RVA: 0x00006C40 File Offset: 0x00004E40
		public string NameQuanPin
		{
			get
			{
				return this._namequanpin;
			}
			set
			{
				this._namequanpin = value;
			}
		}

		// Token: 0x1700043B RID: 1083
		// (get) Token: 0x060008D7 RID: 2263 RVA: 0x00006C5A File Offset: 0x00004E5A
		// (set) Token: 0x060008D6 RID: 2262 RVA: 0x00006C51 File Offset: 0x00004E51
		public string Sex
		{
			get
			{
				return this._sex;
			}
			set
			{
				this._sex = value;
			}
		}

		// Token: 0x1700043C RID: 1084
		// (get) Token: 0x060008D9 RID: 2265 RVA: 0x00006C6B File Offset: 0x00004E6B
		// (set) Token: 0x060008D8 RID: 2264 RVA: 0x00006C62 File Offset: 0x00004E62
		public string Birthday
		{
			get
			{
				return this._birthday;
			}
			set
			{
				this._birthday = value;
			}
		}

		// Token: 0x1700043D RID: 1085
		// (get) Token: 0x060008DB RID: 2267 RVA: 0x00006C7C File Offset: 0x00004E7C
		// (set) Token: 0x060008DA RID: 2266 RVA: 0x00006C73 File Offset: 0x00004E73
		public int NationalID
		{
			get
			{
				return this._nationalid;
			}
			set
			{
				this._nationalid = value;
			}
		}

		// Token: 0x1700043E RID: 1086
		// (get) Token: 0x060008DD RID: 2269 RVA: 0x00006C8D File Offset: 0x00004E8D
		// (set) Token: 0x060008DC RID: 2268 RVA: 0x00006C84 File Offset: 0x00004E84
		public int PoliticalID
		{
			get
			{
				return this._politicalid;
			}
			set
			{
				this._politicalid = value;
			}
		}

		// Token: 0x1700043F RID: 1087
		// (get) Token: 0x060008DF RID: 2271 RVA: 0x00006C9E File Offset: 0x00004E9E
		// (set) Token: 0x060008DE RID: 2270 RVA: 0x00006C95 File Offset: 0x00004E95
		public string NativeID
		{
			get
			{
				return this._nativeid;
			}
			set
			{
				this._nativeid = value;
			}
		}

		// Token: 0x17000440 RID: 1088
		// (get) Token: 0x060008E1 RID: 2273 RVA: 0x00006CAF File Offset: 0x00004EAF
		// (set) Token: 0x060008E0 RID: 2272 RVA: 0x00006CA6 File Offset: 0x00004EA6
		public string UserPhoto
		{
			get
			{
				return this._userphoto;
			}
			set
			{
				this._userphoto = value;
			}
		}

		// Token: 0x17000441 RID: 1089
		// (get) Token: 0x060008E3 RID: 2275 RVA: 0x00006CC0 File Offset: 0x00004EC0
		// (set) Token: 0x060008E2 RID: 2274 RVA: 0x00006CB7 File Offset: 0x00004EB7
		public string IdCard
		{
			get
			{
				return this._idcard;
			}
			set
			{
				this._idcard = value;
			}
		}

		// Token: 0x17000442 RID: 1090
		// (get) Token: 0x060008E5 RID: 2277 RVA: 0x00006CD1 File Offset: 0x00004ED1
		// (set) Token: 0x060008E4 RID: 2276 RVA: 0x00006CC8 File Offset: 0x00004EC8
		public string Telephone
		{
			get
			{
				return this._telephone;
			}
			set
			{
				this._telephone = value;
			}
		}

		// Token: 0x17000443 RID: 1091
		// (get) Token: 0x060008E7 RID: 2279 RVA: 0x00006CE2 File Offset: 0x00004EE2
		// (set) Token: 0x060008E6 RID: 2278 RVA: 0x00006CD9 File Offset: 0x00004ED9
		public string Email
		{
			get
			{
				return this._email;
			}
			set
			{
				this._email = value;
			}
		}

		// Token: 0x17000444 RID: 1092
		// (get) Token: 0x060008E9 RID: 2281 RVA: 0x00006CF3 File Offset: 0x00004EF3
		// (set) Token: 0x060008E8 RID: 2280 RVA: 0x00006CEA File Offset: 0x00004EEA
		public DateTime WorkingTime
		{
			get
			{
				return this._workingtime;
			}
			set
			{
				this._workingtime = value;
			}
		}

		// Token: 0x17000445 RID: 1093
		// (get) Token: 0x060008EB RID: 2283 RVA: 0x00006D04 File Offset: 0x00004F04
		// (set) Token: 0x060008EA RID: 2282 RVA: 0x00006CFB File Offset: 0x00004EFB
		public int QualificationID
		{
			get
			{
				return this._qualificationid;
			}
			set
			{
				this._qualificationid = value;
			}
		}

		// Token: 0x17000446 RID: 1094
		// (get) Token: 0x060008ED RID: 2285 RVA: 0x00006D15 File Offset: 0x00004F15
		// (set) Token: 0x060008EC RID: 2284 RVA: 0x00006D0C File Offset: 0x00004F0C
		public string GraduateSchool
		{
			get
			{
				return this._graduateschool;
			}
			set
			{
				this._graduateschool = value;
			}
		}

		// Token: 0x17000447 RID: 1095
		// (get) Token: 0x060008EF RID: 2287 RVA: 0x00006D26 File Offset: 0x00004F26
		// (set) Token: 0x060008EE RID: 2286 RVA: 0x00006D1D File Offset: 0x00004F1D
		public DateTime? GraduateTime
		{
			get
			{
				return this._graduatetime;
			}
			set
			{
				this._graduatetime = value;
			}
		}

		// Token: 0x17000448 RID: 1096
		// (get) Token: 0x060008F1 RID: 2289 RVA: 0x00006D37 File Offset: 0x00004F37
		// (set) Token: 0x060008F0 RID: 2288 RVA: 0x00006D2E File Offset: 0x00004F2E
		public string MajorName
		{
			get
			{
				return this._majorname;
			}
			set
			{
				this._majorname = value;
			}
		}

		// Token: 0x17000449 RID: 1097
		// (get) Token: 0x060008F3 RID: 2291 RVA: 0x00006D48 File Offset: 0x00004F48
		// (set) Token: 0x060008F2 RID: 2290 RVA: 0x00006D3F File Offset: 0x00004F3F
		public int? OtherQualificationID
		{
			get
			{
				return this._otherqualificationid;
			}
			set
			{
				this._otherqualificationid = value;
			}
		}

		// Token: 0x1700044A RID: 1098
		// (get) Token: 0x060008F5 RID: 2293 RVA: 0x00006D59 File Offset: 0x00004F59
		// (set) Token: 0x060008F4 RID: 2292 RVA: 0x00006D50 File Offset: 0x00004F50
		public int? OtherQualificationGetWay
		{
			get
			{
				return this._otherqualificationgetway;
			}
			set
			{
				this._otherqualificationgetway = value;
			}
		}

		// Token: 0x1700044B RID: 1099
		// (get) Token: 0x060008F7 RID: 2295 RVA: 0x00006D6A File Offset: 0x00004F6A
		// (set) Token: 0x060008F6 RID: 2294 RVA: 0x00006D61 File Offset: 0x00004F61
		public int DegreeID
		{
			get
			{
				return this._degreeid;
			}
			set
			{
				this._degreeid = value;
			}
		}

		// Token: 0x1700044C RID: 1100
		// (get) Token: 0x060008F9 RID: 2297 RVA: 0x00006D7B File Offset: 0x00004F7B
		// (set) Token: 0x060008F8 RID: 2296 RVA: 0x00006D72 File Offset: 0x00004F72
		public int UserTypeID
		{
			get
			{
				return this._usertypeid;
			}
			set
			{
				this._usertypeid = value;
			}
		}

		// Token: 0x1700044D RID: 1101
		// (get) Token: 0x060008FB RID: 2299 RVA: 0x00006D8C File Offset: 0x00004F8C
		// (set) Token: 0x060008FA RID: 2298 RVA: 0x00006D83 File Offset: 0x00004F83
		public string UserTypeName
		{
			get
			{
				return this._usertypename;
			}
			set
			{
				this._usertypename = value;
			}
		}

		// Token: 0x1700044E RID: 1102
		// (get) Token: 0x060008FD RID: 2301 RVA: 0x00006D9D File Offset: 0x00004F9D
		// (set) Token: 0x060008FC RID: 2300 RVA: 0x00006D94 File Offset: 0x00004F94
		public DateTime? AsCurrentJobTime
		{
			get
			{
				return this._ascurrentjobtime;
			}
			set
			{
				this._ascurrentjobtime = value;
			}
		}

		// Token: 0x1700044F RID: 1103
		// (get) Token: 0x060008FF RID: 2303 RVA: 0x00006DAE File Offset: 0x00004FAE
		// (set) Token: 0x060008FE RID: 2302 RVA: 0x00006DA5 File Offset: 0x00004FA5
		public bool? IsGetHeadmasterZGZ
		{
			get
			{
				return this._isgetheadmasterzgz;
			}
			set
			{
				this._isgetheadmasterzgz = value;
			}
		}

		// Token: 0x17000450 RID: 1104
		// (get) Token: 0x06000901 RID: 2305 RVA: 0x00006DBF File Offset: 0x00004FBF
		// (set) Token: 0x06000900 RID: 2304 RVA: 0x00006DB6 File Offset: 0x00004FB6
		public DateTime? GetHeadmasterZGZTime
		{
			get
			{
				return this._getheadmasterzgztime;
			}
			set
			{
				this._getheadmasterzgztime = value;
			}
		}

		// Token: 0x17000451 RID: 1105
		// (get) Token: 0x06000903 RID: 2307 RVA: 0x00006DD0 File Offset: 0x00004FD0
		// (set) Token: 0x06000902 RID: 2306 RVA: 0x00006DC7 File Offset: 0x00004FC7
		public string HeadmasterCultivateCollege
		{
			get
			{
				return this._headmastercultivatecollege;
			}
			set
			{
				this._headmastercultivatecollege = value;
			}
		}

		// Token: 0x17000452 RID: 1106
		// (get) Token: 0x06000905 RID: 2309 RVA: 0x00006DE1 File Offset: 0x00004FE1
		// (set) Token: 0x06000904 RID: 2308 RVA: 0x00006DD8 File Offset: 0x00004FD8
		public bool? IsGetHeadmasterAdvanceCultivateHGZ
		{
			get
			{
				return this._isgetheadmasteradvancecultivatehgz;
			}
			set
			{
				this._isgetheadmasteradvancecultivatehgz = value;
			}
		}

		// Token: 0x17000453 RID: 1107
		// (get) Token: 0x06000907 RID: 2311 RVA: 0x00006DF2 File Offset: 0x00004FF2
		// (set) Token: 0x06000906 RID: 2310 RVA: 0x00006DE9 File Offset: 0x00004FE9
		public DateTime? GetHeadmasterAdvanceCultivateHGZTime
		{
			get
			{
				return this._getheadmasteradvancecultivatehgztime;
			}
			set
			{
				this._getheadmasteradvancecultivatehgztime = value;
			}
		}

		// Token: 0x17000454 RID: 1108
		// (get) Token: 0x06000909 RID: 2313 RVA: 0x00006E03 File Offset: 0x00005003
		// (set) Token: 0x06000908 RID: 2312 RVA: 0x00006DFA File Offset: 0x00004FFA
		public string HeadmasterAdvanceCultivateCollege
		{
			get
			{
				return this._headmasteradvancecultivatecollege;
			}
			set
			{
				this._headmasteradvancecultivatecollege = value;
			}
		}

		// Token: 0x17000455 RID: 1109
		// (get) Token: 0x0600090B RID: 2315 RVA: 0x00006E14 File Offset: 0x00005014
		// (set) Token: 0x0600090A RID: 2314 RVA: 0x00006E0B File Offset: 0x0000500B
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

		// Token: 0x17000456 RID: 1110
		// (get) Token: 0x0600090D RID: 2317 RVA: 0x00006E25 File Offset: 0x00005025
		// (set) Token: 0x0600090C RID: 2316 RVA: 0x00006E1C File Offset: 0x0000501C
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

		// Token: 0x17000457 RID: 1111
		// (get) Token: 0x0600090F RID: 2319 RVA: 0x00006E36 File Offset: 0x00005036
		// (set) Token: 0x0600090E RID: 2318 RVA: 0x00006E2D File Offset: 0x0000502D
		public DateTime SchoolPassTime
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

		// Token: 0x17000458 RID: 1112
		// (get) Token: 0x06000911 RID: 2321 RVA: 0x00006E47 File Offset: 0x00005047
		// (set) Token: 0x06000910 RID: 2320 RVA: 0x00006E3E File Offset: 0x0000503E
		public string SchoolPassComments
		{
			get
			{
				return this._schoolpasscomments;
			}
			set
			{
				this._schoolpasscomments = value;
			}
		}

		// Token: 0x17000459 RID: 1113
		// (get) Token: 0x06000913 RID: 2323 RVA: 0x00006E58 File Offset: 0x00005058
		// (set) Token: 0x06000912 RID: 2322 RVA: 0x00006E4F File Offset: 0x0000504F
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

		// Token: 0x1700045A RID: 1114
		// (get) Token: 0x06000915 RID: 2325 RVA: 0x00006E69 File Offset: 0x00005069
		// (set) Token: 0x06000914 RID: 2324 RVA: 0x00006E60 File Offset: 0x00005060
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

		// Token: 0x1700045B RID: 1115
		// (get) Token: 0x06000917 RID: 2327 RVA: 0x00006E7A File Offset: 0x0000507A
		// (set) Token: 0x06000916 RID: 2326 RVA: 0x00006E71 File Offset: 0x00005071
		public DateTime CountyPassTime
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

		// Token: 0x1700045C RID: 1116
		// (get) Token: 0x06000919 RID: 2329 RVA: 0x00006E8B File Offset: 0x0000508B
		// (set) Token: 0x06000918 RID: 2328 RVA: 0x00006E82 File Offset: 0x00005082
		public string CountyPassComments
		{
			get
			{
				return this._countypasscomments;
			}
			set
			{
				this._countypasscomments = value;
			}
		}

		// Token: 0x1700045D RID: 1117
		// (get) Token: 0x0600091B RID: 2331 RVA: 0x00006E9C File Offset: 0x0000509C
		// (set) Token: 0x0600091A RID: 2330 RVA: 0x00006E93 File Offset: 0x00005093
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

		// Token: 0x1700045E RID: 1118
		// (get) Token: 0x0600091D RID: 2333 RVA: 0x00006EAD File Offset: 0x000050AD
		// (set) Token: 0x0600091C RID: 2332 RVA: 0x00006EA4 File Offset: 0x000050A4
		public DateTime CitylPassTime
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

		// Token: 0x1700045F RID: 1119
		// (get) Token: 0x0600091F RID: 2335 RVA: 0x00006EBE File Offset: 0x000050BE
		// (set) Token: 0x0600091E RID: 2334 RVA: 0x00006EB5 File Offset: 0x000050B5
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

		// Token: 0x17000460 RID: 1120
		// (get) Token: 0x06000921 RID: 2337 RVA: 0x00006ECF File Offset: 0x000050CF
		// (set) Token: 0x06000920 RID: 2336 RVA: 0x00006EC6 File Offset: 0x000050C6
		public string CityPassComments
		{
			get
			{
				return this._citypasscomments;
			}
			set
			{
				this._citypasscomments = value;
			}
		}

		// Token: 0x17000461 RID: 1121
		// (get) Token: 0x06000923 RID: 2339 RVA: 0x00006EE0 File Offset: 0x000050E0
		// (set) Token: 0x06000922 RID: 2338 RVA: 0x00006ED7 File Offset: 0x000050D7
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

		// Token: 0x17000462 RID: 1122
		// (get) Token: 0x06000925 RID: 2341 RVA: 0x00006EF1 File Offset: 0x000050F1
		// (set) Token: 0x06000924 RID: 2340 RVA: 0x00006EE8 File Offset: 0x000050E8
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

		// Token: 0x17000463 RID: 1123
		// (get) Token: 0x06000927 RID: 2343 RVA: 0x00006F02 File Offset: 0x00005102
		// (set) Token: 0x06000926 RID: 2342 RVA: 0x00006EF9 File Offset: 0x000050F9
		public DateTime ProvincePassTime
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

		// Token: 0x17000464 RID: 1124
		// (get) Token: 0x06000929 RID: 2345 RVA: 0x00006F13 File Offset: 0x00005113
		// (set) Token: 0x06000928 RID: 2344 RVA: 0x00006F0A File Offset: 0x0000510A
		public string ProvincePassComments
		{
			get
			{
				return this._provincepasscomments;
			}
			set
			{
				this._provincepasscomments = value;
			}
		}

		// Token: 0x17000465 RID: 1125
		// (get) Token: 0x0600092B RID: 2347 RVA: 0x00006F24 File Offset: 0x00005124
		// (set) Token: 0x0600092A RID: 2346 RVA: 0x00006F1B File Offset: 0x0000511B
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

		// Token: 0x17000466 RID: 1126
		// (get) Token: 0x0600092D RID: 2349 RVA: 0x00006F35 File Offset: 0x00005135
		// (set) Token: 0x0600092C RID: 2348 RVA: 0x00006F2C File Offset: 0x0000512C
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

		// Token: 0x17000467 RID: 1127
		// (get) Token: 0x0600092F RID: 2351 RVA: 0x00006F46 File Offset: 0x00005146
		// (set) Token: 0x0600092E RID: 2350 RVA: 0x00006F3D File Offset: 0x0000513D
		public DateTime LastEditDate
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

		// Token: 0x17000468 RID: 1128
		// (get) Token: 0x06000931 RID: 2353 RVA: 0x00006F57 File Offset: 0x00005157
		// (set) Token: 0x06000930 RID: 2352 RVA: 0x00006F4E File Offset: 0x0000514E
		public string UserPwd
		{
			get
			{
				return this._userpwd;
			}
			set
			{
				this._userpwd = value;
			}
		}

		// Token: 0x17000469 RID: 1129
		// (get) Token: 0x06000933 RID: 2355 RVA: 0x00006F68 File Offset: 0x00005168
		// (set) Token: 0x06000932 RID: 2354 RVA: 0x00006F5F File Offset: 0x0000515F
		public string MobilePhone
		{
			get
			{
				return this._mobilephone;
			}
			set
			{
				this._mobilephone = value;
			}
		}

		// Token: 0x1700046A RID: 1130
		// (get) Token: 0x06000935 RID: 2357 RVA: 0x00006F79 File Offset: 0x00005179
		// (set) Token: 0x06000934 RID: 2356 RVA: 0x00006F70 File Offset: 0x00005170
		public int? StudyDegreeID
		{
			get
			{
				return this._studydegreeid;
			}
			set
			{
				this._studydegreeid = value;
			}
		}

		// Token: 0x1700046B RID: 1131
		// (get) Token: 0x06000937 RID: 2359 RVA: 0x00006F8A File Offset: 0x0000518A
		// (set) Token: 0x06000936 RID: 2358 RVA: 0x00006F81 File Offset: 0x00005181
		public int? StudyQualificationID
		{
			get
			{
				return this._studyqualificationid;
			}
			set
			{
				this._studyqualificationid = value;
			}
		}

		// Token: 0x1700046C RID: 1132
		// (get) Token: 0x06000939 RID: 2361 RVA: 0x00006F9B File Offset: 0x0000519B
		// (set) Token: 0x06000938 RID: 2360 RVA: 0x00006F92 File Offset: 0x00005192
		public string TeachingSubject
		{
			get
			{
				return this._teachingsubject;
			}
			set
			{
				this._teachingsubject = value;
			}
		}

		// Token: 0x1700046D RID: 1133
		// (get) Token: 0x0600093B RID: 2363 RVA: 0x00006FAC File Offset: 0x000051AC
		// (set) Token: 0x0600093A RID: 2362 RVA: 0x00006FA3 File Offset: 0x000051A3
		public string SubjectHeader
		{
			get
			{
				return this._subjectheader;
			}
			set
			{
				this._subjectheader = value;
			}
		}

		// Token: 0x1700046E RID: 1134
		// (get) Token: 0x0600093D RID: 2365 RVA: 0x00006FBD File Offset: 0x000051BD
		// (set) Token: 0x0600093C RID: 2364 RVA: 0x00006FB4 File Offset: 0x000051B4
		public string EliteTeacher
		{
			get
			{
				return this._eliteteacher;
			}
			set
			{
				this._eliteteacher = value;
			}
		}

		// Token: 0x1700046F RID: 1135
		// (get) Token: 0x0600093F RID: 2367 RVA: 0x00006FCE File Offset: 0x000051CE
		// (set) Token: 0x0600093E RID: 2366 RVA: 0x00006FC5 File Offset: 0x000051C5
		public bool GPNCTeacher
		{
			get
			{
				return this._gpncteacher;
			}
			set
			{
				this._gpncteacher = value;
			}
		}

		// Token: 0x17000470 RID: 1136
		// (get) Token: 0x06000941 RID: 2369 RVA: 0x00006FDF File Offset: 0x000051DF
		// (set) Token: 0x06000940 RID: 2368 RVA: 0x00006FD6 File Offset: 0x000051D6
		public bool MBZZTeacher
		{
			get
			{
				return this._mbzzteacher;
			}
			set
			{
				this._mbzzteacher = value;
			}
		}

		// Token: 0x17000471 RID: 1137
		// (get) Token: 0x06000943 RID: 2371 RVA: 0x00006FF0 File Offset: 0x000051F0
		// (set) Token: 0x06000942 RID: 2370 RVA: 0x00006FE7 File Offset: 0x000051E7
		public bool TGTeacher
		{
			get
			{
				return this._tgteacher;
			}
			set
			{
				this._tgteacher = value;
			}
		}

		// Token: 0x17000472 RID: 1138
		// (get) Token: 0x06000945 RID: 2373 RVA: 0x00007001 File Offset: 0x00005201
		// (set) Token: 0x06000944 RID: 2372 RVA: 0x00006FF8 File Offset: 0x000051F8
		public bool? IsEnabledEdit
		{
			get
			{
				return this._isenablededit;
			}
			set
			{
				this._isenablededit = value;
			}
		}

		// Token: 0x17000473 RID: 1139
		// (get) Token: 0x06000947 RID: 2375 RVA: 0x00007012 File Offset: 0x00005212
		// (set) Token: 0x06000946 RID: 2374 RVA: 0x00007009 File Offset: 0x00005209
		public string LastGraduateSchool
		{
			get
			{
				return this._lastgraduateschool;
			}
			set
			{
				this._lastgraduateschool = value;
			}
		}

		// Token: 0x17000474 RID: 1140
		// (get) Token: 0x06000949 RID: 2377 RVA: 0x00007023 File Offset: 0x00005223
		// (set) Token: 0x06000948 RID: 2376 RVA: 0x0000701A File Offset: 0x0000521A
		public DateTime? LastGraduateTime
		{
			get
			{
				return this._lastgraduatetime;
			}
			set
			{
				this._lastgraduatetime = value;
			}
		}

		// Token: 0x17000475 RID: 1141
		// (get) Token: 0x0600094B RID: 2379 RVA: 0x00007034 File Offset: 0x00005234
		// (set) Token: 0x0600094A RID: 2378 RVA: 0x0000702B File Offset: 0x0000522B
		public string LastMajorName
		{
			get
			{
				return this._lastmajorname;
			}
			set
			{
				this._lastmajorname = value;
			}
		}

		// Token: 0x17000476 RID: 1142
		// (get) Token: 0x0600094D RID: 2381 RVA: 0x00007045 File Offset: 0x00005245
		// (set) Token: 0x0600094C RID: 2380 RVA: 0x0000703C File Offset: 0x0000523C
		public int? ZGZType
		{
			get
			{
				return this._zgztype;
			}
			set
			{
				this._zgztype = value;
			}
		}

		// Token: 0x17000477 RID: 1143
		// (get) Token: 0x0600094F RID: 2383 RVA: 0x00007056 File Offset: 0x00005256
		// (set) Token: 0x0600094E RID: 2382 RVA: 0x0000704D File Offset: 0x0000524D
		public int? FirstDegreeID
		{
			get
			{
				return this._firstdegreeid;
			}
			set
			{
				this._firstdegreeid = value;
			}
		}

		// Token: 0x17000478 RID: 1144
		// (get) Token: 0x06000951 RID: 2385 RVA: 0x00007067 File Offset: 0x00005267
		// (set) Token: 0x06000950 RID: 2384 RVA: 0x0000705E File Offset: 0x0000525E
		public int? UserStatus
		{
			get
			{
				return this._userstatus;
			}
			set
			{
				this._userstatus = value;
			}
		}

		// Token: 0x0400042F RID: 1071
		private Guid _userinfoid;

		// Token: 0x04000430 RID: 1072
		private Guid _userid;

		// Token: 0x04000431 RID: 1073
		private string _userno;

		// Token: 0x04000432 RID: 1074
		private string _columnpath;

		// Token: 0x04000433 RID: 1075
		private string _tname;

		// Token: 0x04000434 RID: 1076
		private string _cengyongming;

		// Token: 0x04000435 RID: 1077
		private string _namequanpin;

		// Token: 0x04000436 RID: 1078
		private string _sex;

		// Token: 0x04000437 RID: 1079
		private string _birthday;

		// Token: 0x04000438 RID: 1080
		private int _nationalid;

		// Token: 0x04000439 RID: 1081
		private int _politicalid;

		// Token: 0x0400043A RID: 1082
		private string _nativeid;

		// Token: 0x0400043B RID: 1083
		private string _userphoto;

		// Token: 0x0400043C RID: 1084
		private string _idcard;

		// Token: 0x0400043D RID: 1085
		private string _telephone;

		// Token: 0x0400043E RID: 1086
		private string _email;

		// Token: 0x0400043F RID: 1087
		private DateTime _workingtime;

		// Token: 0x04000440 RID: 1088
		private int _qualificationid;

		// Token: 0x04000441 RID: 1089
		private string _graduateschool;

		// Token: 0x04000442 RID: 1090
		private DateTime? _graduatetime;

		// Token: 0x04000443 RID: 1091
		private string _majorname;

		// Token: 0x04000444 RID: 1092
		private int? _otherqualificationid;

		// Token: 0x04000445 RID: 1093
		private int? _otherqualificationgetway;

		// Token: 0x04000446 RID: 1094
		private int _degreeid;

		// Token: 0x04000447 RID: 1095
		private int _usertypeid;

		// Token: 0x04000448 RID: 1096
		private string _usertypename;

		// Token: 0x04000449 RID: 1097
		private DateTime? _ascurrentjobtime;

		// Token: 0x0400044A RID: 1098
		private bool? _isgetheadmasterzgz;

		// Token: 0x0400044B RID: 1099
		private DateTime? _getheadmasterzgztime;

		// Token: 0x0400044C RID: 1100
		private string _headmastercultivatecollege;

		// Token: 0x0400044D RID: 1101
		private bool? _isgetheadmasteradvancecultivatehgz;

		// Token: 0x0400044E RID: 1102
		private DateTime? _getheadmasteradvancecultivatehgztime;

		// Token: 0x0400044F RID: 1103
		private string _headmasteradvancecultivatecollege;

		// Token: 0x04000450 RID: 1104
		private bool _ispassschool;

		// Token: 0x04000451 RID: 1105
		private Guid _schoolpassby;

		// Token: 0x04000452 RID: 1106
		private DateTime _schoolpasstime;

		// Token: 0x04000453 RID: 1107
		private string _schoolpasscomments;

		// Token: 0x04000454 RID: 1108
		private bool _ispasscounty;

		// Token: 0x04000455 RID: 1109
		private Guid _countypassby;

		// Token: 0x04000456 RID: 1110
		private DateTime _countypasstime;

		// Token: 0x04000457 RID: 1111
		private string _countypasscomments;

		// Token: 0x04000458 RID: 1112
		private bool _ispasscity;

		// Token: 0x04000459 RID: 1113
		private DateTime _citylpasstime;

		// Token: 0x0400045A RID: 1114
		private Guid _citypassby;

		// Token: 0x0400045B RID: 1115
		private string _citypasscomments;

		// Token: 0x0400045C RID: 1116
		private bool _ispassprovince;

		// Token: 0x0400045D RID: 1117
		private Guid _provincepassby;

		// Token: 0x0400045E RID: 1118
		private DateTime _provincepasstime;

		// Token: 0x0400045F RID: 1119
		private string _provincepasscomments;

		// Token: 0x04000460 RID: 1120
		private bool _isdelete;

		// Token: 0x04000461 RID: 1121
		private Guid _lasteditby;

		// Token: 0x04000462 RID: 1122
		private DateTime _lasteditdate = DateTime.Now;

		// Token: 0x04000463 RID: 1123
		private string _userpwd;

		// Token: 0x04000464 RID: 1124
		private string _mobilephone;

		// Token: 0x04000465 RID: 1125
		private int? _studydegreeid;

		// Token: 0x04000466 RID: 1126
		private int? _studyqualificationid;

		// Token: 0x04000467 RID: 1127
		private string _teachingsubject;

		// Token: 0x04000468 RID: 1128
		private string _subjectheader;

		// Token: 0x04000469 RID: 1129
		private string _eliteteacher;

		// Token: 0x0400046A RID: 1130
		private bool _gpncteacher;

		// Token: 0x0400046B RID: 1131
		private bool _mbzzteacher;

		// Token: 0x0400046C RID: 1132
		private bool _tgteacher;

		// Token: 0x0400046D RID: 1133
		private bool? _isenablededit = new bool?(true);

		// Token: 0x0400046E RID: 1134
		private string _lastgraduateschool;

		// Token: 0x0400046F RID: 1135
		private DateTime? _lastgraduatetime;

		// Token: 0x04000470 RID: 1136
		private string _lastmajorname;

		// Token: 0x04000471 RID: 1137
		private int? _zgztype;

		// Token: 0x04000472 RID: 1138
		private int? _firstdegreeid;

		// Token: 0x04000473 RID: 1139
		private int? _userstatus;
	}
}
