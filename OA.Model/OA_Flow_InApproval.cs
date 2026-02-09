using System;

namespace OA.Model
{
	// Token: 0x0200001A RID: 26
	[Serializable]
	public class OA_Flow_InApproval
	{
		// Token: 0x170000F5 RID: 245
		// (get) Token: 0x06000203 RID: 515 RVA: 0x0000318C File Offset: 0x0000138C
		// (set) Token: 0x06000202 RID: 514 RVA: 0x00003183 File Offset: 0x00001383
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

		// Token: 0x170000F6 RID: 246
		// (get) Token: 0x06000205 RID: 517 RVA: 0x0000319D File Offset: 0x0000139D
		// (set) Token: 0x06000204 RID: 516 RVA: 0x00003194 File Offset: 0x00001394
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

		// Token: 0x170000F7 RID: 247
		// (get) Token: 0x06000207 RID: 519 RVA: 0x000031AE File Offset: 0x000013AE
		// (set) Token: 0x06000206 RID: 518 RVA: 0x000031A5 File Offset: 0x000013A5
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

		// Token: 0x170000F8 RID: 248
		// (get) Token: 0x06000209 RID: 521 RVA: 0x000031BF File Offset: 0x000013BF
		// (set) Token: 0x06000208 RID: 520 RVA: 0x000031B6 File Offset: 0x000013B6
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

		// Token: 0x170000F9 RID: 249
		// (get) Token: 0x0600020B RID: 523 RVA: 0x000031D0 File Offset: 0x000013D0
		// (set) Token: 0x0600020A RID: 522 RVA: 0x000031C7 File Offset: 0x000013C7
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

		// Token: 0x170000FA RID: 250
		// (get) Token: 0x0600020D RID: 525 RVA: 0x000031E1 File Offset: 0x000013E1
		// (set) Token: 0x0600020C RID: 524 RVA: 0x000031D8 File Offset: 0x000013D8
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

		// Token: 0x170000FB RID: 251
		// (get) Token: 0x0600020F RID: 527 RVA: 0x000031F2 File Offset: 0x000013F2
		// (set) Token: 0x0600020E RID: 526 RVA: 0x000031E9 File Offset: 0x000013E9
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

		// Token: 0x170000FC RID: 252
		// (get) Token: 0x06000211 RID: 529 RVA: 0x00003203 File Offset: 0x00001403
		// (set) Token: 0x06000210 RID: 528 RVA: 0x000031FA File Offset: 0x000013FA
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

		// Token: 0x170000FD RID: 253
		// (get) Token: 0x06000213 RID: 531 RVA: 0x00003214 File Offset: 0x00001414
		// (set) Token: 0x06000212 RID: 530 RVA: 0x0000320B File Offset: 0x0000140B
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

		// Token: 0x170000FE RID: 254
		// (get) Token: 0x06000215 RID: 533 RVA: 0x00003225 File Offset: 0x00001425
		// (set) Token: 0x06000214 RID: 532 RVA: 0x0000321C File Offset: 0x0000141C
		public Guid applyId
		{
			get
			{
				return this._applyid;
			}
			set
			{
				this._applyid = value;
			}
		}

		// Token: 0x040000F5 RID: 245
		private Guid _id;

		// Token: 0x040000F6 RID: 246
		private string _checkuser;

		// Token: 0x040000F7 RID: 247
		private Guid _flowgroupid;

		// Token: 0x040000F8 RID: 248
		private string _flowcode;

		// Token: 0x040000F9 RID: 249
		private Guid _lasteditor;

		// Token: 0x040000FA RID: 250
		private DateTime _lastedittime;

		// Token: 0x040000FB RID: 251
		private int _checktype;

		// Token: 0x040000FC RID: 252
		private string _carboncopy;

		// Token: 0x040000FD RID: 253
		private string _title;

		// Token: 0x040000FE RID: 254
		private Guid _applyid;
	}
}
