using System;

namespace OA.Model
{
	// Token: 0x02000016 RID: 22
	[Serializable]
	public class OA_Flow_ApplyInfo
	{
		// Token: 0x170000D5 RID: 213
		// (get) Token: 0x060001BF RID: 447 RVA: 0x00002F4C File Offset: 0x0000114C
		// (set) Token: 0x060001BE RID: 446 RVA: 0x00002F43 File Offset: 0x00001143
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

		// Token: 0x170000D6 RID: 214
		// (get) Token: 0x060001C1 RID: 449 RVA: 0x00002F5D File Offset: 0x0000115D
		// (set) Token: 0x060001C0 RID: 448 RVA: 0x00002F54 File Offset: 0x00001154
		public Guid Appliler
		{
			get
			{
				return this._appliler;
			}
			set
			{
				this._appliler = value;
			}
		}

		// Token: 0x170000D7 RID: 215
		// (get) Token: 0x060001C3 RID: 451 RVA: 0x00002F6E File Offset: 0x0000116E
		// (set) Token: 0x060001C2 RID: 450 RVA: 0x00002F65 File Offset: 0x00001165
		public string Applytype
		{
			get
			{
				return this._applytype;
			}
			set
			{
				this._applytype = value;
			}
		}

		// Token: 0x170000D8 RID: 216
		// (get) Token: 0x060001C5 RID: 453 RVA: 0x00002F7F File Offset: 0x0000117F
		// (set) Token: 0x060001C4 RID: 452 RVA: 0x00002F76 File Offset: 0x00001176
		public string FormData
		{
			get
			{
				return this._formdata;
			}
			set
			{
				this._formdata = value;
			}
		}

		// Token: 0x170000D9 RID: 217
		// (get) Token: 0x060001C7 RID: 455 RVA: 0x00002F90 File Offset: 0x00001190
		// (set) Token: 0x060001C6 RID: 454 RVA: 0x00002F87 File Offset: 0x00001187
		public DateTime Applilertime
		{
			get
			{
				return this._applilertime;
			}
			set
			{
				this._applilertime = value;
			}
		}

		// Token: 0x170000DA RID: 218
		// (get) Token: 0x060001C9 RID: 457 RVA: 0x00002FA1 File Offset: 0x000011A1
		// (set) Token: 0x060001C8 RID: 456 RVA: 0x00002F98 File Offset: 0x00001198
		public Guid FlowGroupId
		{
			get
			{
				return this._flowgroupid;
			}
			set
			{
				this._flowgroupid = value;
			}
		}

		// Token: 0x170000DB RID: 219
		// (get) Token: 0x060001CB RID: 459 RVA: 0x00002FB2 File Offset: 0x000011B2
		// (set) Token: 0x060001CA RID: 458 RVA: 0x00002FA9 File Offset: 0x000011A9
		public string FlowCode
		{
			get
			{
				return this._flowcode;
			}
			set
			{
				this._flowcode = value;
			}
		}

		// Token: 0x170000DC RID: 220
		// (get) Token: 0x060001CD RID: 461 RVA: 0x00002FC3 File Offset: 0x000011C3
		// (set) Token: 0x060001CC RID: 460 RVA: 0x00002FBA File Offset: 0x000011BA
		public string Status
		{
			get
			{
				return this._status;
			}
			set
			{
				this._status = value;
			}
		}

		// Token: 0x170000DD RID: 221
		// (get) Token: 0x060001CF RID: 463 RVA: 0x00002FD4 File Offset: 0x000011D4
		// (set) Token: 0x060001CE RID: 462 RVA: 0x00002FCB File Offset: 0x000011CB
		public string ApplyNo
		{
			get
			{
				return this._applyno;
			}
			set
			{
				this._applyno = value;
			}
		}

		// Token: 0x170000DE RID: 222
		// (get) Token: 0x060001D0 RID: 464 RVA: 0x00002FDC File Offset: 0x000011DC
		// (set) Token: 0x060001D1 RID: 465 RVA: 0x00002FE4 File Offset: 0x000011E4
		public int ColumnId
		{
			get
			{
				return this._columnId;
			}
			set
			{
				this._columnId = value;
			}
		}

		// Token: 0x170000DF RID: 223
		// (get) Token: 0x060001D2 RID: 466 RVA: 0x00002FED File Offset: 0x000011ED
		// (set) Token: 0x060001D3 RID: 467 RVA: 0x00002FF5 File Offset: 0x000011F5
		public string ColumnPath
		{
			get
			{
				return this._columnPath;
			}
			set
			{
				this._columnPath = value;
			}
		}

		// Token: 0x170000E0 RID: 224
		// (get) Token: 0x060001D4 RID: 468 RVA: 0x00002FFE File Offset: 0x000011FE
		// (set) Token: 0x060001D5 RID: 469 RVA: 0x00003006 File Offset: 0x00001206
		public int IsSued
		{
			get
			{
				return this._issued;
			}
			set
			{
				this._issued = value;
			}
		}

		// Token: 0x040000D5 RID: 213
		private Guid _id;

		// Token: 0x040000D6 RID: 214
		private Guid _appliler;

		// Token: 0x040000D7 RID: 215
		private string _applytype;

		// Token: 0x040000D8 RID: 216
		private string _formdata;

		// Token: 0x040000D9 RID: 217
		private DateTime _applilertime;

		// Token: 0x040000DA RID: 218
		private Guid _flowgroupid;

		// Token: 0x040000DB RID: 219
		private string _flowcode;

		// Token: 0x040000DC RID: 220
		private string _status;

		// Token: 0x040000DD RID: 221
		private string _applyno;

		// Token: 0x040000DE RID: 222
		private int _columnId;

		// Token: 0x040000DF RID: 223
		private string _columnPath;

		// Token: 0x040000E0 RID: 224
		private int _issued;
	}
}
