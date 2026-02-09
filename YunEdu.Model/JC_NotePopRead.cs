using System;

namespace YunEdu.Model
{
	// Token: 0x0200002C RID: 44
	[Serializable]
	public class JC_NotePopRead
	{
		// Token: 0x1700022A RID: 554
		// (get) Token: 0x0600047F RID: 1151 RVA: 0x0000467A File Offset: 0x0000367A
		// (set) Token: 0x0600047E RID: 1150 RVA: 0x00004671 File Offset: 0x00003671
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

		// Token: 0x1700022B RID: 555
		// (get) Token: 0x06000481 RID: 1153 RVA: 0x0000468B File Offset: 0x0000368B
		// (set) Token: 0x06000480 RID: 1152 RVA: 0x00004682 File Offset: 0x00003682
		public Guid NotePopId
		{
			get
			{
				return this._notepopid;
			}
			set
			{
				this._notepopid = value;
			}
		}

		// Token: 0x1700022C RID: 556
		// (get) Token: 0x06000483 RID: 1155 RVA: 0x0000469C File Offset: 0x0000369C
		// (set) Token: 0x06000482 RID: 1154 RVA: 0x00004693 File Offset: 0x00003693
		public DateTime ReadTime
		{
			get
			{
				return this._readtime;
			}
			set
			{
				this._readtime = value;
			}
		}

		// Token: 0x1700022D RID: 557
		// (get) Token: 0x06000485 RID: 1157 RVA: 0x000046AD File Offset: 0x000036AD
		// (set) Token: 0x06000484 RID: 1156 RVA: 0x000046A4 File Offset: 0x000036A4
		public Guid UserId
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

		// Token: 0x04000232 RID: 562
		private Guid _id;

		// Token: 0x04000233 RID: 563
		private Guid _notepopid;

		// Token: 0x04000234 RID: 564
		private DateTime _readtime;

		// Token: 0x04000235 RID: 565
		private Guid _userid;
	}
}
