using System;

namespace YunEdu.Model
{
	// Token: 0x02000019 RID: 25
	[Serializable]
	public class JC_ClassNotes
	{
		// Token: 0x1700014F RID: 335
		// (get) Token: 0x060002B6 RID: 694 RVA: 0x00003757 File Offset: 0x00002757
		// (set) Token: 0x060002B5 RID: 693 RVA: 0x0000374E File Offset: 0x0000274E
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

		// Token: 0x17000150 RID: 336
		// (get) Token: 0x060002B8 RID: 696 RVA: 0x00003768 File Offset: 0x00002768
		// (set) Token: 0x060002B7 RID: 695 RVA: 0x0000375F File Offset: 0x0000275F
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

		// Token: 0x17000151 RID: 337
		// (get) Token: 0x060002BA RID: 698 RVA: 0x00003779 File Offset: 0x00002779
		// (set) Token: 0x060002B9 RID: 697 RVA: 0x00003770 File Offset: 0x00002770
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

		// Token: 0x17000152 RID: 338
		// (get) Token: 0x060002BC RID: 700 RVA: 0x0000378A File Offset: 0x0000278A
		// (set) Token: 0x060002BB RID: 699 RVA: 0x00003781 File Offset: 0x00002781
		public Guid GradeID
		{
			get
			{
				return this._gradeid;
			}
			set
			{
				this._gradeid = value;
			}
		}

		// Token: 0x17000153 RID: 339
		// (get) Token: 0x060002BE RID: 702 RVA: 0x0000379B File Offset: 0x0000279B
		// (set) Token: 0x060002BD RID: 701 RVA: 0x00003792 File Offset: 0x00002792
		public Guid ClassID
		{
			get
			{
				return this._classid;
			}
			set
			{
				this._classid = value;
			}
		}

		// Token: 0x17000154 RID: 340
		// (get) Token: 0x060002C0 RID: 704 RVA: 0x000037AC File Offset: 0x000027AC
		// (set) Token: 0x060002BF RID: 703 RVA: 0x000037A3 File Offset: 0x000027A3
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

		// Token: 0x17000155 RID: 341
		// (get) Token: 0x060002C2 RID: 706 RVA: 0x000037BD File Offset: 0x000027BD
		// (set) Token: 0x060002C1 RID: 705 RVA: 0x000037B4 File Offset: 0x000027B4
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

		// Token: 0x17000156 RID: 342
		// (get) Token: 0x060002C4 RID: 708 RVA: 0x000037CE File Offset: 0x000027CE
		// (set) Token: 0x060002C3 RID: 707 RVA: 0x000037C5 File Offset: 0x000027C5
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

		// Token: 0x17000157 RID: 343
		// (get) Token: 0x060002C6 RID: 710 RVA: 0x000037DF File Offset: 0x000027DF
		// (set) Token: 0x060002C5 RID: 709 RVA: 0x000037D6 File Offset: 0x000027D6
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

		// Token: 0x17000158 RID: 344
		// (get) Token: 0x060002C8 RID: 712 RVA: 0x000037F0 File Offset: 0x000027F0
		// (set) Token: 0x060002C7 RID: 711 RVA: 0x000037E7 File Offset: 0x000027E7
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

		// Token: 0x17000159 RID: 345
		// (get) Token: 0x060002CA RID: 714 RVA: 0x00003801 File Offset: 0x00002801
		// (set) Token: 0x060002C9 RID: 713 RVA: 0x000037F8 File Offset: 0x000027F8
		public bool IsNoteTeacher
		{
			get
			{
				return this._isnoteteacher;
			}
			set
			{
				this._isnoteteacher = value;
			}
		}

		// Token: 0x1700015A RID: 346
		// (get) Token: 0x060002CC RID: 716 RVA: 0x00003812 File Offset: 0x00002812
		// (set) Token: 0x060002CB RID: 715 RVA: 0x00003809 File Offset: 0x00002809
		public bool IsSmsNote
		{
			get
			{
				return this._issmsnote;
			}
			set
			{
				this._issmsnote = value;
			}
		}

		// Token: 0x1700015B RID: 347
		// (get) Token: 0x060002CE RID: 718 RVA: 0x00003823 File Offset: 0x00002823
		// (set) Token: 0x060002CD RID: 717 RVA: 0x0000381A File Offset: 0x0000281A
		public bool IsInnerNote
		{
			get
			{
				return this._isinnernote;
			}
			set
			{
				this._isinnernote = value;
			}
		}

		// Token: 0x04000150 RID: 336
		private Guid _id;

		// Token: 0x04000151 RID: 337
		private int? _schoolcolumnid;

		// Token: 0x04000152 RID: 338
		private string _schoolcolumnpath;

		// Token: 0x04000153 RID: 339
		private Guid _gradeid;

		// Token: 0x04000154 RID: 340
		private Guid _classid;

		// Token: 0x04000155 RID: 341
		private Guid _termid;

		// Token: 0x04000156 RID: 342
		private string _notetitle;

		// Token: 0x04000157 RID: 343
		private string _notecontent;

		// Token: 0x04000158 RID: 344
		private DateTime? _notedate;

		// Token: 0x04000159 RID: 345
		private Guid _userid;

		// Token: 0x0400015A RID: 346
		private bool _isnoteteacher;

		// Token: 0x0400015B RID: 347
		private bool _issmsnote;

		// Token: 0x0400015C RID: 348
		private bool _isinnernote;

		// Token: 0x0400015D RID: 349
		public string SchoolYear;
	}
}
