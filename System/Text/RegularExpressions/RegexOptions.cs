using System;

namespace System.Text.RegularExpressions
{
	// Token: 0x020006A0 RID: 1696
	[Flags]
	[__DynamicallyInvokable]
	public enum RegexOptions
	{
		// Token: 0x04002E14 RID: 11796
		[__DynamicallyInvokable]
		None = 0,
		// Token: 0x04002E15 RID: 11797
		[__DynamicallyInvokable]
		IgnoreCase = 1,
		// Token: 0x04002E16 RID: 11798
		[__DynamicallyInvokable]
		Multiline = 2,
		// Token: 0x04002E17 RID: 11799
		[__DynamicallyInvokable]
		ExplicitCapture = 4,
		// Token: 0x04002E18 RID: 11800
		[__DynamicallyInvokable]
		Compiled = 8,
		// Token: 0x04002E19 RID: 11801
		[__DynamicallyInvokable]
		Singleline = 16,
		// Token: 0x04002E1A RID: 11802
		[__DynamicallyInvokable]
		IgnorePatternWhitespace = 32,
		// Token: 0x04002E1B RID: 11803
		[__DynamicallyInvokable]
		RightToLeft = 64,
		// Token: 0x04002E1C RID: 11804
		[__DynamicallyInvokable]
		ECMAScript = 256,
		// Token: 0x04002E1D RID: 11805
		[__DynamicallyInvokable]
		CultureInvariant = 512
	}
}
