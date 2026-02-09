using System;
using System.Collections;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x02000222 RID: 546
	[Guid("000209EB-0000-0000-C000-000000000046")]
	[TypeLibType(4288)]
	[ComImport]
	public interface DiagramNodes : IEnumerable
	{
		// Token: 0x17000D0B RID: 3339
		// (get) Token: 0x060019E2 RID: 6626
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000D0C RID: 3340
		// (get) Token: 0x060019E3 RID: 6627
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x060019E4 RID: 6628
		[DispId(-4)]
		[TypeLibFunc(1024)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();

		// Token: 0x17000D0D RID: 3341
		// (get) Token: 0x060019E5 RID: 6629
		[DispId(100)]
		object Parent { [DispId(100)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000D0E RID: 3342
		// (get) Token: 0x060019E6 RID: 6630
		[DispId(101)]
		int Count { [DispId(101)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000D0F RID: 3343
		[DispId(0)]
		DiagramNode this[[MarshalAs(UnmanagedType.Struct)] [In] ref object Index]
		{
			[DispId(0)]
			[MethodImpl(MethodImplOptions.InternalCall)]
			[return: MarshalAs(UnmanagedType.Interface)]
			get;
		}

		// Token: 0x060019E8 RID: 6632
		[DispId(10)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SelectAll();
	}
}
