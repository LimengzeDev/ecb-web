using System;
using System.Collections;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Core
{
	// Token: 0x020000A5 RID: 165
	[DefaultMember("Item")]
	[TypeLibType(4304)]
	[Guid("000C0357-0000-0000-C000-000000000046")]
	[ComImport]
	public interface HTMLProjectItems : _IMsoDispObj, IEnumerable
	{
		// Token: 0x17000398 RID: 920
		// (get) Token: 0x0600069A RID: 1690
		[DispId(1610743808)]
		object Application { [DispId(1610743808)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000399 RID: 921
		// (get) Token: 0x0600069B RID: 1691
		[DispId(1610743809)]
		int Creator { [DispId(1610743809)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x0600069C RID: 1692
		[DispId(0)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		HTMLProjectItem Item([MarshalAs(UnmanagedType.Struct)] [In] ref object Index);

		// Token: 0x1700039A RID: 922
		// (get) Token: 0x0600069D RID: 1693
		[DispId(1)]
		int Count { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x0600069E RID: 1694
		[TypeLibFunc(1025)]
		[DispId(-4)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();

		// Token: 0x1700039B RID: 923
		// (get) Token: 0x0600069F RID: 1695
		[DispId(2)]
		object Parent { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }
	}
}
