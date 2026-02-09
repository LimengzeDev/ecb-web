using System;

namespace System.Runtime.InteropServices.ComTypes
{
	// Token: 0x020003E3 RID: 995
	[Guid("00000103-0000-0000-C000-000000000046")]
	[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
	[ComImport]
	public interface IEnumSTATDATA
	{
		// Token: 0x06002609 RID: 9737
		[PreserveSig]
		int Next(int celt, [MarshalAs(UnmanagedType.LPArray, SizeParamIndex = 0)] [Out] STATDATA[] rgelt, [MarshalAs(UnmanagedType.LPArray, SizeConst = 1)] [Out] int[] pceltFetched);

		// Token: 0x0600260A RID: 9738
		[PreserveSig]
		int Skip(int celt);

		// Token: 0x0600260B RID: 9739
		[PreserveSig]
		int Reset();

		// Token: 0x0600260C RID: 9740
		void Clone(out IEnumSTATDATA newEnum);
	}
}
