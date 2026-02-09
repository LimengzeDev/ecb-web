using System;

namespace WPSL.Model
{
	// Token: 0x02000003 RID: 3
	[Serializable]
	public class wpsl_apply_goods
	{
		// Token: 0x1700000F RID: 15
		// (get) Token: 0x06000020 RID: 32 RVA: 0x00002162 File Offset: 0x00000362
		// (set) Token: 0x0600001F RID: 31 RVA: 0x00002159 File Offset: 0x00000359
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

		// Token: 0x17000010 RID: 16
		// (get) Token: 0x06000022 RID: 34 RVA: 0x00002173 File Offset: 0x00000373
		// (set) Token: 0x06000021 RID: 33 RVA: 0x0000216A File Offset: 0x0000036A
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

		// Token: 0x17000011 RID: 17
		// (get) Token: 0x06000024 RID: 36 RVA: 0x00002184 File Offset: 0x00000384
		// (set) Token: 0x06000023 RID: 35 RVA: 0x0000217B File Offset: 0x0000037B
		public int? ColumnId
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

		// Token: 0x17000012 RID: 18
		// (get) Token: 0x06000026 RID: 38 RVA: 0x00002195 File Offset: 0x00000395
		// (set) Token: 0x06000025 RID: 37 RVA: 0x0000218C File Offset: 0x0000038C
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

		// Token: 0x17000013 RID: 19
		// (get) Token: 0x06000028 RID: 40 RVA: 0x000021A6 File Offset: 0x000003A6
		// (set) Token: 0x06000027 RID: 39 RVA: 0x0000219D File Offset: 0x0000039D
		public string SerialNo
		{
			get
			{
				return this._serialno;
			}
			set
			{
				this._serialno = value;
			}
		}

		// Token: 0x17000014 RID: 20
		// (get) Token: 0x0600002A RID: 42 RVA: 0x000021B7 File Offset: 0x000003B7
		// (set) Token: 0x06000029 RID: 41 RVA: 0x000021AE File Offset: 0x000003AE
		public int? Num
		{
			get
			{
				return this._num;
			}
			set
			{
				this._num = value;
			}
		}

		// Token: 0x0400000F RID: 15
		private Guid _id;

		// Token: 0x04000010 RID: 16
		private string _applyno;

		// Token: 0x04000011 RID: 17
		private int? _columnId;

		// Token: 0x04000012 RID: 18
		private string _columnpath;

		// Token: 0x04000013 RID: 19
		private string _serialno;

		// Token: 0x04000014 RID: 20
		private int? _num;
	}
}
