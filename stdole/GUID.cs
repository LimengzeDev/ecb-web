using System;
using System.Runtime.InteropServices;

namespace stdole
{
	// Token: 0x02000002 RID: 2
	[TypeLibType(16)]
	[StructLayout(LayoutKind.Sequential, Pack = 4)]
	public struct GUID
	{
		// Token: 0x04000001 RID: 1
		public uint Data1;

		// Token: 0x04000002 RID: 2
		public ushort Data2;

		// Token: 0x04000003 RID: 3
		public ushort Data3;

		// Token: 0x04000004 RID: 4
		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 8)]
		public byte[] Data4;
	}
}
