using System;
using System.Text.RegularExpressions;

namespace System.Web.Configuration
{
	// Token: 0x020006D1 RID: 1745
	internal class DelayedRegex
	{
		// Token: 0x0600540E RID: 21518 RVA: 0x00126D7A File Offset: 0x00124F7A
		internal DelayedRegex(string s)
		{
			this._regex = null;
			this._regstring = s;
		}

		// Token: 0x0600540F RID: 21519 RVA: 0x00126D90 File Offset: 0x00124F90
		internal Match Match(string s)
		{
			this.EnsureRegex();
			return this._regex.Match(s);
		}

		// Token: 0x06005410 RID: 21520 RVA: 0x00126DA4 File Offset: 0x00124FA4
		internal int GroupNumberFromName(string name)
		{
			this.EnsureRegex();
			return this._regex.GroupNumberFromName(name);
		}

		// Token: 0x06005411 RID: 21521 RVA: 0x00126DB8 File Offset: 0x00124FB8
		internal void EnsureRegex()
		{
			string regstring = this._regstring;
			if (this._regex == null)
			{
				this._regex = new Regex(regstring);
				this._regstring = null;
			}
		}

		// Token: 0x04002C34 RID: 11316
		private string _regstring;

		// Token: 0x04002C35 RID: 11317
		private Regex _regex;
	}
}
