using System;

namespace ECB.PC.Model
{
	// Token: 0x02000018 RID: 24
	[Serializable]
	public class ecb_GradeRedFlagConfig
	{
		// Token: 0x170000F3 RID: 243
		// (get) Token: 0x060001FD RID: 509 RVA: 0x000041B0 File Offset: 0x000023B0
		// (set) Token: 0x060001FC RID: 508 RVA: 0x000041A4 File Offset: 0x000023A4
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

		// Token: 0x170000F4 RID: 244
		// (get) Token: 0x060001FF RID: 511 RVA: 0x000041D4 File Offset: 0x000023D4
		// (set) Token: 0x060001FE RID: 510 RVA: 0x000041C8 File Offset: 0x000023C8
		public int ColumnId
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

		// Token: 0x170000F5 RID: 245
		// (get) Token: 0x06000201 RID: 513 RVA: 0x000041F8 File Offset: 0x000023F8
		// (set) Token: 0x06000200 RID: 512 RVA: 0x000041EC File Offset: 0x000023EC
		public string ColumnPtah
		{
			get
			{
				return this._columnptah;
			}
			set
			{
				this._columnptah = value;
			}
		}

		// Token: 0x170000F6 RID: 246
		// (get) Token: 0x06000203 RID: 515 RVA: 0x0000421C File Offset: 0x0000241C
		// (set) Token: 0x06000202 RID: 514 RVA: 0x00004210 File Offset: 0x00002410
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

		// Token: 0x170000F7 RID: 247
		// (get) Token: 0x06000205 RID: 517 RVA: 0x00004240 File Offset: 0x00002440
		// (set) Token: 0x06000204 RID: 516 RVA: 0x00004234 File Offset: 0x00002434
		public int FlagCount
		{
			get
			{
				return this._flagcount;
			}
			set
			{
				this._flagcount = value;
			}
		}

		// Token: 0x040000F9 RID: 249
		private Guid _id;

		// Token: 0x040000FA RID: 250
		private int _columnid;

		// Token: 0x040000FB RID: 251
		private string _columnptah;

		// Token: 0x040000FC RID: 252
		private Guid _gradeid;

		// Token: 0x040000FD RID: 253
		private int _flagcount;
	}
}
