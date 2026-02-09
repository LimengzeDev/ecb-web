using System;
using System.ComponentModel;

namespace Microsoft.CSharp.RuntimeBinder
{
	// Token: 0x02000004 RID: 4
	[Flags]
	[EditorBrowsable(EditorBrowsableState.Never)]
	public enum CSharpArgumentInfoFlags
	{
		// Token: 0x04000002 RID: 2
		None = 0,
		// Token: 0x04000003 RID: 3
		UseCompileTimeType = 1,
		// Token: 0x04000004 RID: 4
		Constant = 2,
		// Token: 0x04000005 RID: 5
		NamedArgument = 4,
		// Token: 0x04000006 RID: 6
		IsRef = 8,
		// Token: 0x04000007 RID: 7
		IsOut = 16,
		// Token: 0x04000008 RID: 8
		IsStaticType = 32
	}
}
