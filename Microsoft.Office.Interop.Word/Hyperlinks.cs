using System;
using System.Collections;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x02000152 RID: 338
	[TypeLibType(4288)]
	[Guid("0002099C-0000-0000-C000-000000000046")]
	[ComImport]
	public interface Hyperlinks : IEnumerable
	{
		// Token: 0x170007D2 RID: 2002
		// (get) Token: 0x06000E4C RID: 3660
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170007D3 RID: 2003
		// (get) Token: 0x06000E4D RID: 3661
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170007D4 RID: 2004
		// (get) Token: 0x06000E4E RID: 3662
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x170007D5 RID: 2005
		// (get) Token: 0x06000E4F RID: 3663
		[DispId(1)]
		int Count { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x06000E50 RID: 3664
		[TypeLibFunc(1024)]
		[DispId(-4)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();

		// Token: 0x170007D6 RID: 2006
		[DispId(0)]
		Hyperlink this[[MarshalAs(UnmanagedType.Struct)] [In] ref object Index]
		{
			[DispId(0)]
			[MethodImpl(MethodImplOptions.InternalCall)]
			[return: MarshalAs(UnmanagedType.Interface)]
			get;
		}

		// Token: 0x06000E52 RID: 3666
		[TypeLibFunc(64)]
		[DispId(100)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Hyperlink _Add([MarshalAs(UnmanagedType.IDispatch)] [In] object Anchor, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Address, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object SubAddress);

		// Token: 0x06000E53 RID: 3667
		[DispId(101)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Hyperlink Add([MarshalAs(UnmanagedType.IDispatch)] [In] object Anchor, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Address, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object SubAddress, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ScreenTip, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object TextToDisplay, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Target);
	}
}
