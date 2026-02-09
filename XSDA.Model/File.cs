using System;

namespace XSDA.Model
{
	// Token: 0x02000013 RID: 19
	public class File
	{
		// Token: 0x170000B4 RID: 180
		// (get) Token: 0x06000179 RID: 377 RVA: 0x00002D0B File Offset: 0x00000F0B
		// (set) Token: 0x0600017A RID: 378 RVA: 0x00002D13 File Offset: 0x00000F13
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

		// Token: 0x170000B5 RID: 181
		// (get) Token: 0x0600017B RID: 379 RVA: 0x00002D1C File Offset: 0x00000F1C
		// (set) Token: 0x0600017C RID: 380 RVA: 0x00002D24 File Offset: 0x00000F24
		public string Format
		{
			get
			{
				return this._format;
			}
			set
			{
				this._format = value;
			}
		}

		// Token: 0x170000B6 RID: 182
		// (get) Token: 0x0600017D RID: 381 RVA: 0x00002D2D File Offset: 0x00000F2D
		// (set) Token: 0x0600017E RID: 382 RVA: 0x00002D35 File Offset: 0x00000F35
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

		// Token: 0x040000B4 RID: 180
		private string _name;

		// Token: 0x040000B5 RID: 181
		private string _format;

		// Token: 0x040000B6 RID: 182
		private string _path;
	}
}
