using System;

namespace WPSL.Model
{
	// Token: 0x02000015 RID: 21
	[Serializable]
	public class wpsl_purchase_records
	{
		// Token: 0x170000A7 RID: 167
		// (get) Token: 0x06000162 RID: 354 RVA: 0x00002C20 File Offset: 0x00000E20
		// (set) Token: 0x06000161 RID: 353 RVA: 0x00002C17 File Offset: 0x00000E17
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

		// Token: 0x170000A8 RID: 168
		// (get) Token: 0x06000164 RID: 356 RVA: 0x00002C31 File Offset: 0x00000E31
		// (set) Token: 0x06000163 RID: 355 RVA: 0x00002C28 File Offset: 0x00000E28
		public string PurchaseNo
		{
			get
			{
				return this._purchaseno;
			}
			set
			{
				this._purchaseno = value;
			}
		}

		// Token: 0x170000A9 RID: 169
		// (get) Token: 0x06000166 RID: 358 RVA: 0x00002C42 File Offset: 0x00000E42
		// (set) Token: 0x06000165 RID: 357 RVA: 0x00002C39 File Offset: 0x00000E39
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

		// Token: 0x170000AA RID: 170
		// (get) Token: 0x06000168 RID: 360 RVA: 0x00002C53 File Offset: 0x00000E53
		// (set) Token: 0x06000167 RID: 359 RVA: 0x00002C4A File Offset: 0x00000E4A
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

		// Token: 0x170000AB RID: 171
		// (get) Token: 0x0600016A RID: 362 RVA: 0x00002C64 File Offset: 0x00000E64
		// (set) Token: 0x06000169 RID: 361 RVA: 0x00002C5B File Offset: 0x00000E5B
		public Guid FlowId
		{
			get
			{
				return this._flowid;
			}
			set
			{
				this._flowid = value;
			}
		}

		// Token: 0x170000AC RID: 172
		// (get) Token: 0x0600016C RID: 364 RVA: 0x00002C75 File Offset: 0x00000E75
		// (set) Token: 0x0600016B RID: 363 RVA: 0x00002C6C File Offset: 0x00000E6C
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

		// Token: 0x170000AD RID: 173
		// (get) Token: 0x0600016E RID: 366 RVA: 0x00002C86 File Offset: 0x00000E86
		// (set) Token: 0x0600016D RID: 365 RVA: 0x00002C7D File Offset: 0x00000E7D
		public string StatusCode
		{
			get
			{
				return this._statuscode;
			}
			set
			{
				this._statuscode = value;
			}
		}

		// Token: 0x170000AE RID: 174
		// (get) Token: 0x06000170 RID: 368 RVA: 0x00002C97 File Offset: 0x00000E97
		// (set) Token: 0x0600016F RID: 367 RVA: 0x00002C8E File Offset: 0x00000E8E
		public Guid Modifier
		{
			get
			{
				return this._modifier;
			}
			set
			{
				this._modifier = value;
			}
		}

		// Token: 0x170000AF RID: 175
		// (get) Token: 0x06000172 RID: 370 RVA: 0x00002CA8 File Offset: 0x00000EA8
		// (set) Token: 0x06000171 RID: 369 RVA: 0x00002C9F File Offset: 0x00000E9F
		public DateTime? ModifTime
		{
			get
			{
				return this._modiftime;
			}
			set
			{
				this._modiftime = value;
			}
		}

		// Token: 0x170000B0 RID: 176
		// (get) Token: 0x06000174 RID: 372 RVA: 0x00002CB9 File Offset: 0x00000EB9
		// (set) Token: 0x06000173 RID: 371 RVA: 0x00002CB0 File Offset: 0x00000EB0
		public Guid CheckId
		{
			get
			{
				return this._checkId;
			}
			set
			{
				this._checkId = value;
			}
		}

		// Token: 0x040000A8 RID: 168
		private Guid _id;

		// Token: 0x040000A9 RID: 169
		private string _purchaseno;

		// Token: 0x040000AA RID: 170
		private int _columnid;

		// Token: 0x040000AB RID: 171
		private string _columnpath;

		// Token: 0x040000AC RID: 172
		private Guid _flowid;

		// Token: 0x040000AD RID: 173
		private string _flowcode;

		// Token: 0x040000AE RID: 174
		private string _statuscode;

		// Token: 0x040000AF RID: 175
		private Guid _modifier;

		// Token: 0x040000B0 RID: 176
		private DateTime? _modiftime;

		// Token: 0x040000B1 RID: 177
		private Guid _checkId;
	}
}
