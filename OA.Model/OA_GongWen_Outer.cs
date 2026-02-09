using System;

namespace OA.Model
{
	// Token: 0x02000020 RID: 32
	[Serializable]
	public class OA_GongWen_Outer
	{
		// Token: 0x17000132 RID: 306
		// (get) Token: 0x06000283 RID: 643 RVA: 0x000035C9 File Offset: 0x000017C9
		// (set) Token: 0x06000282 RID: 642 RVA: 0x000035C0 File Offset: 0x000017C0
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

		// Token: 0x17000133 RID: 307
		// (get) Token: 0x06000285 RID: 645 RVA: 0x000035DA File Offset: 0x000017DA
		// (set) Token: 0x06000284 RID: 644 RVA: 0x000035D1 File Offset: 0x000017D1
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

		// Token: 0x17000134 RID: 308
		// (get) Token: 0x06000287 RID: 647 RVA: 0x000035EB File Offset: 0x000017EB
		// (set) Token: 0x06000286 RID: 646 RVA: 0x000035E2 File Offset: 0x000017E2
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

		// Token: 0x17000135 RID: 309
		// (get) Token: 0x06000289 RID: 649 RVA: 0x000035FC File Offset: 0x000017FC
		// (set) Token: 0x06000288 RID: 648 RVA: 0x000035F3 File Offset: 0x000017F3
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

		// Token: 0x17000136 RID: 310
		// (get) Token: 0x0600028B RID: 651 RVA: 0x0000360D File Offset: 0x0000180D
		// (set) Token: 0x0600028A RID: 650 RVA: 0x00003604 File Offset: 0x00001804
		public string ReciveNo
		{
			get
			{
				return this._reciveno;
			}
			set
			{
				this._reciveno = value;
			}
		}

		// Token: 0x17000137 RID: 311
		// (get) Token: 0x0600028D RID: 653 RVA: 0x0000361E File Offset: 0x0000181E
		// (set) Token: 0x0600028C RID: 652 RVA: 0x00003615 File Offset: 0x00001815
		public string ReciveUnit
		{
			get
			{
				return this._reciveunit;
			}
			set
			{
				this._reciveunit = value;
			}
		}

		// Token: 0x17000138 RID: 312
		// (get) Token: 0x0600028F RID: 655 RVA: 0x0000362F File Offset: 0x0000182F
		// (set) Token: 0x0600028E RID: 654 RVA: 0x00003626 File Offset: 0x00001826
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

		// Token: 0x17000139 RID: 313
		// (get) Token: 0x06000291 RID: 657 RVA: 0x00003640 File Offset: 0x00001840
		// (set) Token: 0x06000290 RID: 656 RVA: 0x00003637 File Offset: 0x00001837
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

		// Token: 0x1700013A RID: 314
		// (get) Token: 0x06000293 RID: 659 RVA: 0x00003651 File Offset: 0x00001851
		// (set) Token: 0x06000292 RID: 658 RVA: 0x00003648 File Offset: 0x00001848
		public string Mark
		{
			get
			{
				return this._mark;
			}
			set
			{
				this._mark = value;
			}
		}

		// Token: 0x1700013B RID: 315
		// (get) Token: 0x06000295 RID: 661 RVA: 0x00003662 File Offset: 0x00001862
		// (set) Token: 0x06000294 RID: 660 RVA: 0x00003659 File Offset: 0x00001859
		public int Node
		{
			get
			{
				return this._node;
			}
			set
			{
				this._node = value;
			}
		}

		// Token: 0x04000132 RID: 306
		private Guid _id;

		// Token: 0x04000133 RID: 307
		private int _columnid;

		// Token: 0x04000134 RID: 308
		private string _columnpath;

		// Token: 0x04000135 RID: 309
		private string _title;

		// Token: 0x04000136 RID: 310
		private string _reciveno;

		// Token: 0x04000137 RID: 311
		private string _reciveunit;

		// Token: 0x04000138 RID: 312
		private Guid _creator;

		// Token: 0x04000139 RID: 313
		private DateTime _createtime;

		// Token: 0x0400013A RID: 314
		private string _mark;

		// Token: 0x0400013B RID: 315
		private int _node;
	}
}
