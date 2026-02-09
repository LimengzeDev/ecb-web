using System;

namespace YunEdu.Model
{
	// Token: 0x0200009F RID: 159
	[Serializable]
	public class UserInfos
	{
		// Token: 0x170008A1 RID: 2209
		// (get) Token: 0x060011DF RID: 4575 RVA: 0x0000B91C File Offset: 0x0000A91C
		// (set) Token: 0x060011E0 RID: 4576 RVA: 0x0000B924 File Offset: 0x0000A924
		public DateTime? StatusTime { get; set; }

		// Token: 0x170008A2 RID: 2210
		// (get) Token: 0x060011E1 RID: 4577 RVA: 0x0000B92D File Offset: 0x0000A92D
		// (set) Token: 0x060011E2 RID: 4578 RVA: 0x0000B935 File Offset: 0x0000A935
		public int ColumnId { get; set; }

		// Token: 0x170008A3 RID: 2211
		// (get) Token: 0x060011E3 RID: 4579 RVA: 0x0000B93E File Offset: 0x0000A93E
		// (set) Token: 0x060011E4 RID: 4580 RVA: 0x0000B946 File Offset: 0x0000A946
		public string NewCardId { get; set; }

		// Token: 0x170008A4 RID: 2212
		// (get) Token: 0x060011E5 RID: 4581 RVA: 0x0000B94F File Offset: 0x0000A94F
		// (set) Token: 0x060011E6 RID: 4582 RVA: 0x0000B957 File Offset: 0x0000A957
		public bool IsMinBan { get; set; }

		// Token: 0x170008A5 RID: 2213
		// (get) Token: 0x060011E7 RID: 4583 RVA: 0x0000B960 File Offset: 0x0000A960
		// (set) Token: 0x060011E8 RID: 4584 RVA: 0x0000B968 File Offset: 0x0000A968
		public bool IsDeleted { get; set; }

		// Token: 0x170008A6 RID: 2214
		// (get) Token: 0x060011E9 RID: 4585 RVA: 0x0000B971 File Offset: 0x0000A971
		// (set) Token: 0x060011EA RID: 4586 RVA: 0x0000B979 File Offset: 0x0000A979
		public string UserQQ { get; set; }

		// Token: 0x170008A7 RID: 2215
		// (get) Token: 0x060011EB RID: 4587 RVA: 0x0000B982 File Offset: 0x0000A982
		// (set) Token: 0x060011EC RID: 4588 RVA: 0x0000B98A File Offset: 0x0000A98A
		public string isOrg { get; set; }

		// Token: 0x170008A8 RID: 2216
		// (get) Token: 0x060011EE RID: 4590 RVA: 0x0000B99C File Offset: 0x0000A99C
		// (set) Token: 0x060011ED RID: 4589 RVA: 0x0000B993 File Offset: 0x0000A993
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

		// Token: 0x170008A9 RID: 2217
		// (get) Token: 0x060011F0 RID: 4592 RVA: 0x0000B9AD File Offset: 0x0000A9AD
		// (set) Token: 0x060011EF RID: 4591 RVA: 0x0000B9A4 File Offset: 0x0000A9A4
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

		// Token: 0x170008AA RID: 2218
		// (get) Token: 0x060011F2 RID: 4594 RVA: 0x0000B9BE File Offset: 0x0000A9BE
		// (set) Token: 0x060011F1 RID: 4593 RVA: 0x0000B9B5 File Offset: 0x0000A9B5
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

		// Token: 0x170008AB RID: 2219
		// (get) Token: 0x060011F4 RID: 4596 RVA: 0x0000B9CF File Offset: 0x0000A9CF
		// (set) Token: 0x060011F3 RID: 4595 RVA: 0x0000B9C6 File Offset: 0x0000A9C6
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

		// Token: 0x170008AC RID: 2220
		// (get) Token: 0x060011F6 RID: 4598 RVA: 0x0000B9E0 File Offset: 0x0000A9E0
		// (set) Token: 0x060011F5 RID: 4597 RVA: 0x0000B9D7 File Offset: 0x0000A9D7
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

		// Token: 0x170008AD RID: 2221
		// (get) Token: 0x060011F8 RID: 4600 RVA: 0x0000B9F1 File Offset: 0x0000A9F1
		// (set) Token: 0x060011F7 RID: 4599 RVA: 0x0000B9E8 File Offset: 0x0000A9E8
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

		// Token: 0x170008AE RID: 2222
		// (get) Token: 0x060011FA RID: 4602 RVA: 0x0000BA02 File Offset: 0x0000AA02
		// (set) Token: 0x060011F9 RID: 4601 RVA: 0x0000B9F9 File Offset: 0x0000A9F9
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

		// Token: 0x170008AF RID: 2223
		// (get) Token: 0x060011FC RID: 4604 RVA: 0x0000BA13 File Offset: 0x0000AA13
		// (set) Token: 0x060011FB RID: 4603 RVA: 0x0000BA0A File Offset: 0x0000AA0A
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

		// Token: 0x170008B0 RID: 2224
		// (get) Token: 0x060011FE RID: 4606 RVA: 0x0000BA24 File Offset: 0x0000AA24
		// (set) Token: 0x060011FD RID: 4605 RVA: 0x0000BA1B File Offset: 0x0000AA1B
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

		// Token: 0x170008B1 RID: 2225
		// (get) Token: 0x06001200 RID: 4608 RVA: 0x0000BA35 File Offset: 0x0000AA35
		// (set) Token: 0x060011FF RID: 4607 RVA: 0x0000BA2C File Offset: 0x0000AA2C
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

		// Token: 0x170008B2 RID: 2226
		// (get) Token: 0x06001202 RID: 4610 RVA: 0x0000BA46 File Offset: 0x0000AA46
		// (set) Token: 0x06001201 RID: 4609 RVA: 0x0000BA3D File Offset: 0x0000AA3D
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

		// Token: 0x170008B3 RID: 2227
		// (get) Token: 0x06001204 RID: 4612 RVA: 0x0000BA57 File Offset: 0x0000AA57
		// (set) Token: 0x06001203 RID: 4611 RVA: 0x0000BA4E File Offset: 0x0000AA4E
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

		// Token: 0x170008B4 RID: 2228
		// (get) Token: 0x06001206 RID: 4614 RVA: 0x0000BA68 File Offset: 0x0000AA68
		// (set) Token: 0x06001205 RID: 4613 RVA: 0x0000BA5F File Offset: 0x0000AA5F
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

		// Token: 0x170008B5 RID: 2229
		// (get) Token: 0x06001208 RID: 4616 RVA: 0x0000BA79 File Offset: 0x0000AA79
		// (set) Token: 0x06001207 RID: 4615 RVA: 0x0000BA70 File Offset: 0x0000AA70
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

		// Token: 0x170008B6 RID: 2230
		// (get) Token: 0x0600120A RID: 4618 RVA: 0x0000BA8A File Offset: 0x0000AA8A
		// (set) Token: 0x06001209 RID: 4617 RVA: 0x0000BA81 File Offset: 0x0000AA81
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

		// Token: 0x170008B7 RID: 2231
		// (get) Token: 0x0600120C RID: 4620 RVA: 0x0000BA9B File Offset: 0x0000AA9B
		// (set) Token: 0x0600120B RID: 4619 RVA: 0x0000BA92 File Offset: 0x0000AA92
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

		// Token: 0x170008B8 RID: 2232
		// (get) Token: 0x0600120E RID: 4622 RVA: 0x0000BAAC File Offset: 0x0000AAAC
		// (set) Token: 0x0600120D RID: 4621 RVA: 0x0000BAA3 File Offset: 0x0000AAA3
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

		// Token: 0x170008B9 RID: 2233
		// (get) Token: 0x06001210 RID: 4624 RVA: 0x0000BABD File Offset: 0x0000AABD
		// (set) Token: 0x0600120F RID: 4623 RVA: 0x0000BAB4 File Offset: 0x0000AAB4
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

		// Token: 0x170008BA RID: 2234
		// (get) Token: 0x06001212 RID: 4626 RVA: 0x0000BACE File Offset: 0x0000AACE
		// (set) Token: 0x06001211 RID: 4625 RVA: 0x0000BAC5 File Offset: 0x0000AAC5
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

		// Token: 0x170008BB RID: 2235
		// (get) Token: 0x06001214 RID: 4628 RVA: 0x0000BADF File Offset: 0x0000AADF
		// (set) Token: 0x06001213 RID: 4627 RVA: 0x0000BAD6 File Offset: 0x0000AAD6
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

		// Token: 0x170008BC RID: 2236
		// (get) Token: 0x06001216 RID: 4630 RVA: 0x0000BAF0 File Offset: 0x0000AAF0
		// (set) Token: 0x06001215 RID: 4629 RVA: 0x0000BAE7 File Offset: 0x0000AAE7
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

		// Token: 0x170008BD RID: 2237
		// (get) Token: 0x06001218 RID: 4632 RVA: 0x0000BB01 File Offset: 0x0000AB01
		// (set) Token: 0x06001217 RID: 4631 RVA: 0x0000BAF8 File Offset: 0x0000AAF8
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

		// Token: 0x170008BE RID: 2238
		// (get) Token: 0x0600121A RID: 4634 RVA: 0x0000BB12 File Offset: 0x0000AB12
		// (set) Token: 0x06001219 RID: 4633 RVA: 0x0000BB09 File Offset: 0x0000AB09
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

		// Token: 0x170008BF RID: 2239
		// (get) Token: 0x0600121C RID: 4636 RVA: 0x0000BB23 File Offset: 0x0000AB23
		// (set) Token: 0x0600121B RID: 4635 RVA: 0x0000BB1A File Offset: 0x0000AB1A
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

		// Token: 0x170008C0 RID: 2240
		// (get) Token: 0x0600121E RID: 4638 RVA: 0x0000BB34 File Offset: 0x0000AB34
		// (set) Token: 0x0600121D RID: 4637 RVA: 0x0000BB2B File Offset: 0x0000AB2B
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

		// Token: 0x170008C1 RID: 2241
		// (get) Token: 0x06001220 RID: 4640 RVA: 0x0000BB45 File Offset: 0x0000AB45
		// (set) Token: 0x0600121F RID: 4639 RVA: 0x0000BB3C File Offset: 0x0000AB3C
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

		// Token: 0x170008C2 RID: 2242
		// (get) Token: 0x06001222 RID: 4642 RVA: 0x0000BB56 File Offset: 0x0000AB56
		// (set) Token: 0x06001221 RID: 4641 RVA: 0x0000BB4D File Offset: 0x0000AB4D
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

		// Token: 0x170008C3 RID: 2243
		// (get) Token: 0x06001224 RID: 4644 RVA: 0x0000BB67 File Offset: 0x0000AB67
		// (set) Token: 0x06001223 RID: 4643 RVA: 0x0000BB5E File Offset: 0x0000AB5E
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

		// Token: 0x170008C4 RID: 2244
		// (get) Token: 0x06001226 RID: 4646 RVA: 0x0000BB78 File Offset: 0x0000AB78
		// (set) Token: 0x06001225 RID: 4645 RVA: 0x0000BB6F File Offset: 0x0000AB6F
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

		// Token: 0x170008C5 RID: 2245
		// (get) Token: 0x06001228 RID: 4648 RVA: 0x0000BB89 File Offset: 0x0000AB89
		// (set) Token: 0x06001227 RID: 4647 RVA: 0x0000BB80 File Offset: 0x0000AB80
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

		// Token: 0x170008C6 RID: 2246
		// (get) Token: 0x0600122A RID: 4650 RVA: 0x0000BB9A File Offset: 0x0000AB9A
		// (set) Token: 0x06001229 RID: 4649 RVA: 0x0000BB91 File Offset: 0x0000AB91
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

		// Token: 0x170008C7 RID: 2247
		// (get) Token: 0x0600122C RID: 4652 RVA: 0x0000BBAB File Offset: 0x0000ABAB
		// (set) Token: 0x0600122B RID: 4651 RVA: 0x0000BBA2 File Offset: 0x0000ABA2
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

		// Token: 0x170008C8 RID: 2248
		// (get) Token: 0x0600122E RID: 4654 RVA: 0x0000BBBC File Offset: 0x0000ABBC
		// (set) Token: 0x0600122D RID: 4653 RVA: 0x0000BBB3 File Offset: 0x0000ABB3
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

		// Token: 0x170008C9 RID: 2249
		// (get) Token: 0x06001230 RID: 4656 RVA: 0x0000BBCD File Offset: 0x0000ABCD
		// (set) Token: 0x0600122F RID: 4655 RVA: 0x0000BBC4 File Offset: 0x0000ABC4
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

		// Token: 0x170008CA RID: 2250
		// (get) Token: 0x06001232 RID: 4658 RVA: 0x0000BBDE File Offset: 0x0000ABDE
		// (set) Token: 0x06001231 RID: 4657 RVA: 0x0000BBD5 File Offset: 0x0000ABD5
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

		// Token: 0x170008CB RID: 2251
		// (get) Token: 0x06001234 RID: 4660 RVA: 0x0000BBEF File Offset: 0x0000ABEF
		// (set) Token: 0x06001233 RID: 4659 RVA: 0x0000BBE6 File Offset: 0x0000ABE6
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

		// Token: 0x170008CC RID: 2252
		// (get) Token: 0x06001236 RID: 4662 RVA: 0x0000BC00 File Offset: 0x0000AC00
		// (set) Token: 0x06001235 RID: 4661 RVA: 0x0000BBF7 File Offset: 0x0000ABF7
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

		// Token: 0x170008CD RID: 2253
		// (get) Token: 0x06001238 RID: 4664 RVA: 0x0000BC11 File Offset: 0x0000AC11
		// (set) Token: 0x06001237 RID: 4663 RVA: 0x0000BC08 File Offset: 0x0000AC08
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

		// Token: 0x170008CE RID: 2254
		// (get) Token: 0x0600123A RID: 4666 RVA: 0x0000BC22 File Offset: 0x0000AC22
		// (set) Token: 0x06001239 RID: 4665 RVA: 0x0000BC19 File Offset: 0x0000AC19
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

		// Token: 0x170008CF RID: 2255
		// (get) Token: 0x0600123C RID: 4668 RVA: 0x0000BC33 File Offset: 0x0000AC33
		// (set) Token: 0x0600123B RID: 4667 RVA: 0x0000BC2A File Offset: 0x0000AC2A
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

		// Token: 0x170008D0 RID: 2256
		// (get) Token: 0x0600123E RID: 4670 RVA: 0x0000BC44 File Offset: 0x0000AC44
		// (set) Token: 0x0600123D RID: 4669 RVA: 0x0000BC3B File Offset: 0x0000AC3B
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

		// Token: 0x170008D1 RID: 2257
		// (get) Token: 0x06001240 RID: 4672 RVA: 0x0000BC55 File Offset: 0x0000AC55
		// (set) Token: 0x0600123F RID: 4671 RVA: 0x0000BC4C File Offset: 0x0000AC4C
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

		// Token: 0x170008D2 RID: 2258
		// (get) Token: 0x06001242 RID: 4674 RVA: 0x0000BC66 File Offset: 0x0000AC66
		// (set) Token: 0x06001241 RID: 4673 RVA: 0x0000BC5D File Offset: 0x0000AC5D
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

		// Token: 0x170008D3 RID: 2259
		// (get) Token: 0x06001244 RID: 4676 RVA: 0x0000BC77 File Offset: 0x0000AC77
		// (set) Token: 0x06001243 RID: 4675 RVA: 0x0000BC6E File Offset: 0x0000AC6E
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

		// Token: 0x170008D4 RID: 2260
		// (get) Token: 0x06001246 RID: 4678 RVA: 0x0000BC88 File Offset: 0x0000AC88
		// (set) Token: 0x06001245 RID: 4677 RVA: 0x0000BC7F File Offset: 0x0000AC7F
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

		// Token: 0x170008D5 RID: 2261
		// (get) Token: 0x06001248 RID: 4680 RVA: 0x0000BC99 File Offset: 0x0000AC99
		// (set) Token: 0x06001247 RID: 4679 RVA: 0x0000BC90 File Offset: 0x0000AC90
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

		// Token: 0x170008D6 RID: 2262
		// (get) Token: 0x0600124A RID: 4682 RVA: 0x0000BCAA File Offset: 0x0000ACAA
		// (set) Token: 0x06001249 RID: 4681 RVA: 0x0000BCA1 File Offset: 0x0000ACA1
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

		// Token: 0x170008D7 RID: 2263
		// (get) Token: 0x0600124C RID: 4684 RVA: 0x0000BCBB File Offset: 0x0000ACBB
		// (set) Token: 0x0600124B RID: 4683 RVA: 0x0000BCB2 File Offset: 0x0000ACB2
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

		// Token: 0x170008D8 RID: 2264
		// (get) Token: 0x0600124E RID: 4686 RVA: 0x0000BCCC File Offset: 0x0000ACCC
		// (set) Token: 0x0600124D RID: 4685 RVA: 0x0000BCC3 File Offset: 0x0000ACC3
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

		// Token: 0x170008D9 RID: 2265
		// (get) Token: 0x06001250 RID: 4688 RVA: 0x0000BCDD File Offset: 0x0000ACDD
		// (set) Token: 0x0600124F RID: 4687 RVA: 0x0000BCD4 File Offset: 0x0000ACD4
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

		// Token: 0x170008DA RID: 2266
		// (get) Token: 0x06001252 RID: 4690 RVA: 0x0000BCEE File Offset: 0x0000ACEE
		// (set) Token: 0x06001251 RID: 4689 RVA: 0x0000BCE5 File Offset: 0x0000ACE5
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

		// Token: 0x170008DB RID: 2267
		// (get) Token: 0x06001254 RID: 4692 RVA: 0x0000BCFF File Offset: 0x0000ACFF
		// (set) Token: 0x06001253 RID: 4691 RVA: 0x0000BCF6 File Offset: 0x0000ACF6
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

		// Token: 0x170008DC RID: 2268
		// (get) Token: 0x06001256 RID: 4694 RVA: 0x0000BD10 File Offset: 0x0000AD10
		// (set) Token: 0x06001255 RID: 4693 RVA: 0x0000BD07 File Offset: 0x0000AD07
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

		// Token: 0x170008DD RID: 2269
		// (get) Token: 0x06001258 RID: 4696 RVA: 0x0000BD21 File Offset: 0x0000AD21
		// (set) Token: 0x06001257 RID: 4695 RVA: 0x0000BD18 File Offset: 0x0000AD18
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

		// Token: 0x170008DE RID: 2270
		// (get) Token: 0x0600125A RID: 4698 RVA: 0x0000BD32 File Offset: 0x0000AD32
		// (set) Token: 0x06001259 RID: 4697 RVA: 0x0000BD29 File Offset: 0x0000AD29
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

		// Token: 0x170008DF RID: 2271
		// (get) Token: 0x0600125C RID: 4700 RVA: 0x0000BD43 File Offset: 0x0000AD43
		// (set) Token: 0x0600125B RID: 4699 RVA: 0x0000BD3A File Offset: 0x0000AD3A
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

		// Token: 0x170008E0 RID: 2272
		// (get) Token: 0x0600125E RID: 4702 RVA: 0x0000BD54 File Offset: 0x0000AD54
		// (set) Token: 0x0600125D RID: 4701 RVA: 0x0000BD4B File Offset: 0x0000AD4B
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

		// Token: 0x170008E1 RID: 2273
		// (get) Token: 0x06001260 RID: 4704 RVA: 0x0000BD65 File Offset: 0x0000AD65
		// (set) Token: 0x0600125F RID: 4703 RVA: 0x0000BD5C File Offset: 0x0000AD5C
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

		// Token: 0x170008E2 RID: 2274
		// (get) Token: 0x06001262 RID: 4706 RVA: 0x0000BD76 File Offset: 0x0000AD76
		// (set) Token: 0x06001261 RID: 4705 RVA: 0x0000BD6D File Offset: 0x0000AD6D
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

		// Token: 0x170008E3 RID: 2275
		// (get) Token: 0x06001264 RID: 4708 RVA: 0x0000BD87 File Offset: 0x0000AD87
		// (set) Token: 0x06001263 RID: 4707 RVA: 0x0000BD7E File Offset: 0x0000AD7E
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

		// Token: 0x170008E4 RID: 2276
		// (get) Token: 0x06001266 RID: 4710 RVA: 0x0000BD98 File Offset: 0x0000AD98
		// (set) Token: 0x06001265 RID: 4709 RVA: 0x0000BD8F File Offset: 0x0000AD8F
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

		// Token: 0x170008E5 RID: 2277
		// (get) Token: 0x06001268 RID: 4712 RVA: 0x0000BDA9 File Offset: 0x0000ADA9
		// (set) Token: 0x06001267 RID: 4711 RVA: 0x0000BDA0 File Offset: 0x0000ADA0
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

		// Token: 0x170008E6 RID: 2278
		// (get) Token: 0x0600126A RID: 4714 RVA: 0x0000BDBA File Offset: 0x0000ADBA
		// (set) Token: 0x06001269 RID: 4713 RVA: 0x0000BDB1 File Offset: 0x0000ADB1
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

		// Token: 0x170008E7 RID: 2279
		// (get) Token: 0x0600126C RID: 4716 RVA: 0x0000BDCB File Offset: 0x0000ADCB
		// (set) Token: 0x0600126B RID: 4715 RVA: 0x0000BDC2 File Offset: 0x0000ADC2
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

		// Token: 0x170008E8 RID: 2280
		// (get) Token: 0x0600126E RID: 4718 RVA: 0x0000BDDC File Offset: 0x0000ADDC
		// (set) Token: 0x0600126D RID: 4717 RVA: 0x0000BDD3 File Offset: 0x0000ADD3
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

		// Token: 0x170008E9 RID: 2281
		// (get) Token: 0x06001270 RID: 4720 RVA: 0x0000BDED File Offset: 0x0000ADED
		// (set) Token: 0x0600126F RID: 4719 RVA: 0x0000BDE4 File Offset: 0x0000ADE4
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

		// Token: 0x170008EA RID: 2282
		// (get) Token: 0x06001272 RID: 4722 RVA: 0x0000BDFE File Offset: 0x0000ADFE
		// (set) Token: 0x06001271 RID: 4721 RVA: 0x0000BDF5 File Offset: 0x0000ADF5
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

		// Token: 0x170008EB RID: 2283
		// (get) Token: 0x06001274 RID: 4724 RVA: 0x0000BE0F File Offset: 0x0000AE0F
		// (set) Token: 0x06001273 RID: 4723 RVA: 0x0000BE06 File Offset: 0x0000AE06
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

		// Token: 0x170008EC RID: 2284
		// (get) Token: 0x06001276 RID: 4726 RVA: 0x0000BE20 File Offset: 0x0000AE20
		// (set) Token: 0x06001275 RID: 4725 RVA: 0x0000BE17 File Offset: 0x0000AE17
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

		// Token: 0x040008B8 RID: 2232
		private Guid _userinfoid;

		// Token: 0x040008B9 RID: 2233
		private Guid _userid;

		// Token: 0x040008BA RID: 2234
		private string _userno;

		// Token: 0x040008BB RID: 2235
		private string _columnpath;

		// Token: 0x040008BC RID: 2236
		private string _tname;

		// Token: 0x040008BD RID: 2237
		private string _cengyongming;

		// Token: 0x040008BE RID: 2238
		private string _namequanpin;

		// Token: 0x040008BF RID: 2239
		private string _sex;

		// Token: 0x040008C0 RID: 2240
		private string _birthday;

		// Token: 0x040008C1 RID: 2241
		private int _nationalid;

		// Token: 0x040008C2 RID: 2242
		private int _politicalid;

		// Token: 0x040008C3 RID: 2243
		private string _nativeid;

		// Token: 0x040008C4 RID: 2244
		private string _userphoto;

		// Token: 0x040008C5 RID: 2245
		private string _idcard;

		// Token: 0x040008C6 RID: 2246
		private string _telephone;

		// Token: 0x040008C7 RID: 2247
		private string _email;

		// Token: 0x040008C8 RID: 2248
		private DateTime? _workingtime;

		// Token: 0x040008C9 RID: 2249
		private int _qualificationid;

		// Token: 0x040008CA RID: 2250
		private string _graduateschool;

		// Token: 0x040008CB RID: 2251
		private DateTime? _graduatetime;

		// Token: 0x040008CC RID: 2252
		private string _majorname;

		// Token: 0x040008CD RID: 2253
		private int? _otherqualificationid;

		// Token: 0x040008CE RID: 2254
		private int? _otherqualificationgetway;

		// Token: 0x040008CF RID: 2255
		private int _degreeid;

		// Token: 0x040008D0 RID: 2256
		private int _usertypeid;

		// Token: 0x040008D1 RID: 2257
		private string _usertypename;

		// Token: 0x040008D2 RID: 2258
		private DateTime? _ascurrentjobtime;

		// Token: 0x040008D3 RID: 2259
		private bool? _isgetheadmasterzgz;

		// Token: 0x040008D4 RID: 2260
		private DateTime? _getheadmasterzgztime;

		// Token: 0x040008D5 RID: 2261
		private string _headmastercultivatecollege;

		// Token: 0x040008D6 RID: 2262
		private bool? _isgetheadmasteradvancecultivatehgz;

		// Token: 0x040008D7 RID: 2263
		private DateTime? _getheadmasteradvancecultivatehgztime;

		// Token: 0x040008D8 RID: 2264
		private string _headmasteradvancecultivatecollege;

		// Token: 0x040008D9 RID: 2265
		private bool _ispassschool;

		// Token: 0x040008DA RID: 2266
		private Guid _schoolpassby;

		// Token: 0x040008DB RID: 2267
		private DateTime? _schoolpasstime;

		// Token: 0x040008DC RID: 2268
		private string _schoolpasscomments;

		// Token: 0x040008DD RID: 2269
		private bool _ispasscounty;

		// Token: 0x040008DE RID: 2270
		private Guid _countypassby;

		// Token: 0x040008DF RID: 2271
		private DateTime? _countypasstime;

		// Token: 0x040008E0 RID: 2272
		private string _countypasscomments;

		// Token: 0x040008E1 RID: 2273
		private bool _ispasscity;

		// Token: 0x040008E2 RID: 2274
		private DateTime? _citylpasstime;

		// Token: 0x040008E3 RID: 2275
		private Guid _citypassby;

		// Token: 0x040008E4 RID: 2276
		private string _citypasscomments;

		// Token: 0x040008E5 RID: 2277
		private bool _ispassprovince;

		// Token: 0x040008E6 RID: 2278
		private Guid _provincepassby;

		// Token: 0x040008E7 RID: 2279
		private DateTime? _provincepasstime;

		// Token: 0x040008E8 RID: 2280
		private string _provincepasscomments;

		// Token: 0x040008E9 RID: 2281
		private bool _isdelete;

		// Token: 0x040008EA RID: 2282
		private Guid _lasteditby;

		// Token: 0x040008EB RID: 2283
		private DateTime _lasteditdate = DateTime.Now;

		// Token: 0x040008EC RID: 2284
		private string _userpwd;

		// Token: 0x040008ED RID: 2285
		private string _mobilephone;

		// Token: 0x040008EE RID: 2286
		private int? _studydegreeid;

		// Token: 0x040008EF RID: 2287
		private int? _studyqualificationid;

		// Token: 0x040008F0 RID: 2288
		private string _teachingsubject;

		// Token: 0x040008F1 RID: 2289
		private string _subjectheader;

		// Token: 0x040008F2 RID: 2290
		private string _eliteteacher;

		// Token: 0x040008F3 RID: 2291
		private bool _gpncteacher;

		// Token: 0x040008F4 RID: 2292
		private bool _mbzzteacher;

		// Token: 0x040008F5 RID: 2293
		private bool _tgteacher;

		// Token: 0x040008F6 RID: 2294
		private bool? _isenablededit = new bool?(true);

		// Token: 0x040008F7 RID: 2295
		private string _lastgraduateschool;

		// Token: 0x040008F8 RID: 2296
		private DateTime? _lastgraduatetime;

		// Token: 0x040008F9 RID: 2297
		private string _lastmajorname;

		// Token: 0x040008FA RID: 2298
		private string _zgztype;

		// Token: 0x040008FB RID: 2299
		private int? _firstdegreeid;

		// Token: 0x040008FC RID: 2300
		private int? _userstatus;
	}
}
