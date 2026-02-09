using System;
using System.Collections;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Microsoft.Office.Core;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x02000221 RID: 545
	[Guid("000209EA-0000-0000-C000-000000000046")]
	[TypeLibType(4288)]
	[ComImport]
	public interface DiagramNodeChildren : IEnumerable
	{
		// Token: 0x17000D04 RID: 3332
		// (get) Token: 0x060019D8 RID: 6616
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000D05 RID: 3333
		// (get) Token: 0x060019D9 RID: 6617
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x060019DA RID: 6618
		[TypeLibFunc(1024)]
		[DispId(-4)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();

		// Token: 0x17000D06 RID: 3334
		// (get) Token: 0x060019DB RID: 6619
		[DispId(100)]
		object Parent { [DispId(100)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000D07 RID: 3335
		// (get) Token: 0x060019DC RID: 6620
		[DispId(101)]
		int Count { [DispId(101)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000D08 RID: 3336
		// (get) Token: 0x060019DD RID: 6621
		[DispId(103)]
		DiagramNode FirstChild { [DispId(103)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000D09 RID: 3337
		// (get) Token: 0x060019DE RID: 6622
		[DispId(104)]
		DiagramNode LastChild { [DispId(104)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000D0A RID: 3338
		[DispId(0)]
		DiagramNode this[[MarshalAs(UnmanagedType.Struct)] [In] ref object Index]
		{
			[DispId(0)]
			[MethodImpl(MethodImplOptions.InternalCall)]
			[return: MarshalAs(UnmanagedType.Interface)]
			get;
		}

		// Token: 0x060019E0 RID: 6624
		[DispId(10)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		DiagramNode AddNode([MarshalAs(UnmanagedType.Struct)] [In] ref object Index = -1, [In] MsoDiagramNodeType NodeType = MsoDiagramNodeType.msoDiagramNode);

		// Token: 0x060019E1 RID: 6625
		[DispId(11)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SelectAll();
	}
}
