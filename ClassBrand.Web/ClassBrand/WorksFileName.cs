using System;

namespace ClassBrand.Web.ClassBrand
{
	// Token: 0x02000025 RID: 37
	public class WorksFileName
	{
		// Token: 0x17000006 RID: 6
		// (get) Token: 0x060000E8 RID: 232 RVA: 0x0000D924 File Offset: 0x0000BB24
		// (set) Token: 0x060000E9 RID: 233 RVA: 0x0000D93C File Offset: 0x0000BB3C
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

		// Token: 0x17000007 RID: 7
		// (get) Token: 0x060000EA RID: 234 RVA: 0x0000D948 File Offset: 0x0000BB48
		// (set) Token: 0x060000EB RID: 235 RVA: 0x0000D960 File Offset: 0x0000BB60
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

		// Token: 0x040001A1 RID: 417
		private string _name;

		// Token: 0x040001A2 RID: 418
		private string _path;
	}
}
