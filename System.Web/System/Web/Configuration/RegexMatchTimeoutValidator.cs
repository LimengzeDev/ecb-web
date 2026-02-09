using System;
using System.Configuration;

namespace System.Web.Configuration
{
	// Token: 0x020006C8 RID: 1736
	internal sealed class RegexMatchTimeoutValidator : TimeSpanValidator
	{
		// Token: 0x060053D4 RID: 21460 RVA: 0x0012670F File Offset: 0x0012490F
		public RegexMatchTimeoutValidator() : base(RegexMatchTimeoutValidator._minValue, RegexMatchTimeoutValidator._maxValue)
		{
		}

		// Token: 0x04002C12 RID: 11282
		private static readonly TimeSpan _minValue = TimeSpan.Zero;

		// Token: 0x04002C13 RID: 11283
		private static readonly TimeSpan _maxValue = TimeSpan.FromMilliseconds(2147483646.0);
	}
}
