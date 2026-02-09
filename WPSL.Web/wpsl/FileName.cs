using System;

namespace WPSL.Web.wpsl
{
	// Token: 0x02000022 RID: 34
	public class FileName
	{
		// Token: 0x1700002C RID: 44
		// (get) Token: 0x06000102 RID: 258 RVA: 0x00017E38 File Offset: 0x00016038
		// (set) Token: 0x06000103 RID: 259 RVA: 0x00017E50 File Offset: 0x00016050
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

		// Token: 0x1700002D RID: 45
		// (get) Token: 0x06000104 RID: 260 RVA: 0x00017E5C File Offset: 0x0001605C
		// (set) Token: 0x06000105 RID: 261 RVA: 0x00017E74 File Offset: 0x00016074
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

		// Token: 0x04000163 RID: 355
		private string _name;

		// Token: 0x04000164 RID: 356
		private string _path;
	}
}
