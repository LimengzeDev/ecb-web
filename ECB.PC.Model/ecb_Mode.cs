using System;

namespace ECB.PC.Model
{
	// Token: 0x0200001D RID: 29
	[Serializable]
	public class ecb_Mode
	{
		// Token: 0x17000113 RID: 275
		// (get) Token: 0x06000242 RID: 578 RVA: 0x00004630 File Offset: 0x00002830
		// (set) Token: 0x06000241 RID: 577 RVA: 0x00004624 File Offset: 0x00002824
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

		// Token: 0x17000114 RID: 276
		// (get) Token: 0x06000244 RID: 580 RVA: 0x00004654 File Offset: 0x00002854
		// (set) Token: 0x06000243 RID: 579 RVA: 0x00004648 File Offset: 0x00002848
		public string ModeNam
		{
			get
			{
				return this._modenam;
			}
			set
			{
				this._modenam = value;
			}
		}

		// Token: 0x17000115 RID: 277
		// (get) Token: 0x06000246 RID: 582 RVA: 0x00004678 File Offset: 0x00002878
		// (set) Token: 0x06000245 RID: 581 RVA: 0x0000466C File Offset: 0x0000286C
		public string ModePath
		{
			get
			{
				return this._modepath;
			}
			set
			{
				this._modepath = value;
			}
		}

		// Token: 0x17000116 RID: 278
		// (get) Token: 0x06000248 RID: 584 RVA: 0x0000469C File Offset: 0x0000289C
		// (set) Token: 0x06000247 RID: 583 RVA: 0x00004690 File Offset: 0x00002890
		public int ModeType
		{
			get
			{
				return this._modetype;
			}
			set
			{
				this._modetype = value;
			}
		}

		// Token: 0x17000117 RID: 279
		// (get) Token: 0x0600024A RID: 586 RVA: 0x000046C0 File Offset: 0x000028C0
		// (set) Token: 0x06000249 RID: 585 RVA: 0x000046B4 File Offset: 0x000028B4
		public int ModeLevel
		{
			get
			{
				return this._modelevel;
			}
			set
			{
				this._modelevel = value;
			}
		}

		// Token: 0x04000119 RID: 281
		private Guid _id;

		// Token: 0x0400011A RID: 282
		private string _modenam;

		// Token: 0x0400011B RID: 283
		private string _modepath;

		// Token: 0x0400011C RID: 284
		private int _modetype;

		// Token: 0x0400011D RID: 285
		private int _modelevel;
	}
}
