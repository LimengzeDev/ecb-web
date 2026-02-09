using System;

namespace OA.Model
{
	// Token: 0x02000040 RID: 64
	public class File
	{
		// Token: 0x170002B1 RID: 689
		// (get) Token: 0x0600059F RID: 1439 RVA: 0x0000508B File Offset: 0x0000328B
		// (set) Token: 0x060005A0 RID: 1440 RVA: 0x00005093 File Offset: 0x00003293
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

		// Token: 0x170002B2 RID: 690
		// (get) Token: 0x060005A1 RID: 1441 RVA: 0x0000509C File Offset: 0x0000329C
		// (set) Token: 0x060005A2 RID: 1442 RVA: 0x000050A4 File Offset: 0x000032A4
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

		// Token: 0x040002B1 RID: 689
		private string _name;

		// Token: 0x040002B2 RID: 690
		private string _path;
	}
}
