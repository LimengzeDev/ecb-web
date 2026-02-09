using System;
using System.Collections;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x0200012E RID: 302
	[TypeLibType(4288)]
	[Guid("00020978-0000-0000-C000-000000000046")]
	[ComImport]
	public interface CaptionLabels : IEnumerable
	{
		// Token: 0x170006C4 RID: 1732
		// (get) Token: 0x06000CBC RID: 3260
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170006C5 RID: 1733
		// (get) Token: 0x06000CBD RID: 3261
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170006C6 RID: 1734
		// (get) Token: 0x06000CBE RID: 3262
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x06000CBF RID: 3263
		[DispId(-4)]
		[TypeLibFunc(1024)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();

		// Token: 0x170006C7 RID: 1735
		// (get) Token: 0x06000CC0 RID: 3264
		[DispId(1)]
		int Count { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170006C8 RID: 1736
		[DispId(0)]
		CaptionLabel this[[MarshalAs(UnmanagedType.Struct)] [In] ref object Index]
		{
			[DispId(0)]
			[MethodImpl(MethodImplOptions.InternalCall)]
			[return: MarshalAs(UnmanagedType.Interface)]
			get;
		}

		// Token: 0x06000CC2 RID: 3266
		[DispId(100)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		CaptionLabel Add([MarshalAs(UnmanagedType.BStr)] [In] string Name);
	}
}
