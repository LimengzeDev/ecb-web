using System;

namespace YunEdu.Model
{
	// Token: 0x02000058 RID: 88
	[Serializable]
	public class Payment_GroupModule
	{
		// Token: 0x170004C2 RID: 1218
		// (get) Token: 0x060009DA RID: 2522 RVA: 0x00007409 File Offset: 0x00006409
		// (set) Token: 0x060009DB RID: 2523 RVA: 0x00007411 File Offset: 0x00006411
		public int Sortid
		{
			get
			{
				return this._sortid;
			}
			set
			{
				this._sortid = value;
			}
		}

		// Token: 0x170004C3 RID: 1219
		// (get) Token: 0x060009DC RID: 2524 RVA: 0x0000741A File Offset: 0x0000641A
		// (set) Token: 0x060009DD RID: 2525 RVA: 0x00007422 File Offset: 0x00006422
		public string Img
		{
			get
			{
				return this._img;
			}
			set
			{
				this._img = value;
			}
		}

		// Token: 0x170004C4 RID: 1220
		// (get) Token: 0x060009DF RID: 2527 RVA: 0x00007434 File Offset: 0x00006434
		// (set) Token: 0x060009DE RID: 2526 RVA: 0x0000742B File Offset: 0x0000642B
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

		// Token: 0x170004C5 RID: 1221
		// (get) Token: 0x060009E1 RID: 2529 RVA: 0x00007445 File Offset: 0x00006445
		// (set) Token: 0x060009E0 RID: 2528 RVA: 0x0000743C File Offset: 0x0000643C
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

		// Token: 0x170004C6 RID: 1222
		// (get) Token: 0x060009E3 RID: 2531 RVA: 0x00007456 File Offset: 0x00006456
		// (set) Token: 0x060009E2 RID: 2530 RVA: 0x0000744D File Offset: 0x0000644D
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

		// Token: 0x170004C7 RID: 1223
		// (get) Token: 0x060009E5 RID: 2533 RVA: 0x00007467 File Offset: 0x00006467
		// (set) Token: 0x060009E4 RID: 2532 RVA: 0x0000745E File Offset: 0x0000645E
		public string ModuleCodes
		{
			get
			{
				return this._modulecodes;
			}
			set
			{
				this._modulecodes = value;
			}
		}

		// Token: 0x170004C8 RID: 1224
		// (get) Token: 0x060009E7 RID: 2535 RVA: 0x00007478 File Offset: 0x00006478
		// (set) Token: 0x060009E6 RID: 2534 RVA: 0x0000746F File Offset: 0x0000646F
		public bool IsEnable
		{
			get
			{
				return this._isenable;
			}
			set
			{
				this._isenable = value;
			}
		}

		// Token: 0x170004C9 RID: 1225
		// (get) Token: 0x060009E9 RID: 2537 RVA: 0x00007489 File Offset: 0x00006489
		// (set) Token: 0x060009E8 RID: 2536 RVA: 0x00007480 File Offset: 0x00006480
		public decimal? Price
		{
			get
			{
				return this._price;
			}
			set
			{
				this._price = value;
			}
		}

		// Token: 0x170004CA RID: 1226
		// (get) Token: 0x060009EB RID: 2539 RVA: 0x0000749A File Offset: 0x0000649A
		// (set) Token: 0x060009EA RID: 2538 RVA: 0x00007491 File Offset: 0x00006491
		public string GroupName
		{
			get
			{
				return this._groupname;
			}
			set
			{
				this._groupname = value;
			}
		}

		// Token: 0x170004CB RID: 1227
		// (get) Token: 0x060009ED RID: 2541 RVA: 0x000074AB File Offset: 0x000064AB
		// (set) Token: 0x060009EC RID: 2540 RVA: 0x000074A2 File Offset: 0x000064A2
		public string Description
		{
			get
			{
				return this._description;
			}
			set
			{
				this._description = value;
			}
		}

		// Token: 0x170004CC RID: 1228
		// (get) Token: 0x060009EF RID: 2543 RVA: 0x000074BC File Offset: 0x000064BC
		// (set) Token: 0x060009EE RID: 2542 RVA: 0x000074B3 File Offset: 0x000064B3
		public DateTime? StartTime
		{
			get
			{
				return this._starttime;
			}
			set
			{
				this._starttime = value;
			}
		}

		// Token: 0x170004CD RID: 1229
		// (get) Token: 0x060009F1 RID: 2545 RVA: 0x000074CD File Offset: 0x000064CD
		// (set) Token: 0x060009F0 RID: 2544 RVA: 0x000074C4 File Offset: 0x000064C4
		public DateTime? EndTime
		{
			get
			{
				return this._endtime;
			}
			set
			{
				this._endtime = value;
			}
		}

		// Token: 0x040004D5 RID: 1237
		private Guid _id;

		// Token: 0x040004D6 RID: 1238
		private int? _columnid;

		// Token: 0x040004D7 RID: 1239
		private string _columnpath;

		// Token: 0x040004D8 RID: 1240
		private string _modulecodes;

		// Token: 0x040004D9 RID: 1241
		private bool _isenable;

		// Token: 0x040004DA RID: 1242
		private decimal? _price;

		// Token: 0x040004DB RID: 1243
		private string _groupname;

		// Token: 0x040004DC RID: 1244
		private string _description;

		// Token: 0x040004DD RID: 1245
		private DateTime? _starttime;

		// Token: 0x040004DE RID: 1246
		private DateTime? _endtime;

		// Token: 0x040004DF RID: 1247
		private string _img;

		// Token: 0x040004E0 RID: 1248
		private int _sortid;
	}
}
