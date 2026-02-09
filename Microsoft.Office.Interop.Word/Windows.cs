using System;
using System.Collections;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x020000D3 RID: 211
	[TypeLibType(4288)]
	[Guid("00020961-0000-0000-C000-000000000046")]
	[ComImport]
	public interface Windows : IEnumerable
	{
		// Token: 0x0600036B RID: 875
		[TypeLibFunc(1024)]
		[DispId(-4)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();

		// Token: 0x170001D9 RID: 473
		// (get) Token: 0x0600036C RID: 876
		[DispId(2)]
		int Count { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170001DA RID: 474
		// (get) Token: 0x0600036D RID: 877
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170001DB RID: 475
		// (get) Token: 0x0600036E RID: 878
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170001DC RID: 476
		// (get) Token: 0x0600036F RID: 879
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x170001DD RID: 477
		[DispId(0)]
		Window this[[MarshalAs(UnmanagedType.Struct)] [In] ref object Index]
		{
			[DispId(0)]
			[MethodImpl(MethodImplOptions.InternalCall)]
			[return: MarshalAs(UnmanagedType.Interface)]
			get;
		}

		// Token: 0x06000371 RID: 881
		[DispId(10)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Window Add([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Window);

		// Token: 0x06000372 RID: 882
		[DispId(11)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Arrange([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ArrangeStyle);

		// Token: 0x06000373 RID: 883
		[DispId(12)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		bool CompareSideBySideWith([MarshalAs(UnmanagedType.Struct)] [In] ref object Document);

		// Token: 0x06000374 RID: 884
		[DispId(13)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		bool BreakSideBySide();

		// Token: 0x06000375 RID: 885
		[DispId(14)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ResetPositionsSideBySide();

		// Token: 0x170001DE RID: 478
		// (get) Token: 0x06000376 RID: 886
		// (set) Token: 0x06000377 RID: 887
		[DispId(1003)]
		bool SyncScrollingSideBySide { [DispId(1003)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1003)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }
	}
}
