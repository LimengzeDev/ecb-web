using System;

namespace System.Web.Configuration
{
	// Token: 0x020006EB RID: 1771
	internal class HandlerMappingMemo
	{
		// Token: 0x06005524 RID: 21796 RVA: 0x00129858 File Offset: 0x00127A58
		internal HandlerMappingMemo(HttpHandlerAction mapping, string verb, VirtualPath path)
		{
			this._mapping = mapping;
			this._verb = verb;
			this._path = path;
		}

		// Token: 0x06005525 RID: 21797 RVA: 0x00129875 File Offset: 0x00127A75
		internal bool IsMatch(string verb, VirtualPath path)
		{
			return this._verb.Equals(verb) && this._path.Equals(path);
		}

		// Token: 0x17001842 RID: 6210
		// (get) Token: 0x06005526 RID: 21798 RVA: 0x00129893 File Offset: 0x00127A93
		internal HttpHandlerAction Mapping
		{
			get
			{
				return this._mapping;
			}
		}

		// Token: 0x04002C94 RID: 11412
		private HttpHandlerAction _mapping;

		// Token: 0x04002C95 RID: 11413
		private string _verb;

		// Token: 0x04002C96 RID: 11414
		private VirtualPath _path;
	}
}
