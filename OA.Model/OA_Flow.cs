using System;

namespace OA.Model
{
	// Token: 0x02000015 RID: 21
	[Serializable]
	public class OA_Flow
	{
		// Token: 0x170000C9 RID: 201
		// (get) Token: 0x060001A6 RID: 422 RVA: 0x00002E78 File Offset: 0x00001078
		// (set) Token: 0x060001A5 RID: 421 RVA: 0x00002E6F File Offset: 0x0000106F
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

		// Token: 0x170000CA RID: 202
		// (get) Token: 0x060001A8 RID: 424 RVA: 0x00002E89 File Offset: 0x00001089
		// (set) Token: 0x060001A7 RID: 423 RVA: 0x00002E80 File Offset: 0x00001080
		public string CategoryId
		{
			get
			{
				return this._categoryid;
			}
			set
			{
				this._categoryid = value;
			}
		}

		// Token: 0x170000CB RID: 203
		// (get) Token: 0x060001AA RID: 426 RVA: 0x00002E9A File Offset: 0x0000109A
		// (set) Token: 0x060001A9 RID: 425 RVA: 0x00002E91 File Offset: 0x00001091
		public string FlowName
		{
			get
			{
				return this._flowname;
			}
			set
			{
				this._flowname = value;
			}
		}

		// Token: 0x170000CC RID: 204
		// (get) Token: 0x060001AC RID: 428 RVA: 0x00002EAB File Offset: 0x000010AB
		// (set) Token: 0x060001AB RID: 427 RVA: 0x00002EA2 File Offset: 0x000010A2
		public string FlowDescription
		{
			get
			{
				return this._flowdescription;
			}
			set
			{
				this._flowdescription = value;
			}
		}

		// Token: 0x170000CD RID: 205
		// (get) Token: 0x060001AE RID: 430 RVA: 0x00002EBC File Offset: 0x000010BC
		// (set) Token: 0x060001AD RID: 429 RVA: 0x00002EB3 File Offset: 0x000010B3
		public string FormDesign
		{
			get
			{
				return this._formdesign;
			}
			set
			{
				this._formdesign = value;
			}
		}

		// Token: 0x170000CE RID: 206
		// (get) Token: 0x060001B0 RID: 432 RVA: 0x00002ECD File Offset: 0x000010CD
		// (set) Token: 0x060001AF RID: 431 RVA: 0x00002EC4 File Offset: 0x000010C4
		public int? Mode
		{
			get
			{
				return this._mode;
			}
			set
			{
				this._mode = value;
			}
		}

		// Token: 0x170000CF RID: 207
		// (get) Token: 0x060001B2 RID: 434 RVA: 0x00002EDE File Offset: 0x000010DE
		// (set) Token: 0x060001B1 RID: 433 RVA: 0x00002ED5 File Offset: 0x000010D5
		public string Range
		{
			get
			{
				return this._range;
			}
			set
			{
				this._range = value;
			}
		}

		// Token: 0x170000D0 RID: 208
		// (get) Token: 0x060001B4 RID: 436 RVA: 0x00002EEF File Offset: 0x000010EF
		// (set) Token: 0x060001B3 RID: 435 RVA: 0x00002EE6 File Offset: 0x000010E6
		public Guid NumruleId
		{
			get
			{
				return this._numruleid;
			}
			set
			{
				this._numruleid = value;
			}
		}

		// Token: 0x170000D1 RID: 209
		// (get) Token: 0x060001B5 RID: 437 RVA: 0x00002EF7 File Offset: 0x000010F7
		// (set) Token: 0x060001B6 RID: 438 RVA: 0x00002EFF File Offset: 0x000010FF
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

		// Token: 0x170000D2 RID: 210
		// (get) Token: 0x060001B7 RID: 439 RVA: 0x00002F08 File Offset: 0x00001108
		// (set) Token: 0x060001B8 RID: 440 RVA: 0x00002F10 File Offset: 0x00001110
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

		// Token: 0x170000D3 RID: 211
		// (get) Token: 0x060001B9 RID: 441 RVA: 0x00002F19 File Offset: 0x00001119
		// (set) Token: 0x060001BA RID: 442 RVA: 0x00002F21 File Offset: 0x00001121
		public Guid LastEditor
		{
			get
			{
				return this._lastEditor;
			}
			set
			{
				this._lastEditor = value;
			}
		}

		// Token: 0x170000D4 RID: 212
		// (get) Token: 0x060001BB RID: 443 RVA: 0x00002F2A File Offset: 0x0000112A
		// (set) Token: 0x060001BC RID: 444 RVA: 0x00002F32 File Offset: 0x00001132
		public DateTime LastEditTime
		{
			get
			{
				return this._lastEditTime;
			}
			set
			{
				this._lastEditTime = value;
			}
		}

		// Token: 0x040000C9 RID: 201
		private Guid _id;

		// Token: 0x040000CA RID: 202
		private string _categoryid;

		// Token: 0x040000CB RID: 203
		private string _flowname;

		// Token: 0x040000CC RID: 204
		private string _flowdescription;

		// Token: 0x040000CD RID: 205
		private string _formdesign;

		// Token: 0x040000CE RID: 206
		private int? _mode;

		// Token: 0x040000CF RID: 207
		private string _range;

		// Token: 0x040000D0 RID: 208
		private Guid _numruleid;

		// Token: 0x040000D1 RID: 209
		private int _columnId;

		// Token: 0x040000D2 RID: 210
		private string _columnPath;

		// Token: 0x040000D3 RID: 211
		private Guid _lastEditor;

		// Token: 0x040000D4 RID: 212
		private DateTime _lastEditTime;
	}
}
