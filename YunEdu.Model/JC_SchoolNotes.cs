using System;

namespace YunEdu.Model
{
	// Token: 0x02000033 RID: 51
	[Serializable]
	public class JC_SchoolNotes
	{
		// Token: 0x17000296 RID: 662
		// (get) Token: 0x0600055D RID: 1373 RVA: 0x00004DD5 File Offset: 0x00003DD5
		// (set) Token: 0x0600055E RID: 1374 RVA: 0x00004DDD File Offset: 0x00003DDD
		public int SendType { get; set; }

		// Token: 0x17000297 RID: 663
		// (get) Token: 0x06000560 RID: 1376 RVA: 0x00004DEF File Offset: 0x00003DEF
		// (set) Token: 0x0600055F RID: 1375 RVA: 0x00004DE6 File Offset: 0x00003DE6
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

		// Token: 0x17000298 RID: 664
		// (get) Token: 0x06000562 RID: 1378 RVA: 0x00004E00 File Offset: 0x00003E00
		// (set) Token: 0x06000561 RID: 1377 RVA: 0x00004DF7 File Offset: 0x00003DF7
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

		// Token: 0x17000299 RID: 665
		// (get) Token: 0x06000564 RID: 1380 RVA: 0x00004E11 File Offset: 0x00003E11
		// (set) Token: 0x06000563 RID: 1379 RVA: 0x00004E08 File Offset: 0x00003E08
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

		// Token: 0x1700029A RID: 666
		// (get) Token: 0x06000566 RID: 1382 RVA: 0x00004E22 File Offset: 0x00003E22
		// (set) Token: 0x06000565 RID: 1381 RVA: 0x00004E19 File Offset: 0x00003E19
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

		// Token: 0x1700029B RID: 667
		// (get) Token: 0x06000568 RID: 1384 RVA: 0x00004E33 File Offset: 0x00003E33
		// (set) Token: 0x06000567 RID: 1383 RVA: 0x00004E2A File Offset: 0x00003E2A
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

		// Token: 0x1700029C RID: 668
		// (get) Token: 0x0600056A RID: 1386 RVA: 0x00004E44 File Offset: 0x00003E44
		// (set) Token: 0x06000569 RID: 1385 RVA: 0x00004E3B File Offset: 0x00003E3B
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

		// Token: 0x1700029D RID: 669
		// (get) Token: 0x0600056C RID: 1388 RVA: 0x00004E55 File Offset: 0x00003E55
		// (set) Token: 0x0600056B RID: 1387 RVA: 0x00004E4C File Offset: 0x00003E4C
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

		// Token: 0x1700029E RID: 670
		// (get) Token: 0x0600056E RID: 1390 RVA: 0x00004E66 File Offset: 0x00003E66
		// (set) Token: 0x0600056D RID: 1389 RVA: 0x00004E5D File Offset: 0x00003E5D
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

		// Token: 0x1700029F RID: 671
		// (get) Token: 0x06000570 RID: 1392 RVA: 0x00004E77 File Offset: 0x00003E77
		// (set) Token: 0x0600056F RID: 1391 RVA: 0x00004E6E File Offset: 0x00003E6E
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

		// Token: 0x170002A0 RID: 672
		// (get) Token: 0x06000572 RID: 1394 RVA: 0x00004E88 File Offset: 0x00003E88
		// (set) Token: 0x06000571 RID: 1393 RVA: 0x00004E7F File Offset: 0x00003E7F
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

		// Token: 0x040002A0 RID: 672
		private Guid _id;

		// Token: 0x040002A1 RID: 673
		private int? _schoolcolumnid;

		// Token: 0x040002A2 RID: 674
		private string _schoolcolumnpath;

		// Token: 0x040002A3 RID: 675
		private string _notetitle;

		// Token: 0x040002A4 RID: 676
		private string _notecontent;

		// Token: 0x040002A5 RID: 677
		private DateTime? _notedate;

		// Token: 0x040002A6 RID: 678
		private Guid _userid;

		// Token: 0x040002A7 RID: 679
		private int? _notetype;

		// Token: 0x040002A8 RID: 680
		private bool _isremind;

		// Token: 0x040002A9 RID: 681
		private bool _isenabled;

		// Token: 0x040002AA RID: 682
		public string SchoolYear;

		// Token: 0x040002AB RID: 683
		public Guid TermID;

		// Token: 0x040002AC RID: 684
		public string Attachment;

		// Token: 0x040002AD RID: 685
		public string SendArea;

		// Token: 0x040002AE RID: 686
		public string Creator;

		// Token: 0x040002AF RID: 687
		public string Ids;
	}
}
