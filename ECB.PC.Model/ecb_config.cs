using System;

namespace ECB.PC.Model
{
	// Token: 0x02000011 RID: 17
	[Serializable]
	public class ecb_config
	{
		// Token: 0x170000A1 RID: 161
		// (get) Token: 0x06000151 RID: 337 RVA: 0x000036B4 File Offset: 0x000018B4
		// (set) Token: 0x06000152 RID: 338 RVA: 0x000036BC File Offset: 0x000018BC
		public string TeaWorkTime { get; set; }

		// Token: 0x170000A2 RID: 162
		// (get) Token: 0x06000153 RID: 339 RVA: 0x000036C5 File Offset: 0x000018C5
		// (set) Token: 0x06000154 RID: 340 RVA: 0x000036CD File Offset: 0x000018CD
		public int TimeSpan { get; set; }

		// Token: 0x170000A3 RID: 163
		// (get) Token: 0x06000155 RID: 341 RVA: 0x000036D6 File Offset: 0x000018D6
		// (set) Token: 0x06000156 RID: 342 RVA: 0x000036DE File Offset: 0x000018DE
		public string EnableAttedanceMode { get; set; }

		// Token: 0x170000A4 RID: 164
		// (get) Token: 0x06000157 RID: 343 RVA: 0x000036E7 File Offset: 0x000018E7
		// (set) Token: 0x06000158 RID: 344 RVA: 0x000036EF File Offset: 0x000018EF
		public int IsArriveSchoolAttendance { get; set; }

		// Token: 0x170000A5 RID: 165
		// (get) Token: 0x06000159 RID: 345 RVA: 0x000036F8 File Offset: 0x000018F8
		// (set) Token: 0x0600015A RID: 346 RVA: 0x00003700 File Offset: 0x00001900
		public int IsArriveSchoolAttendance_stu { get; set; }

		// Token: 0x170000A6 RID: 166
		// (get) Token: 0x0600015B RID: 347 RVA: 0x00003709 File Offset: 0x00001909
		// (set) Token: 0x0600015C RID: 348 RVA: 0x00003711 File Offset: 0x00001911
		public string StuWorkTime { get; set; }

		// Token: 0x170000A7 RID: 167
		// (get) Token: 0x0600015D RID: 349 RVA: 0x0000371A File Offset: 0x0000191A
		// (set) Token: 0x0600015E RID: 350 RVA: 0x00003722 File Offset: 0x00001922
		public int InClassAttendType { get; set; }

		// Token: 0x170000A8 RID: 168
		// (get) Token: 0x0600015F RID: 351 RVA: 0x0000372B File Offset: 0x0000192B
		// (set) Token: 0x06000160 RID: 352 RVA: 0x00003733 File Offset: 0x00001933
		public int MaxStuCount { get; set; }

		// Token: 0x170000A9 RID: 169
		// (get) Token: 0x06000162 RID: 354 RVA: 0x00003748 File Offset: 0x00001948
		// (set) Token: 0x06000161 RID: 353 RVA: 0x0000373C File Offset: 0x0000193C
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

		// Token: 0x170000AA RID: 170
		// (get) Token: 0x06000164 RID: 356 RVA: 0x0000376C File Offset: 0x0000196C
		// (set) Token: 0x06000163 RID: 355 RVA: 0x00003760 File Offset: 0x00001960
		public int ColumnId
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

		// Token: 0x170000AB RID: 171
		// (get) Token: 0x06000166 RID: 358 RVA: 0x00003790 File Offset: 0x00001990
		// (set) Token: 0x06000165 RID: 357 RVA: 0x00003784 File Offset: 0x00001984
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

		// Token: 0x170000AC RID: 172
		// (get) Token: 0x06000168 RID: 360 RVA: 0x000037B4 File Offset: 0x000019B4
		// (set) Token: 0x06000167 RID: 359 RVA: 0x000037A8 File Offset: 0x000019A8
		public string AttendanceMode
		{
			get
			{
				return this._attendancemode;
			}
			set
			{
				this._attendancemode = value;
			}
		}

		// Token: 0x170000AD RID: 173
		// (get) Token: 0x0600016A RID: 362 RVA: 0x000037D8 File Offset: 0x000019D8
		// (set) Token: 0x06000169 RID: 361 RVA: 0x000037CC File Offset: 0x000019CC
		public int? StartPoint
		{
			get
			{
				return this._startpoint;
			}
			set
			{
				this._startpoint = value;
			}
		}

		// Token: 0x170000AE RID: 174
		// (get) Token: 0x0600016C RID: 364 RVA: 0x000037FC File Offset: 0x000019FC
		// (set) Token: 0x0600016B RID: 363 RVA: 0x000037F0 File Offset: 0x000019F0
		public int? IsContinuousSignOnce
		{
			get
			{
				return this._iscontinuoussignonce;
			}
			set
			{
				this._iscontinuoussignonce = value;
			}
		}

		// Token: 0x170000AF RID: 175
		// (get) Token: 0x0600016E RID: 366 RVA: 0x00003820 File Offset: 0x00001A20
		// (set) Token: 0x0600016D RID: 365 RVA: 0x00003814 File Offset: 0x00001A14
		public string InClassTitle
		{
			get
			{
				return this._inclasstitle;
			}
			set
			{
				this._inclasstitle = value;
			}
		}

		// Token: 0x170000B0 RID: 176
		// (get) Token: 0x06000170 RID: 368 RVA: 0x00003844 File Offset: 0x00001A44
		// (set) Token: 0x0600016F RID: 367 RVA: 0x00003838 File Offset: 0x00001A38
		public string TestTitle
		{
			get
			{
				return this._testtitle;
			}
			set
			{
				this._testtitle = value;
			}
		}

		// Token: 0x170000B1 RID: 177
		// (get) Token: 0x06000172 RID: 370 RVA: 0x00003868 File Offset: 0x00001A68
		// (set) Token: 0x06000171 RID: 369 RVA: 0x0000385C File Offset: 0x00001A5C
		public string AfterSchoolBanner
		{
			get
			{
				return this._afterschoolbanner;
			}
			set
			{
				this._afterschoolbanner = value;
			}
		}

		// Token: 0x170000B2 RID: 178
		// (get) Token: 0x06000174 RID: 372 RVA: 0x0000388C File Offset: 0x00001A8C
		// (set) Token: 0x06000173 RID: 371 RVA: 0x00003880 File Offset: 0x00001A80
		public string SchoolMotto
		{
			get
			{
				return this._schoolmotto;
			}
			set
			{
				this._schoolmotto = value;
			}
		}

		// Token: 0x170000B3 RID: 179
		// (get) Token: 0x06000176 RID: 374 RVA: 0x000038B0 File Offset: 0x00001AB0
		// (set) Token: 0x06000175 RID: 373 RVA: 0x000038A4 File Offset: 0x00001AA4
		public string SchoolDesc
		{
			get
			{
				return this._schooldesc;
			}
			set
			{
				this._schooldesc = value;
			}
		}

		// Token: 0x170000B4 RID: 180
		// (get) Token: 0x06000178 RID: 376 RVA: 0x000038D4 File Offset: 0x00001AD4
		// (set) Token: 0x06000177 RID: 375 RVA: 0x000038C8 File Offset: 0x00001AC8
		public int? RedFlagCount
		{
			get
			{
				return this._redflagcount;
			}
			set
			{
				this._redflagcount = value;
			}
		}

		// Token: 0x170000B5 RID: 181
		// (get) Token: 0x0600017A RID: 378 RVA: 0x000038F8 File Offset: 0x00001AF8
		// (set) Token: 0x06000179 RID: 377 RVA: 0x000038EC File Offset: 0x00001AEC
		public string QiniuAK
		{
			get
			{
				return this._qiniuak;
			}
			set
			{
				this._qiniuak = value;
			}
		}

		// Token: 0x170000B6 RID: 182
		// (get) Token: 0x0600017C RID: 380 RVA: 0x0000391C File Offset: 0x00001B1C
		// (set) Token: 0x0600017B RID: 379 RVA: 0x00003910 File Offset: 0x00001B10
		public string QiniuSK
		{
			get
			{
				return this._qiniusk;
			}
			set
			{
				this._qiniusk = value;
			}
		}

		// Token: 0x170000B7 RID: 183
		// (get) Token: 0x0600017E RID: 382 RVA: 0x00003940 File Offset: 0x00001B40
		// (set) Token: 0x0600017D RID: 381 RVA: 0x00003934 File Offset: 0x00001B34
		public string QiniuBucket
		{
			get
			{
				return this._qiniubucket;
			}
			set
			{
				this._qiniubucket = value;
			}
		}

		// Token: 0x170000B8 RID: 184
		// (get) Token: 0x06000180 RID: 384 RVA: 0x00003964 File Offset: 0x00001B64
		// (set) Token: 0x0600017F RID: 383 RVA: 0x00003958 File Offset: 0x00001B58
		public string QiniuDomain
		{
			get
			{
				return this._qiniudomain;
			}
			set
			{
				this._qiniudomain = value;
			}
		}

		// Token: 0x170000B9 RID: 185
		// (get) Token: 0x06000182 RID: 386 RVA: 0x00003988 File Offset: 0x00001B88
		// (set) Token: 0x06000181 RID: 385 RVA: 0x0000397C File Offset: 0x00001B7C
		public int VideoType
		{
			get
			{
				return this._videotype;
			}
			set
			{
				this._videotype = value;
			}
		}

		// Token: 0x040000A7 RID: 167
		private Guid _id;

		// Token: 0x040000A8 RID: 168
		private int _columnid;

		// Token: 0x040000A9 RID: 169
		private string _columnpath;

		// Token: 0x040000AA RID: 170
		private string _attendancemode;

		// Token: 0x040000AB RID: 171
		private int? _startpoint;

		// Token: 0x040000AC RID: 172
		private int? _iscontinuoussignonce;

		// Token: 0x040000AD RID: 173
		private string _inclasstitle;

		// Token: 0x040000AE RID: 174
		private string _testtitle;

		// Token: 0x040000AF RID: 175
		private string _afterschoolbanner;

		// Token: 0x040000B0 RID: 176
		private string _schoolmotto;

		// Token: 0x040000B1 RID: 177
		private string _schooldesc;

		// Token: 0x040000B2 RID: 178
		private int? _redflagcount;

		// Token: 0x040000B3 RID: 179
		private string _qiniuak;

		// Token: 0x040000B4 RID: 180
		private string _qiniusk;

		// Token: 0x040000B5 RID: 181
		private string _qiniubucket;

		// Token: 0x040000B6 RID: 182
		private string _qiniudomain;

		// Token: 0x040000B7 RID: 183
		private int _videotype;
	}
}
