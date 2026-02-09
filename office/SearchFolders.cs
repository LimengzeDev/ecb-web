using System;
using System.Collections;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Core
{
	// Token: 0x020000C0 RID: 192
	[TypeLibType(4160)]
	[Guid("000C036A-0000-0000-C000-000000000046")]
	[ComImport]
	public interface SearchFolders : _IMsoDispObj, IEnumerable
	{
		// Token: 0x170003E8 RID: 1000
		// (get) Token: 0x06000722 RID: 1826
		[DispId(1610743808)]
		object Application { [DispId(1610743808)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x170003E9 RID: 1001
		// (get) Token: 0x06000723 RID: 1827
		[DispId(1610743809)]
		int Creator { [DispId(1610743809)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170003EA RID: 1002
		[DispId(0)]
		ScopeFolder this[[In] int Index]
		{
			[DispId(0)]
			[MethodImpl(MethodImplOptions.InternalCall)]
			[return: MarshalAs(UnmanagedType.Interface)]
			get;
		}

		// Token: 0x170003EB RID: 1003
		// (get) Token: 0x06000725 RID: 1829
		[DispId(2)]
		int Count { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x06000726 RID: 1830
		[DispId(3)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Add([MarshalAs(UnmanagedType.Interface)] [In] ScopeFolder ScopeFolder);

		// Token: 0x06000727 RID: 1831
		[DispId(4)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Remove([In] int Index);

		// Token: 0x06000728 RID: 1832
		[DispId(-4)]
		[TypeLibFunc(1024)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();
	}
}
