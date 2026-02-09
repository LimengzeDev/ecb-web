using System;
using System.Text.RegularExpressions;

namespace System.Web.Configuration
{
	// Token: 0x020006B6 RID: 1718
	internal class CheckPair
	{
		// Token: 0x0600532B RID: 21291 RVA: 0x00124760 File Offset: 0x00122960
		internal CheckPair(string header, string match, bool nonMatch)
		{
			this._header = header;
			this._match = match;
			this._nonMatch = nonMatch;
			Regex regex = new Regex(match);
		}

		// Token: 0x0600532C RID: 21292 RVA: 0x00124790 File Offset: 0x00122990
		internal CheckPair(string header, string match)
		{
			this._header = header;
			this._match = match;
			this._nonMatch = false;
			Regex regex = new Regex(match);
		}

		// Token: 0x170017A7 RID: 6055
		// (get) Token: 0x0600532D RID: 21293 RVA: 0x001247BF File Offset: 0x001229BF
		public string Header
		{
			get
			{
				return this._header;
			}
		}

		// Token: 0x170017A8 RID: 6056
		// (get) Token: 0x0600532E RID: 21294 RVA: 0x001247C7 File Offset: 0x001229C7
		public string MatchString
		{
			get
			{
				return this._match;
			}
		}

		// Token: 0x170017A9 RID: 6057
		// (get) Token: 0x0600532F RID: 21295 RVA: 0x001247CF File Offset: 0x001229CF
		public bool NonMatch
		{
			get
			{
				return this._nonMatch;
			}
		}

		// Token: 0x04002BA0 RID: 11168
		private string _header;

		// Token: 0x04002BA1 RID: 11169
		private string _match;

		// Token: 0x04002BA2 RID: 11170
		private bool _nonMatch;
	}
}
