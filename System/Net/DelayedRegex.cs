using System;
using System.Text.RegularExpressions;

namespace System.Net
{
	// Token: 0x02000186 RID: 390
	[Serializable]
	internal class DelayedRegex
	{
		// Token: 0x06000E73 RID: 3699 RVA: 0x0004B8E4 File Offset: 0x00049AE4
		internal DelayedRegex(string regexString)
		{
			if (regexString == null)
			{
				throw new ArgumentNullException("regexString");
			}
			this._AsString = regexString;
		}

		// Token: 0x06000E74 RID: 3700 RVA: 0x0004B901 File Offset: 0x00049B01
		internal DelayedRegex(Regex regex)
		{
			if (regex == null)
			{
				throw new ArgumentNullException("regex");
			}
			this._AsRegex = regex;
		}

		// Token: 0x17000331 RID: 817
		// (get) Token: 0x06000E75 RID: 3701 RVA: 0x0004B91E File Offset: 0x00049B1E
		internal Regex AsRegex
		{
			get
			{
				if (this._AsRegex == null)
				{
					this._AsRegex = new Regex(this._AsString + "[/]?", RegexOptions.IgnoreCase | RegexOptions.Compiled | RegexOptions.Singleline | RegexOptions.CultureInvariant);
				}
				return this._AsRegex;
			}
		}

		// Token: 0x06000E76 RID: 3702 RVA: 0x0004B950 File Offset: 0x00049B50
		public override string ToString()
		{
			if (this._AsString == null)
			{
				return this._AsString = this._AsRegex.ToString();
			}
			return this._AsString;
		}

		// Token: 0x0400125D RID: 4701
		private Regex _AsRegex;

		// Token: 0x0400125E RID: 4702
		private string _AsString;
	}
}
