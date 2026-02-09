using System;
using System.Collections;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Core
{
	// Token: 0x0200011F RID: 287
	[TypeLibType(4288)]
	[Guid("000CDB02-0000-0000-C000-000000000046")]
	[ComImport]
	public interface _CustomXMLSchemaCollection : _IMsoDispObj, IEnumerable
	{
		// Token: 0x17000564 RID: 1380
		// (get) Token: 0x060009D9 RID: 2521
		[DispId(1610743808)]
		object Application { [DispId(1610743808)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000565 RID: 1381
		// (get) Token: 0x060009DA RID: 2522
		[DispId(1610743809)]
		int Creator { [DispId(1610743809)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000566 RID: 1382
		// (get) Token: 0x060009DB RID: 2523
		[DispId(1610809344)]
		object Parent { [DispId(1610809344)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000567 RID: 1383
		// (get) Token: 0x060009DC RID: 2524
		[DispId(1610809345)]
		int Count { [DispId(1610809345)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000568 RID: 1384
		[DispId(0)]
		CustomXMLSchema this[[MarshalAs(UnmanagedType.Struct)] [In] object Index]
		{
			[DispId(0)]
			[MethodImpl(MethodImplOptions.InternalCall)]
			[return: MarshalAs(UnmanagedType.Interface)]
			get;
		}

		// Token: 0x17000569 RID: 1385
		// (get) Token: 0x060009DE RID: 2526
		[DispId(1610809347)]
		string NamespaceURI { [DispId(1610809347)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x060009DF RID: 2527
		[DispId(1610809348)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		CustomXMLSchema Add([MarshalAs(UnmanagedType.BStr)] [In] string NamespaceURI = "", [MarshalAs(UnmanagedType.BStr)] [In] string Alias = "", [MarshalAs(UnmanagedType.BStr)] [In] string FileName = "", [In] bool InstallForAllUsers = false);

		// Token: 0x060009E0 RID: 2528
		[DispId(1610809349)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void AddCollection([MarshalAs(UnmanagedType.Interface)] [In] CustomXMLSchemaCollection SchemaCollection);

		// Token: 0x060009E1 RID: 2529
		[DispId(1610809350)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		bool Validate();

		// Token: 0x060009E2 RID: 2530
		[TypeLibFunc(1024)]
		[DispId(-4)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();
	}
}
