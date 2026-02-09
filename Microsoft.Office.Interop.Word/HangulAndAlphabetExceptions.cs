using System;
using System.Collections;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x0200016D RID: 365
	[Guid("000209D1-0000-0000-C000-000000000046")]
	[TypeLibType(4288)]
	[ComImport]
	public interface HangulAndAlphabetExceptions : IEnumerable
	{
		// Token: 0x17000A09 RID: 2569
		// (get) Token: 0x06001261 RID: 4705
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000A0A RID: 2570
		// (get) Token: 0x06001262 RID: 4706
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000A0B RID: 2571
		// (get) Token: 0x06001263 RID: 4707
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x06001264 RID: 4708
		[DispId(-4)]
		[TypeLibFunc(1024)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();

		// Token: 0x17000A0C RID: 2572
		// (get) Token: 0x06001265 RID: 4709
		[DispId(1)]
		int Count { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000A0D RID: 2573
		[DispId(0)]
		HangulAndAlphabetException this[[MarshalAs(UnmanagedType.Struct)] [In] ref object Index]
		{
			[DispId(0)]
			[MethodImpl(MethodImplOptions.InternalCall)]
			[return: MarshalAs(UnmanagedType.Interface)]
			get;
		}

		// Token: 0x06001267 RID: 4711
		[DispId(101)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		HangulAndAlphabetException Add([MarshalAs(UnmanagedType.BStr)] [In] string Name);
	}
}
