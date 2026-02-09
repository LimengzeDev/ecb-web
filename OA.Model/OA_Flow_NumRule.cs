using System;

namespace OA.Model
{
	// Token: 0x0200001B RID: 27
	[Serializable]
	public class OA_Flow_NumRule
	{
		// Token: 0x170000FF RID: 255
		// (get) Token: 0x06000218 RID: 536 RVA: 0x0000323E File Offset: 0x0000143E
		// (set) Token: 0x06000217 RID: 535 RVA: 0x00003235 File Offset: 0x00001435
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

		// Token: 0x17000100 RID: 256
		// (get) Token: 0x0600021A RID: 538 RVA: 0x0000324F File Offset: 0x0000144F
		// (set) Token: 0x06000219 RID: 537 RVA: 0x00003246 File Offset: 0x00001446
		public string Datespan
		{
			get
			{
				return this._datespan;
			}
			set
			{
				this._datespan = value;
			}
		}

		// Token: 0x17000101 RID: 257
		// (get) Token: 0x0600021C RID: 540 RVA: 0x00003260 File Offset: 0x00001460
		// (set) Token: 0x0600021B RID: 539 RVA: 0x00003257 File Offset: 0x00001457
		public string Textspan
		{
			get
			{
				return this._textspan;
			}
			set
			{
				this._textspan = value;
			}
		}

		// Token: 0x17000102 RID: 258
		// (get) Token: 0x0600021E RID: 542 RVA: 0x00003271 File Offset: 0x00001471
		// (set) Token: 0x0600021D RID: 541 RVA: 0x00003268 File Offset: 0x00001468
		public string Addrule
		{
			get
			{
				return this._addrule;
			}
			set
			{
				this._addrule = value;
			}
		}

		// Token: 0x17000103 RID: 259
		// (get) Token: 0x06000220 RID: 544 RVA: 0x00003282 File Offset: 0x00001482
		// (set) Token: 0x0600021F RID: 543 RVA: 0x00003279 File Offset: 0x00001479
		public string Input
		{
			get
			{
				return this._input;
			}
			set
			{
				this._input = value;
			}
		}

		// Token: 0x17000104 RID: 260
		// (get) Token: 0x06000222 RID: 546 RVA: 0x00003293 File Offset: 0x00001493
		// (set) Token: 0x06000221 RID: 545 RVA: 0x0000328A File Offset: 0x0000148A
		public string Order
		{
			get
			{
				return this._order;
			}
			set
			{
				this._order = value;
			}
		}

		// Token: 0x17000105 RID: 261
		// (get) Token: 0x06000224 RID: 548 RVA: 0x000032A4 File Offset: 0x000014A4
		// (set) Token: 0x06000223 RID: 547 RVA: 0x0000329B File Offset: 0x0000149B
		public string Joinchar
		{
			get
			{
				return this._joinchar;
			}
			set
			{
				this._joinchar = value;
			}
		}

		// Token: 0x040000FF RID: 255
		private Guid _id;

		// Token: 0x04000100 RID: 256
		private string _datespan;

		// Token: 0x04000101 RID: 257
		private string _textspan;

		// Token: 0x04000102 RID: 258
		private string _addrule;

		// Token: 0x04000103 RID: 259
		private string _input;

		// Token: 0x04000104 RID: 260
		private string _order;

		// Token: 0x04000105 RID: 261
		private string _joinchar;
	}
}
