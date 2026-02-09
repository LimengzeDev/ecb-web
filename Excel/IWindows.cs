using System;
using System.Collections;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Excel
{
	// Token: 0x020000D7 RID: 215
	[TypeLibType(4112)]
	[Guid("00020892-0001-0000-C000-000000000046")]
	[ComImport]
	public interface IWindows : IEnumerable
	{
		// Token: 0x170000D0 RID: 208
		// (get) Token: 0x06000185 RID: 389
		[DispId(148)]
		Application Application { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170000D1 RID: 209
		// (get) Token: 0x06000186 RID: 390
		[DispId(149)]
		XlCreator Creator { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170000D2 RID: 210
		// (get) Token: 0x06000187 RID: 391
		[DispId(150)]
		object Parent { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x06000188 RID: 392
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Arrange([In] XlArrangeStyle ArrangeStyle = XlArrangeStyle.xlArrangeStyleTiled, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ActiveWorkbook, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object SyncHorizontal, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object SyncVertical);

		// Token: 0x170000D3 RID: 211
		// (get) Token: 0x06000189 RID: 393
		[DispId(118)]
		int Count { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170000D4 RID: 212
		// (get) Token: 0x0600018A RID: 394
		[DispId(170)]
		Window Item { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x0600018B RID: 395
		[TypeLibFunc(1024)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();

		// Token: 0x170000D5 RID: 213
		[DispId(0)]
		[IndexerName("_Default")]
		Window this[[MarshalAs(UnmanagedType.Struct)] [In] object Index]
		{
			[TypeLibFunc(1024)]
			[MethodImpl(MethodImplOptions.InternalCall)]
			[return: MarshalAs(UnmanagedType.Interface)]
			get;
		}

		// Token: 0x0600018D RID: 397
		[MethodImpl(MethodImplOptions.InternalCall)]
		bool CompareSideBySideWith([MarshalAs(UnmanagedType.Struct)] [In] object WindowName);

		// Token: 0x0600018E RID: 398
		[MethodImpl(MethodImplOptions.InternalCall)]
		bool BreakSideBySide();

		// Token: 0x170000D6 RID: 214
		// (get) Token: 0x0600018F RID: 399
		// (set) Token: 0x06000190 RID: 400
		[DispId(2249)]
		bool SyncScrollingSideBySide { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06000191 RID: 401
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ResetPositionsSideBySide();
	}
}
