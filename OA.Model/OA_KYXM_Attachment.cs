using System;

namespace OA.Model
{
	// Token: 0x0200003F RID: 63
	[Serializable]
	public class OA_KYXM_Attachment
	{
		// Token: 0x170002AB RID: 683
		// (get) Token: 0x06000594 RID: 1428 RVA: 0x0000502E File Offset: 0x0000322E
		// (set) Token: 0x06000593 RID: 1427 RVA: 0x00005025 File Offset: 0x00003225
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
		// (get) Token: 0x06000596 RID: 1430 RVA: 0x0000503F File Offset: 0x0000323F
		// (set) Token: 0x06000595 RID: 1429 RVA: 0x00005036 File Offset: 0x00003236
		public Guid ProjectID
		{
			get
			{
				return this._projectid;
			}
			set
			{
				this._projectid = value;
			}
		}

		// Token: 0x170002AD RID: 685
		// (get) Token: 0x06000598 RID: 1432 RVA: 0x00005050 File Offset: 0x00003250
		// (set) Token: 0x06000597 RID: 1431 RVA: 0x00005047 File Offset: 0x00003247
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

		// Token: 0x170002AE RID: 686
		// (get) Token: 0x0600059A RID: 1434 RVA: 0x00005061 File Offset: 0x00003261
		// (set) Token: 0x06000599 RID: 1433 RVA: 0x00005058 File Offset: 0x00003258
		public string CoverImage
		{
			get
			{
				return this._coverimage;
			}
			set
			{
				this._coverimage = value;
			}
		}

		// Token: 0x170002AF RID: 687
		// (get) Token: 0x0600059C RID: 1436 RVA: 0x00005072 File Offset: 0x00003272
		// (set) Token: 0x0600059B RID: 1435 RVA: 0x00005069 File Offset: 0x00003269
		public DateTime? CreateDate
		{
			get
			{
				return this._createdate;
			}
			set
			{
				this._createdate = value;
			}
		}

		// Token: 0x170002B0 RID: 688
		// (get) Token: 0x0600059E RID: 1438 RVA: 0x00005083 File Offset: 0x00003283
		// (set) Token: 0x0600059D RID: 1437 RVA: 0x0000507A File Offset: 0x0000327A
		public string AttachName
		{
			get
			{
				return this._attachname;
			}
			set
			{
				this._attachname = value;
			}
		}

		// Token: 0x040002AB RID: 683
		private Guid _id;

		// Token: 0x040002AC RID: 684
		private Guid _projectid;

		// Token: 0x040002AD RID: 685
		private string _attachment;

		// Token: 0x040002AE RID: 686
		private string _coverimage;

		// Token: 0x040002AF RID: 687
		private DateTime? _createdate;

		// Token: 0x040002B0 RID: 688
		private string _attachname;
	}
}
