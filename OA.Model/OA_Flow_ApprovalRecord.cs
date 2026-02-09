using System;

namespace OA.Model
{
	// Token: 0x02000017 RID: 23
	[Serializable]
	public class OA_Flow_ApprovalRecord
	{
		// Token: 0x170000E1 RID: 225
		// (get) Token: 0x060001D8 RID: 472 RVA: 0x00003020 File Offset: 0x00001220
		// (set) Token: 0x060001D7 RID: 471 RVA: 0x00003017 File Offset: 0x00001217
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

		// Token: 0x170000E2 RID: 226
		// (get) Token: 0x060001DA RID: 474 RVA: 0x00003031 File Offset: 0x00001231
		// (set) Token: 0x060001D9 RID: 473 RVA: 0x00003028 File Offset: 0x00001228
		public Guid CheckId
		{
			get
			{
				return this._checkid;
			}
			set
			{
				this._checkid = value;
			}
		}

		// Token: 0x170000E3 RID: 227
		// (get) Token: 0x060001DC RID: 476 RVA: 0x00003042 File Offset: 0x00001242
		// (set) Token: 0x060001DB RID: 475 RVA: 0x00003039 File Offset: 0x00001239
		public string Reason
		{
			get
			{
				return this._reason;
			}
			set
			{
				this._reason = value;
			}
		}

		// Token: 0x170000E4 RID: 228
		// (get) Token: 0x060001DE RID: 478 RVA: 0x00003053 File Offset: 0x00001253
		// (set) Token: 0x060001DD RID: 477 RVA: 0x0000304A File Offset: 0x0000124A
		public bool Checkresult
		{
			get
			{
				return this._checkresult;
			}
			set
			{
				this._checkresult = value;
			}
		}

		// Token: 0x170000E5 RID: 229
		// (get) Token: 0x060001E0 RID: 480 RVA: 0x00003064 File Offset: 0x00001264
		// (set) Token: 0x060001DF RID: 479 RVA: 0x0000305B File Offset: 0x0000125B
		public DateTime CheckTime
		{
			get
			{
				return this._checktime;
			}
			set
			{
				this._checktime = value;
			}
		}

		// Token: 0x170000E6 RID: 230
		// (get) Token: 0x060001E2 RID: 482 RVA: 0x00003075 File Offset: 0x00001275
		// (set) Token: 0x060001E1 RID: 481 RVA: 0x0000306C File Offset: 0x0000126C
		public string Status
		{
			get
			{
				return this._status;
			}
			set
			{
				this._status = value;
			}
		}

		// Token: 0x170000E7 RID: 231
		// (get) Token: 0x060001E4 RID: 484 RVA: 0x00003086 File Offset: 0x00001286
		// (set) Token: 0x060001E3 RID: 483 RVA: 0x0000307D File Offset: 0x0000127D
		public Guid Lasteditor
		{
			get
			{
				return this._lasteditor;
			}
			set
			{
				this._lasteditor = value;
			}
		}

		// Token: 0x170000E8 RID: 232
		// (get) Token: 0x060001E6 RID: 486 RVA: 0x00003097 File Offset: 0x00001297
		// (set) Token: 0x060001E5 RID: 485 RVA: 0x0000308E File Offset: 0x0000128E
		public string Flowcode
		{
			get
			{
				return this._flowcode;
			}
			set
			{
				this._flowcode = value;
			}
		}

		// Token: 0x040000E1 RID: 225
		private Guid _id;

		// Token: 0x040000E2 RID: 226
		private Guid _checkid;

		// Token: 0x040000E3 RID: 227
		private string _reason;

		// Token: 0x040000E4 RID: 228
		private bool _checkresult;

		// Token: 0x040000E5 RID: 229
		private DateTime _checktime;

		// Token: 0x040000E6 RID: 230
		private string _status;

		// Token: 0x040000E7 RID: 231
		private Guid _lasteditor;

		// Token: 0x040000E8 RID: 232
		private string _flowcode;
	}
}
