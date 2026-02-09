using System;

namespace YunEdu.Model
{
	// Token: 0x02000059 RID: 89
	[Serializable]
	public class Payment_Module
	{
		// Token: 0x170004CE RID: 1230
		// (get) Token: 0x060009F3 RID: 2547 RVA: 0x000074DD File Offset: 0x000064DD
		// (set) Token: 0x060009F4 RID: 2548 RVA: 0x000074E5 File Offset: 0x000064E5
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

		// Token: 0x170004CF RID: 1231
		// (get) Token: 0x060009F5 RID: 2549 RVA: 0x000074EE File Offset: 0x000064EE
		// (set) Token: 0x060009F6 RID: 2550 RVA: 0x000074F6 File Offset: 0x000064F6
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

		// Token: 0x170004D0 RID: 1232
		// (get) Token: 0x060009F8 RID: 2552 RVA: 0x00007508 File Offset: 0x00006508
		// (set) Token: 0x060009F7 RID: 2551 RVA: 0x000074FF File Offset: 0x000064FF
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

		// Token: 0x170004D1 RID: 1233
		// (get) Token: 0x060009FA RID: 2554 RVA: 0x00007519 File Offset: 0x00006519
		// (set) Token: 0x060009F9 RID: 2553 RVA: 0x00007510 File Offset: 0x00006510
		public string ModuleCode
		{
			get
			{
				return this._modulecode;
			}
			set
			{
				this._modulecode = value;
			}
		}

		// Token: 0x170004D2 RID: 1234
		// (get) Token: 0x060009FC RID: 2556 RVA: 0x0000752A File Offset: 0x0000652A
		// (set) Token: 0x060009FB RID: 2555 RVA: 0x00007521 File Offset: 0x00006521
		public string ModuleName
		{
			get
			{
				return this._modulename;
			}
			set
			{
				this._modulename = value;
			}
		}

		// Token: 0x170004D3 RID: 1235
		// (get) Token: 0x060009FE RID: 2558 RVA: 0x0000753B File Offset: 0x0000653B
		// (set) Token: 0x060009FD RID: 2557 RVA: 0x00007532 File Offset: 0x00006532
		public string ParentCode
		{
			get
			{
				return this._parentcode;
			}
			set
			{
				this._parentcode = value;
			}
		}

		// Token: 0x170004D4 RID: 1236
		// (get) Token: 0x06000A00 RID: 2560 RVA: 0x0000754C File Offset: 0x0000654C
		// (set) Token: 0x060009FF RID: 2559 RVA: 0x00007543 File Offset: 0x00006543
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

		// Token: 0x170004D5 RID: 1237
		// (get) Token: 0x06000A02 RID: 2562 RVA: 0x0000755D File Offset: 0x0000655D
		// (set) Token: 0x06000A01 RID: 2561 RVA: 0x00007554 File Offset: 0x00006554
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

		// Token: 0x170004D6 RID: 1238
		// (get) Token: 0x06000A04 RID: 2564 RVA: 0x0000756E File Offset: 0x0000656E
		// (set) Token: 0x06000A03 RID: 2563 RVA: 0x00007565 File Offset: 0x00006565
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

		// Token: 0x170004D7 RID: 1239
		// (get) Token: 0x06000A06 RID: 2566 RVA: 0x0000757F File Offset: 0x0000657F
		// (set) Token: 0x06000A05 RID: 2565 RVA: 0x00007576 File Offset: 0x00006576
		public bool IsFree
		{
			get
			{
				return this._isfree;
			}
			set
			{
				this._isfree = value;
			}
		}

		// Token: 0x170004D8 RID: 1240
		// (get) Token: 0x06000A08 RID: 2568 RVA: 0x00007590 File Offset: 0x00006590
		// (set) Token: 0x06000A07 RID: 2567 RVA: 0x00007587 File Offset: 0x00006587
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

		// Token: 0x170004D9 RID: 1241
		// (get) Token: 0x06000A0A RID: 2570 RVA: 0x000075A1 File Offset: 0x000065A1
		// (set) Token: 0x06000A09 RID: 2569 RVA: 0x00007598 File Offset: 0x00006598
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

		// Token: 0x170004DA RID: 1242
		// (get) Token: 0x06000A0C RID: 2572 RVA: 0x000075B2 File Offset: 0x000065B2
		// (set) Token: 0x06000A0B RID: 2571 RVA: 0x000075A9 File Offset: 0x000065A9
		public bool IsTry
		{
			get
			{
				return this._istry;
			}
			set
			{
				this._istry = value;
			}
		}

		// Token: 0x170004DB RID: 1243
		// (get) Token: 0x06000A0E RID: 2574 RVA: 0x000075C3 File Offset: 0x000065C3
		// (set) Token: 0x06000A0D RID: 2573 RVA: 0x000075BA File Offset: 0x000065BA
		public int? TryTimes
		{
			get
			{
				return this._trytimes;
			}
			set
			{
				this._trytimes = value;
			}
		}

		// Token: 0x170004DC RID: 1244
		// (get) Token: 0x06000A10 RID: 2576 RVA: 0x000075D4 File Offset: 0x000065D4
		// (set) Token: 0x06000A0F RID: 2575 RVA: 0x000075CB File Offset: 0x000065CB
		public int? TryDays
		{
			get
			{
				return this._trydays;
			}
			set
			{
				this._trydays = value;
			}
		}

		// Token: 0x040004E1 RID: 1249
		private Guid _id;

		// Token: 0x040004E2 RID: 1250
		private string _modulecode;

		// Token: 0x040004E3 RID: 1251
		private string _modulename;

		// Token: 0x040004E4 RID: 1252
		private string _parentcode;

		// Token: 0x040004E5 RID: 1253
		private int? _columnid;

		// Token: 0x040004E6 RID: 1254
		private string _columnpath;

		// Token: 0x040004E7 RID: 1255
		private bool _isenable;

		// Token: 0x040004E8 RID: 1256
		private bool _isfree;

		// Token: 0x040004E9 RID: 1257
		private decimal? _price;

		// Token: 0x040004EA RID: 1258
		private string _description;

		// Token: 0x040004EB RID: 1259
		private bool _istry;

		// Token: 0x040004EC RID: 1260
		private int? _trytimes;

		// Token: 0x040004ED RID: 1261
		private int? _trydays;

		// Token: 0x040004EE RID: 1262
		private string _img;

		// Token: 0x040004EF RID: 1263
		private int _sortid;
	}
}
