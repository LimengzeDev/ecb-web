using System;

namespace YunEdu.Model
{
	// Token: 0x0200002B RID: 43
	[Serializable]
	public class JC_NotePop
	{
		// Token: 0x17000221 RID: 545
		// (get) Token: 0x0600046C RID: 1132 RVA: 0x000045D9 File Offset: 0x000035D9
		// (set) Token: 0x0600046B RID: 1131 RVA: 0x000045D0 File Offset: 0x000035D0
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

		// Token: 0x17000222 RID: 546
		// (get) Token: 0x0600046E RID: 1134 RVA: 0x000045EA File Offset: 0x000035EA
		// (set) Token: 0x0600046D RID: 1133 RVA: 0x000045E1 File Offset: 0x000035E1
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

		// Token: 0x17000223 RID: 547
		// (get) Token: 0x06000470 RID: 1136 RVA: 0x000045FB File Offset: 0x000035FB
		// (set) Token: 0x0600046F RID: 1135 RVA: 0x000045F2 File Offset: 0x000035F2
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

		// Token: 0x17000224 RID: 548
		// (get) Token: 0x06000471 RID: 1137 RVA: 0x00004603 File Offset: 0x00003603
		// (set) Token: 0x06000472 RID: 1138 RVA: 0x0000460B File Offset: 0x0000360B
		public string Title
		{
			get
			{
				return this._title;
			}
			set
			{
				this._title = value;
			}
		}

		// Token: 0x17000225 RID: 549
		// (get) Token: 0x06000474 RID: 1140 RVA: 0x0000461D File Offset: 0x0000361D
		// (set) Token: 0x06000473 RID: 1139 RVA: 0x00004614 File Offset: 0x00003614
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

		// Token: 0x17000226 RID: 550
		// (get) Token: 0x06000476 RID: 1142 RVA: 0x0000462E File Offset: 0x0000362E
		// (set) Token: 0x06000475 RID: 1141 RVA: 0x00004625 File Offset: 0x00003625
		public string RoleLevels
		{
			get
			{
				return this._rolelevels;
			}
			set
			{
				this._rolelevels = value;
			}
		}

		// Token: 0x17000227 RID: 551
		// (get) Token: 0x06000478 RID: 1144 RVA: 0x0000463F File Offset: 0x0000363F
		// (set) Token: 0x06000477 RID: 1143 RVA: 0x00004636 File Offset: 0x00003636
		public bool IsEnable
		{
			get
			{
				return this._isenable;
			}
			set
			{
				this._isenable = value;
			}
		}

		// Token: 0x17000228 RID: 552
		// (get) Token: 0x0600047A RID: 1146 RVA: 0x00004650 File Offset: 0x00003650
		// (set) Token: 0x06000479 RID: 1145 RVA: 0x00004647 File Offset: 0x00003647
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

		// Token: 0x17000229 RID: 553
		// (get) Token: 0x0600047C RID: 1148 RVA: 0x00004661 File Offset: 0x00003661
		// (set) Token: 0x0600047B RID: 1147 RVA: 0x00004658 File Offset: 0x00003658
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

		// Token: 0x04000229 RID: 553
		private Guid _id;

		// Token: 0x0400022A RID: 554
		private int _columnid;

		// Token: 0x0400022B RID: 555
		private string _columnpath;

		// Token: 0x0400022C RID: 556
		private string _notecontent;

		// Token: 0x0400022D RID: 557
		private string _rolelevels;

		// Token: 0x0400022E RID: 558
		private bool _isenable;

		// Token: 0x0400022F RID: 559
		private Guid _creator;

		// Token: 0x04000230 RID: 560
		private DateTime _createtime;

		// Token: 0x04000231 RID: 561
		private string _title;
	}
}
