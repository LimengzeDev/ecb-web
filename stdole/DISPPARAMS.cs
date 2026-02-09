using System;
using System.Runtime.InteropServices;

namespace stdole
{
	// Token: 0x02000003 RID: 3
	[ComConversionLoss]
	[TypeLibType(512)]
	[StructLayout(LayoutKind.Sequential, Pack = 4)]
	public struct DISPPARAMS
	{
		// Token: 0x04000005 RID: 5
		[ComConversionLoss]
		public IntPtr rgvarg;

		// Token: 0x04000006 RID: 6
		[ComConversionLoss]
		public IntPtr rgdispidNamedArgs;

		// Token: 0x04000007 RID: 7
		public uint cArgs;

		// Token: 0x04000008 RID: 8
		public uint cNamedArgs;
	}
}
