using System;
using System.ComponentModel;

namespace System.Text.RegularExpressions
{
	// Token: 0x020006A4 RID: 1700
	[EditorBrowsable(EditorBrowsableState.Never)]
	public abstract class RegexRunnerFactory
	{
		// Token: 0x06003FAB RID: 16299
		protected internal abstract RegexRunner CreateInstance();
	}
}
