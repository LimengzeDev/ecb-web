using System;
using System.Collections;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x02000229 RID: 553
	[TypeLibType(4288)]
	[Guid("07B7CC7E-E66C-11D3-9454-00105AA31A08")]
	[ComImport]
	public interface StyleSheets : IEnumerable
	{
		// Token: 0x17000D3A RID: 3386
		// (get) Token: 0x06001A25 RID: 6693
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000D3B RID: 3387
		// (get) Token: 0x06001A26 RID: 6694
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000D3C RID: 3388
		// (get) Token: 0x06001A27 RID: 6695
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x06001A28 RID: 6696
		[DispId(-4)]
		[TypeLibFunc(1024)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();

		// Token: 0x17000D3D RID: 3389
		// (get) Token: 0x06001A29 RID: 6697
		[DispId(1)]
		int Count { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000D3E RID: 3390
		[DispId(0)]
		StyleSheet this[[MarshalAs(UnmanagedType.Struct)] [In] ref object Index]
		{
			[DispId(0)]
			[MethodImpl(MethodImplOptions.InternalCall)]
			[return: MarshalAs(UnmanagedType.Interface)]
			get;
		}

		// Token: 0x06001A2B RID: 6699
		[DispId(2)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		StyleSheet Add([MarshalAs(UnmanagedType.BStr)] [In] string FileName, [In] WdStyleSheetLinkType LinkType, [MarshalAs(UnmanagedType.BStr)] [In] string Title, [In] WdStyleSheetPrecedence Precedence);
	}
}
