using System;

namespace ECB.PC.Model
{
	// Token: 0x02000015 RID: 21
	[Serializable]
	public class ecb_Event
	{
		// Token: 0x170000D6 RID: 214
		// (get) Token: 0x060001C0 RID: 448 RVA: 0x00003D9C File Offset: 0x00001F9C
		// (set) Token: 0x060001BF RID: 447 RVA: 0x00003D90 File Offset: 0x00001F90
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

		// Token: 0x170000D7 RID: 215
		// (get) Token: 0x060001C2 RID: 450 RVA: 0x00003DC0 File Offset: 0x00001FC0
		// (set) Token: 0x060001C1 RID: 449 RVA: 0x00003DB4 File Offset: 0x00001FB4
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

		// Token: 0x170000D8 RID: 216
		// (get) Token: 0x060001C4 RID: 452 RVA: 0x00003DE4 File Offset: 0x00001FE4
		// (set) Token: 0x060001C3 RID: 451 RVA: 0x00003DD8 File Offset: 0x00001FD8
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

		// Token: 0x170000D9 RID: 217
		// (get) Token: 0x060001C6 RID: 454 RVA: 0x00003E08 File Offset: 0x00002008
		// (set) Token: 0x060001C5 RID: 453 RVA: 0x00003DFC File Offset: 0x00001FFC
		public Guid RecordId
		{
			get
			{
				return this._recordid;
			}
			set
			{
				this._recordid = value;
			}
		}

		// Token: 0x170000DA RID: 218
		// (get) Token: 0x060001C8 RID: 456 RVA: 0x00003E2C File Offset: 0x0000202C
		// (set) Token: 0x060001C7 RID: 455 RVA: 0x00003E20 File Offset: 0x00002020
		public DateTime StaDate
		{
			get
			{
				return this._stadate;
			}
			set
			{
				this._stadate = value;
			}
		}

		// Token: 0x170000DB RID: 219
		// (get) Token: 0x060001CA RID: 458 RVA: 0x00003E50 File Offset: 0x00002050
		// (set) Token: 0x060001C9 RID: 457 RVA: 0x00003E44 File Offset: 0x00002044
		public DateTime? EndDate
		{
			get
			{
				return this._enddate;
			}
			set
			{
				this._enddate = value;
			}
		}

		// Token: 0x170000DC RID: 220
		// (get) Token: 0x060001CC RID: 460 RVA: 0x00003E74 File Offset: 0x00002074
		// (set) Token: 0x060001CB RID: 459 RVA: 0x00003E68 File Offset: 0x00002068
		public string Remark
		{
			get
			{
				return this._remark;
			}
			set
			{
				this._remark = value;
			}
		}

		// Token: 0x170000DD RID: 221
		// (get) Token: 0x060001CE RID: 462 RVA: 0x00003E98 File Offset: 0x00002098
		// (set) Token: 0x060001CD RID: 461 RVA: 0x00003E8C File Offset: 0x0000208C
		public int Type
		{
			get
			{
				return this._type;
			}
			set
			{
				this._type = value;
			}
		}

		// Token: 0x170000DE RID: 222
		// (get) Token: 0x060001D0 RID: 464 RVA: 0x00003EBC File Offset: 0x000020BC
		// (set) Token: 0x060001CF RID: 463 RVA: 0x00003EB0 File Offset: 0x000020B0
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

		// Token: 0x170000DF RID: 223
		// (get) Token: 0x060001D2 RID: 466 RVA: 0x00003EE0 File Offset: 0x000020E0
		// (set) Token: 0x060001D1 RID: 465 RVA: 0x00003ED4 File Offset: 0x000020D4
		public DateTime CreateTime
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

		// Token: 0x040000DC RID: 220
		private Guid _id;

		// Token: 0x040000DD RID: 221
		private int _columnid;

		// Token: 0x040000DE RID: 222
		private string _columnpath;

		// Token: 0x040000DF RID: 223
		private Guid _recordid;

		// Token: 0x040000E0 RID: 224
		private DateTime _stadate;

		// Token: 0x040000E1 RID: 225
		private DateTime? _enddate;

		// Token: 0x040000E2 RID: 226
		private string _remark;

		// Token: 0x040000E3 RID: 227
		private int _type;

		// Token: 0x040000E4 RID: 228
		private Guid _creator;

		// Token: 0x040000E5 RID: 229
		private DateTime _createtime;
	}
}
