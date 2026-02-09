using System;
using System.Collections;

namespace System.Text.RegularExpressions
{
	// Token: 0x020006A5 RID: 1701
	internal sealed class RegexTree
	{
		// Token: 0x06003FAC RID: 16300 RVA: 0x0010B246 File Offset: 0x00109446
		internal RegexTree(RegexNode root, Hashtable caps, int[] capnumlist, int captop, Hashtable capnames, string[] capslist, RegexOptions opts)
		{
			this._root = root;
			this._caps = caps;
			this._capnumlist = capnumlist;
			this._capnames = capnames;
			this._capslist = capslist;
			this._captop = captop;
			this._options = opts;
		}

		// Token: 0x04002E54 RID: 11860
		internal RegexNode _root;

		// Token: 0x04002E55 RID: 11861
		internal Hashtable _caps;

		// Token: 0x04002E56 RID: 11862
		internal int[] _capnumlist;

		// Token: 0x04002E57 RID: 11863
		internal Hashtable _capnames;

		// Token: 0x04002E58 RID: 11864
		internal string[] _capslist;

		// Token: 0x04002E59 RID: 11865
		internal RegexOptions _options;

		// Token: 0x04002E5A RID: 11866
		internal int _captop;
	}
}
