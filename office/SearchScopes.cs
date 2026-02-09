using System;
using System.Collections;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Core
{
	// Token: 0x020000C4 RID: 196
	[TypeLibType(4160)]
	[Guid("000C0366-0000-0000-C000-000000000046")]
	[ComImport]
	public interface SearchScopes : _IMsoDispObj, IEnumerable
	{
		// Token: 0x170003F9 RID: 1017
		// (get) Token: 0x06000738 RID: 1848
		[DispId(1610743808)]
		object Application { [DispId(1610743808)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x170003FA RID: 1018
		// (get) Token: 0x06000739 RID: 1849
		[DispId(1610743809)]
		int Creator { [DispId(1610743809)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170003FB RID: 1019
		[DispId(0)]
		SearchScope this[[In] int Index]
		{
			[DispId(0)]
			[MethodImpl(MethodImplOptions.InternalCall)]
			[return: MarshalAs(UnmanagedType.Interface)]
			get;
		}

		// Token: 0x170003FC RID: 1020
		// (get) Token: 0x0600073B RID: 1851
		[DispId(4)]
		int Count { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x0600073C RID: 1852
		[TypeLibFunc(1024)]
		[DispId(-4)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();
	}
}
