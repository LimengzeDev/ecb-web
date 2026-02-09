using System;
using System.Text.RegularExpressions;

namespace System.Web.Util
{
	// Token: 0x0200022D RID: 557
	internal abstract class WildcardPath : Wildcard
	{
		// Token: 0x06001A7E RID: 6782 RVA: 0x000534D3 File Offset: 0x000516D3
		internal WildcardPath(string pattern, bool caseInsensitive) : base(pattern, caseInsensitive)
		{
		}

		// Token: 0x06001A7F RID: 6783 RVA: 0x000534DD File Offset: 0x000516DD
		internal bool IsSuffix(string input)
		{
			this.EnsureSuffix();
			return this._suffix.IsMatch(input);
		}

		// Token: 0x06001A80 RID: 6784 RVA: 0x000534F1 File Offset: 0x000516F1
		protected void EnsureSuffix()
		{
			if (this._suffix != null)
			{
				return;
			}
			this._suffix = this.SuffixFromWildcard(this._pattern, this._caseInsensitive);
		}

		// Token: 0x06001A81 RID: 6785
		protected abstract Regex SuffixFromWildcard(string pattern, bool caseInsensitive);

		// Token: 0x06001A82 RID: 6786
		protected abstract Regex[][] DirsFromWildcard(string pattern);

		// Token: 0x06001A83 RID: 6787
		protected abstract string[] SplitDirs(string input);

		// Token: 0x04001841 RID: 6209
		private Regex _suffix;
	}
}
