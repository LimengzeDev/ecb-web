using System;

namespace System.Web
{
	// Token: 0x020000DA RID: 218
	internal class ModuleConfigurationInfo
	{
		// Token: 0x06000E1B RID: 3611 RVA: 0x00027FF6 File Offset: 0x000261F6
		internal ModuleConfigurationInfo(string name, string type, string condition)
		{
			this._type = type;
			this._name = name;
			this._precondition = condition;
		}

		// Token: 0x170004EE RID: 1262
		// (get) Token: 0x06000E1C RID: 3612 RVA: 0x00028013 File Offset: 0x00026213
		internal string Type
		{
			get
			{
				return this._type;
			}
		}

		// Token: 0x170004EF RID: 1263
		// (get) Token: 0x06000E1D RID: 3613 RVA: 0x0002801B File Offset: 0x0002621B
		internal string Name
		{
			get
			{
				return this._name;
			}
		}

		// Token: 0x170004F0 RID: 1264
		// (get) Token: 0x06000E1E RID: 3614 RVA: 0x00028023 File Offset: 0x00026223
		internal string Precondition
		{
			get
			{
				return this._precondition;
			}
		}

		// Token: 0x04000533 RID: 1331
		private string _type;

		// Token: 0x04000534 RID: 1332
		private string _name;

		// Token: 0x04000535 RID: 1333
		private string _precondition;
	}
}
