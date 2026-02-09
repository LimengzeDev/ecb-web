using System;
using System.Collections;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Core
{
	// Token: 0x0200012F RID: 303
	[Guid("000CDB09-0000-0000-C000-000000000046")]
	[TypeLibType(4304)]
	[ComImport]
	public interface _CustomXMLParts : _IMsoDispObj, IEnumerable
	{
		// Token: 0x170005AB RID: 1451
		// (get) Token: 0x06000A61 RID: 2657
		[DispId(1610743808)]
		object Application { [DispId(1610743808)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x170005AC RID: 1452
		// (get) Token: 0x06000A62 RID: 2658
		[DispId(1610743809)]
		int Creator { [DispId(1610743809)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170005AD RID: 1453
		// (get) Token: 0x06000A63 RID: 2659
		[DispId(1610809344)]
		object Parent { [DispId(1610809344)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x170005AE RID: 1454
		// (get) Token: 0x06000A64 RID: 2660
		[DispId(1610809345)]
		int Count { [DispId(1610809345)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170005AF RID: 1455
		[DispId(0)]
		CustomXMLPart this[[MarshalAs(UnmanagedType.Struct)] [In] object Index]
		{
			[DispId(0)]
			[MethodImpl(MethodImplOptions.InternalCall)]
			[return: MarshalAs(UnmanagedType.Interface)]
			get;
		}

		// Token: 0x06000A66 RID: 2662
		[DispId(1610809347)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		CustomXMLPart Add([MarshalAs(UnmanagedType.BStr)] [In] string XML = "", [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object SchemaCollection);

		// Token: 0x06000A67 RID: 2663
		[DispId(1610809348)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		CustomXMLPart SelectByID([MarshalAs(UnmanagedType.BStr)] [In] string Id);

		// Token: 0x06000A68 RID: 2664
		[DispId(1610809349)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		CustomXMLParts SelectByNamespace([MarshalAs(UnmanagedType.BStr)] [In] string NamespaceURI);

		// Token: 0x06000A69 RID: 2665
		[TypeLibFunc(1024)]
		[DispId(-4)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();
	}
}
