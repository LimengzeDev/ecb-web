using System;

namespace OA.Model
{
	// Token: 0x02000019 RID: 25
	[Serializable]
	public class OA_Flow_CheckUser
	{
		// Token: 0x170000EC RID: 236
		// (get) Token: 0x060001F0 RID: 496 RVA: 0x000030EB File Offset: 0x000012EB
		// (set) Token: 0x060001EF RID: 495 RVA: 0x000030E2 File Offset: 0x000012E2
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

		// Token: 0x170000ED RID: 237
		// (get) Token: 0x060001F2 RID: 498 RVA: 0x000030FC File Offset: 0x000012FC
		// (set) Token: 0x060001F1 RID: 497 RVA: 0x000030F3 File Offset: 0x000012F3
		public string CheckUser
		{
			get
			{
				return this._checkuser;
			}
			set
			{
				this._checkuser = value;
			}
		}

		// Token: 0x170000EE RID: 238
		// (get) Token: 0x060001F4 RID: 500 RVA: 0x0000310D File Offset: 0x0000130D
		// (set) Token: 0x060001F3 RID: 499 RVA: 0x00003104 File Offset: 0x00001304
		public Guid FlowGroupId
		{
			get
			{
				return this._flowgroupid;
			}
			set
			{
				this._flowgroupid = value;
			}
		}

		// Token: 0x170000EF RID: 239
		// (get) Token: 0x060001F6 RID: 502 RVA: 0x0000311E File Offset: 0x0000131E
		// (set) Token: 0x060001F5 RID: 501 RVA: 0x00003115 File Offset: 0x00001315
		public string FlowCode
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

		// Token: 0x170000F0 RID: 240
		// (get) Token: 0x060001F8 RID: 504 RVA: 0x0000312F File Offset: 0x0000132F
		// (set) Token: 0x060001F7 RID: 503 RVA: 0x00003126 File Offset: 0x00001326
		public Guid LastEditor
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

		// Token: 0x170000F1 RID: 241
		// (get) Token: 0x060001FA RID: 506 RVA: 0x00003140 File Offset: 0x00001340
		// (set) Token: 0x060001F9 RID: 505 RVA: 0x00003137 File Offset: 0x00001337
		public DateTime LastEditTime
		{
			get
			{
				return this._lastedittime;
			}
			set
			{
				this._lastedittime = value;
			}
		}

		// Token: 0x170000F2 RID: 242
		// (get) Token: 0x060001FC RID: 508 RVA: 0x00003151 File Offset: 0x00001351
		// (set) Token: 0x060001FB RID: 507 RVA: 0x00003148 File Offset: 0x00001348
		public int Checktype
		{
			get
			{
				return this._checktype;
			}
			set
			{
				this._checktype = value;
			}
		}

		// Token: 0x170000F3 RID: 243
		// (get) Token: 0x060001FE RID: 510 RVA: 0x00003162 File Offset: 0x00001362
		// (set) Token: 0x060001FD RID: 509 RVA: 0x00003159 File Offset: 0x00001359
		public string Carboncopy
		{
			get
			{
				return this._carboncopy;
			}
			set
			{
				this._carboncopy = value;
			}
		}

		// Token: 0x170000F4 RID: 244
		// (get) Token: 0x06000200 RID: 512 RVA: 0x00003173 File Offset: 0x00001373
		// (set) Token: 0x060001FF RID: 511 RVA: 0x0000316A File Offset: 0x0000136A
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

		// Token: 0x040000EC RID: 236
		private Guid _id;

		// Token: 0x040000ED RID: 237
		private string _checkuser;

		// Token: 0x040000EE RID: 238
		private Guid _flowgroupid;

		// Token: 0x040000EF RID: 239
		private string _flowcode;

		// Token: 0x040000F0 RID: 240
		private Guid _lasteditor;

		// Token: 0x040000F1 RID: 241
		private DateTime _lastedittime;

		// Token: 0x040000F2 RID: 242
		private int _checktype;

		// Token: 0x040000F3 RID: 243
		private string _carboncopy;

		// Token: 0x040000F4 RID: 244
		private string _title;
	}
}
