using System;

namespace ECB.PC.Web.ECB.PC
{
	// Token: 0x0200006F RID: 111
	public class WorksFileName
	{
		// Token: 0x17000003 RID: 3
		// (get) Token: 0x060002B4 RID: 692 RVA: 0x00033300 File Offset: 0x00031500
		// (set) Token: 0x060002B5 RID: 693 RVA: 0x00033318 File Offset: 0x00031518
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

		// Token: 0x17000004 RID: 4
		// (get) Token: 0x060002B6 RID: 694 RVA: 0x00033324 File Offset: 0x00031524
		// (set) Token: 0x060002B7 RID: 695 RVA: 0x0003333C File Offset: 0x0003153C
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

		// Token: 0x040005B3 RID: 1459
		private string _name;

		// Token: 0x040005B4 RID: 1460
		private string _path;
	}
}
