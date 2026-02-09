using System;

namespace WPSL.Model
{
	// Token: 0x02000014 RID: 20
	[Serializable]
	public class wpsl_purchase_files
	{
		// Token: 0x170000A3 RID: 163
		// (get) Token: 0x06000159 RID: 345 RVA: 0x00002BD4 File Offset: 0x00000DD4
		// (set) Token: 0x06000158 RID: 344 RVA: 0x00002BCB File Offset: 0x00000DCB
		public string PurchaseNo
		{
			get
			{
				return this._purchaseno;
			}
			set
			{
				this._purchaseno = value;
			}
		}

		// Token: 0x170000A4 RID: 164
		// (get) Token: 0x0600015B RID: 347 RVA: 0x00002BE5 File Offset: 0x00000DE5
		// (set) Token: 0x0600015A RID: 346 RVA: 0x00002BDC File Offset: 0x00000DDC
		public string SerialNo
		{
			get
			{
				return this._serialno;
			}
			set
			{
				this._serialno = value;
			}
		}

		// Token: 0x170000A5 RID: 165
		// (get) Token: 0x0600015D RID: 349 RVA: 0x00002BF6 File Offset: 0x00000DF6
		// (set) Token: 0x0600015C RID: 348 RVA: 0x00002BED File Offset: 0x00000DED
		public string Name
		{
			get
			{
				return this._name;
			}
			set
			{
				this._name = value;
			}
		}

		// Token: 0x170000A6 RID: 166
		// (get) Token: 0x0600015F RID: 351 RVA: 0x00002C07 File Offset: 0x00000E07
		// (set) Token: 0x0600015E RID: 350 RVA: 0x00002BFE File Offset: 0x00000DFE
		public string Path
		{
			get
			{
				return this._path;
			}
			set
			{
				this._path = value;
			}
		}

		// Token: 0x040000A4 RID: 164
		private string _purchaseno;

		// Token: 0x040000A5 RID: 165
		private string _serialno;

		// Token: 0x040000A6 RID: 166
		private string _name;

		// Token: 0x040000A7 RID: 167
		private string _path;
	}
}
