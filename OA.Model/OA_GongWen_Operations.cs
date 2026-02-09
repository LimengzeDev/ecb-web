using System;

namespace OA.Model
{
	// Token: 0x0200001F RID: 31
	[Serializable]
	public class OA_GongWen_Operations
	{
		// Token: 0x17000129 RID: 297
		// (get) Token: 0x06000270 RID: 624 RVA: 0x00003528 File Offset: 0x00001728
		// (set) Token: 0x0600026F RID: 623 RVA: 0x0000351F File Offset: 0x0000171F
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

		// Token: 0x1700012A RID: 298
		// (get) Token: 0x06000272 RID: 626 RVA: 0x00003539 File Offset: 0x00001739
		// (set) Token: 0x06000271 RID: 625 RVA: 0x00003530 File Offset: 0x00001730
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

		// Token: 0x1700012B RID: 299
		// (get) Token: 0x06000274 RID: 628 RVA: 0x0000354A File Offset: 0x0000174A
		// (set) Token: 0x06000273 RID: 627 RVA: 0x00003541 File Offset: 0x00001741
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

		// Token: 0x1700012C RID: 300
		// (get) Token: 0x06000276 RID: 630 RVA: 0x0000355B File Offset: 0x0000175B
		// (set) Token: 0x06000275 RID: 629 RVA: 0x00003552 File Offset: 0x00001752
		public Guid GongWenId
		{
			get
			{
				return this._gongwenid;
			}
			set
			{
				this._gongwenid = value;
			}
		}

		// Token: 0x1700012D RID: 301
		// (get) Token: 0x06000278 RID: 632 RVA: 0x0000356C File Offset: 0x0000176C
		// (set) Token: 0x06000277 RID: 631 RVA: 0x00003563 File Offset: 0x00001763
		public string KeyId
		{
			get
			{
				return this._keyid;
			}
			set
			{
				this._keyid = value;
			}
		}

		// Token: 0x1700012E RID: 302
		// (get) Token: 0x0600027A RID: 634 RVA: 0x0000357D File Offset: 0x0000177D
		// (set) Token: 0x06000279 RID: 633 RVA: 0x00003574 File Offset: 0x00001774
		public string OperationCode
		{
			get
			{
				return this._operationcode;
			}
			set
			{
				this._operationcode = value;
			}
		}

		// Token: 0x1700012F RID: 303
		// (get) Token: 0x0600027C RID: 636 RVA: 0x0000358E File Offset: 0x0000178E
		// (set) Token: 0x0600027B RID: 635 RVA: 0x00003585 File Offset: 0x00001785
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

		// Token: 0x17000130 RID: 304
		// (get) Token: 0x0600027E RID: 638 RVA: 0x0000359F File Offset: 0x0000179F
		// (set) Token: 0x0600027D RID: 637 RVA: 0x00003596 File Offset: 0x00001796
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

		// Token: 0x17000131 RID: 305
		// (get) Token: 0x06000280 RID: 640 RVA: 0x000035B0 File Offset: 0x000017B0
		// (set) Token: 0x0600027F RID: 639 RVA: 0x000035A7 File Offset: 0x000017A7
		public bool Issued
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

		// Token: 0x04000129 RID: 297
		private Guid _id;

		// Token: 0x0400012A RID: 298
		private int _columnid;

		// Token: 0x0400012B RID: 299
		private string _columnpath;

		// Token: 0x0400012C RID: 300
		private Guid _gongwenid;

		// Token: 0x0400012D RID: 301
		private string _keyid;

		// Token: 0x0400012E RID: 302
		private string _operationcode;

		// Token: 0x0400012F RID: 303
		private DateTime _createtime;

		// Token: 0x04000130 RID: 304
		private Guid _creator;

		// Token: 0x04000131 RID: 305
		private bool _issued;
	}
}
