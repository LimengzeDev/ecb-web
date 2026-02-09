using System;

namespace YunEdu.Model
{
	// Token: 0x02000094 RID: 148
	[Serializable]
	public class UserInfos_History
	{
		// Token: 0x170007F7 RID: 2039
		// (get) Token: 0x06001081 RID: 4225 RVA: 0x0000AD35 File Offset: 0x00009D35
		// (set) Token: 0x06001080 RID: 4224 RVA: 0x0000AD2C File Offset: 0x00009D2C
		public Guid HistoryID
		{
			get
			{
				return this._historyid;
			}
			set
			{
				this._historyid = value;
			}
		}

		// Token: 0x170007F8 RID: 2040
		// (get) Token: 0x06001083 RID: 4227 RVA: 0x0000AD46 File Offset: 0x00009D46
		// (set) Token: 0x06001082 RID: 4226 RVA: 0x0000AD3D File Offset: 0x00009D3D
		public string UpdateType
		{
			get
			{
				return this._updatetype;
			}
			set
			{
				this._updatetype = value;
			}
		}

		// Token: 0x170007F9 RID: 2041
		// (get) Token: 0x06001085 RID: 4229 RVA: 0x0000AD57 File Offset: 0x00009D57
		// (set) Token: 0x06001084 RID: 4228 RVA: 0x0000AD4E File Offset: 0x00009D4E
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

		// Token: 0x170007FA RID: 2042
		// (get) Token: 0x06001087 RID: 4231 RVA: 0x0000AD68 File Offset: 0x00009D68
		// (set) Token: 0x06001086 RID: 4230 RVA: 0x0000AD5F File Offset: 0x00009D5F
		public bool? UpdateOver
		{
			get
			{
				return this._updateover;
			}
			set
			{
				this._updateover = value;
			}
		}

		// Token: 0x170007FB RID: 2043
		// (get) Token: 0x06001089 RID: 4233 RVA: 0x0000AD79 File Offset: 0x00009D79
		// (set) Token: 0x06001088 RID: 4232 RVA: 0x0000AD70 File Offset: 0x00009D70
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

		// Token: 0x170007FC RID: 2044
		// (get) Token: 0x0600108B RID: 4235 RVA: 0x0000AD8A File Offset: 0x00009D8A
		// (set) Token: 0x0600108A RID: 4234 RVA: 0x0000AD81 File Offset: 0x00009D81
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

		// Token: 0x170007FD RID: 2045
		// (get) Token: 0x0600108D RID: 4237 RVA: 0x0000AD9B File Offset: 0x00009D9B
		// (set) Token: 0x0600108C RID: 4236 RVA: 0x0000AD92 File Offset: 0x00009D92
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

		// Token: 0x170007FE RID: 2046
		// (get) Token: 0x0600108F RID: 4239 RVA: 0x0000ADAC File Offset: 0x00009DAC
		// (set) Token: 0x0600108E RID: 4238 RVA: 0x0000ADA3 File Offset: 0x00009DA3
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

		// Token: 0x170007FF RID: 2047
		// (get) Token: 0x06001091 RID: 4241 RVA: 0x0000ADBD File Offset: 0x00009DBD
		// (set) Token: 0x06001090 RID: 4240 RVA: 0x0000ADB4 File Offset: 0x00009DB4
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

		// Token: 0x17000800 RID: 2048
		// (get) Token: 0x06001093 RID: 4243 RVA: 0x0000ADCE File Offset: 0x00009DCE
		// (set) Token: 0x06001092 RID: 4242 RVA: 0x0000ADC5 File Offset: 0x00009DC5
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

		// Token: 0x17000801 RID: 2049
		// (get) Token: 0x06001095 RID: 4245 RVA: 0x0000ADDF File Offset: 0x00009DDF
		// (set) Token: 0x06001094 RID: 4244 RVA: 0x0000ADD6 File Offset: 0x00009DD6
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

		// Token: 0x17000802 RID: 2050
		// (get) Token: 0x06001097 RID: 4247 RVA: 0x0000ADF0 File Offset: 0x00009DF0
		// (set) Token: 0x06001096 RID: 4246 RVA: 0x0000ADE7 File Offset: 0x00009DE7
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

		// Token: 0x17000803 RID: 2051
		// (get) Token: 0x06001099 RID: 4249 RVA: 0x0000AE01 File Offset: 0x00009E01
		// (set) Token: 0x06001098 RID: 4248 RVA: 0x0000ADF8 File Offset: 0x00009DF8
		public int? NationalID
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

		// Token: 0x17000804 RID: 2052
		// (get) Token: 0x0600109B RID: 4251 RVA: 0x0000AE12 File Offset: 0x00009E12
		// (set) Token: 0x0600109A RID: 4250 RVA: 0x0000AE09 File Offset: 0x00009E09
		public int? PoliticalID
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

		// Token: 0x17000805 RID: 2053
		// (get) Token: 0x0600109D RID: 4253 RVA: 0x0000AE23 File Offset: 0x00009E23
		// (set) Token: 0x0600109C RID: 4252 RVA: 0x0000AE1A File Offset: 0x00009E1A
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

		// Token: 0x17000806 RID: 2054
		// (get) Token: 0x0600109F RID: 4255 RVA: 0x0000AE34 File Offset: 0x00009E34
		// (set) Token: 0x0600109E RID: 4254 RVA: 0x0000AE2B File Offset: 0x00009E2B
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

		// Token: 0x17000807 RID: 2055
		// (get) Token: 0x060010A1 RID: 4257 RVA: 0x0000AE45 File Offset: 0x00009E45
		// (set) Token: 0x060010A0 RID: 4256 RVA: 0x0000AE3C File Offset: 0x00009E3C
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

		// Token: 0x17000808 RID: 2056
		// (get) Token: 0x060010A3 RID: 4259 RVA: 0x0000AE56 File Offset: 0x00009E56
		// (set) Token: 0x060010A2 RID: 4258 RVA: 0x0000AE4D File Offset: 0x00009E4D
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

		// Token: 0x17000809 RID: 2057
		// (get) Token: 0x060010A5 RID: 4261 RVA: 0x0000AE67 File Offset: 0x00009E67
		// (set) Token: 0x060010A4 RID: 4260 RVA: 0x0000AE5E File Offset: 0x00009E5E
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

		// Token: 0x1700080A RID: 2058
		// (get) Token: 0x060010A7 RID: 4263 RVA: 0x0000AE78 File Offset: 0x00009E78
		// (set) Token: 0x060010A6 RID: 4262 RVA: 0x0000AE6F File Offset: 0x00009E6F
		public DateTime? WorkingTime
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

		// Token: 0x1700080B RID: 2059
		// (get) Token: 0x060010A9 RID: 4265 RVA: 0x0000AE89 File Offset: 0x00009E89
		// (set) Token: 0x060010A8 RID: 4264 RVA: 0x0000AE80 File Offset: 0x00009E80
		public int? QualificationID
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

		// Token: 0x1700080C RID: 2060
		// (get) Token: 0x060010AB RID: 4267 RVA: 0x0000AE9A File Offset: 0x00009E9A
		// (set) Token: 0x060010AA RID: 4266 RVA: 0x0000AE91 File Offset: 0x00009E91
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

		// Token: 0x1700080D RID: 2061
		// (get) Token: 0x060010AD RID: 4269 RVA: 0x0000AEAB File Offset: 0x00009EAB
		// (set) Token: 0x060010AC RID: 4268 RVA: 0x0000AEA2 File Offset: 0x00009EA2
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

		// Token: 0x1700080E RID: 2062
		// (get) Token: 0x060010AF RID: 4271 RVA: 0x0000AEBC File Offset: 0x00009EBC
		// (set) Token: 0x060010AE RID: 4270 RVA: 0x0000AEB3 File Offset: 0x00009EB3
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

		// Token: 0x1700080F RID: 2063
		// (get) Token: 0x060010B1 RID: 4273 RVA: 0x0000AECD File Offset: 0x00009ECD
		// (set) Token: 0x060010B0 RID: 4272 RVA: 0x0000AEC4 File Offset: 0x00009EC4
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

		// Token: 0x17000810 RID: 2064
		// (get) Token: 0x060010B3 RID: 4275 RVA: 0x0000AEDE File Offset: 0x00009EDE
		// (set) Token: 0x060010B2 RID: 4274 RVA: 0x0000AED5 File Offset: 0x00009ED5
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

		// Token: 0x17000811 RID: 2065
		// (get) Token: 0x060010B5 RID: 4277 RVA: 0x0000AEEF File Offset: 0x00009EEF
		// (set) Token: 0x060010B4 RID: 4276 RVA: 0x0000AEE6 File Offset: 0x00009EE6
		public int? DegreeID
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

		// Token: 0x17000812 RID: 2066
		// (get) Token: 0x060010B7 RID: 4279 RVA: 0x0000AF00 File Offset: 0x00009F00
		// (set) Token: 0x060010B6 RID: 4278 RVA: 0x0000AEF7 File Offset: 0x00009EF7
		public int? UserTypeID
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

		// Token: 0x17000813 RID: 2067
		// (get) Token: 0x060010B9 RID: 4281 RVA: 0x0000AF11 File Offset: 0x00009F11
		// (set) Token: 0x060010B8 RID: 4280 RVA: 0x0000AF08 File Offset: 0x00009F08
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

		// Token: 0x17000814 RID: 2068
		// (get) Token: 0x060010BB RID: 4283 RVA: 0x0000AF22 File Offset: 0x00009F22
		// (set) Token: 0x060010BA RID: 4282 RVA: 0x0000AF19 File Offset: 0x00009F19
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

		// Token: 0x17000815 RID: 2069
		// (get) Token: 0x060010BD RID: 4285 RVA: 0x0000AF33 File Offset: 0x00009F33
		// (set) Token: 0x060010BC RID: 4284 RVA: 0x0000AF2A File Offset: 0x00009F2A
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

		// Token: 0x17000816 RID: 2070
		// (get) Token: 0x060010BF RID: 4287 RVA: 0x0000AF44 File Offset: 0x00009F44
		// (set) Token: 0x060010BE RID: 4286 RVA: 0x0000AF3B File Offset: 0x00009F3B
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

		// Token: 0x17000817 RID: 2071
		// (get) Token: 0x060010C1 RID: 4289 RVA: 0x0000AF55 File Offset: 0x00009F55
		// (set) Token: 0x060010C0 RID: 4288 RVA: 0x0000AF4C File Offset: 0x00009F4C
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

		// Token: 0x17000818 RID: 2072
		// (get) Token: 0x060010C3 RID: 4291 RVA: 0x0000AF66 File Offset: 0x00009F66
		// (set) Token: 0x060010C2 RID: 4290 RVA: 0x0000AF5D File Offset: 0x00009F5D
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

		// Token: 0x17000819 RID: 2073
		// (get) Token: 0x060010C5 RID: 4293 RVA: 0x0000AF77 File Offset: 0x00009F77
		// (set) Token: 0x060010C4 RID: 4292 RVA: 0x0000AF6E File Offset: 0x00009F6E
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

		// Token: 0x1700081A RID: 2074
		// (get) Token: 0x060010C7 RID: 4295 RVA: 0x0000AF88 File Offset: 0x00009F88
		// (set) Token: 0x060010C6 RID: 4294 RVA: 0x0000AF7F File Offset: 0x00009F7F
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

		// Token: 0x1700081B RID: 2075
		// (get) Token: 0x060010C9 RID: 4297 RVA: 0x0000AF99 File Offset: 0x00009F99
		// (set) Token: 0x060010C8 RID: 4296 RVA: 0x0000AF90 File Offset: 0x00009F90
		public bool? IsPassSchool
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

		// Token: 0x1700081C RID: 2076
		// (get) Token: 0x060010CB RID: 4299 RVA: 0x0000AFAA File Offset: 0x00009FAA
		// (set) Token: 0x060010CA RID: 4298 RVA: 0x0000AFA1 File Offset: 0x00009FA1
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

		// Token: 0x1700081D RID: 2077
		// (get) Token: 0x060010CD RID: 4301 RVA: 0x0000AFBB File Offset: 0x00009FBB
		// (set) Token: 0x060010CC RID: 4300 RVA: 0x0000AFB2 File Offset: 0x00009FB2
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

		// Token: 0x1700081E RID: 2078
		// (get) Token: 0x060010CF RID: 4303 RVA: 0x0000AFCC File Offset: 0x00009FCC
		// (set) Token: 0x060010CE RID: 4302 RVA: 0x0000AFC3 File Offset: 0x00009FC3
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

		// Token: 0x1700081F RID: 2079
		// (get) Token: 0x060010D1 RID: 4305 RVA: 0x0000AFDD File Offset: 0x00009FDD
		// (set) Token: 0x060010D0 RID: 4304 RVA: 0x0000AFD4 File Offset: 0x00009FD4
		public bool? IsPassCounty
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

		// Token: 0x17000820 RID: 2080
		// (get) Token: 0x060010D3 RID: 4307 RVA: 0x0000AFEE File Offset: 0x00009FEE
		// (set) Token: 0x060010D2 RID: 4306 RVA: 0x0000AFE5 File Offset: 0x00009FE5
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

		// Token: 0x17000821 RID: 2081
		// (get) Token: 0x060010D5 RID: 4309 RVA: 0x0000AFFF File Offset: 0x00009FFF
		// (set) Token: 0x060010D4 RID: 4308 RVA: 0x0000AFF6 File Offset: 0x00009FF6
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

		// Token: 0x17000822 RID: 2082
		// (get) Token: 0x060010D7 RID: 4311 RVA: 0x0000B010 File Offset: 0x0000A010
		// (set) Token: 0x060010D6 RID: 4310 RVA: 0x0000B007 File Offset: 0x0000A007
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

		// Token: 0x17000823 RID: 2083
		// (get) Token: 0x060010D9 RID: 4313 RVA: 0x0000B021 File Offset: 0x0000A021
		// (set) Token: 0x060010D8 RID: 4312 RVA: 0x0000B018 File Offset: 0x0000A018
		public bool? IsPassCity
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

		// Token: 0x17000824 RID: 2084
		// (get) Token: 0x060010DB RID: 4315 RVA: 0x0000B032 File Offset: 0x0000A032
		// (set) Token: 0x060010DA RID: 4314 RVA: 0x0000B029 File Offset: 0x0000A029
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

		// Token: 0x17000825 RID: 2085
		// (get) Token: 0x060010DD RID: 4317 RVA: 0x0000B043 File Offset: 0x0000A043
		// (set) Token: 0x060010DC RID: 4316 RVA: 0x0000B03A File Offset: 0x0000A03A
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

		// Token: 0x17000826 RID: 2086
		// (get) Token: 0x060010DF RID: 4319 RVA: 0x0000B054 File Offset: 0x0000A054
		// (set) Token: 0x060010DE RID: 4318 RVA: 0x0000B04B File Offset: 0x0000A04B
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

		// Token: 0x17000827 RID: 2087
		// (get) Token: 0x060010E1 RID: 4321 RVA: 0x0000B065 File Offset: 0x0000A065
		// (set) Token: 0x060010E0 RID: 4320 RVA: 0x0000B05C File Offset: 0x0000A05C
		public bool? IsPassProvince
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

		// Token: 0x17000828 RID: 2088
		// (get) Token: 0x060010E3 RID: 4323 RVA: 0x0000B076 File Offset: 0x0000A076
		// (set) Token: 0x060010E2 RID: 4322 RVA: 0x0000B06D File Offset: 0x0000A06D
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

		// Token: 0x17000829 RID: 2089
		// (get) Token: 0x060010E5 RID: 4325 RVA: 0x0000B087 File Offset: 0x0000A087
		// (set) Token: 0x060010E4 RID: 4324 RVA: 0x0000B07E File Offset: 0x0000A07E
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

		// Token: 0x1700082A RID: 2090
		// (get) Token: 0x060010E7 RID: 4327 RVA: 0x0000B098 File Offset: 0x0000A098
		// (set) Token: 0x060010E6 RID: 4326 RVA: 0x0000B08F File Offset: 0x0000A08F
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

		// Token: 0x1700082B RID: 2091
		// (get) Token: 0x060010E9 RID: 4329 RVA: 0x0000B0A9 File Offset: 0x0000A0A9
		// (set) Token: 0x060010E8 RID: 4328 RVA: 0x0000B0A0 File Offset: 0x0000A0A0
		public bool? IsDelete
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

		// Token: 0x1700082C RID: 2092
		// (get) Token: 0x060010EB RID: 4331 RVA: 0x0000B0BA File Offset: 0x0000A0BA
		// (set) Token: 0x060010EA RID: 4330 RVA: 0x0000B0B1 File Offset: 0x0000A0B1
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

		// Token: 0x1700082D RID: 2093
		// (get) Token: 0x060010ED RID: 4333 RVA: 0x0000B0CB File Offset: 0x0000A0CB
		// (set) Token: 0x060010EC RID: 4332 RVA: 0x0000B0C2 File Offset: 0x0000A0C2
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

		// Token: 0x1700082E RID: 2094
		// (get) Token: 0x060010EF RID: 4335 RVA: 0x0000B0DC File Offset: 0x0000A0DC
		// (set) Token: 0x060010EE RID: 4334 RVA: 0x0000B0D3 File Offset: 0x0000A0D3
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

		// Token: 0x1700082F RID: 2095
		// (get) Token: 0x060010F1 RID: 4337 RVA: 0x0000B0ED File Offset: 0x0000A0ED
		// (set) Token: 0x060010F0 RID: 4336 RVA: 0x0000B0E4 File Offset: 0x0000A0E4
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

		// Token: 0x17000830 RID: 2096
		// (get) Token: 0x060010F3 RID: 4339 RVA: 0x0000B0FE File Offset: 0x0000A0FE
		// (set) Token: 0x060010F2 RID: 4338 RVA: 0x0000B0F5 File Offset: 0x0000A0F5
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

		// Token: 0x17000831 RID: 2097
		// (get) Token: 0x060010F5 RID: 4341 RVA: 0x0000B10F File Offset: 0x0000A10F
		// (set) Token: 0x060010F4 RID: 4340 RVA: 0x0000B106 File Offset: 0x0000A106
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

		// Token: 0x17000832 RID: 2098
		// (get) Token: 0x060010F7 RID: 4343 RVA: 0x0000B120 File Offset: 0x0000A120
		// (set) Token: 0x060010F6 RID: 4342 RVA: 0x0000B117 File Offset: 0x0000A117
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

		// Token: 0x17000833 RID: 2099
		// (get) Token: 0x060010F9 RID: 4345 RVA: 0x0000B131 File Offset: 0x0000A131
		// (set) Token: 0x060010F8 RID: 4344 RVA: 0x0000B128 File Offset: 0x0000A128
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

		// Token: 0x17000834 RID: 2100
		// (get) Token: 0x060010FB RID: 4347 RVA: 0x0000B142 File Offset: 0x0000A142
		// (set) Token: 0x060010FA RID: 4346 RVA: 0x0000B139 File Offset: 0x0000A139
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

		// Token: 0x17000835 RID: 2101
		// (get) Token: 0x060010FD RID: 4349 RVA: 0x0000B153 File Offset: 0x0000A153
		// (set) Token: 0x060010FC RID: 4348 RVA: 0x0000B14A File Offset: 0x0000A14A
		public bool? GPNCTeacher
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

		// Token: 0x17000836 RID: 2102
		// (get) Token: 0x060010FF RID: 4351 RVA: 0x0000B164 File Offset: 0x0000A164
		// (set) Token: 0x060010FE RID: 4350 RVA: 0x0000B15B File Offset: 0x0000A15B
		public bool? MBZZTeacher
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

		// Token: 0x17000837 RID: 2103
		// (get) Token: 0x06001101 RID: 4353 RVA: 0x0000B175 File Offset: 0x0000A175
		// (set) Token: 0x06001100 RID: 4352 RVA: 0x0000B16C File Offset: 0x0000A16C
		public bool? TGTeacher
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

		// Token: 0x17000838 RID: 2104
		// (get) Token: 0x06001103 RID: 4355 RVA: 0x0000B186 File Offset: 0x0000A186
		// (set) Token: 0x06001102 RID: 4354 RVA: 0x0000B17D File Offset: 0x0000A17D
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

		// Token: 0x17000839 RID: 2105
		// (get) Token: 0x06001105 RID: 4357 RVA: 0x0000B197 File Offset: 0x0000A197
		// (set) Token: 0x06001104 RID: 4356 RVA: 0x0000B18E File Offset: 0x0000A18E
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

		// Token: 0x1700083A RID: 2106
		// (get) Token: 0x06001107 RID: 4359 RVA: 0x0000B1A8 File Offset: 0x0000A1A8
		// (set) Token: 0x06001106 RID: 4358 RVA: 0x0000B19F File Offset: 0x0000A19F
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

		// Token: 0x1700083B RID: 2107
		// (get) Token: 0x06001109 RID: 4361 RVA: 0x0000B1B9 File Offset: 0x0000A1B9
		// (set) Token: 0x06001108 RID: 4360 RVA: 0x0000B1B0 File Offset: 0x0000A1B0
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

		// Token: 0x1700083C RID: 2108
		// (get) Token: 0x0600110B RID: 4363 RVA: 0x0000B1CA File Offset: 0x0000A1CA
		// (set) Token: 0x0600110A RID: 4362 RVA: 0x0000B1C1 File Offset: 0x0000A1C1
		public string ZGZType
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

		// Token: 0x1700083D RID: 2109
		// (get) Token: 0x0600110D RID: 4365 RVA: 0x0000B1DB File Offset: 0x0000A1DB
		// (set) Token: 0x0600110C RID: 4364 RVA: 0x0000B1D2 File Offset: 0x0000A1D2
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

		// Token: 0x1700083E RID: 2110
		// (get) Token: 0x0600110F RID: 4367 RVA: 0x0000B1EC File Offset: 0x0000A1EC
		// (set) Token: 0x0600110E RID: 4366 RVA: 0x0000B1E3 File Offset: 0x0000A1E3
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

		// Token: 0x0400080B RID: 2059
		private Guid _historyid;

		// Token: 0x0400080C RID: 2060
		private string _updatetype;

		// Token: 0x0400080D RID: 2061
		private DateTime? _updatetime;

		// Token: 0x0400080E RID: 2062
		private bool? _updateover;

		// Token: 0x0400080F RID: 2063
		private Guid _userid;

		// Token: 0x04000810 RID: 2064
		private string _userno;

		// Token: 0x04000811 RID: 2065
		private string _columnpath;

		// Token: 0x04000812 RID: 2066
		private string _tname;

		// Token: 0x04000813 RID: 2067
		private string _cengyongming;

		// Token: 0x04000814 RID: 2068
		private string _namequanpin;

		// Token: 0x04000815 RID: 2069
		private string _sex;

		// Token: 0x04000816 RID: 2070
		private string _birthday;

		// Token: 0x04000817 RID: 2071
		private int? _nationalid;

		// Token: 0x04000818 RID: 2072
		private int? _politicalid;

		// Token: 0x04000819 RID: 2073
		private string _nativeid;

		// Token: 0x0400081A RID: 2074
		private string _userphoto;

		// Token: 0x0400081B RID: 2075
		private string _idcard;

		// Token: 0x0400081C RID: 2076
		private string _telephone;

		// Token: 0x0400081D RID: 2077
		private string _email;

		// Token: 0x0400081E RID: 2078
		private DateTime? _workingtime;

		// Token: 0x0400081F RID: 2079
		private int? _qualificationid;

		// Token: 0x04000820 RID: 2080
		private string _graduateschool;

		// Token: 0x04000821 RID: 2081
		private DateTime? _graduatetime;

		// Token: 0x04000822 RID: 2082
		private string _majorname;

		// Token: 0x04000823 RID: 2083
		private int? _otherqualificationid;

		// Token: 0x04000824 RID: 2084
		private int? _otherqualificationgetway;

		// Token: 0x04000825 RID: 2085
		private int? _degreeid;

		// Token: 0x04000826 RID: 2086
		private int? _usertypeid;

		// Token: 0x04000827 RID: 2087
		private string _usertypename;

		// Token: 0x04000828 RID: 2088
		private DateTime? _ascurrentjobtime;

		// Token: 0x04000829 RID: 2089
		private bool? _isgetheadmasterzgz;

		// Token: 0x0400082A RID: 2090
		private DateTime? _getheadmasterzgztime;

		// Token: 0x0400082B RID: 2091
		private string _headmastercultivatecollege;

		// Token: 0x0400082C RID: 2092
		private bool? _isgetheadmasteradvancecultivatehgz;

		// Token: 0x0400082D RID: 2093
		private DateTime? _getheadmasteradvancecultivatehgztime;

		// Token: 0x0400082E RID: 2094
		private string _headmasteradvancecultivatecollege;

		// Token: 0x0400082F RID: 2095
		private bool? _ispassschool;

		// Token: 0x04000830 RID: 2096
		private Guid _schoolpassby;

		// Token: 0x04000831 RID: 2097
		private DateTime? _schoolpasstime;

		// Token: 0x04000832 RID: 2098
		private string _schoolpasscomments;

		// Token: 0x04000833 RID: 2099
		private bool? _ispasscounty;

		// Token: 0x04000834 RID: 2100
		private Guid _countypassby;

		// Token: 0x04000835 RID: 2101
		private DateTime? _countypasstime;

		// Token: 0x04000836 RID: 2102
		private string _countypasscomments;

		// Token: 0x04000837 RID: 2103
		private bool? _ispasscity;

		// Token: 0x04000838 RID: 2104
		private DateTime? _citylpasstime;

		// Token: 0x04000839 RID: 2105
		private Guid _citypassby;

		// Token: 0x0400083A RID: 2106
		private string _citypasscomments;

		// Token: 0x0400083B RID: 2107
		private bool? _ispassprovince;

		// Token: 0x0400083C RID: 2108
		private Guid _provincepassby;

		// Token: 0x0400083D RID: 2109
		private DateTime? _provincepasstime;

		// Token: 0x0400083E RID: 2110
		private string _provincepasscomments;

		// Token: 0x0400083F RID: 2111
		private bool? _isdelete = new bool?(false);

		// Token: 0x04000840 RID: 2112
		private Guid _lasteditby;

		// Token: 0x04000841 RID: 2113
		private DateTime? _lasteditdate = new DateTime?(DateTime.Now);

		// Token: 0x04000842 RID: 2114
		private string _userpwd;

		// Token: 0x04000843 RID: 2115
		private string _mobilephone;

		// Token: 0x04000844 RID: 2116
		private int? _studydegreeid;

		// Token: 0x04000845 RID: 2117
		private int? _studyqualificationid;

		// Token: 0x04000846 RID: 2118
		private string _teachingsubject;

		// Token: 0x04000847 RID: 2119
		private string _subjectheader;

		// Token: 0x04000848 RID: 2120
		private string _eliteteacher;

		// Token: 0x04000849 RID: 2121
		private bool? _gpncteacher;

		// Token: 0x0400084A RID: 2122
		private bool? _mbzzteacher;

		// Token: 0x0400084B RID: 2123
		private bool? _tgteacher;

		// Token: 0x0400084C RID: 2124
		private bool? _isenablededit = new bool?(true);

		// Token: 0x0400084D RID: 2125
		private string _lastgraduateschool;

		// Token: 0x0400084E RID: 2126
		private DateTime? _lastgraduatetime;

		// Token: 0x0400084F RID: 2127
		private string _lastmajorname;

		// Token: 0x04000850 RID: 2128
		private string _zgztype;

		// Token: 0x04000851 RID: 2129
		private int? _firstdegreeid;

		// Token: 0x04000852 RID: 2130
		private int? _userstatus;

		// Token: 0x04000853 RID: 2131
		public DateTime? StatusTime;
	}
}
