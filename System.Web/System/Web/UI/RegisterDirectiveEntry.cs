using System;

namespace System.Web.UI
{
	// Token: 0x02000241 RID: 577
	internal abstract class RegisterDirectiveEntry : SourceLineInfo
	{
		// Token: 0x06001AE4 RID: 6884 RVA: 0x0005468D File Offset: 0x0005288D
		internal RegisterDirectiveEntry(string tagPrefix)
		{
			this._tagPrefix = tagPrefix;
		}

		// Token: 0x1700078C RID: 1932
		// (get) Token: 0x06001AE5 RID: 6885 RVA: 0x0005469C File Offset: 0x0005289C
		internal string TagPrefix
		{
			get
			{
				return this._tagPrefix;
			}
		}

		// Token: 0x04001872 RID: 6258
		private string _tagPrefix;
	}
}
