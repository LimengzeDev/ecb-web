using System;

namespace ClassBrand.Model
{
	// Token: 0x02000010 RID: 16
	[Serializable]
	public class ecb_kq_class_config
	{
		// Token: 0x17000076 RID: 118
		// (get) Token: 0x060000FB RID: 251 RVA: 0x00003180 File Offset: 0x00001380
		// (set) Token: 0x060000FA RID: 250 RVA: 0x00003173 File Offset: 0x00001373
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

		// Token: 0x17000077 RID: 119
		// (get) Token: 0x060000FD RID: 253 RVA: 0x000031A4 File Offset: 0x000013A4
		// (set) Token: 0x060000FC RID: 252 RVA: 0x00003198 File Offset: 0x00001398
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

		// Token: 0x17000078 RID: 120
		// (get) Token: 0x060000FF RID: 255 RVA: 0x000031C8 File Offset: 0x000013C8
		// (set) Token: 0x060000FE RID: 254 RVA: 0x000031BC File Offset: 0x000013BC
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

		// Token: 0x17000079 RID: 121
		// (get) Token: 0x06000101 RID: 257 RVA: 0x000031EC File Offset: 0x000013EC
		// (set) Token: 0x06000100 RID: 256 RVA: 0x000031E0 File Offset: 0x000013E0
		public int StartPoint
		{
			get
			{
				return this._startpoint;
			}
			set
			{
				this._startpoint = value;
			}
		}

		// Token: 0x1700007A RID: 122
		// (get) Token: 0x06000103 RID: 259 RVA: 0x00003210 File Offset: 0x00001410
		// (set) Token: 0x06000102 RID: 258 RVA: 0x00003204 File Offset: 0x00001404
		public int IsContinuousSignOnce
		{
			get
			{
				return this._iscontinuoussignonce;
			}
			set
			{
				this._iscontinuoussignonce = value;
			}
		}

		// Token: 0x04000076 RID: 118
		private Guid _id;

		// Token: 0x04000077 RID: 119
		private int _columnid;

		// Token: 0x04000078 RID: 120
		private string _columnpath;

		// Token: 0x04000079 RID: 121
		private int _startpoint;

		// Token: 0x0400007A RID: 122
		private int _iscontinuoussignonce;
	}
}
