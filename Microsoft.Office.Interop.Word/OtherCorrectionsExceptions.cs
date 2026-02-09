using System;
using System.Collections;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x0200021A RID: 538
	[TypeLibType(4288)]
	[Guid("000209DF-0000-0000-C000-000000000046")]
	[ComImport]
	public interface OtherCorrectionsExceptions : IEnumerable
	{
		// Token: 0x17000CD7 RID: 3287
		// (get) Token: 0x06001992 RID: 6546
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000CD8 RID: 3288
		// (get) Token: 0x06001993 RID: 6547
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000CD9 RID: 3289
		// (get) Token: 0x06001994 RID: 6548
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x06001995 RID: 6549
		[DispId(-4)]
		[TypeLibFunc(1024)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();

		// Token: 0x17000CDA RID: 3290
		// (get) Token: 0x06001996 RID: 6550
		[DispId(1)]
		int Count { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000CDB RID: 3291
		[DispId(0)]
		OtherCorrectionsException this[[MarshalAs(UnmanagedType.Struct)] [In] ref object Index]
		{
			[DispId(0)]
			[MethodImpl(MethodImplOptions.InternalCall)]
			[return: MarshalAs(UnmanagedType.Interface)]
			get;
		}

		// Token: 0x06001998 RID: 6552
		[DispId(101)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		OtherCorrectionsException Add([MarshalAs(UnmanagedType.BStr)] [In] string Name);
	}
}
