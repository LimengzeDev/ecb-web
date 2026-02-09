using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace stdole
{
	// Token: 0x02000016 RID: 22
	[Guid("4EF6100A-AF88-11D0-9846-00C04FC29993")]
	[TypeLibType(4112)]
	[InterfaceType(2)]
	[ComImport]
	public interface FontEvents
	{
		// Token: 0x0600009C RID: 156
		[DispId(9)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void FontChanged([MarshalAs(UnmanagedType.BStr)] [In] string PropertyName);
	}
}
