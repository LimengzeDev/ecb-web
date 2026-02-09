using System;

namespace YunEdu.Model
{
	// Token: 0x0200006A RID: 106
	[Serializable]
	public class SMS_BuyModule
	{
		// Token: 0x170005B7 RID: 1463
		// (get) Token: 0x06000BD6 RID: 3030 RVA: 0x000084DE File Offset: 0x000074DE
		// (set) Token: 0x06000BD7 RID: 3031 RVA: 0x000084E6 File Offset: 0x000074E6
		public string Phone { get; set; }

		// Token: 0x170005B8 RID: 1464
		// (get) Token: 0x06000BD9 RID: 3033 RVA: 0x000084F8 File Offset: 0x000074F8
		// (set) Token: 0x06000BD8 RID: 3032 RVA: 0x000084EF File Offset: 0x000074EF
		public Guid Id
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

		// Token: 0x170005B9 RID: 1465
		// (get) Token: 0x06000BDB RID: 3035 RVA: 0x00008509 File Offset: 0x00007509
		// (set) Token: 0x06000BDA RID: 3034 RVA: 0x00008500 File Offset: 0x00007500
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

		// Token: 0x170005BA RID: 1466
		// (get) Token: 0x06000BDD RID: 3037 RVA: 0x0000851A File Offset: 0x0000751A
		// (set) Token: 0x06000BDC RID: 3036 RVA: 0x00008511 File Offset: 0x00007511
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

		// Token: 0x170005BB RID: 1467
		// (get) Token: 0x06000BDF RID: 3039 RVA: 0x0000852B File Offset: 0x0000752B
		// (set) Token: 0x06000BDE RID: 3038 RVA: 0x00008522 File Offset: 0x00007522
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

		// Token: 0x170005BC RID: 1468
		// (get) Token: 0x06000BE1 RID: 3041 RVA: 0x0000853C File Offset: 0x0000753C
		// (set) Token: 0x06000BE0 RID: 3040 RVA: 0x00008533 File Offset: 0x00007533
		public Guid ModuleId
		{
			get
			{
				return this._moduleid;
			}
			set
			{
				this._moduleid = value;
			}
		}

		// Token: 0x170005BD RID: 1469
		// (get) Token: 0x06000BE3 RID: 3043 RVA: 0x0000854D File Offset: 0x0000754D
		// (set) Token: 0x06000BE2 RID: 3042 RVA: 0x00008544 File Offset: 0x00007544
		public DateTime? EffectiveStartTime
		{
			get
			{
				return this._effectivestarttime;
			}
			set
			{
				this._effectivestarttime = value;
			}
		}

		// Token: 0x170005BE RID: 1470
		// (get) Token: 0x06000BE5 RID: 3045 RVA: 0x0000855E File Offset: 0x0000755E
		// (set) Token: 0x06000BE4 RID: 3044 RVA: 0x00008555 File Offset: 0x00007555
		public DateTime? EffectiveEndTime
		{
			get
			{
				return this._effectiveendtime;
			}
			set
			{
				this._effectiveendtime = value;
			}
		}

		// Token: 0x040005CA RID: 1482
		private Guid _id;

		// Token: 0x040005CB RID: 1483
		private int? _columnid;

		// Token: 0x040005CC RID: 1484
		private string _columnpath;

		// Token: 0x040005CD RID: 1485
		private Guid _userid;

		// Token: 0x040005CE RID: 1486
		private Guid _moduleid;

		// Token: 0x040005CF RID: 1487
		private DateTime? _effectivestarttime;

		// Token: 0x040005D0 RID: 1488
		private DateTime? _effectiveendtime;
	}
}
