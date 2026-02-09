using System;
using System.Collections;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Core
{
	// Token: 0x020000CC RID: 204
	[TypeLibType(4304)]
	[DefaultMember("Item")]
	[Guid("000C036F-0000-0000-C000-000000000046")]
	[ComImport]
	public interface DiagramNodeChildren : _IMsoDispObj, IEnumerable
	{
		// Token: 0x17000409 RID: 1033
		// (get) Token: 0x06000751 RID: 1873
		[DispId(1610743808)]
		object Application { [DispId(1610743808)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x1700040A RID: 1034
		// (get) Token: 0x06000752 RID: 1874
		[DispId(1610743809)]
		int Creator { [DispId(1610743809)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x06000753 RID: 1875
		[TypeLibFunc(1024)]
		[DispId(-4)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();

		// Token: 0x06000754 RID: 1876
		[DispId(0)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		DiagramNode Item([MarshalAs(UnmanagedType.Struct)] [In] object Index);

		// Token: 0x06000755 RID: 1877
		[DispId(10)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		DiagramNode AddNode([MarshalAs(UnmanagedType.Struct)] [In] object Index = -1, [In] MsoDiagramNodeType NodeType = MsoDiagramNodeType.msoDiagramNode);

		// Token: 0x06000756 RID: 1878
		[DispId(11)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SelectAll();

		// Token: 0x1700040B RID: 1035
		// (get) Token: 0x06000757 RID: 1879
		[DispId(100)]
		object Parent { [DispId(100)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x1700040C RID: 1036
		// (get) Token: 0x06000758 RID: 1880
		[DispId(101)]
		int Count { [DispId(101)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700040D RID: 1037
		// (get) Token: 0x06000759 RID: 1881
		[DispId(103)]
		DiagramNode FirstChild { [DispId(103)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700040E RID: 1038
		// (get) Token: 0x0600075A RID: 1882
		[DispId(104)]
		DiagramNode LastChild { [DispId(104)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }
	}
}
