using System;

namespace WPSL.Web.wpsl
{
	// Token: 0x02000020 RID: 32
	public class File1
	{
		// Token: 0x1700002A RID: 42
		// (get) Token: 0x060000F6 RID: 246 RVA: 0x00016CA4 File Offset: 0x00014EA4
		// (set) Token: 0x060000F7 RID: 247 RVA: 0x00016CBC File Offset: 0x00014EBC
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

		// Token: 0x1700002B RID: 43
		// (get) Token: 0x060000F8 RID: 248 RVA: 0x00016CC8 File Offset: 0x00014EC8
		// (set) Token: 0x060000F9 RID: 249 RVA: 0x00016CE0 File Offset: 0x00014EE0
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

		// Token: 0x0400014A RID: 330
		private string _name;

		// Token: 0x0400014B RID: 331
		private string _path;
	}
}
