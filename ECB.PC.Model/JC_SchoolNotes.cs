using System;

namespace ECB.PC.Model
{
	// Token: 0x02000048 RID: 72
	[Serializable]
	public class JC_SchoolNotes
	{
		// Token: 0x170002AB RID: 683
		// (get) Token: 0x0600059D RID: 1437 RVA: 0x00007F6C File Offset: 0x0000616C
		// (set) Token: 0x0600059C RID: 1436 RVA: 0x00007F60 File Offset: 0x00006160
		public Guid ID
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

		// Token: 0x170002AC RID: 684
		// (get) Token: 0x0600059F RID: 1439 RVA: 0x00007F90 File Offset: 0x00006190
		// (set) Token: 0x0600059E RID: 1438 RVA: 0x00007F84 File Offset: 0x00006184
		public int? SchoolColumnID
		{
			get
			{
				return this._schoolcolumnid;
			}
			set
			{
				this._schoolcolumnid = value;
			}
		}

		// Token: 0x170002AD RID: 685
		// (get) Token: 0x060005A1 RID: 1441 RVA: 0x00007FB4 File Offset: 0x000061B4
		// (set) Token: 0x060005A0 RID: 1440 RVA: 0x00007FA8 File Offset: 0x000061A8
		public string SchoolColumnPath
		{
			get
			{
				return this._schoolcolumnpath;
			}
			set
			{
				this._schoolcolumnpath = value;
			}
		}

		// Token: 0x170002AE RID: 686
		// (get) Token: 0x060005A3 RID: 1443 RVA: 0x00007FD8 File Offset: 0x000061D8
		// (set) Token: 0x060005A2 RID: 1442 RVA: 0x00007FCC File Offset: 0x000061CC
		public string NoteTitle
		{
			get
			{
				return this._notetitle;
			}
			set
			{
				this._notetitle = value;
			}
		}

		// Token: 0x170002AF RID: 687
		// (get) Token: 0x060005A5 RID: 1445 RVA: 0x00007FFC File Offset: 0x000061FC
		// (set) Token: 0x060005A4 RID: 1444 RVA: 0x00007FF0 File Offset: 0x000061F0
		public string NoteContent
		{
			get
			{
				return this._notecontent;
			}
			set
			{
				this._notecontent = value;
			}
		}

		// Token: 0x170002B0 RID: 688
		// (get) Token: 0x060005A7 RID: 1447 RVA: 0x00008020 File Offset: 0x00006220
		// (set) Token: 0x060005A6 RID: 1446 RVA: 0x00008014 File Offset: 0x00006214
		public DateTime? NoteDate
		{
			get
			{
				return this._notedate;
			}
			set
			{
				this._notedate = value;
			}
		}

		// Token: 0x170002B1 RID: 689
		// (get) Token: 0x060005A9 RID: 1449 RVA: 0x00008044 File Offset: 0x00006244
		// (set) Token: 0x060005A8 RID: 1448 RVA: 0x00008038 File Offset: 0x00006238
		public Guid UserID
		{
			get
			{
				return this._userid;
			}
			set
			{
				this._userid = value;
			}
		}

		// Token: 0x170002B2 RID: 690
		// (get) Token: 0x060005AB RID: 1451 RVA: 0x00008068 File Offset: 0x00006268
		// (set) Token: 0x060005AA RID: 1450 RVA: 0x0000805C File Offset: 0x0000625C
		public int? NoteType
		{
			get
			{
				return this._notetype;
			}
			set
			{
				this._notetype = value;
			}
		}

		// Token: 0x170002B3 RID: 691
		// (get) Token: 0x060005AD RID: 1453 RVA: 0x0000808C File Offset: 0x0000628C
		// (set) Token: 0x060005AC RID: 1452 RVA: 0x00008080 File Offset: 0x00006280
		public bool IsRemind
		{
			get
			{
				return this._isremind;
			}
			set
			{
				this._isremind = value;
			}
		}

		// Token: 0x170002B4 RID: 692
		// (get) Token: 0x060005AF RID: 1455 RVA: 0x000080B0 File Offset: 0x000062B0
		// (set) Token: 0x060005AE RID: 1454 RVA: 0x000080A4 File Offset: 0x000062A4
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

		// Token: 0x170002B5 RID: 693
		// (get) Token: 0x060005B1 RID: 1457 RVA: 0x000080D4 File Offset: 0x000062D4
		// (set) Token: 0x060005B0 RID: 1456 RVA: 0x000080C8 File Offset: 0x000062C8
		public int? SendType
		{
			get
			{
				return this._sendtype;
			}
			set
			{
				this._sendtype = value;
			}
		}

		// Token: 0x170002B6 RID: 694
		// (get) Token: 0x060005B3 RID: 1459 RVA: 0x000080F8 File Offset: 0x000062F8
		// (set) Token: 0x060005B2 RID: 1458 RVA: 0x000080EC File Offset: 0x000062EC
		public string SchoolYear
		{
			get
			{
				return this._schoolyear;
			}
			set
			{
				this._schoolyear = value;
			}
		}

		// Token: 0x170002B7 RID: 695
		// (get) Token: 0x060005B5 RID: 1461 RVA: 0x0000811C File Offset: 0x0000631C
		// (set) Token: 0x060005B4 RID: 1460 RVA: 0x00008110 File Offset: 0x00006310
		public Guid TermID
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

		// Token: 0x170002B8 RID: 696
		// (get) Token: 0x060005B7 RID: 1463 RVA: 0x00008140 File Offset: 0x00006340
		// (set) Token: 0x060005B6 RID: 1462 RVA: 0x00008134 File Offset: 0x00006334
		public string Attachment
		{
			get
			{
				return this._attachment;
			}
			set
			{
				this._attachment = value;
			}
		}

		// Token: 0x170002B9 RID: 697
		// (get) Token: 0x060005B9 RID: 1465 RVA: 0x00008164 File Offset: 0x00006364
		// (set) Token: 0x060005B8 RID: 1464 RVA: 0x00008158 File Offset: 0x00006358
		public string SendArea
		{
			get
			{
				return this._sendarea;
			}
			set
			{
				this._sendarea = value;
			}
		}

		// Token: 0x170002BA RID: 698
		// (get) Token: 0x060005BB RID: 1467 RVA: 0x00008188 File Offset: 0x00006388
		// (set) Token: 0x060005BA RID: 1466 RVA: 0x0000817C File Offset: 0x0000637C
		public string Creator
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

		// Token: 0x170002BB RID: 699
		// (get) Token: 0x060005BD RID: 1469 RVA: 0x000081AC File Offset: 0x000063AC
		// (set) Token: 0x060005BC RID: 1468 RVA: 0x000081A0 File Offset: 0x000063A0
		public string Ids
		{
			get
			{
				return this._ids;
			}
			set
			{
				this._ids = value;
			}
		}

		// Token: 0x040002B6 RID: 694
		private Guid _id;

		// Token: 0x040002B7 RID: 695
		private int? _schoolcolumnid;

		// Token: 0x040002B8 RID: 696
		private string _schoolcolumnpath;

		// Token: 0x040002B9 RID: 697
		private string _notetitle;

		// Token: 0x040002BA RID: 698
		private string _notecontent;

		// Token: 0x040002BB RID: 699
		private DateTime? _notedate;

		// Token: 0x040002BC RID: 700
		private Guid _userid;

		// Token: 0x040002BD RID: 701
		private int? _notetype;

		// Token: 0x040002BE RID: 702
		private bool _isremind;

		// Token: 0x040002BF RID: 703
		private bool _isenabled;

		// Token: 0x040002C0 RID: 704
		private int? _sendtype;

		// Token: 0x040002C1 RID: 705
		private string _schoolyear;

		// Token: 0x040002C2 RID: 706
		private Guid _termid;

		// Token: 0x040002C3 RID: 707
		private string _attachment;

		// Token: 0x040002C4 RID: 708
		private string _sendarea;

		// Token: 0x040002C5 RID: 709
		private string _creator;

		// Token: 0x040002C6 RID: 710
		private string _ids;
	}
}
