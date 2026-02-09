using System;
using System.Runtime.InteropServices;

namespace System.ComponentModel.Design
{
	// Token: 0x020005FB RID: 1531
	[Flags]
	[ComVisible(true)]
	public enum SelectionTypes
	{
		// Token: 0x04002AF7 RID: 10999
		Auto = 1,
		// Token: 0x04002AF8 RID: 11000
		[Obsolete("This value has been deprecated. Use SelectionTypes.Auto instead.  http://go.microsoft.com/fwlink/?linkid=14202")]
		Normal = 1,
		// Token: 0x04002AF9 RID: 11001
		Replace = 2,
		// Token: 0x04002AFA RID: 11002
		[Obsolete("This value has been deprecated.  It is no longer supported. http://go.microsoft.com/fwlink/?linkid=14202")]
		MouseDown = 4,
		// Token: 0x04002AFB RID: 11003
		[Obsolete("This value has been deprecated.  It is no longer supported. http://go.microsoft.com/fwlink/?linkid=14202")]
		MouseUp = 8,
		// Token: 0x04002AFC RID: 11004
		[Obsolete("This value has been deprecated. Use SelectionTypes.Primary instead.  http://go.microsoft.com/fwlink/?linkid=14202")]
		Click = 16,
		// Token: 0x04002AFD RID: 11005
		Primary = 16,
		// Token: 0x04002AFE RID: 11006
		Toggle = 32,
		// Token: 0x04002AFF RID: 11007
		Add = 64,
		// Token: 0x04002B00 RID: 11008
		Remove = 128,
		// Token: 0x04002B01 RID: 11009
		[Obsolete("This value has been deprecated. Use Enum class methods to determine valid values, or use a type converter. http://go.microsoft.com/fwlink/?linkid=14202")]
		Valid = 31
	}
}
