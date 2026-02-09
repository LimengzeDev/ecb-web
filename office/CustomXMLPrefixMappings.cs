using System;
using System.Collections;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Core
{
	// Token: 0x0200011D RID: 285
	[TypeLibType(4288)]
	[Guid("000CDB00-0000-0000-C000-000000000046")]
	[ComImport]
	public interface CustomXMLPrefixMappings : _IMsoDispObj, IEnumerable
	{
		// Token: 0x1700055A RID: 1370
		// (get) Token: 0x060009C9 RID: 2505
		[DispId(1610743808)]
		object Application { [DispId(1610743808)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x1700055B RID: 1371
		// (get) Token: 0x060009CA RID: 2506
		[DispId(1610743809)]
		int Creator { [DispId(1610743809)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700055C RID: 1372
		// (get) Token: 0x060009CB RID: 2507
		[DispId(1610809344)]
		object Parent { [DispId(1610809344)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x1700055D RID: 1373
		// (get) Token: 0x060009CC RID: 2508
		[DispId(1610809345)]
		int Count { [DispId(1610809345)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700055E RID: 1374
		[DispId(0)]
		CustomXMLPrefixMapping this[[MarshalAs(UnmanagedType.Struct)] [In] object Index]
		{
			[DispId(0)]
			[MethodImpl(MethodImplOptions.InternalCall)]
			[return: MarshalAs(UnmanagedType.Interface)]
			get;
		}

		// Token: 0x060009CE RID: 2510
		[DispId(1610809347)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void AddNamespace([MarshalAs(UnmanagedType.BStr)] [In] string Prefix, [MarshalAs(UnmanagedType.BStr)] [In] string NamespaceURI);

		// Token: 0x060009CF RID: 2511
		[DispId(1610809348)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		string LookupNamespace([MarshalAs(UnmanagedType.BStr)] [In] string Prefix);

		// Token: 0x060009D0 RID: 2512
		[DispId(1610809349)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		string LookupPrefix([MarshalAs(UnmanagedType.BStr)] [In] string NamespaceURI);

		// Token: 0x060009D1 RID: 2513
		[DispId(-4)]
		[TypeLibFunc(1024)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();
	}
}
