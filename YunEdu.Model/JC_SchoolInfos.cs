using System;

namespace YunEdu.Model
{
	// Token: 0x02000031 RID: 49
	[Serializable]
	public class JC_SchoolInfos
	{
		// Token: 0x1700025D RID: 605
		// (get) Token: 0x060004EA RID: 1258 RVA: 0x00004A05 File Offset: 0x00003A05
		// (set) Token: 0x060004E9 RID: 1257 RVA: 0x000049FC File Offset: 0x000039FC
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

		// Token: 0x1700025E RID: 606
		// (get) Token: 0x060004EC RID: 1260 RVA: 0x00004A16 File Offset: 0x00003A16
		// (set) Token: 0x060004EB RID: 1259 RVA: 0x00004A0D File Offset: 0x00003A0D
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

		// Token: 0x1700025F RID: 607
		// (get) Token: 0x060004EE RID: 1262 RVA: 0x00004A27 File Offset: 0x00003A27
		// (set) Token: 0x060004ED RID: 1261 RVA: 0x00004A1E File Offset: 0x00003A1E
		public string SchoolCode
		{
			get
			{
				return this._schoolcode;
			}
			set
			{
				this._schoolcode = value;
			}
		}

		// Token: 0x17000260 RID: 608
		// (get) Token: 0x060004F0 RID: 1264 RVA: 0x00004A38 File Offset: 0x00003A38
		// (set) Token: 0x060004EF RID: 1263 RVA: 0x00004A2F File Offset: 0x00003A2F
		public string SchoolName
		{
			get
			{
				return this._schoolname;
			}
			set
			{
				this._schoolname = value;
			}
		}

		// Token: 0x17000261 RID: 609
		// (get) Token: 0x060004F2 RID: 1266 RVA: 0x00004A49 File Offset: 0x00003A49
		// (set) Token: 0x060004F1 RID: 1265 RVA: 0x00004A40 File Offset: 0x00003A40
		public string SchoolNameEN
		{
			get
			{
				return this._schoolnameen;
			}
			set
			{
				this._schoolnameen = value;
			}
		}

		// Token: 0x17000262 RID: 610
		// (get) Token: 0x060004F4 RID: 1268 RVA: 0x00004A5A File Offset: 0x00003A5A
		// (set) Token: 0x060004F3 RID: 1267 RVA: 0x00004A51 File Offset: 0x00003A51
		public string AreaCode
		{
			get
			{
				return this._areacode;
			}
			set
			{
				this._areacode = value;
			}
		}

		// Token: 0x17000263 RID: 611
		// (get) Token: 0x060004F6 RID: 1270 RVA: 0x00004A6B File Offset: 0x00003A6B
		// (set) Token: 0x060004F5 RID: 1269 RVA: 0x00004A62 File Offset: 0x00003A62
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

		// Token: 0x17000264 RID: 612
		// (get) Token: 0x060004F8 RID: 1272 RVA: 0x00004A7C File Offset: 0x00003A7C
		// (set) Token: 0x060004F7 RID: 1271 RVA: 0x00004A73 File Offset: 0x00003A73
		public string StationTypeCode
		{
			get
			{
				return this._stationtypecode;
			}
			set
			{
				this._stationtypecode = value;
			}
		}

		// Token: 0x17000265 RID: 613
		// (get) Token: 0x060004FA RID: 1274 RVA: 0x00004A8D File Offset: 0x00003A8D
		// (set) Token: 0x060004F9 RID: 1273 RVA: 0x00004A84 File Offset: 0x00003A84
		public string EduAdminName
		{
			get
			{
				return this._eduadminname;
			}
			set
			{
				this._eduadminname = value;
			}
		}

		// Token: 0x17000266 RID: 614
		// (get) Token: 0x060004FC RID: 1276 RVA: 0x00004A9E File Offset: 0x00003A9E
		// (set) Token: 0x060004FB RID: 1275 RVA: 0x00004A95 File Offset: 0x00003A95
		public string EduAdminCode
		{
			get
			{
				return this._eduadmincode;
			}
			set
			{
				this._eduadmincode = value;
			}
		}

		// Token: 0x17000267 RID: 615
		// (get) Token: 0x060004FE RID: 1278 RVA: 0x00004AAF File Offset: 0x00003AAF
		// (set) Token: 0x060004FD RID: 1277 RVA: 0x00004AA6 File Offset: 0x00003AA6
		public string BelongEduAdminName
		{
			get
			{
				return this._belongeduadminname;
			}
			set
			{
				this._belongeduadminname = value;
			}
		}

		// Token: 0x17000268 RID: 616
		// (get) Token: 0x06000500 RID: 1280 RVA: 0x00004AC0 File Offset: 0x00003AC0
		// (set) Token: 0x060004FF RID: 1279 RVA: 0x00004AB7 File Offset: 0x00003AB7
		public string BelongEduAdminCode
		{
			get
			{
				return this._belongeduadmincode;
			}
			set
			{
				this._belongeduadmincode = value;
			}
		}

		// Token: 0x17000269 RID: 617
		// (get) Token: 0x06000502 RID: 1282 RVA: 0x00004AD1 File Offset: 0x00003AD1
		// (set) Token: 0x06000501 RID: 1281 RVA: 0x00004AC8 File Offset: 0x00003AC8
		public string EduTypeCode
		{
			get
			{
				return this._edutypecode;
			}
			set
			{
				this._edutypecode = value;
			}
		}

		// Token: 0x1700026A RID: 618
		// (get) Token: 0x06000504 RID: 1284 RVA: 0x00004AE2 File Offset: 0x00003AE2
		// (set) Token: 0x06000503 RID: 1283 RVA: 0x00004AD9 File Offset: 0x00003AD9
		public string SponsorTypeCode
		{
			get
			{
				return this._sponsortypecode;
			}
			set
			{
				this._sponsortypecode = value;
			}
		}

		// Token: 0x1700026B RID: 619
		// (get) Token: 0x06000506 RID: 1286 RVA: 0x00004AF3 File Offset: 0x00003AF3
		// (set) Token: 0x06000505 RID: 1285 RVA: 0x00004AEA File Offset: 0x00003AEA
		public string HeadmasterName
		{
			get
			{
				return this._headmastername;
			}
			set
			{
				this._headmastername = value;
			}
		}

		// Token: 0x1700026C RID: 620
		// (get) Token: 0x06000508 RID: 1288 RVA: 0x00004B04 File Offset: 0x00003B04
		// (set) Token: 0x06000507 RID: 1287 RVA: 0x00004AFB File Offset: 0x00003AFB
		public string HeadmasterPhone
		{
			get
			{
				return this._headmasterphone;
			}
			set
			{
				this._headmasterphone = value;
			}
		}

		// Token: 0x1700026D RID: 621
		// (get) Token: 0x0600050A RID: 1290 RVA: 0x00004B15 File Offset: 0x00003B15
		// (set) Token: 0x06000509 RID: 1289 RVA: 0x00004B0C File Offset: 0x00003B0C
		public string OfficePhone
		{
			get
			{
				return this._officephone;
			}
			set
			{
				this._officephone = value;
			}
		}

		// Token: 0x1700026E RID: 622
		// (get) Token: 0x0600050C RID: 1292 RVA: 0x00004B26 File Offset: 0x00003B26
		// (set) Token: 0x0600050B RID: 1291 RVA: 0x00004B1D File Offset: 0x00003B1D
		public string FaxPhone
		{
			get
			{
				return this._faxphone;
			}
			set
			{
				this._faxphone = value;
			}
		}

		// Token: 0x1700026F RID: 623
		// (get) Token: 0x0600050E RID: 1294 RVA: 0x00004B37 File Offset: 0x00003B37
		// (set) Token: 0x0600050D RID: 1293 RVA: 0x00004B2E File Offset: 0x00003B2E
		public string PostalCode
		{
			get
			{
				return this._postalcode;
			}
			set
			{
				this._postalcode = value;
			}
		}

		// Token: 0x17000270 RID: 624
		// (get) Token: 0x06000510 RID: 1296 RVA: 0x00004B48 File Offset: 0x00003B48
		// (set) Token: 0x0600050F RID: 1295 RVA: 0x00004B3F File Offset: 0x00003B3F
		public string HomePage
		{
			get
			{
				return this._homepage;
			}
			set
			{
				this._homepage = value;
			}
		}

		// Token: 0x17000271 RID: 625
		// (get) Token: 0x06000512 RID: 1298 RVA: 0x00004B59 File Offset: 0x00003B59
		// (set) Token: 0x06000511 RID: 1297 RVA: 0x00004B50 File Offset: 0x00003B50
		public string SchoolEmail
		{
			get
			{
				return this._schoolemail;
			}
			set
			{
				this._schoolemail = value;
			}
		}

		// Token: 0x17000272 RID: 626
		// (get) Token: 0x06000514 RID: 1300 RVA: 0x00004B6A File Offset: 0x00003B6A
		// (set) Token: 0x06000513 RID: 1299 RVA: 0x00004B61 File Offset: 0x00003B61
		public string PreparerEmail
		{
			get
			{
				return this._prepareremail;
			}
			set
			{
				this._prepareremail = value;
			}
		}

		// Token: 0x17000273 RID: 627
		// (get) Token: 0x06000516 RID: 1302 RVA: 0x00004B7B File Offset: 0x00003B7B
		// (set) Token: 0x06000515 RID: 1301 RVA: 0x00004B72 File Offset: 0x00003B72
		public string SetClassTypeCode
		{
			get
			{
				return this._setclasstypecode;
			}
			set
			{
				this._setclasstypecode = value;
			}
		}

		// Token: 0x17000274 RID: 628
		// (get) Token: 0x06000518 RID: 1304 RVA: 0x00004B8C File Offset: 0x00003B8C
		// (set) Token: 0x06000517 RID: 1303 RVA: 0x00004B83 File Offset: 0x00003B83
		public string SchoolingLength
		{
			get
			{
				return this._schoolinglength;
			}
			set
			{
				this._schoolinglength = value;
			}
		}

		// Token: 0x17000275 RID: 629
		// (get) Token: 0x0600051A RID: 1306 RVA: 0x00004B9D File Offset: 0x00003B9D
		// (set) Token: 0x06000519 RID: 1305 RVA: 0x00004B94 File Offset: 0x00003B94
		public string OrgCode
		{
			get
			{
				return this._orgcode;
			}
			set
			{
				this._orgcode = value;
			}
		}

		// Token: 0x17000276 RID: 630
		// (get) Token: 0x0600051C RID: 1308 RVA: 0x00004BAE File Offset: 0x00003BAE
		// (set) Token: 0x0600051B RID: 1307 RVA: 0x00004BA5 File Offset: 0x00003BA5
		public string LegalPersonCode
		{
			get
			{
				return this._legalpersoncode;
			}
			set
			{
				this._legalpersoncode = value;
			}
		}

		// Token: 0x17000277 RID: 631
		// (get) Token: 0x0600051E RID: 1310 RVA: 0x00004BBF File Offset: 0x00003BBF
		// (set) Token: 0x0600051D RID: 1309 RVA: 0x00004BB6 File Offset: 0x00003BB6
		public int? SchoolYear
		{
			get
			{
				return this._schoolyear;
			}
			set
			{
				this._schoolyear = value;
			}
		}

		// Token: 0x17000278 RID: 632
		// (get) Token: 0x06000520 RID: 1312 RVA: 0x00004BD0 File Offset: 0x00003BD0
		// (set) Token: 0x0600051F RID: 1311 RVA: 0x00004BC7 File Offset: 0x00003BC7
		public DateTime? SchoolDay
		{
			get
			{
				return this._schoolday;
			}
			set
			{
				this._schoolday = value;
			}
		}

		// Token: 0x17000279 RID: 633
		// (get) Token: 0x06000522 RID: 1314 RVA: 0x00004BE1 File Offset: 0x00003BE1
		// (set) Token: 0x06000521 RID: 1313 RVA: 0x00004BD8 File Offset: 0x00003BD8
		public string SchoolLandRights
		{
			get
			{
				return this._schoollandrights;
			}
			set
			{
				this._schoollandrights = value;
			}
		}

		// Token: 0x1700027A RID: 634
		// (get) Token: 0x06000524 RID: 1316 RVA: 0x00004BF2 File Offset: 0x00003BF2
		// (set) Token: 0x06000523 RID: 1315 RVA: 0x00004BE9 File Offset: 0x00003BE9
		public string LandCardNo
		{
			get
			{
				return this._landcardno;
			}
			set
			{
				this._landcardno = value;
			}
		}

		// Token: 0x1700027B RID: 635
		// (get) Token: 0x06000526 RID: 1318 RVA: 0x00004C03 File Offset: 0x00003C03
		// (set) Token: 0x06000525 RID: 1317 RVA: 0x00004BFA File Offset: 0x00003BFA
		public string lodgeTypeCode
		{
			get
			{
				return this._lodgetypecode;
			}
			set
			{
				this._lodgetypecode = value;
			}
		}

		// Token: 0x1700027C RID: 636
		// (get) Token: 0x06000528 RID: 1320 RVA: 0x00004C14 File Offset: 0x00003C14
		// (set) Token: 0x06000527 RID: 1319 RVA: 0x00004C0B File Offset: 0x00003C0B
		public decimal? Altitude
		{
			get
			{
				return this._altitude;
			}
			set
			{
				this._altitude = value;
			}
		}

		// Token: 0x1700027D RID: 637
		// (get) Token: 0x0600052A RID: 1322 RVA: 0x00004C25 File Offset: 0x00003C25
		// (set) Token: 0x06000529 RID: 1321 RVA: 0x00004C1C File Offset: 0x00003C1C
		public decimal? Longitude
		{
			get
			{
				return this._longitude;
			}
			set
			{
				this._longitude = value;
			}
		}

		// Token: 0x1700027E RID: 638
		// (get) Token: 0x0600052C RID: 1324 RVA: 0x00004C36 File Offset: 0x00003C36
		// (set) Token: 0x0600052B RID: 1323 RVA: 0x00004C2D File Offset: 0x00003C2D
		public decimal? Latitude
		{
			get
			{
				return this._latitude;
			}
			set
			{
				this._latitude = value;
			}
		}

		// Token: 0x1700027F RID: 639
		// (get) Token: 0x0600052E RID: 1326 RVA: 0x00004C47 File Offset: 0x00003C47
		// (set) Token: 0x0600052D RID: 1325 RVA: 0x00004C3E File Offset: 0x00003C3E
		public string LocationEconomicCode
		{
			get
			{
				return this._locationeconomiccode;
			}
			set
			{
				this._locationeconomiccode = value;
			}
		}

		// Token: 0x17000280 RID: 640
		// (get) Token: 0x06000530 RID: 1328 RVA: 0x00004C58 File Offset: 0x00003C58
		// (set) Token: 0x0600052F RID: 1327 RVA: 0x00004C4F File Offset: 0x00003C4F
		public string LocationNationCode
		{
			get
			{
				return this._locationnationcode;
			}
			set
			{
				this._locationnationcode = value;
			}
		}

		// Token: 0x17000281 RID: 641
		// (get) Token: 0x06000532 RID: 1330 RVA: 0x00004C69 File Offset: 0x00003C69
		// (set) Token: 0x06000531 RID: 1329 RVA: 0x00004C60 File Offset: 0x00003C60
		public string LocationAreaCode
		{
			get
			{
				return this._locationareacode;
			}
			set
			{
				this._locationareacode = value;
			}
		}

		// Token: 0x17000282 RID: 642
		// (get) Token: 0x06000534 RID: 1332 RVA: 0x00004C7A File Offset: 0x00003C7A
		// (set) Token: 0x06000533 RID: 1331 RVA: 0x00004C71 File Offset: 0x00003C71
		public string RecruitRadius
		{
			get
			{
				return this._recruitradius;
			}
			set
			{
				this._recruitradius = value;
			}
		}

		// Token: 0x17000283 RID: 643
		// (get) Token: 0x06000536 RID: 1334 RVA: 0x00004C8B File Offset: 0x00003C8B
		// (set) Token: 0x06000535 RID: 1333 RVA: 0x00004C82 File Offset: 0x00003C82
		public string FirstTeachingLanguage
		{
			get
			{
				return this._firstteachinglanguage;
			}
			set
			{
				this._firstteachinglanguage = value;
			}
		}

		// Token: 0x17000284 RID: 644
		// (get) Token: 0x06000538 RID: 1336 RVA: 0x00004C9C File Offset: 0x00003C9C
		// (set) Token: 0x06000537 RID: 1335 RVA: 0x00004C93 File Offset: 0x00003C93
		public string SecondTeachingLanguage
		{
			get
			{
				return this._secondteachinglanguage;
			}
			set
			{
				this._secondteachinglanguage = value;
			}
		}

		// Token: 0x17000285 RID: 645
		// (get) Token: 0x0600053A RID: 1338 RVA: 0x00004CAD File Offset: 0x00003CAD
		// (set) Token: 0x06000539 RID: 1337 RVA: 0x00004CA4 File Offset: 0x00003CA4
		public bool IsIndependentMinoritySchool
		{
			get
			{
				return this._isindependentminorityschool;
			}
			set
			{
				this._isindependentminorityschool = value;
			}
		}

		// Token: 0x17000286 RID: 646
		// (get) Token: 0x0600053C RID: 1340 RVA: 0x00004CBE File Offset: 0x00003CBE
		// (set) Token: 0x0600053B RID: 1339 RVA: 0x00004CB5 File Offset: 0x00003CB5
		public string HistoricalDevelopment
		{
			get
			{
				return this._historicaldevelopment;
			}
			set
			{
				this._historicaldevelopment = value;
			}
		}

		// Token: 0x04000265 RID: 613
		private int _columnid;

		// Token: 0x04000266 RID: 614
		private string _columnpath;

		// Token: 0x04000267 RID: 615
		private string _schoolcode;

		// Token: 0x04000268 RID: 616
		private string _schoolname;

		// Token: 0x04000269 RID: 617
		private string _schoolnameen;

		// Token: 0x0400026A RID: 618
		private string _areacode;

		// Token: 0x0400026B RID: 619
		private string _address;

		// Token: 0x0400026C RID: 620
		private string _stationtypecode;

		// Token: 0x0400026D RID: 621
		private string _eduadminname;

		// Token: 0x0400026E RID: 622
		private string _eduadmincode;

		// Token: 0x0400026F RID: 623
		private string _belongeduadminname;

		// Token: 0x04000270 RID: 624
		private string _belongeduadmincode;

		// Token: 0x04000271 RID: 625
		private string _edutypecode;

		// Token: 0x04000272 RID: 626
		private string _sponsortypecode;

		// Token: 0x04000273 RID: 627
		private string _headmastername;

		// Token: 0x04000274 RID: 628
		private string _headmasterphone;

		// Token: 0x04000275 RID: 629
		private string _officephone;

		// Token: 0x04000276 RID: 630
		private string _faxphone;

		// Token: 0x04000277 RID: 631
		private string _postalcode;

		// Token: 0x04000278 RID: 632
		private string _homepage;

		// Token: 0x04000279 RID: 633
		private string _schoolemail;

		// Token: 0x0400027A RID: 634
		private string _prepareremail;

		// Token: 0x0400027B RID: 635
		private string _setclasstypecode;

		// Token: 0x0400027C RID: 636
		private string _schoolinglength;

		// Token: 0x0400027D RID: 637
		private string _orgcode;

		// Token: 0x0400027E RID: 638
		private string _legalpersoncode;

		// Token: 0x0400027F RID: 639
		private int? _schoolyear;

		// Token: 0x04000280 RID: 640
		private DateTime? _schoolday;

		// Token: 0x04000281 RID: 641
		private string _schoollandrights;

		// Token: 0x04000282 RID: 642
		private string _landcardno;

		// Token: 0x04000283 RID: 643
		private string _lodgetypecode;

		// Token: 0x04000284 RID: 644
		private decimal? _altitude;

		// Token: 0x04000285 RID: 645
		private decimal? _longitude;

		// Token: 0x04000286 RID: 646
		private decimal? _latitude;

		// Token: 0x04000287 RID: 647
		private string _locationeconomiccode;

		// Token: 0x04000288 RID: 648
		private string _locationnationcode;

		// Token: 0x04000289 RID: 649
		private string _locationareacode;

		// Token: 0x0400028A RID: 650
		private string _recruitradius;

		// Token: 0x0400028B RID: 651
		private string _firstteachinglanguage;

		// Token: 0x0400028C RID: 652
		private string _secondteachinglanguage;

		// Token: 0x0400028D RID: 653
		private bool _isindependentminorityschool;

		// Token: 0x0400028E RID: 654
		private string _historicaldevelopment;
	}
}
