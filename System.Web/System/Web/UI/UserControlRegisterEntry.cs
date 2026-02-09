using System;

namespace System.Web.UI
{
	// Token: 0x02000243 RID: 579
	internal class UserControlRegisterEntry : RegisterDirectiveEntry
	{
		// Token: 0x06001AE9 RID: 6889 RVA: 0x000546CB File Offset: 0x000528CB
		internal UserControlRegisterEntry(string tagPrefix, string tagName) : base(tagPrefix)
		{
			this._tagName = tagName;
		}

		// Token: 0x1700078F RID: 1935
		// (get) Token: 0x06001AEA RID: 6890 RVA: 0x000546DB File Offset: 0x000528DB
		internal string TagName
		{
			get
			{
				return this._tagName;
			}
		}

		// Token: 0x17000790 RID: 1936
		// (get) Token: 0x06001AEB RID: 6891 RVA: 0x000546E3 File Offset: 0x000528E3
		// (set) Token: 0x06001AEC RID: 6892 RVA: 0x000546EB File Offset: 0x000528EB
		internal VirtualPath UserControlSource
		{
			get
			{
				return this._source;
			}
			set
			{
				this._source = value;
			}
		}

		// Token: 0x17000791 RID: 1937
		// (get) Token: 0x06001AED RID: 6893 RVA: 0x000546F4 File Offset: 0x000528F4
		// (set) Token: 0x06001AEE RID: 6894 RVA: 0x000546FC File Offset: 0x000528FC
		internal bool ComesFromConfig
		{
			get
			{
				return this._comesFromConfig;
			}
			set
			{
				this._comesFromConfig = value;
			}
		}

		// Token: 0x17000792 RID: 1938
		// (get) Token: 0x06001AEF RID: 6895 RVA: 0x00054705 File Offset: 0x00052905
		internal string Key
		{
			get
			{
				return base.TagPrefix + ":" + this._tagName;
			}
		}

		// Token: 0x04001875 RID: 6261
		private string _tagName;

		// Token: 0x04001876 RID: 6262
		private VirtualPath _source;

		// Token: 0x04001877 RID: 6263
		private bool _comesFromConfig;
	}
}
