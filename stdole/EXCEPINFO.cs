using System;
using System.Runtime.InteropServices;

namespace stdole
{
	// Token: 0x02000004 RID: 4
	[TypeLibType(512)]
	[ComConversionLoss]
	[StructLayout(LayoutKind.Sequential, Pack = 4)]
	public struct EXCEPINFO
	{
		// Token: 0x04000009 RID: 9
		public ushort wCode;

		// Token: 0x0400000A RID: 10
		public ushort wReserved;

		// Token: 0x0400000B RID: 11
		[MarshalAs(UnmanagedType.BStr)]
		public string bstrSource;

		// Token: 0x0400000C RID: 12
		[MarshalAs(UnmanagedType.BStr)]
		public string bstrDescription;

		// Token: 0x0400000D RID: 13
		[MarshalAs(UnmanagedType.BStr)]
		public string bstrHelpFile;

		// Token: 0x0400000E RID: 14
		public uint dwHelpContext;

		// Token: 0x0400000F RID: 15
		[ComConversionLoss]
		public IntPtr pvReserved;

		// Token: 0x04000010 RID: 16
		[ComConversionLoss]
		public IntPtr pfnDeferredFillIn;

		// Token: 0x04000011 RID: 17
		[MarshalAs(UnmanagedType.Error)]
		public int scode;
	}
}
