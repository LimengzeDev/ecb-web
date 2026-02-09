using System;

namespace YunEdu.Model
{
	// Token: 0x02000035 RID: 53
	[Serializable]
	public class JC_StationSMS_Info
	{
		// Token: 0x170002AD RID: 685
		// (get) Token: 0x0600058E RID: 1422 RVA: 0x00004F75 File Offset: 0x00003F75
		// (set) Token: 0x0600058D RID: 1421 RVA: 0x00004F6C File Offset: 0x00003F6C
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

		// Token: 0x170002AE RID: 686
		// (get) Token: 0x06000590 RID: 1424 RVA: 0x00004F86 File Offset: 0x00003F86
		// (set) Token: 0x0600058F RID: 1423 RVA: 0x00004F7D File Offset: 0x00003F7D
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

		// Token: 0x170002AF RID: 687
		// (get) Token: 0x06000592 RID: 1426 RVA: 0x00004F97 File Offset: 0x00003F97
		// (set) Token: 0x06000591 RID: 1425 RVA: 0x00004F8E File Offset: 0x00003F8E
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

		// Token: 0x170002B0 RID: 688
		// (get) Token: 0x06000594 RID: 1428 RVA: 0x00004FA8 File Offset: 0x00003FA8
		// (set) Token: 0x06000593 RID: 1427 RVA: 0x00004F9F File Offset: 0x00003F9F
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

		// Token: 0x170002B1 RID: 689
		// (get) Token: 0x06000596 RID: 1430 RVA: 0x00004FB9 File Offset: 0x00003FB9
		// (set) Token: 0x06000595 RID: 1429 RVA: 0x00004FB0 File Offset: 0x00003FB0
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

		// Token: 0x170002B2 RID: 690
		// (get) Token: 0x06000598 RID: 1432 RVA: 0x00004FCA File Offset: 0x00003FCA
		// (set) Token: 0x06000597 RID: 1431 RVA: 0x00004FC1 File Offset: 0x00003FC1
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

		// Token: 0x170002B3 RID: 691
		// (get) Token: 0x0600059A RID: 1434 RVA: 0x00004FDB File Offset: 0x00003FDB
		// (set) Token: 0x06000599 RID: 1433 RVA: 0x00004FD2 File Offset: 0x00003FD2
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

		// Token: 0x170002B4 RID: 692
		// (get) Token: 0x0600059C RID: 1436 RVA: 0x00004FEC File Offset: 0x00003FEC
		// (set) Token: 0x0600059B RID: 1435 RVA: 0x00004FE3 File Offset: 0x00003FE3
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

		// Token: 0x040002BD RID: 701
		private Guid _id;

		// Token: 0x040002BE RID: 702
		private int? _schoolcolumnid;

		// Token: 0x040002BF RID: 703
		private string _schoolcolumnpath;

		// Token: 0x040002C0 RID: 704
		private string _notetitle;

		// Token: 0x040002C1 RID: 705
		private string _notecontent;

		// Token: 0x040002C2 RID: 706
		private DateTime? _notedate;

		// Token: 0x040002C3 RID: 707
		private Guid _userid;

		// Token: 0x040002C4 RID: 708
		private bool _isenabled;

		// Token: 0x040002C5 RID: 709
		public int? SmsType;
	}
}
