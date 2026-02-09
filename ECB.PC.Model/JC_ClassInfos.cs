using System;

namespace ECB.PC.Model
{
	// Token: 0x02000041 RID: 65
	[Serializable]
	public class JC_ClassInfos
	{
		// Token: 0x17000251 RID: 593
		// (get) Token: 0x060004E2 RID: 1250 RVA: 0x000072CC File Offset: 0x000054CC
		// (set) Token: 0x060004E1 RID: 1249 RVA: 0x000072C0 File Offset: 0x000054C0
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

		// Token: 0x17000252 RID: 594
		// (get) Token: 0x060004E4 RID: 1252 RVA: 0x000072F0 File Offset: 0x000054F0
		// (set) Token: 0x060004E3 RID: 1251 RVA: 0x000072E4 File Offset: 0x000054E4
		public string ClassName
		{
			get
			{
				return this._classname;
			}
			set
			{
				this._classname = value;
			}
		}

		// Token: 0x17000253 RID: 595
		// (get) Token: 0x060004E6 RID: 1254 RVA: 0x00007314 File Offset: 0x00005514
		// (set) Token: 0x060004E5 RID: 1253 RVA: 0x00007308 File Offset: 0x00005508
		public string AliasName
		{
			get
			{
				return this._aliasname;
			}
			set
			{
				this._aliasname = value;
			}
		}

		// Token: 0x17000254 RID: 596
		// (get) Token: 0x060004E8 RID: 1256 RVA: 0x00007338 File Offset: 0x00005538
		// (set) Token: 0x060004E7 RID: 1255 RVA: 0x0000732C File Offset: 0x0000552C
		public string ClassTypeCode
		{
			get
			{
				return this._classtypecode;
			}
			set
			{
				this._classtypecode = value;
			}
		}

		// Token: 0x17000255 RID: 597
		// (get) Token: 0x060004EA RID: 1258 RVA: 0x0000735C File Offset: 0x0000555C
		// (set) Token: 0x060004E9 RID: 1257 RVA: 0x00007350 File Offset: 0x00005550
		public string ClassPropertyCode
		{
			get
			{
				return this._classpropertycode;
			}
			set
			{
				this._classpropertycode = value;
			}
		}

		// Token: 0x17000256 RID: 598
		// (get) Token: 0x060004EC RID: 1260 RVA: 0x00007380 File Offset: 0x00005580
		// (set) Token: 0x060004EB RID: 1259 RVA: 0x00007374 File Offset: 0x00005574
		public string SchoolId
		{
			get
			{
				return this._schoolid;
			}
			set
			{
				this._schoolid = value;
			}
		}

		// Token: 0x17000257 RID: 599
		// (get) Token: 0x060004EE RID: 1262 RVA: 0x000073A4 File Offset: 0x000055A4
		// (set) Token: 0x060004ED RID: 1261 RVA: 0x00007398 File Offset: 0x00005598
		public Guid GradeId
		{
			get
			{
				return this._gradeid;
			}
			set
			{
				this._gradeid = value;
			}
		}

		// Token: 0x17000258 RID: 600
		// (get) Token: 0x060004F0 RID: 1264 RVA: 0x000073C8 File Offset: 0x000055C8
		// (set) Token: 0x060004EF RID: 1263 RVA: 0x000073BC File Offset: 0x000055BC
		public string HeadTeacherName
		{
			get
			{
				return this._headteachername;
			}
			set
			{
				this._headteachername = value;
			}
		}

		// Token: 0x17000259 RID: 601
		// (get) Token: 0x060004F2 RID: 1266 RVA: 0x000073EC File Offset: 0x000055EC
		// (set) Token: 0x060004F1 RID: 1265 RVA: 0x000073E0 File Offset: 0x000055E0
		public string ClassDesc
		{
			get
			{
				return this._classdesc;
			}
			set
			{
				this._classdesc = value;
			}
		}

		// Token: 0x1700025A RID: 602
		// (get) Token: 0x060004F4 RID: 1268 RVA: 0x00007410 File Offset: 0x00005610
		// (set) Token: 0x060004F3 RID: 1267 RVA: 0x00007404 File Offset: 0x00005604
		public string ClassMotto
		{
			get
			{
				return this._classmotto;
			}
			set
			{
				this._classmotto = value;
			}
		}

		// Token: 0x1700025B RID: 603
		// (get) Token: 0x060004F6 RID: 1270 RVA: 0x00007434 File Offset: 0x00005634
		// (set) Token: 0x060004F5 RID: 1269 RVA: 0x00007428 File Offset: 0x00005628
		public string ClassroomAddress
		{
			get
			{
				return this._classroomaddress;
			}
			set
			{
				this._classroomaddress = value;
			}
		}

		// Token: 0x1700025C RID: 604
		// (get) Token: 0x060004F8 RID: 1272 RVA: 0x00007458 File Offset: 0x00005658
		// (set) Token: 0x060004F7 RID: 1271 RVA: 0x0000744C File Offset: 0x0000564C
		public int? OrderId
		{
			get
			{
				return this._orderid;
			}
			set
			{
				this._orderid = value;
			}
		}

		// Token: 0x1700025D RID: 605
		// (get) Token: 0x060004FA RID: 1274 RVA: 0x0000747C File Offset: 0x0000567C
		// (set) Token: 0x060004F9 RID: 1273 RVA: 0x00007470 File Offset: 0x00005670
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

		// Token: 0x1700025E RID: 606
		// (get) Token: 0x060004FC RID: 1276 RVA: 0x000074A0 File Offset: 0x000056A0
		// (set) Token: 0x060004FB RID: 1275 RVA: 0x00007494 File Offset: 0x00005694
		public string SchoolColumnPath
		{
			get
			{
				return this._schoolcolumnpath;
			}
			set
			{
				this._schoolcolumnpath = value;
			}
		}

		// Token: 0x1700025F RID: 607
		// (get) Token: 0x060004FE RID: 1278 RVA: 0x000074C4 File Offset: 0x000056C4
		// (set) Token: 0x060004FD RID: 1277 RVA: 0x000074B8 File Offset: 0x000056B8
		public string Namerule
		{
			get
			{
				return this._namerule;
			}
			set
			{
				this._namerule = value;
			}
		}

		// Token: 0x17000260 RID: 608
		// (get) Token: 0x06000500 RID: 1280 RVA: 0x000074E8 File Offset: 0x000056E8
		// (set) Token: 0x060004FF RID: 1279 RVA: 0x000074DC File Offset: 0x000056DC
		public string SchoolYear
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

		// Token: 0x17000261 RID: 609
		// (get) Token: 0x06000502 RID: 1282 RVA: 0x0000750C File Offset: 0x0000570C
		// (set) Token: 0x06000501 RID: 1281 RVA: 0x00007500 File Offset: 0x00005700
		public byte[] NewClassId
		{
			get
			{
				return this._newclassid;
			}
			set
			{
				this._newclassid = value;
			}
		}

		// Token: 0x17000262 RID: 610
		// (get) Token: 0x06000503 RID: 1283 RVA: 0x00007524 File Offset: 0x00005724
		// (set) Token: 0x06000504 RID: 1284 RVA: 0x0000753C File Offset: 0x0000573C
		public Guid PlaceId
		{
			get
			{
				return this._placeid;
			}
			set
			{
				this._placeid = value;
			}
		}

		// Token: 0x0400025B RID: 603
		private Guid _id;

		// Token: 0x0400025C RID: 604
		private string _classname;

		// Token: 0x0400025D RID: 605
		private string _aliasname;

		// Token: 0x0400025E RID: 606
		private string _classtypecode;

		// Token: 0x0400025F RID: 607
		private string _classpropertycode;

		// Token: 0x04000260 RID: 608
		private string _schoolid;

		// Token: 0x04000261 RID: 609
		private Guid _gradeid;

		// Token: 0x04000262 RID: 610
		private string _headteachername;

		// Token: 0x04000263 RID: 611
		private string _classdesc;

		// Token: 0x04000264 RID: 612
		private string _classmotto;

		// Token: 0x04000265 RID: 613
		private string _classroomaddress;

		// Token: 0x04000266 RID: 614
		private int? _orderid;

		// Token: 0x04000267 RID: 615
		private string _teacherno;

		// Token: 0x04000268 RID: 616
		private string _schoolcolumnpath;

		// Token: 0x04000269 RID: 617
		private string _namerule;

		// Token: 0x0400026A RID: 618
		private string _schoolyear;

		// Token: 0x0400026B RID: 619
		private byte[] _newclassid;

		// Token: 0x0400026C RID: 620
		private Guid _placeid;
	}
}
