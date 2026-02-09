using System;

namespace YunEdu.Model
{
	// Token: 0x02000017 RID: 23
	[Serializable]
	public class JC_ClassInfos
	{
		// Token: 0x17000133 RID: 307
		// (get) Token: 0x0600027B RID: 635 RVA: 0x00003562 File Offset: 0x00002562
		// (set) Token: 0x0600027C RID: 636 RVA: 0x0000356A File Offset: 0x0000256A
		public string SchoolYear
		{
			get
			{
				return this._schoolYear;
			}
			set
			{
				this._schoolYear = value;
			}
		}

		// Token: 0x17000134 RID: 308
		// (get) Token: 0x0600027D RID: 637 RVA: 0x00003573 File Offset: 0x00002573
		// (set) Token: 0x0600027E RID: 638 RVA: 0x0000357B File Offset: 0x0000257B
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

		// Token: 0x17000135 RID: 309
		// (get) Token: 0x0600027F RID: 639 RVA: 0x00003584 File Offset: 0x00002584
		// (set) Token: 0x06000280 RID: 640 RVA: 0x0000358C File Offset: 0x0000258C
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

		// Token: 0x17000136 RID: 310
		// (get) Token: 0x06000282 RID: 642 RVA: 0x0000359E File Offset: 0x0000259E
		// (set) Token: 0x06000281 RID: 641 RVA: 0x00003595 File Offset: 0x00002595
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

		// Token: 0x17000137 RID: 311
		// (get) Token: 0x06000284 RID: 644 RVA: 0x000035AF File Offset: 0x000025AF
		// (set) Token: 0x06000283 RID: 643 RVA: 0x000035A6 File Offset: 0x000025A6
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

		// Token: 0x17000138 RID: 312
		// (get) Token: 0x06000286 RID: 646 RVA: 0x000035C0 File Offset: 0x000025C0
		// (set) Token: 0x06000285 RID: 645 RVA: 0x000035B7 File Offset: 0x000025B7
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

		// Token: 0x17000139 RID: 313
		// (get) Token: 0x06000288 RID: 648 RVA: 0x000035D1 File Offset: 0x000025D1
		// (set) Token: 0x06000287 RID: 647 RVA: 0x000035C8 File Offset: 0x000025C8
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

		// Token: 0x1700013A RID: 314
		// (get) Token: 0x0600028A RID: 650 RVA: 0x000035E2 File Offset: 0x000025E2
		// (set) Token: 0x06000289 RID: 649 RVA: 0x000035D9 File Offset: 0x000025D9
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

		// Token: 0x1700013B RID: 315
		// (get) Token: 0x0600028C RID: 652 RVA: 0x000035F3 File Offset: 0x000025F3
		// (set) Token: 0x0600028B RID: 651 RVA: 0x000035EA File Offset: 0x000025EA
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

		// Token: 0x1700013C RID: 316
		// (get) Token: 0x0600028E RID: 654 RVA: 0x00003604 File Offset: 0x00002604
		// (set) Token: 0x0600028D RID: 653 RVA: 0x000035FB File Offset: 0x000025FB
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

		// Token: 0x1700013D RID: 317
		// (get) Token: 0x06000290 RID: 656 RVA: 0x00003615 File Offset: 0x00002615
		// (set) Token: 0x0600028F RID: 655 RVA: 0x0000360C File Offset: 0x0000260C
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

		// Token: 0x1700013E RID: 318
		// (get) Token: 0x06000291 RID: 657 RVA: 0x0000361D File Offset: 0x0000261D
		// (set) Token: 0x06000292 RID: 658 RVA: 0x00003625 File Offset: 0x00002625
		public string ClassroomAddress
		{
			get
			{
				return this._classroomAddress;
			}
			set
			{
				this._classroomAddress = value;
			}
		}

		// Token: 0x1700013F RID: 319
		// (get) Token: 0x06000294 RID: 660 RVA: 0x00003637 File Offset: 0x00002637
		// (set) Token: 0x06000293 RID: 659 RVA: 0x0000362E File Offset: 0x0000262E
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

		// Token: 0x17000140 RID: 320
		// (get) Token: 0x06000295 RID: 661 RVA: 0x0000363F File Offset: 0x0000263F
		// (set) Token: 0x06000296 RID: 662 RVA: 0x00003647 File Offset: 0x00002647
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

		// Token: 0x17000141 RID: 321
		// (get) Token: 0x06000297 RID: 663 RVA: 0x00003650 File Offset: 0x00002650
		// (set) Token: 0x06000298 RID: 664 RVA: 0x00003658 File Offset: 0x00002658
		public string AliasName
		{
			get
			{
				return this._aliasName;
			}
			set
			{
				this._aliasName = value;
			}
		}

		// Token: 0x17000142 RID: 322
		// (get) Token: 0x06000299 RID: 665 RVA: 0x00003661 File Offset: 0x00002661
		// (set) Token: 0x0600029A RID: 666 RVA: 0x00003669 File Offset: 0x00002669
		public string ClassMotto
		{
			get
			{
				return this._classMotto;
			}
			set
			{
				this._classMotto = value;
			}
		}

		// Token: 0x17000143 RID: 323
		// (get) Token: 0x0600029B RID: 667 RVA: 0x00003672 File Offset: 0x00002672
		// (set) Token: 0x0600029C RID: 668 RVA: 0x0000367A File Offset: 0x0000267A
		public Guid PlaceId
		{
			get
			{
				return this._placeId;
			}
			set
			{
				this._placeId = value;
			}
		}

		// Token: 0x04000133 RID: 307
		private Guid _id;

		// Token: 0x04000134 RID: 308
		private string _classname;

		// Token: 0x04000135 RID: 309
		private string _classtypecode;

		// Token: 0x04000136 RID: 310
		private string _classpropertycode;

		// Token: 0x04000137 RID: 311
		private string _schoolid;

		// Token: 0x04000138 RID: 312
		private Guid _gradeid;

		// Token: 0x04000139 RID: 313
		private string _headteachername;

		// Token: 0x0400013A RID: 314
		private string _classdesc;

		// Token: 0x0400013B RID: 315
		private string _classroomAddress;

		// Token: 0x0400013C RID: 316
		private int? _orderid;

		// Token: 0x0400013D RID: 317
		private string _teacherno;

		// Token: 0x0400013E RID: 318
		private string _schoolcolumnpath;

		// Token: 0x0400013F RID: 319
		private string _namerule;

		// Token: 0x04000140 RID: 320
		private string _schoolYear;

		// Token: 0x04000141 RID: 321
		private string _aliasName;

		// Token: 0x04000142 RID: 322
		private string _classMotto;

		// Token: 0x04000143 RID: 323
		private Guid _placeId;
	}
}
