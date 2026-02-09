using System;

namespace YunEdu.Model
{
	// Token: 0x0200005C RID: 92
	[Serializable]
	public class Payment_Price
	{
		// Token: 0x170004F8 RID: 1272
		// (get) Token: 0x06000A4B RID: 2635 RVA: 0x000077C8 File Offset: 0x000067C8
		// (set) Token: 0x06000A4A RID: 2634 RVA: 0x000077BF File Offset: 0x000067BF
		public int Id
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

		// Token: 0x170004F9 RID: 1273
		// (get) Token: 0x06000A4D RID: 2637 RVA: 0x000077D9 File Offset: 0x000067D9
		// (set) Token: 0x06000A4C RID: 2636 RVA: 0x000077D0 File Offset: 0x000067D0
		public string Name
		{
			get
			{
				return this._name;
			}
			set
			{
				this._name = value;
			}
		}

		// Token: 0x170004FA RID: 1274
		// (get) Token: 0x06000A4F RID: 2639 RVA: 0x000077EA File Offset: 0x000067EA
		// (set) Token: 0x06000A4E RID: 2638 RVA: 0x000077E1 File Offset: 0x000067E1
		public int? MonthCount
		{
			get
			{
				return this._monthcount;
			}
			set
			{
				this._monthcount = value;
			}
		}

		// Token: 0x170004FB RID: 1275
		// (get) Token: 0x06000A51 RID: 2641 RVA: 0x000077FB File Offset: 0x000067FB
		// (set) Token: 0x06000A50 RID: 2640 RVA: 0x000077F2 File Offset: 0x000067F2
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

		// Token: 0x170004FC RID: 1276
		// (get) Token: 0x06000A53 RID: 2643 RVA: 0x0000780C File Offset: 0x0000680C
		// (set) Token: 0x06000A52 RID: 2642 RVA: 0x00007803 File Offset: 0x00006803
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

		// Token: 0x170004FD RID: 1277
		// (get) Token: 0x06000A55 RID: 2645 RVA: 0x0000781D File Offset: 0x0000681D
		// (set) Token: 0x06000A54 RID: 2644 RVA: 0x00007814 File Offset: 0x00006814
		public Guid Creator
		{
			get
			{
				return this._creator;
			}
			set
			{
				this._creator = value;
			}
		}

		// Token: 0x170004FE RID: 1278
		// (get) Token: 0x06000A57 RID: 2647 RVA: 0x0000782E File Offset: 0x0000682E
		// (set) Token: 0x06000A56 RID: 2646 RVA: 0x00007825 File Offset: 0x00006825
		public DateTime? CreateTime
		{
			get
			{
				return this._createtime;
			}
			set
			{
				this._createtime = value;
			}
		}

		// Token: 0x170004FF RID: 1279
		// (get) Token: 0x06000A59 RID: 2649 RVA: 0x0000783F File Offset: 0x0000683F
		// (set) Token: 0x06000A58 RID: 2648 RVA: 0x00007836 File Offset: 0x00006836
		public int? Sortid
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

		// Token: 0x0400050B RID: 1291
		private int _id;

		// Token: 0x0400050C RID: 1292
		private string _name;

		// Token: 0x0400050D RID: 1293
		private int? _monthcount;

		// Token: 0x0400050E RID: 1294
		private decimal? _price;

		// Token: 0x0400050F RID: 1295
		private Guid _moduleid;

		// Token: 0x04000510 RID: 1296
		private Guid _creator;

		// Token: 0x04000511 RID: 1297
		private DateTime? _createtime;

		// Token: 0x04000512 RID: 1298
		private int? _sortid;
	}
}
