using System;

namespace YunEdu.Model
{
	// Token: 0x02000030 RID: 48
	[Serializable]
	public class JC_SchoolHonors
	{
		// Token: 0x17000247 RID: 583
		// (get) Token: 0x060004BD RID: 1213 RVA: 0x00004887 File Offset: 0x00003887
		// (set) Token: 0x060004BC RID: 1212 RVA: 0x0000487E File Offset: 0x0000387E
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

		// Token: 0x17000248 RID: 584
		// (get) Token: 0x060004BF RID: 1215 RVA: 0x00004898 File Offset: 0x00003898
		// (set) Token: 0x060004BE RID: 1214 RVA: 0x0000488F File Offset: 0x0000388F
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

		// Token: 0x17000249 RID: 585
		// (get) Token: 0x060004C1 RID: 1217 RVA: 0x000048A9 File Offset: 0x000038A9
		// (set) Token: 0x060004C0 RID: 1216 RVA: 0x000048A0 File Offset: 0x000038A0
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

		// Token: 0x1700024A RID: 586
		// (get) Token: 0x060004C3 RID: 1219 RVA: 0x000048BA File Offset: 0x000038BA
		// (set) Token: 0x060004C2 RID: 1218 RVA: 0x000048B1 File Offset: 0x000038B1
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

		// Token: 0x1700024B RID: 587
		// (get) Token: 0x060004C5 RID: 1221 RVA: 0x000048CB File Offset: 0x000038CB
		// (set) Token: 0x060004C4 RID: 1220 RVA: 0x000048C2 File Offset: 0x000038C2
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

		// Token: 0x1700024C RID: 588
		// (get) Token: 0x060004C7 RID: 1223 RVA: 0x000048DC File Offset: 0x000038DC
		// (set) Token: 0x060004C6 RID: 1222 RVA: 0x000048D3 File Offset: 0x000038D3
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

		// Token: 0x1700024D RID: 589
		// (get) Token: 0x060004C9 RID: 1225 RVA: 0x000048ED File Offset: 0x000038ED
		// (set) Token: 0x060004C8 RID: 1224 RVA: 0x000048E4 File Offset: 0x000038E4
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

		// Token: 0x1700024E RID: 590
		// (get) Token: 0x060004CB RID: 1227 RVA: 0x000048FE File Offset: 0x000038FE
		// (set) Token: 0x060004CA RID: 1226 RVA: 0x000048F5 File Offset: 0x000038F5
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

		// Token: 0x1700024F RID: 591
		// (get) Token: 0x060004CD RID: 1229 RVA: 0x0000490F File Offset: 0x0000390F
		// (set) Token: 0x060004CC RID: 1228 RVA: 0x00004906 File Offset: 0x00003906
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

		// Token: 0x17000250 RID: 592
		// (get) Token: 0x060004CF RID: 1231 RVA: 0x00004920 File Offset: 0x00003920
		// (set) Token: 0x060004CE RID: 1230 RVA: 0x00004917 File Offset: 0x00003917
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

		// Token: 0x17000251 RID: 593
		// (get) Token: 0x060004D1 RID: 1233 RVA: 0x00004931 File Offset: 0x00003931
		// (set) Token: 0x060004D0 RID: 1232 RVA: 0x00004928 File Offset: 0x00003928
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

		// Token: 0x17000252 RID: 594
		// (get) Token: 0x060004D3 RID: 1235 RVA: 0x00004942 File Offset: 0x00003942
		// (set) Token: 0x060004D2 RID: 1234 RVA: 0x00004939 File Offset: 0x00003939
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

		// Token: 0x17000253 RID: 595
		// (get) Token: 0x060004D5 RID: 1237 RVA: 0x00004953 File Offset: 0x00003953
		// (set) Token: 0x060004D4 RID: 1236 RVA: 0x0000494A File Offset: 0x0000394A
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

		// Token: 0x17000254 RID: 596
		// (get) Token: 0x060004D7 RID: 1239 RVA: 0x00004964 File Offset: 0x00003964
		// (set) Token: 0x060004D6 RID: 1238 RVA: 0x0000495B File Offset: 0x0000395B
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

		// Token: 0x17000255 RID: 597
		// (get) Token: 0x060004D9 RID: 1241 RVA: 0x00004975 File Offset: 0x00003975
		// (set) Token: 0x060004D8 RID: 1240 RVA: 0x0000496C File Offset: 0x0000396C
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

		// Token: 0x17000256 RID: 598
		// (get) Token: 0x060004DB RID: 1243 RVA: 0x00004986 File Offset: 0x00003986
		// (set) Token: 0x060004DA RID: 1242 RVA: 0x0000497D File Offset: 0x0000397D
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

		// Token: 0x17000257 RID: 599
		// (get) Token: 0x060004DD RID: 1245 RVA: 0x00004997 File Offset: 0x00003997
		// (set) Token: 0x060004DC RID: 1244 RVA: 0x0000498E File Offset: 0x0000398E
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

		// Token: 0x17000258 RID: 600
		// (get) Token: 0x060004DF RID: 1247 RVA: 0x000049A8 File Offset: 0x000039A8
		// (set) Token: 0x060004DE RID: 1246 RVA: 0x0000499F File Offset: 0x0000399F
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

		// Token: 0x17000259 RID: 601
		// (get) Token: 0x060004E1 RID: 1249 RVA: 0x000049B9 File Offset: 0x000039B9
		// (set) Token: 0x060004E0 RID: 1248 RVA: 0x000049B0 File Offset: 0x000039B0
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

		// Token: 0x1700025A RID: 602
		// (get) Token: 0x060004E3 RID: 1251 RVA: 0x000049CA File Offset: 0x000039CA
		// (set) Token: 0x060004E2 RID: 1250 RVA: 0x000049C1 File Offset: 0x000039C1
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

		// Token: 0x1700025B RID: 603
		// (get) Token: 0x060004E5 RID: 1253 RVA: 0x000049DB File Offset: 0x000039DB
		// (set) Token: 0x060004E4 RID: 1252 RVA: 0x000049D2 File Offset: 0x000039D2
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

		// Token: 0x1700025C RID: 604
		// (get) Token: 0x060004E7 RID: 1255 RVA: 0x000049EC File Offset: 0x000039EC
		// (set) Token: 0x060004E6 RID: 1254 RVA: 0x000049E3 File Offset: 0x000039E3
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

		// Token: 0x0400024F RID: 591
		private Guid _id;

		// Token: 0x04000250 RID: 592
		private int? _columnid;

		// Token: 0x04000251 RID: 593
		private string _columnpath;

		// Token: 0x04000252 RID: 594
		private string _awardsname;

		// Token: 0x04000253 RID: 595
		private string _typecode;

		// Token: 0x04000254 RID: 596
		private string _levecode;

		// Token: 0x04000255 RID: 597
		private string _rankcode;

		// Token: 0x04000256 RID: 598
		private DateTime? _awardsdate;

		// Token: 0x04000257 RID: 599
		private string _awardsdesc;

		// Token: 0x04000258 RID: 600
		private string _toawardsunit;

		// Token: 0x04000259 RID: 601
		private bool _ispasscounty;

		// Token: 0x0400025A RID: 602
		private DateTime? _countypasstime;

		// Token: 0x0400025B RID: 603
		private Guid _countypassby;

		// Token: 0x0400025C RID: 604
		private bool _ispasscity;

		// Token: 0x0400025D RID: 605
		private DateTime? _citylpasstime;

		// Token: 0x0400025E RID: 606
		private Guid _citypassby;

		// Token: 0x0400025F RID: 607
		private bool _ispassprovince;

		// Token: 0x04000260 RID: 608
		private DateTime? _provincepasstime;

		// Token: 0x04000261 RID: 609
		private Guid _provincepassby;

		// Token: 0x04000262 RID: 610
		private DateTime? _createdate;

		// Token: 0x04000263 RID: 611
		private DateTime? _lasteditdate;

		// Token: 0x04000264 RID: 612
		private Guid _lasteditby;
	}
}
