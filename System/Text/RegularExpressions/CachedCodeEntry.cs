using System;
using System.Collections;

namespace System.Text.RegularExpressions
{
	// Token: 0x02000686 RID: 1670
	internal sealed class CachedCodeEntry
	{
		// Token: 0x06003DCE RID: 15822 RVA: 0x000FCA60 File Offset: 0x000FAC60
		internal CachedCodeEntry(string key, Hashtable capnames, string[] capslist, RegexCode code, Hashtable caps, int capsize, ExclusiveReference runner, SharedReference repl)
		{
			this._key = key;
			this._capnames = capnames;
			this._capslist = capslist;
			this._code = code;
			this._caps = caps;
			this._capsize = capsize;
			this._runnerref = runner;
			this._replref = repl;
		}

		// Token: 0x06003DCF RID: 15823 RVA: 0x000FCAB0 File Offset: 0x000FACB0
		internal void AddCompiled(RegexRunnerFactory factory)
		{
			this._factory = factory;
			this._code = null;
		}

		// Token: 0x04002CC3 RID: 11459
		internal string _key;

		// Token: 0x04002CC4 RID: 11460
		internal RegexCode _code;

		// Token: 0x04002CC5 RID: 11461
		internal Hashtable _caps;

		// Token: 0x04002CC6 RID: 11462
		internal Hashtable _capnames;

		// Token: 0x04002CC7 RID: 11463
		internal string[] _capslist;

		// Token: 0x04002CC8 RID: 11464
		internal int _capsize;

		// Token: 0x04002CC9 RID: 11465
		internal RegexRunnerFactory _factory;

		// Token: 0x04002CCA RID: 11466
		internal ExclusiveReference _runnerref;

		// Token: 0x04002CCB RID: 11467
		internal SharedReference _replref;
	}
}
