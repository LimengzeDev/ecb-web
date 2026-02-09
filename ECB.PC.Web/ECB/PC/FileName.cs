using System;

namespace ECB.PC.Web.ECB.PC
{
	// Token: 0x02000014 RID: 20
	public class FileName
	{
		// Token: 0x17000001 RID: 1
		// (get) Token: 0x06000060 RID: 96 RVA: 0x00009D78 File Offset: 0x00007F78
		// (set) Token: 0x06000061 RID: 97 RVA: 0x00009D90 File Offset: 0x00007F90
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

		// Token: 0x17000002 RID: 2
		// (get) Token: 0x06000062 RID: 98 RVA: 0x00009D9C File Offset: 0x00007F9C
		// (set) Token: 0x06000063 RID: 99 RVA: 0x00009DB4 File Offset: 0x00007FB4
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

		// Token: 0x0400010E RID: 270
		private string _name;

		// Token: 0x0400010F RID: 271
		private string _path;
	}
}
