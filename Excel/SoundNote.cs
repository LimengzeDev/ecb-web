using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Excel
{
	// Token: 0x020001F5 RID: 501
	[TypeLibType(4096)]
	[Guid("0002087B-0000-0000-C000-000000000046")]
	[InterfaceType(2)]
	[ComImport]
	public interface SoundNote
	{
		// Token: 0x1700123B RID: 4667
		// (get) Token: 0x0600249C RID: 9372
		[DispId(148)]
		Application Application { [DispId(148)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700123C RID: 4668
		// (get) Token: 0x0600249D RID: 9373
		[DispId(149)]
		XlCreator Creator { [DispId(149)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700123D RID: 4669
		// (get) Token: 0x0600249E RID: 9374
		[DispId(150)]
		object Parent { [DispId(150)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x0600249F RID: 9375
		[DispId(117)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Delete();

		// Token: 0x060024A0 RID: 9376
		[DispId(917)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Import([MarshalAs(UnmanagedType.BStr)] [In] string Filename);

		// Token: 0x060024A1 RID: 9377
		[DispId(918)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Play();

		// Token: 0x060024A2 RID: 9378
		[DispId(919)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Record();
	}
}
