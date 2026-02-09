using System;
using System.Collections;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Core
{
	// Token: 0x020000CB RID: 203
	[Guid("000C036E-0000-0000-C000-000000000046")]
	[TypeLibType(4304)]
	[DefaultMember("Item")]
	[ComImport]
	public interface DiagramNodes : _IMsoDispObj, IEnumerable
	{
		// Token: 0x17000405 RID: 1029
		// (get) Token: 0x0600074A RID: 1866
		[DispId(1610743808)]
		object Application { [DispId(1610743808)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000406 RID: 1030
		// (get) Token: 0x0600074B RID: 1867
		[DispId(1610743809)]
		int Creator { [DispId(1610743809)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x0600074C RID: 1868
		[DispId(-4)]
		[TypeLibFunc(1024)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();

		// Token: 0x0600074D RID: 1869
		[DispId(0)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		DiagramNode Item([MarshalAs(UnmanagedType.Struct)] [In] object Index);

		// Token: 0x0600074E RID: 1870
		[DispId(10)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SelectAll();

		// Token: 0x17000407 RID: 1031
		// (get) Token: 0x0600074F RID: 1871
		[DispId(100)]
		object Parent { [DispId(100)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000408 RID: 1032
		// (get) Token: 0x06000750 RID: 1872
		[DispId(101)]
		int Count { [DispId(101)] [MethodImpl(MethodImplOptions.InternalCall)] get; }
	}
}
