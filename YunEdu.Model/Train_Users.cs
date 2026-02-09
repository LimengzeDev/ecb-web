using System;

namespace YunEdu.Model
{
	// Token: 0x02000091 RID: 145
	[Serializable]
	public class Train_Users
	{
		// Token: 0x170007CE RID: 1998
		// (get) Token: 0x0600102B RID: 4139 RVA: 0x0000AA33 File Offset: 0x00009A33
		// (set) Token: 0x0600102C RID: 4140 RVA: 0x0000AA3B File Offset: 0x00009A3B
		public string ColumnPath { get; set; }

		// Token: 0x170007CF RID: 1999
		// (get) Token: 0x0600102D RID: 4141 RVA: 0x0000AA44 File Offset: 0x00009A44
		// (set) Token: 0x0600102E RID: 4142 RVA: 0x0000AA4C File Offset: 0x00009A4C
		public string CertId { get; set; }

		// Token: 0x170007D0 RID: 2000
		// (get) Token: 0x0600102F RID: 4143 RVA: 0x0000AA55 File Offset: 0x00009A55
		// (set) Token: 0x06001030 RID: 4144 RVA: 0x0000AA5D File Offset: 0x00009A5D
		public Guid ProjectId { get; set; }

		// Token: 0x170007D1 RID: 2001
		// (get) Token: 0x06001031 RID: 4145 RVA: 0x0000AA66 File Offset: 0x00009A66
		// (set) Token: 0x06001032 RID: 4146 RVA: 0x0000AA6E File Offset: 0x00009A6E
		public int UserTypeId { get; set; }

		// Token: 0x170007D2 RID: 2002
		// (get) Token: 0x06001034 RID: 4148 RVA: 0x0000AA80 File Offset: 0x00009A80
		// (set) Token: 0x06001033 RID: 4147 RVA: 0x0000AA77 File Offset: 0x00009A77
		public Guid TrainUserID
		{
			get
			{
				return this._trainuserid;
			}
			set
			{
				this._trainuserid = value;
			}
		}

		// Token: 0x170007D3 RID: 2003
		// (get) Token: 0x06001036 RID: 4150 RVA: 0x0000AA91 File Offset: 0x00009A91
		// (set) Token: 0x06001035 RID: 4149 RVA: 0x0000AA88 File Offset: 0x00009A88
		public Guid UserId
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

		// Token: 0x170007D4 RID: 2004
		// (get) Token: 0x06001038 RID: 4152 RVA: 0x0000AAA2 File Offset: 0x00009AA2
		// (set) Token: 0x06001037 RID: 4151 RVA: 0x0000AA99 File Offset: 0x00009A99
		public string IdCards
		{
			get
			{
				return this._idcards;
			}
			set
			{
				this._idcards = value;
			}
		}

		// Token: 0x170007D5 RID: 2005
		// (get) Token: 0x0600103A RID: 4154 RVA: 0x0000AAB3 File Offset: 0x00009AB3
		// (set) Token: 0x06001039 RID: 4153 RVA: 0x0000AAAA File Offset: 0x00009AAA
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

		// Token: 0x170007D6 RID: 2006
		// (get) Token: 0x0600103C RID: 4156 RVA: 0x0000AAC4 File Offset: 0x00009AC4
		// (set) Token: 0x0600103B RID: 4155 RVA: 0x0000AABB File Offset: 0x00009ABB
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

		// Token: 0x170007D7 RID: 2007
		// (get) Token: 0x0600103E RID: 4158 RVA: 0x0000AAD5 File Offset: 0x00009AD5
		// (set) Token: 0x0600103D RID: 4157 RVA: 0x0000AACC File Offset: 0x00009ACC
		public string Achievement
		{
			get
			{
				return this._achievement;
			}
			set
			{
				this._achievement = value;
			}
		}

		// Token: 0x170007D8 RID: 2008
		// (get) Token: 0x06001040 RID: 4160 RVA: 0x0000AAE6 File Offset: 0x00009AE6
		// (set) Token: 0x0600103F RID: 4159 RVA: 0x0000AADD File Offset: 0x00009ADD
		public bool? IsOnline
		{
			get
			{
				return this._isonline;
			}
			set
			{
				this._isonline = value;
			}
		}

		// Token: 0x170007D9 RID: 2009
		// (get) Token: 0x06001042 RID: 4162 RVA: 0x0000AAF7 File Offset: 0x00009AF7
		// (set) Token: 0x06001041 RID: 4161 RVA: 0x0000AAEE File Offset: 0x00009AEE
		public bool? IsPassed
		{
			get
			{
				return this._ispassed;
			}
			set
			{
				this._ispassed = value;
			}
		}

		// Token: 0x170007DA RID: 2010
		// (get) Token: 0x06001044 RID: 4164 RVA: 0x0000AB08 File Offset: 0x00009B08
		// (set) Token: 0x06001043 RID: 4163 RVA: 0x0000AAFF File Offset: 0x00009AFF
		public Guid PassedBy
		{
			get
			{
				return this._passedby;
			}
			set
			{
				this._passedby = value;
			}
		}

		// Token: 0x170007DB RID: 2011
		// (get) Token: 0x06001046 RID: 4166 RVA: 0x0000AB19 File Offset: 0x00009B19
		// (set) Token: 0x06001045 RID: 4165 RVA: 0x0000AB10 File Offset: 0x00009B10
		public DateTime? PassTime
		{
			get
			{
				return this._passtime;
			}
			set
			{
				this._passtime = value;
			}
		}

		// Token: 0x170007DC RID: 2012
		// (get) Token: 0x06001048 RID: 4168 RVA: 0x0000AB2A File Offset: 0x00009B2A
		// (set) Token: 0x06001047 RID: 4167 RVA: 0x0000AB21 File Offset: 0x00009B21
		public bool? IsDeny
		{
			get
			{
				return this._isdeny;
			}
			set
			{
				this._isdeny = value;
			}
		}

		// Token: 0x170007DD RID: 2013
		// (get) Token: 0x0600104A RID: 4170 RVA: 0x0000AB3B File Offset: 0x00009B3B
		// (set) Token: 0x06001049 RID: 4169 RVA: 0x0000AB32 File Offset: 0x00009B32
		public string DenyReason
		{
			get
			{
				return this._denyreason;
			}
			set
			{
				this._denyreason = value;
			}
		}

		// Token: 0x170007DE RID: 2014
		// (get) Token: 0x0600104C RID: 4172 RVA: 0x0000AB4C File Offset: 0x00009B4C
		// (set) Token: 0x0600104B RID: 4171 RVA: 0x0000AB43 File Offset: 0x00009B43
		public DateTime? OperatTime
		{
			get
			{
				return this._operattime;
			}
			set
			{
				this._operattime = value;
			}
		}

		// Token: 0x170007DF RID: 2015
		// (get) Token: 0x0600104E RID: 4174 RVA: 0x0000AB5D File Offset: 0x00009B5D
		// (set) Token: 0x0600104D RID: 4173 RVA: 0x0000AB54 File Offset: 0x00009B54
		public string CertIdPreFix
		{
			get
			{
				return this._certidprefix;
			}
			set
			{
				this._certidprefix = value;
			}
		}

		// Token: 0x170007E0 RID: 2016
		// (get) Token: 0x06001050 RID: 4176 RVA: 0x0000AB6E File Offset: 0x00009B6E
		// (set) Token: 0x0600104F RID: 4175 RVA: 0x0000AB65 File Offset: 0x00009B65
		public int? CertIdPreFixNo
		{
			get
			{
				return this._certidprefixno;
			}
			set
			{
				this._certidprefixno = value;
			}
		}

		// Token: 0x170007E1 RID: 2017
		// (get) Token: 0x06001052 RID: 4178 RVA: 0x0000AB7F File Offset: 0x00009B7F
		// (set) Token: 0x06001051 RID: 4177 RVA: 0x0000AB76 File Offset: 0x00009B76
		public bool? IsChecked
		{
			get
			{
				return this._ischecked;
			}
			set
			{
				this._ischecked = value;
			}
		}

		// Token: 0x170007E2 RID: 2018
		// (get) Token: 0x06001054 RID: 4180 RVA: 0x0000AB90 File Offset: 0x00009B90
		// (set) Token: 0x06001053 RID: 4179 RVA: 0x0000AB87 File Offset: 0x00009B87
		public Guid IsCheckedBy
		{
			get
			{
				return this._ischeckedby;
			}
			set
			{
				this._ischeckedby = value;
			}
		}

		// Token: 0x170007E3 RID: 2019
		// (get) Token: 0x06001056 RID: 4182 RVA: 0x0000ABA1 File Offset: 0x00009BA1
		// (set) Token: 0x06001055 RID: 4181 RVA: 0x0000AB98 File Offset: 0x00009B98
		public DateTime? IsCheckedTime
		{
			get
			{
				return this._ischeckedtime;
			}
			set
			{
				this._ischeckedtime = value;
			}
		}

		// Token: 0x170007E4 RID: 2020
		// (get) Token: 0x06001058 RID: 4184 RVA: 0x0000ABB2 File Offset: 0x00009BB2
		// (set) Token: 0x06001057 RID: 4183 RVA: 0x0000ABA9 File Offset: 0x00009BA9
		public bool? IsCountyPassed
		{
			get
			{
				return this._iscountypassed;
			}
			set
			{
				this._iscountypassed = value;
			}
		}

		// Token: 0x170007E5 RID: 2021
		// (get) Token: 0x0600105A RID: 4186 RVA: 0x0000ABC3 File Offset: 0x00009BC3
		// (set) Token: 0x06001059 RID: 4185 RVA: 0x0000ABBA File Offset: 0x00009BBA
		public DateTime? IsCountyPassedTime
		{
			get
			{
				return this._iscountypassedtime;
			}
			set
			{
				this._iscountypassedtime = value;
			}
		}

		// Token: 0x170007E6 RID: 2022
		// (get) Token: 0x0600105C RID: 4188 RVA: 0x0000ABD4 File Offset: 0x00009BD4
		// (set) Token: 0x0600105B RID: 4187 RVA: 0x0000ABCB File Offset: 0x00009BCB
		public bool? IsCityPassed
		{
			get
			{
				return this._iscitypassed;
			}
			set
			{
				this._iscitypassed = value;
			}
		}

		// Token: 0x170007E7 RID: 2023
		// (get) Token: 0x0600105E RID: 4190 RVA: 0x0000ABE5 File Offset: 0x00009BE5
		// (set) Token: 0x0600105D RID: 4189 RVA: 0x0000ABDC File Offset: 0x00009BDC
		public DateTime? IsCityPassedTime
		{
			get
			{
				return this._iscitypassedtime;
			}
			set
			{
				this._iscitypassedtime = value;
			}
		}

		// Token: 0x170007E8 RID: 2024
		// (get) Token: 0x06001060 RID: 4192 RVA: 0x0000ABF6 File Offset: 0x00009BF6
		// (set) Token: 0x0600105F RID: 4191 RVA: 0x0000ABED File Offset: 0x00009BED
		public bool? IsOK
		{
			get
			{
				return this._isok;
			}
			set
			{
				this._isok = value;
			}
		}

		// Token: 0x170007E9 RID: 2025
		// (get) Token: 0x06001062 RID: 4194 RVA: 0x0000AC07 File Offset: 0x00009C07
		// (set) Token: 0x06001061 RID: 4193 RVA: 0x0000ABFE File Offset: 0x00009BFE
		public DateTime? IsOKTime
		{
			get
			{
				return this._isoktime;
			}
			set
			{
				this._isoktime = value;
			}
		}

		// Token: 0x170007EA RID: 2026
		// (get) Token: 0x06001063 RID: 4195 RVA: 0x0000AC0F File Offset: 0x00009C0F
		// (set) Token: 0x06001064 RID: 4196 RVA: 0x0000AC17 File Offset: 0x00009C17
		public string TrainSubject { get; set; }

		// Token: 0x040007E2 RID: 2018
		private Guid _trainuserid;

		// Token: 0x040007E3 RID: 2019
		private Guid _userid;

		// Token: 0x040007E4 RID: 2020
		private string _idcards;

		// Token: 0x040007E5 RID: 2021
		private int? _columnid;

		// Token: 0x040007E6 RID: 2022
		private DateTime? _createdate;

		// Token: 0x040007E7 RID: 2023
		private string _achievement;

		// Token: 0x040007E8 RID: 2024
		private bool? _isonline;

		// Token: 0x040007E9 RID: 2025
		private bool? _ispassed = new bool?(false);

		// Token: 0x040007EA RID: 2026
		private Guid _passedby;

		// Token: 0x040007EB RID: 2027
		private DateTime? _passtime;

		// Token: 0x040007EC RID: 2028
		private bool? _isdeny = new bool?(false);

		// Token: 0x040007ED RID: 2029
		private string _denyreason;

		// Token: 0x040007EE RID: 2030
		private DateTime? _operattime;

		// Token: 0x040007EF RID: 2031
		private string _certidprefix;

		// Token: 0x040007F0 RID: 2032
		private int? _certidprefixno;

		// Token: 0x040007F1 RID: 2033
		private bool? _ischecked;

		// Token: 0x040007F2 RID: 2034
		private Guid _ischeckedby;

		// Token: 0x040007F3 RID: 2035
		private DateTime? _ischeckedtime;

		// Token: 0x040007F4 RID: 2036
		private bool? _iscountypassed;

		// Token: 0x040007F5 RID: 2037
		private DateTime? _iscountypassedtime;

		// Token: 0x040007F6 RID: 2038
		private bool? _iscitypassed;

		// Token: 0x040007F7 RID: 2039
		private DateTime? _iscitypassedtime;

		// Token: 0x040007F8 RID: 2040
		private bool? _isok;

		// Token: 0x040007F9 RID: 2041
		private DateTime? _isoktime;
	}
}
