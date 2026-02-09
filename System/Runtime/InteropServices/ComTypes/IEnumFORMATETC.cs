using System;

namespace System.Runtime.InteropServices.ComTypes
{
	// Token: 0x020003E2 RID: 994
	[Guid("00000103-0000-0000-C000-000000000046")]
	[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
	[__DynamicallyInvokable]
	[ComImport]
	public interface IEnumFORMATETC
	{
		// Token: 0x06002605 RID: 9733
		[__DynamicallyInvokable]
		[PreserveSig]
		int Next(int celt, [MarshalAs(UnmanagedType.LPArray, SizeParamIndex = 0)] [Out] FORMATETC[] rgelt, [MarshalAs(UnmanagedType.LPArray)] [Out] int[] pceltFetched);

		// Token: 0x06002606 RID: 9734
		[__DynamicallyInvokable]
		[PreserveSig]
		int Skip(int celt);

		// Token: 0x06002607 RID: 9735
		[__DynamicallyInvokable]
		[PreserveSig]
		int Reset();

		// Token: 0x06002608 RID: 9736
		[__DynamicallyInvokable]
		void Clone(out IEnumFORMATETC newEnum);
	}
}
