using System;

namespace ECB.PC.Model
{
	// Token: 0x02000024 RID: 36
	[Serializable]
	public class ecb_Praise
	{
		// Token: 0x17000158 RID: 344
		// (get) Token: 0x060002D3 RID: 723 RVA: 0x00004FE4 File Offset: 0x000031E4
		// (set) Token: 0x060002D2 RID: 722 RVA: 0x00004FD8 File Offset: 0x000031D8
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

		// Token: 0x17000159 RID: 345
		// (get) Token: 0x060002D5 RID: 725 RVA: 0x00005008 File Offset: 0x00003208
		// (set) Token: 0x060002D4 RID: 724 RVA: 0x00004FFC File Offset: 0x000031FC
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

		// Token: 0x1700015A RID: 346
		// (get) Token: 0x060002D7 RID: 727 RVA: 0x0000502C File Offset: 0x0000322C
		// (set) Token: 0x060002D6 RID: 726 RVA: 0x00005020 File Offset: 0x00003220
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

		// Token: 0x1700015B RID: 347
		// (get) Token: 0x060002D9 RID: 729 RVA: 0x00005050 File Offset: 0x00003250
		// (set) Token: 0x060002D8 RID: 728 RVA: 0x00005044 File Offset: 0x00003244
		public Guid TypeId
		{
			get
			{
				return this._typeid;
			}
			set
			{
				this._typeid = value;
			}
		}

		// Token: 0x1700015C RID: 348
		// (get) Token: 0x060002DB RID: 731 RVA: 0x00005074 File Offset: 0x00003274
		// (set) Token: 0x060002DA RID: 730 RVA: 0x00005068 File Offset: 0x00003268
		public int PraiseLevel
		{
			get
			{
				return this._praiselevel;
			}
			set
			{
				this._praiselevel = value;
			}
		}

		// Token: 0x1700015D RID: 349
		// (get) Token: 0x060002DD RID: 733 RVA: 0x00005098 File Offset: 0x00003298
		// (set) Token: 0x060002DC RID: 732 RVA: 0x0000508C File Offset: 0x0000328C
		public Guid StudentId
		{
			get
			{
				return this._studentid;
			}
			set
			{
				this._studentid = value;
			}
		}

		// Token: 0x1700015E RID: 350
		// (get) Token: 0x060002DF RID: 735 RVA: 0x000050BC File Offset: 0x000032BC
		// (set) Token: 0x060002DE RID: 734 RVA: 0x000050B0 File Offset: 0x000032B0
		public string PraiseDesc
		{
			get
			{
				return this._praisedesc;
			}
			set
			{
				this._praisedesc = value;
			}
		}

		// Token: 0x1700015F RID: 351
		// (get) Token: 0x060002E1 RID: 737 RVA: 0x000050E0 File Offset: 0x000032E0
		// (set) Token: 0x060002E0 RID: 736 RVA: 0x000050D4 File Offset: 0x000032D4
		public string ImgPath
		{
			get
			{
				return this._imgpath;
			}
			set
			{
				this._imgpath = value;
			}
		}

		// Token: 0x17000160 RID: 352
		// (get) Token: 0x060002E3 RID: 739 RVA: 0x00005104 File Offset: 0x00003304
		// (set) Token: 0x060002E2 RID: 738 RVA: 0x000050F8 File Offset: 0x000032F8
		public Guid ClassId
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

		// Token: 0x17000161 RID: 353
		// (get) Token: 0x060002E5 RID: 741 RVA: 0x00005128 File Offset: 0x00003328
		// (set) Token: 0x060002E4 RID: 740 RVA: 0x0000511C File Offset: 0x0000331C
		public Guid GradeId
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

		// Token: 0x17000162 RID: 354
		// (get) Token: 0x060002E7 RID: 743 RVA: 0x0000514C File Offset: 0x0000334C
		// (set) Token: 0x060002E6 RID: 742 RVA: 0x00005140 File Offset: 0x00003340
		public Guid TermId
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

		// Token: 0x17000163 RID: 355
		// (get) Token: 0x060002E9 RID: 745 RVA: 0x00005170 File Offset: 0x00003370
		// (set) Token: 0x060002E8 RID: 744 RVA: 0x00005164 File Offset: 0x00003364
		public Guid CreateUserId
		{
			get
			{
				return this._createuserid;
			}
			set
			{
				this._createuserid = value;
			}
		}

		// Token: 0x17000164 RID: 356
		// (get) Token: 0x060002EB RID: 747 RVA: 0x00005194 File Offset: 0x00003394
		// (set) Token: 0x060002EA RID: 746 RVA: 0x00005188 File Offset: 0x00003388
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

		// Token: 0x0400015E RID: 350
		private Guid _id;

		// Token: 0x0400015F RID: 351
		private int _columnid;

		// Token: 0x04000160 RID: 352
		private string _columnpath;

		// Token: 0x04000161 RID: 353
		private Guid _typeid;

		// Token: 0x04000162 RID: 354
		private int _praiselevel;

		// Token: 0x04000163 RID: 355
		private Guid _studentid;

		// Token: 0x04000164 RID: 356
		private string _praisedesc;

		// Token: 0x04000165 RID: 357
		private string _imgpath;

		// Token: 0x04000166 RID: 358
		private Guid _classid;

		// Token: 0x04000167 RID: 359
		private Guid _gradeid;

		// Token: 0x04000168 RID: 360
		private Guid _termid;

		// Token: 0x04000169 RID: 361
		private Guid _createuserid;

		// Token: 0x0400016A RID: 362
		private DateTime _createtime;
	}
}
