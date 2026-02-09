using System;

namespace ECB.PC.Model
{
	// Token: 0x0200002D RID: 45
	[Serializable]
	public class ecb_RedFlag
	{
		// Token: 0x170001A2 RID: 418
		// (get) Token: 0x06000370 RID: 880 RVA: 0x00005A4C File Offset: 0x00003C4C
		// (set) Token: 0x0600036F RID: 879 RVA: 0x00005A40 File Offset: 0x00003C40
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

		// Token: 0x170001A3 RID: 419
		// (get) Token: 0x06000372 RID: 882 RVA: 0x00005A70 File Offset: 0x00003C70
		// (set) Token: 0x06000371 RID: 881 RVA: 0x00005A64 File Offset: 0x00003C64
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

		// Token: 0x170001A4 RID: 420
		// (get) Token: 0x06000374 RID: 884 RVA: 0x00005A94 File Offset: 0x00003C94
		// (set) Token: 0x06000373 RID: 883 RVA: 0x00005A88 File Offset: 0x00003C88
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

		// Token: 0x170001A5 RID: 421
		// (get) Token: 0x06000376 RID: 886 RVA: 0x00005AB8 File Offset: 0x00003CB8
		// (set) Token: 0x06000375 RID: 885 RVA: 0x00005AAC File Offset: 0x00003CAC
		public Guid ClassId
		{
			get
			{
				return this._classid;
			}
			set
			{
				this._classid = value;
			}
		}

		// Token: 0x170001A6 RID: 422
		// (get) Token: 0x06000378 RID: 888 RVA: 0x00005ADC File Offset: 0x00003CDC
		// (set) Token: 0x06000377 RID: 887 RVA: 0x00005AD0 File Offset: 0x00003CD0
		public Guid TermId
		{
			get
			{
				return this._termid;
			}
			set
			{
				this._termid = value;
			}
		}

		// Token: 0x170001A7 RID: 423
		// (get) Token: 0x0600037A RID: 890 RVA: 0x00005B00 File Offset: 0x00003D00
		// (set) Token: 0x06000379 RID: 889 RVA: 0x00005AF4 File Offset: 0x00003CF4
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

		// Token: 0x170001A8 RID: 424
		// (get) Token: 0x0600037C RID: 892 RVA: 0x00005B24 File Offset: 0x00003D24
		// (set) Token: 0x0600037B RID: 891 RVA: 0x00005B18 File Offset: 0x00003D18
		public bool IsEnabled
		{
			get
			{
				return this._isenabled;
			}
			set
			{
				this._isenabled = value;
			}
		}

		// Token: 0x040001AA RID: 426
		private Guid _id;

		// Token: 0x040001AB RID: 427
		private int _columnid;

		// Token: 0x040001AC RID: 428
		private string _columnpath;

		// Token: 0x040001AD RID: 429
		private Guid _classid;

		// Token: 0x040001AE RID: 430
		private Guid _termid;

		// Token: 0x040001AF RID: 431
		private DateTime _createtime;

		// Token: 0x040001B0 RID: 432
		private bool _isenabled;
	}
}
