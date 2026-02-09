using System;

namespace OA.Model
{
	// Token: 0x0200005E RID: 94
	[Serializable]
	public class OA_UserInfo
	{
		// Token: 0x170003E9 RID: 1001
		// (get) Token: 0x0600082F RID: 2095 RVA: 0x000066B1 File Offset: 0x000048B1
		// (set) Token: 0x0600082E RID: 2094 RVA: 0x000066A8 File Offset: 0x000048A8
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

		// Token: 0x170003EA RID: 1002
		// (get) Token: 0x06000831 RID: 2097 RVA: 0x000066C2 File Offset: 0x000048C2
		// (set) Token: 0x06000830 RID: 2096 RVA: 0x000066B9 File Offset: 0x000048B9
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

		// Token: 0x170003EB RID: 1003
		// (get) Token: 0x06000833 RID: 2099 RVA: 0x000066D3 File Offset: 0x000048D3
		// (set) Token: 0x06000832 RID: 2098 RVA: 0x000066CA File Offset: 0x000048CA
		public string ShowName
		{
			get
			{
				return this._showname;
			}
			set
			{
				this._showname = value;
			}
		}

		// Token: 0x170003EC RID: 1004
		// (get) Token: 0x06000835 RID: 2101 RVA: 0x000066E4 File Offset: 0x000048E4
		// (set) Token: 0x06000834 RID: 2100 RVA: 0x000066DB File Offset: 0x000048DB
		public string CnName
		{
			get
			{
				return this._cnname;
			}
			set
			{
				this._cnname = value;
			}
		}

		// Token: 0x170003ED RID: 1005
		// (get) Token: 0x06000837 RID: 2103 RVA: 0x000066F5 File Offset: 0x000048F5
		// (set) Token: 0x06000836 RID: 2102 RVA: 0x000066EC File Offset: 0x000048EC
		public int? DeptID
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

		// Token: 0x170003EE RID: 1006
		// (get) Token: 0x06000839 RID: 2105 RVA: 0x00006706 File Offset: 0x00004906
		// (set) Token: 0x06000838 RID: 2104 RVA: 0x000066FD File Offset: 0x000048FD
		public string QQ
		{
			get
			{
				return this._qq;
			}
			set
			{
				this._qq = value;
			}
		}

		// Token: 0x170003EF RID: 1007
		// (get) Token: 0x0600083B RID: 2107 RVA: 0x00006717 File Offset: 0x00004917
		// (set) Token: 0x0600083A RID: 2106 RVA: 0x0000670E File Offset: 0x0000490E
		public string Msn
		{
			get
			{
				return this._msn;
			}
			set
			{
				this._msn = value;
			}
		}

		// Token: 0x170003F0 RID: 1008
		// (get) Token: 0x0600083D RID: 2109 RVA: 0x00006728 File Offset: 0x00004928
		// (set) Token: 0x0600083C RID: 2108 RVA: 0x0000671F File Offset: 0x0000491F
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

		// Token: 0x170003F1 RID: 1009
		// (get) Token: 0x0600083F RID: 2111 RVA: 0x00006739 File Offset: 0x00004939
		// (set) Token: 0x0600083E RID: 2110 RVA: 0x00006730 File Offset: 0x00004930
		public DateTime? CreateTime
		{
			get
			{
				return this._createtime;
			}
			set
			{
				this._createtime = value;
			}
		}

		// Token: 0x170003F2 RID: 1010
		// (get) Token: 0x06000841 RID: 2113 RVA: 0x0000674A File Offset: 0x0000494A
		// (set) Token: 0x06000840 RID: 2112 RVA: 0x00006741 File Offset: 0x00004941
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

		// Token: 0x170003F3 RID: 1011
		// (get) Token: 0x06000843 RID: 2115 RVA: 0x0000675B File Offset: 0x0000495B
		// (set) Token: 0x06000842 RID: 2114 RVA: 0x00006752 File Offset: 0x00004952
		public DateTime? Birthday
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

		// Token: 0x170003F4 RID: 1012
		// (get) Token: 0x06000845 RID: 2117 RVA: 0x0000676C File Offset: 0x0000496C
		// (set) Token: 0x06000844 RID: 2116 RVA: 0x00006763 File Offset: 0x00004963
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

		// Token: 0x170003F5 RID: 1013
		// (get) Token: 0x06000847 RID: 2119 RVA: 0x0000677D File Offset: 0x0000497D
		// (set) Token: 0x06000846 RID: 2118 RVA: 0x00006774 File Offset: 0x00004974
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

		// Token: 0x170003F6 RID: 1014
		// (get) Token: 0x06000849 RID: 2121 RVA: 0x0000678E File Offset: 0x0000498E
		// (set) Token: 0x06000848 RID: 2120 RVA: 0x00006785 File Offset: 0x00004985
		public string ZipCode
		{
			get
			{
				return this._zipcode;
			}
			set
			{
				this._zipcode = value;
			}
		}

		// Token: 0x170003F7 RID: 1015
		// (get) Token: 0x0600084B RID: 2123 RVA: 0x0000679F File Offset: 0x0000499F
		// (set) Token: 0x0600084A RID: 2122 RVA: 0x00006796 File Offset: 0x00004996
		public string PhonePrefix
		{
			get
			{
				return this._phoneprefix;
			}
			set
			{
				this._phoneprefix = value;
			}
		}

		// Token: 0x170003F8 RID: 1016
		// (get) Token: 0x0600084D RID: 2125 RVA: 0x000067B0 File Offset: 0x000049B0
		// (set) Token: 0x0600084C RID: 2124 RVA: 0x000067A7 File Offset: 0x000049A7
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

		// Token: 0x170003F9 RID: 1017
		// (get) Token: 0x0600084F RID: 2127 RVA: 0x000067C1 File Offset: 0x000049C1
		// (set) Token: 0x0600084E RID: 2126 RVA: 0x000067B8 File Offset: 0x000049B8
		public string PhonePostfix
		{
			get
			{
				return this._phonepostfix;
			}
			set
			{
				this._phonepostfix = value;
			}
		}

		// Token: 0x170003FA RID: 1018
		// (get) Token: 0x06000851 RID: 2129 RVA: 0x000067D2 File Offset: 0x000049D2
		// (set) Token: 0x06000850 RID: 2128 RVA: 0x000067C9 File Offset: 0x000049C9
		public bool IsPhone
		{
			get
			{
				return this._isphone;
			}
			set
			{
				this._isphone = value;
			}
		}

		// Token: 0x170003FB RID: 1019
		// (get) Token: 0x06000853 RID: 2131 RVA: 0x000067E3 File Offset: 0x000049E3
		// (set) Token: 0x06000852 RID: 2130 RVA: 0x000067DA File Offset: 0x000049DA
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

		// Token: 0x170003FC RID: 1020
		// (get) Token: 0x06000855 RID: 2133 RVA: 0x000067F4 File Offset: 0x000049F4
		// (set) Token: 0x06000854 RID: 2132 RVA: 0x000067EB File Offset: 0x000049EB
		public int? Marks
		{
			get
			{
				return this._marks;
			}
			set
			{
				this._marks = value;
			}
		}

		// Token: 0x170003FD RID: 1021
		// (get) Token: 0x06000857 RID: 2135 RVA: 0x00006805 File Offset: 0x00004A05
		// (set) Token: 0x06000856 RID: 2134 RVA: 0x000067FC File Offset: 0x000049FC
		public int? HistoryMarks
		{
			get
			{
				return this._historymarks;
			}
			set
			{
				this._historymarks = value;
			}
		}

		// Token: 0x170003FE RID: 1022
		// (get) Token: 0x06000859 RID: 2137 RVA: 0x00006816 File Offset: 0x00004A16
		// (set) Token: 0x06000858 RID: 2136 RVA: 0x0000680D File Offset: 0x00004A0D
		public decimal? UserMoney
		{
			get
			{
				return this._usermoney;
			}
			set
			{
				this._usermoney = value;
			}
		}

		// Token: 0x170003FF RID: 1023
		// (get) Token: 0x0600085B RID: 2139 RVA: 0x00006827 File Offset: 0x00004A27
		// (set) Token: 0x0600085A RID: 2138 RVA: 0x0000681E File Offset: 0x00004A1E
		public string AlipayUserName
		{
			get
			{
				return this._alipayusername;
			}
			set
			{
				this._alipayusername = value;
			}
		}

		// Token: 0x17000400 RID: 1024
		// (get) Token: 0x0600085D RID: 2141 RVA: 0x00006838 File Offset: 0x00004A38
		// (set) Token: 0x0600085C RID: 2140 RVA: 0x0000682F File Offset: 0x00004A2F
		public string AlipayPwd
		{
			get
			{
				return this._alipaypwd;
			}
			set
			{
				this._alipaypwd = value;
			}
		}

		// Token: 0x17000401 RID: 1025
		// (get) Token: 0x0600085F RID: 2143 RVA: 0x00006849 File Offset: 0x00004A49
		// (set) Token: 0x0600085E RID: 2142 RVA: 0x00006840 File Offset: 0x00004A40
		public DateTime? LastLoginTime
		{
			get
			{
				return this._lastlogintime;
			}
			set
			{
				this._lastlogintime = value;
			}
		}

		// Token: 0x17000402 RID: 1026
		// (get) Token: 0x06000861 RID: 2145 RVA: 0x0000685A File Offset: 0x00004A5A
		// (set) Token: 0x06000860 RID: 2144 RVA: 0x00006851 File Offset: 0x00004A51
		public string LastIp
		{
			get
			{
				return this._lastip;
			}
			set
			{
				this._lastip = value;
			}
		}

		// Token: 0x17000403 RID: 1027
		// (get) Token: 0x06000863 RID: 2147 RVA: 0x0000686B File Offset: 0x00004A6B
		// (set) Token: 0x06000862 RID: 2146 RVA: 0x00006862 File Offset: 0x00004A62
		public string UserNote
		{
			get
			{
				return this._usernote;
			}
			set
			{
				this._usernote = value;
			}
		}

		// Token: 0x17000404 RID: 1028
		// (get) Token: 0x06000865 RID: 2149 RVA: 0x0000687C File Offset: 0x00004A7C
		// (set) Token: 0x06000864 RID: 2148 RVA: 0x00006873 File Offset: 0x00004A73
		public string UserFace
		{
			get
			{
				return this._userface;
			}
			set
			{
				this._userface = value;
			}
		}

		// Token: 0x17000405 RID: 1029
		// (get) Token: 0x06000867 RID: 2151 RVA: 0x0000688D File Offset: 0x00004A8D
		// (set) Token: 0x06000866 RID: 2150 RVA: 0x00006884 File Offset: 0x00004A84
		public string CardId
		{
			get
			{
				return this._cardid;
			}
			set
			{
				this._cardid = value;
			}
		}

		// Token: 0x17000406 RID: 1030
		// (get) Token: 0x06000869 RID: 2153 RVA: 0x0000689E File Offset: 0x00004A9E
		// (set) Token: 0x06000868 RID: 2152 RVA: 0x00006895 File Offset: 0x00004A95
		public string CardPicture
		{
			get
			{
				return this._cardpicture;
			}
			set
			{
				this._cardpicture = value;
			}
		}

		// Token: 0x17000407 RID: 1031
		// (get) Token: 0x0600086B RID: 2155 RVA: 0x000068AF File Offset: 0x00004AAF
		// (set) Token: 0x0600086A RID: 2154 RVA: 0x000068A6 File Offset: 0x00004AA6
		public bool IsValid
		{
			get
			{
				return this._isvalid;
			}
			set
			{
				this._isvalid = value;
			}
		}

		// Token: 0x17000408 RID: 1032
		// (get) Token: 0x0600086D RID: 2157 RVA: 0x000068C0 File Offset: 0x00004AC0
		// (set) Token: 0x0600086C RID: 2156 RVA: 0x000068B7 File Offset: 0x00004AB7
		public string DefaultUrl
		{
			get
			{
				return this._defaulturl;
			}
			set
			{
				this._defaulturl = value;
			}
		}

		// Token: 0x17000409 RID: 1033
		// (get) Token: 0x0600086F RID: 2159 RVA: 0x000068D1 File Offset: 0x00004AD1
		// (set) Token: 0x0600086E RID: 2158 RVA: 0x000068C8 File Offset: 0x00004AC8
		public int? ThemeId
		{
			get
			{
				return this._themeid;
			}
			set
			{
				this._themeid = value;
			}
		}

		// Token: 0x1700040A RID: 1034
		// (get) Token: 0x06000871 RID: 2161 RVA: 0x000068E2 File Offset: 0x00004AE2
		// (set) Token: 0x06000870 RID: 2160 RVA: 0x000068D9 File Offset: 0x00004AD9
		public decimal? ServiceScore
		{
			get
			{
				return this._servicescore;
			}
			set
			{
				this._servicescore = value;
			}
		}

		// Token: 0x1700040B RID: 1035
		// (get) Token: 0x06000873 RID: 2163 RVA: 0x000068F3 File Offset: 0x00004AF3
		// (set) Token: 0x06000872 RID: 2162 RVA: 0x000068EA File Offset: 0x00004AEA
		public bool IsPass
		{
			get
			{
				return this._ispass;
			}
			set
			{
				this._ispass = value;
			}
		}

		// Token: 0x1700040C RID: 1036
		// (get) Token: 0x06000875 RID: 2165 RVA: 0x00006904 File Offset: 0x00004B04
		// (set) Token: 0x06000874 RID: 2164 RVA: 0x000068FB File Offset: 0x00004AFB
		public string PayPWD
		{
			get
			{
				return this._paypwd;
			}
			set
			{
				this._paypwd = value;
			}
		}

		// Token: 0x1700040D RID: 1037
		// (get) Token: 0x06000877 RID: 2167 RVA: 0x00006915 File Offset: 0x00004B15
		// (set) Token: 0x06000876 RID: 2166 RVA: 0x0000690C File Offset: 0x00004B0C
		public int? LoginCount
		{
			get
			{
				return this._logincount;
			}
			set
			{
				this._logincount = value;
			}
		}

		// Token: 0x1700040E RID: 1038
		// (get) Token: 0x06000879 RID: 2169 RVA: 0x00006926 File Offset: 0x00004B26
		// (set) Token: 0x06000878 RID: 2168 RVA: 0x0000691D File Offset: 0x00004B1D
		public bool isWork
		{
			get
			{
				return this._iswork;
			}
			set
			{
				this._iswork = value;
			}
		}

		// Token: 0x1700040F RID: 1039
		// (get) Token: 0x0600087B RID: 2171 RVA: 0x00006937 File Offset: 0x00004B37
		// (set) Token: 0x0600087A RID: 2170 RVA: 0x0000692E File Offset: 0x00004B2E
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

		// Token: 0x17000410 RID: 1040
		// (get) Token: 0x0600087D RID: 2173 RVA: 0x00006948 File Offset: 0x00004B48
		// (set) Token: 0x0600087C RID: 2172 RVA: 0x0000693F File Offset: 0x00004B3F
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

		// Token: 0x17000411 RID: 1041
		// (get) Token: 0x0600087F RID: 2175 RVA: 0x00006959 File Offset: 0x00004B59
		// (set) Token: 0x0600087E RID: 2174 RVA: 0x00006950 File Offset: 0x00004B50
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

		// Token: 0x17000412 RID: 1042
		// (get) Token: 0x06000881 RID: 2177 RVA: 0x0000696A File Offset: 0x00004B6A
		// (set) Token: 0x06000880 RID: 2176 RVA: 0x00006961 File Offset: 0x00004B61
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

		// Token: 0x17000413 RID: 1043
		// (get) Token: 0x06000883 RID: 2179 RVA: 0x0000697B File Offset: 0x00004B7B
		// (set) Token: 0x06000882 RID: 2178 RVA: 0x00006972 File Offset: 0x00004B72
		public bool IsEnabledEdit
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

		// Token: 0x17000414 RID: 1044
		// (get) Token: 0x06000885 RID: 2181 RVA: 0x0000698C File Offset: 0x00004B8C
		// (set) Token: 0x06000884 RID: 2180 RVA: 0x00006983 File Offset: 0x00004B83
		public Guid EditBy
		{
			get
			{
				return this._editby;
			}
			set
			{
				this._editby = value;
			}
		}

		// Token: 0x17000415 RID: 1045
		// (get) Token: 0x06000887 RID: 2183 RVA: 0x0000699D File Offset: 0x00004B9D
		// (set) Token: 0x06000886 RID: 2182 RVA: 0x00006994 File Offset: 0x00004B94
		public DateTime? EditDate
		{
			get
			{
				return this._editdate;
			}
			set
			{
				this._editdate = value;
			}
		}

		// Token: 0x17000416 RID: 1046
		// (get) Token: 0x06000889 RID: 2185 RVA: 0x000069AE File Offset: 0x00004BAE
		// (set) Token: 0x06000888 RID: 2184 RVA: 0x000069A5 File Offset: 0x00004BA5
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

		// Token: 0x17000417 RID: 1047
		// (get) Token: 0x0600088B RID: 2187 RVA: 0x000069BF File Offset: 0x00004BBF
		// (set) Token: 0x0600088A RID: 2186 RVA: 0x000069B6 File Offset: 0x00004BB6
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

		// Token: 0x17000418 RID: 1048
		// (get) Token: 0x0600088D RID: 2189 RVA: 0x000069D0 File Offset: 0x00004BD0
		// (set) Token: 0x0600088C RID: 2188 RVA: 0x000069C7 File Offset: 0x00004BC7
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

		// Token: 0x040003E9 RID: 1001
		private Guid _userid;

		// Token: 0x040003EA RID: 1002
		private string _username;

		// Token: 0x040003EB RID: 1003
		private string _showname;

		// Token: 0x040003EC RID: 1004
		private string _cnname;

		// Token: 0x040003ED RID: 1005
		private int? _deptid = new int?(0);

		// Token: 0x040003EE RID: 1006
		private string _qq;

		// Token: 0x040003EF RID: 1007
		private string _msn;

		// Token: 0x040003F0 RID: 1008
		private string _email;

		// Token: 0x040003F1 RID: 1009
		private DateTime? _createtime = new DateTime?(DateTime.Now);

		// Token: 0x040003F2 RID: 1010
		private string _sex;

		// Token: 0x040003F3 RID: 1011
		private DateTime? _birthday;

		// Token: 0x040003F4 RID: 1012
		private string _userpwd;

		// Token: 0x040003F5 RID: 1013
		private string _address;

		// Token: 0x040003F6 RID: 1014
		private string _zipcode;

		// Token: 0x040003F7 RID: 1015
		private string _phoneprefix;

		// Token: 0x040003F8 RID: 1016
		private string _phone;

		// Token: 0x040003F9 RID: 1017
		private string _phonepostfix;

		// Token: 0x040003FA RID: 1018
		private bool _isphone;

		// Token: 0x040003FB RID: 1019
		private string _mobilephone;

		// Token: 0x040003FC RID: 1020
		private int? _marks = new int?(0);

		// Token: 0x040003FD RID: 1021
		private int? _historymarks = new int?(0);

		// Token: 0x040003FE RID: 1022
		private decimal? _usermoney = new decimal?(0m);

		// Token: 0x040003FF RID: 1023
		private string _alipayusername;

		// Token: 0x04000400 RID: 1024
		private string _alipaypwd;

		// Token: 0x04000401 RID: 1025
		private DateTime? _lastlogintime = new DateTime?(DateTime.Now);

		// Token: 0x04000402 RID: 1026
		private string _lastip;

		// Token: 0x04000403 RID: 1027
		private string _usernote;

		// Token: 0x04000404 RID: 1028
		private string _userface;

		// Token: 0x04000405 RID: 1029
		private string _cardid;

		// Token: 0x04000406 RID: 1030
		private string _cardpicture;

		// Token: 0x04000407 RID: 1031
		private bool _isvalid;

		// Token: 0x04000408 RID: 1032
		private string _defaulturl;

		// Token: 0x04000409 RID: 1033
		private int? _themeid;

		// Token: 0x0400040A RID: 1034
		private decimal? _servicescore;

		// Token: 0x0400040B RID: 1035
		private bool _ispass;

		// Token: 0x0400040C RID: 1036
		private string _paypwd;

		// Token: 0x0400040D RID: 1037
		private int? _logincount = new int?(0);

		// Token: 0x0400040E RID: 1038
		private bool _iswork;

		// Token: 0x0400040F RID: 1039
		private DateTime? _workingtime;

		// Token: 0x04000410 RID: 1040
		private string _graduateschool;

		// Token: 0x04000411 RID: 1041
		private DateTime? _graduatetime;

		// Token: 0x04000412 RID: 1042
		private string _majorname;

		// Token: 0x04000413 RID: 1043
		private bool _isenablededit;

		// Token: 0x04000414 RID: 1044
		private Guid _editby;

		// Token: 0x04000415 RID: 1045
		private DateTime? _editdate;

		// Token: 0x04000416 RID: 1046
		private bool _isdelete;

		// Token: 0x04000417 RID: 1047
		private int? _columnid;

		// Token: 0x04000418 RID: 1048
		private string _columnpath;
	}
}
