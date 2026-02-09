using System;

namespace YunEdu.Model
{
	// Token: 0x02000011 RID: 17
	[Serializable]
	public class Cms_Columns
	{
		// Token: 0x170000C2 RID: 194
		// (get) Token: 0x06000193 RID: 403 RVA: 0x00002DB1 File Offset: 0x00001DB1
		// (set) Token: 0x06000194 RID: 404 RVA: 0x00002DB9 File Offset: 0x00001DB9
		public int ColumnOrderId { get; set; }

		// Token: 0x170000C3 RID: 195
		// (get) Token: 0x06000196 RID: 406 RVA: 0x00002DCB File Offset: 0x00001DCB
		// (set) Token: 0x06000195 RID: 405 RVA: 0x00002DC2 File Offset: 0x00001DC2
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

		// Token: 0x170000C4 RID: 196
		// (get) Token: 0x06000198 RID: 408 RVA: 0x00002DDC File Offset: 0x00001DDC
		// (set) Token: 0x06000197 RID: 407 RVA: 0x00002DD3 File Offset: 0x00001DD3
		public string ColumnName
		{
			get
			{
				return this._columnname;
			}
			set
			{
				this._columnname = value;
			}
		}

		// Token: 0x170000C5 RID: 197
		// (get) Token: 0x0600019A RID: 410 RVA: 0x00002DED File Offset: 0x00001DED
		// (set) Token: 0x06000199 RID: 409 RVA: 0x00002DE4 File Offset: 0x00001DE4
		public int ParentID
		{
			get
			{
				return this._parentid;
			}
			set
			{
				this._parentid = value;
			}
		}

		// Token: 0x170000C6 RID: 198
		// (get) Token: 0x0600019C RID: 412 RVA: 0x00002DFE File Offset: 0x00001DFE
		// (set) Token: 0x0600019B RID: 411 RVA: 0x00002DF5 File Offset: 0x00001DF5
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

		// Token: 0x170000C7 RID: 199
		// (get) Token: 0x0600019E RID: 414 RVA: 0x00002E0F File Offset: 0x00001E0F
		// (set) Token: 0x0600019D RID: 413 RVA: 0x00002E06 File Offset: 0x00001E06
		public int? ColumnDepth
		{
			get
			{
				return this._columndepth;
			}
			set
			{
				this._columndepth = value;
			}
		}

		// Token: 0x170000C8 RID: 200
		// (get) Token: 0x060001A0 RID: 416 RVA: 0x00002E20 File Offset: 0x00001E20
		// (set) Token: 0x0600019F RID: 415 RVA: 0x00002E17 File Offset: 0x00001E17
		public int ColumnOrder
		{
			get
			{
				return this._columnorder;
			}
			set
			{
				this._columnorder = value;
			}
		}

		// Token: 0x170000C9 RID: 201
		// (get) Token: 0x060001A2 RID: 418 RVA: 0x00002E31 File Offset: 0x00001E31
		// (set) Token: 0x060001A1 RID: 417 RVA: 0x00002E28 File Offset: 0x00001E28
		public string ColumnIntro
		{
			get
			{
				return this._columnintro;
			}
			set
			{
				this._columnintro = value;
			}
		}

		// Token: 0x170000CA RID: 202
		// (get) Token: 0x060001A4 RID: 420 RVA: 0x00002E42 File Offset: 0x00001E42
		// (set) Token: 0x060001A3 RID: 419 RVA: 0x00002E39 File Offset: 0x00001E39
		public Guid ApplicationId
		{
			get
			{
				return this._applicationid;
			}
			set
			{
				this._applicationid = value;
			}
		}

		// Token: 0x170000CB RID: 203
		// (get) Token: 0x060001A6 RID: 422 RVA: 0x00002E53 File Offset: 0x00001E53
		// (set) Token: 0x060001A5 RID: 421 RVA: 0x00002E4A File Offset: 0x00001E4A
		public string ColumnPic
		{
			get
			{
				return this._columnpic;
			}
			set
			{
				this._columnpic = value;
			}
		}

		// Token: 0x170000CC RID: 204
		// (get) Token: 0x060001A8 RID: 424 RVA: 0x00002E64 File Offset: 0x00001E64
		// (set) Token: 0x060001A7 RID: 423 RVA: 0x00002E5B File Offset: 0x00001E5B
		public string ColumnUrl
		{
			get
			{
				return this._columnurl;
			}
			set
			{
				this._columnurl = value;
			}
		}

		// Token: 0x170000CD RID: 205
		// (get) Token: 0x060001AA RID: 426 RVA: 0x00002E75 File Offset: 0x00001E75
		// (set) Token: 0x060001A9 RID: 425 RVA: 0x00002E6C File Offset: 0x00001E6C
		public string ColumnUrlTarget
		{
			get
			{
				return this._columnurltarget;
			}
			set
			{
				this._columnurltarget = value;
			}
		}

		// Token: 0x170000CE RID: 206
		// (get) Token: 0x060001AC RID: 428 RVA: 0x00002E86 File Offset: 0x00001E86
		// (set) Token: 0x060001AB RID: 427 RVA: 0x00002E7D File Offset: 0x00001E7D
		public int? ChildNum
		{
			get
			{
				return this._childnum;
			}
			set
			{
				this._childnum = value;
			}
		}

		// Token: 0x170000CF RID: 207
		// (get) Token: 0x060001AE RID: 430 RVA: 0x00002E97 File Offset: 0x00001E97
		// (set) Token: 0x060001AD RID: 429 RVA: 0x00002E8E File Offset: 0x00001E8E
		public int? CountNum
		{
			get
			{
				return this._countnum;
			}
			set
			{
				this._countnum = value;
			}
		}

		// Token: 0x170000D0 RID: 208
		// (get) Token: 0x060001B0 RID: 432 RVA: 0x00002EA8 File Offset: 0x00001EA8
		// (set) Token: 0x060001AF RID: 431 RVA: 0x00002E9F File Offset: 0x00001E9F
		public string ColumnStyle
		{
			get
			{
				return this._columnstyle;
			}
			set
			{
				this._columnstyle = value;
			}
		}

		// Token: 0x170000D1 RID: 209
		// (get) Token: 0x060001B2 RID: 434 RVA: 0x00002EB9 File Offset: 0x00001EB9
		// (set) Token: 0x060001B1 RID: 433 RVA: 0x00002EB0 File Offset: 0x00001EB0
		public string ColumnDock
		{
			get
			{
				return this._columndock;
			}
			set
			{
				this._columndock = value;
			}
		}

		// Token: 0x170000D2 RID: 210
		// (get) Token: 0x060001B4 RID: 436 RVA: 0x00002ECA File Offset: 0x00001ECA
		// (set) Token: 0x060001B3 RID: 435 RVA: 0x00002EC1 File Offset: 0x00001EC1
		public int? ContentNum
		{
			get
			{
				return this._contentnum;
			}
			set
			{
				this._contentnum = value;
			}
		}

		// Token: 0x170000D3 RID: 211
		// (get) Token: 0x060001B6 RID: 438 RVA: 0x00002EDB File Offset: 0x00001EDB
		// (set) Token: 0x060001B5 RID: 437 RVA: 0x00002ED2 File Offset: 0x00001ED2
		public int? ListStyle
		{
			get
			{
				return this._liststyle;
			}
			set
			{
				this._liststyle = value;
			}
		}

		// Token: 0x170000D4 RID: 212
		// (get) Token: 0x060001B8 RID: 440 RVA: 0x00002EEC File Offset: 0x00001EEC
		// (set) Token: 0x060001B7 RID: 439 RVA: 0x00002EE3 File Offset: 0x00001EE3
		public int? ColumnType
		{
			get
			{
				return this._columntype;
			}
			set
			{
				this._columntype = value;
			}
		}

		// Token: 0x170000D5 RID: 213
		// (get) Token: 0x060001BA RID: 442 RVA: 0x00002EFD File Offset: 0x00001EFD
		// (set) Token: 0x060001B9 RID: 441 RVA: 0x00002EF4 File Offset: 0x00001EF4
		public int? SubColumnId
		{
			get
			{
				return this._subcolumnid;
			}
			set
			{
				this._subcolumnid = value;
			}
		}

		// Token: 0x170000D6 RID: 214
		// (get) Token: 0x060001BC RID: 444 RVA: 0x00002F0E File Offset: 0x00001F0E
		// (set) Token: 0x060001BB RID: 443 RVA: 0x00002F05 File Offset: 0x00001F05
		public bool IsRelated
		{
			get
			{
				return this._isrelated;
			}
			set
			{
				this._isrelated = value;
			}
		}

		// Token: 0x170000D7 RID: 215
		// (get) Token: 0x060001BE RID: 446 RVA: 0x00002F1F File Offset: 0x00001F1F
		// (set) Token: 0x060001BD RID: 445 RVA: 0x00002F16 File Offset: 0x00001F16
		public Guid SubAppId
		{
			get
			{
				return this._subappid;
			}
			set
			{
				this._subappid = value;
			}
		}

		// Token: 0x170000D8 RID: 216
		// (get) Token: 0x060001C0 RID: 448 RVA: 0x00002F30 File Offset: 0x00001F30
		// (set) Token: 0x060001BF RID: 447 RVA: 0x00002F27 File Offset: 0x00001F27
		public bool IsShowDatetime
		{
			get
			{
				return this._isshowdatetime;
			}
			set
			{
				this._isshowdatetime = value;
			}
		}

		// Token: 0x170000D9 RID: 217
		// (get) Token: 0x060001C2 RID: 450 RVA: 0x00002F41 File Offset: 0x00001F41
		// (set) Token: 0x060001C1 RID: 449 RVA: 0x00002F38 File Offset: 0x00001F38
		public int? ColumnSpace
		{
			get
			{
				return this._columnspace;
			}
			set
			{
				this._columnspace = value;
			}
		}

		// Token: 0x170000DA RID: 218
		// (get) Token: 0x060001C4 RID: 452 RVA: 0x00002F52 File Offset: 0x00001F52
		// (set) Token: 0x060001C3 RID: 451 RVA: 0x00002F49 File Offset: 0x00001F49
		public bool ColumnAd
		{
			get
			{
				return this._columnad;
			}
			set
			{
				this._columnad = value;
			}
		}

		// Token: 0x170000DB RID: 219
		// (get) Token: 0x060001C6 RID: 454 RVA: 0x00002F63 File Offset: 0x00001F63
		// (set) Token: 0x060001C5 RID: 453 RVA: 0x00002F5A File Offset: 0x00001F5A
		public string ColumnAdCode
		{
			get
			{
				return this._columnadcode;
			}
			set
			{
				this._columnadcode = value;
			}
		}

		// Token: 0x170000DC RID: 220
		// (get) Token: 0x060001C8 RID: 456 RVA: 0x00002F74 File Offset: 0x00001F74
		// (set) Token: 0x060001C7 RID: 455 RVA: 0x00002F6B File Offset: 0x00001F6B
		public int? ColumnAdLoc
		{
			get
			{
				return this._columnadloc;
			}
			set
			{
				this._columnadloc = value;
			}
		}

		// Token: 0x170000DD RID: 221
		// (get) Token: 0x060001CA RID: 458 RVA: 0x00002F85 File Offset: 0x00001F85
		// (set) Token: 0x060001C9 RID: 457 RVA: 0x00002F7C File Offset: 0x00001F7C
		public DateTime? ColumnUpdateTime
		{
			get
			{
				return this._columnupdatetime;
			}
			set
			{
				this._columnupdatetime = value;
			}
		}

		// Token: 0x040000C2 RID: 194
		private int _columnid;

		// Token: 0x040000C3 RID: 195
		private string _columnname;

		// Token: 0x040000C4 RID: 196
		private int _parentid;

		// Token: 0x040000C5 RID: 197
		private string _columnpath;

		// Token: 0x040000C6 RID: 198
		private int? _columndepth;

		// Token: 0x040000C7 RID: 199
		private int _columnorder;

		// Token: 0x040000C8 RID: 200
		private string _columnintro;

		// Token: 0x040000C9 RID: 201
		private Guid _applicationid;

		// Token: 0x040000CA RID: 202
		private string _columnpic;

		// Token: 0x040000CB RID: 203
		private string _columnurl;

		// Token: 0x040000CC RID: 204
		private string _columnurltarget;

		// Token: 0x040000CD RID: 205
		private int? _childnum;

		// Token: 0x040000CE RID: 206
		private int? _countnum;

		// Token: 0x040000CF RID: 207
		private string _columnstyle;

		// Token: 0x040000D0 RID: 208
		private string _columndock;

		// Token: 0x040000D1 RID: 209
		private int? _contentnum;

		// Token: 0x040000D2 RID: 210
		private int? _liststyle;

		// Token: 0x040000D3 RID: 211
		private int? _columntype;

		// Token: 0x040000D4 RID: 212
		private int? _subcolumnid;

		// Token: 0x040000D5 RID: 213
		private bool _isrelated;

		// Token: 0x040000D6 RID: 214
		private Guid _subappid;

		// Token: 0x040000D7 RID: 215
		private bool _isshowdatetime;

		// Token: 0x040000D8 RID: 216
		private int? _columnspace;

		// Token: 0x040000D9 RID: 217
		private bool _columnad;

		// Token: 0x040000DA RID: 218
		private string _columnadcode;

		// Token: 0x040000DB RID: 219
		private int? _columnadloc;

		// Token: 0x040000DC RID: 220
		private DateTime? _columnupdatetime = new DateTime?(DateTime.Now);
	}
}
