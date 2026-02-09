using System;

namespace ClassBrand.Web.ClassBrand
{
	// Token: 0x02000008 RID: 8
	public class FileName
	{
		// Token: 0x17000003 RID: 3
		// (get) Token: 0x06000026 RID: 38 RVA: 0x00004E98 File Offset: 0x00003098
		// (set) Token: 0x06000027 RID: 39 RVA: 0x00004EB0 File Offset: 0x000030B0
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
		// (get) Token: 0x06000028 RID: 40 RVA: 0x00004EBC File Offset: 0x000030BC
		// (set) Token: 0x06000029 RID: 41 RVA: 0x00004ED4 File Offset: 0x000030D4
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

		// Token: 0x0400004F RID: 79
		private string _name;

		// Token: 0x04000050 RID: 80
		private string _path;
	}
}
