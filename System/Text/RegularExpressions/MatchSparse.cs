using System;
using System.Collections;

namespace System.Text.RegularExpressions
{
	// Token: 0x0200069B RID: 1691
	internal class MatchSparse : Match
	{
		// Token: 0x06003F08 RID: 16136 RVA: 0x00106BC2 File Offset: 0x00104DC2
		internal MatchSparse(Regex regex, Hashtable caps, int capcount, string text, int begpos, int len, int startpos) : base(regex, capcount, text, begpos, len, startpos)
		{
			this._caps = caps;
		}

		// Token: 0x17000EC5 RID: 3781
		// (get) Token: 0x06003F09 RID: 16137 RVA: 0x00106BDB File Offset: 0x00104DDB
		public override GroupCollection Groups
		{
			get
			{
				if (this._groupcoll == null)
				{
					this._groupcoll = new GroupCollection(this, this._caps);
				}
				return this._groupcoll;
			}
		}

		// Token: 0x04002DD8 RID: 11736
		internal new Hashtable _caps;
	}
}
