using System;

namespace System.Text.RegularExpressions
{
	// Token: 0x02000695 RID: 1685
	internal sealed class RegexPrefix
	{
		// Token: 0x06003EB2 RID: 16050 RVA: 0x00104AF4 File Offset: 0x00102CF4
		internal RegexPrefix(string prefix, bool ci)
		{
			this._prefix = prefix;
			this._caseInsensitive = ci;
		}

		// Token: 0x17000EB5 RID: 3765
		// (get) Token: 0x06003EB3 RID: 16051 RVA: 0x00104B0A File Offset: 0x00102D0A
		internal string Prefix
		{
			get
			{
				return this._prefix;
			}
		}

		// Token: 0x17000EB6 RID: 3766
		// (get) Token: 0x06003EB4 RID: 16052 RVA: 0x00104B12 File Offset: 0x00102D12
		internal bool CaseInsensitive
		{
			get
			{
				return this._caseInsensitive;
			}
		}

		// Token: 0x17000EB7 RID: 3767
		// (get) Token: 0x06003EB5 RID: 16053 RVA: 0x00104B1A File Offset: 0x00102D1A
		internal static RegexPrefix Empty
		{
			get
			{
				return RegexPrefix._empty;
			}
		}

		// Token: 0x04002DB4 RID: 11700
		internal string _prefix;

		// Token: 0x04002DB5 RID: 11701
		internal bool _caseInsensitive;

		// Token: 0x04002DB6 RID: 11702
		internal static RegexPrefix _empty = new RegexPrefix(string.Empty, false);
	}
}
