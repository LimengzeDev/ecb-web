using System;
using System.Collections;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Core
{
	// Token: 0x02000132 RID: 306
	[Guid("000CDB0C-0000-0000-C000-000000000046")]
	[ClassInterface(0)]
	[ComSourceInterfaces("Microsoft.Office.Core._CustomXMLPartsEvents\0\0")]
	[ComImport]
	public class CustomXMLPartsClass : _CustomXMLParts, CustomXMLParts, _CustomXMLPartsEvents_Event, IEnumerable
	{
		// Token: 0x06000A70 RID: 2672
		[MethodImpl(MethodImplOptions.InternalCall)]
		internal extern CustomXMLPartsClass();

		// Token: 0x170005B0 RID: 1456
		// (get) Token: 0x06000A71 RID: 2673
		[DispId(1610743808)]
		public virtual extern object Application { [DispId(1610743808)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x170005B1 RID: 1457
		// (get) Token: 0x06000A72 RID: 2674
		[DispId(1610743809)]
		public virtual extern int Creator { [DispId(1610743809)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170005B2 RID: 1458
		// (get) Token: 0x06000A73 RID: 2675
		[DispId(1610809344)]
		public virtual extern object Parent { [DispId(1610809344)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x170005B3 RID: 1459
		// (get) Token: 0x06000A74 RID: 2676
		[DispId(1610809345)]
		public virtual extern int Count { [DispId(1610809345)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170005B4 RID: 1460
		[DispId(0)]
		public virtual extern CustomXMLPart this[[MarshalAs(UnmanagedType.Struct)] [In] object Index]
		{
			[DispId(0)]
			[MethodImpl(MethodImplOptions.InternalCall)]
			[return: MarshalAs(UnmanagedType.Interface)]
			get;
		}

		// Token: 0x06000A76 RID: 2678
		[DispId(1610809347)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern CustomXMLPart Add([MarshalAs(UnmanagedType.BStr)] [In] string XML = "", [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object SchemaCollection);

		// Token: 0x06000A77 RID: 2679
		[DispId(1610809348)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern CustomXMLPart SelectByID([MarshalAs(UnmanagedType.BStr)] [In] string Id);

		// Token: 0x06000A78 RID: 2680
		[DispId(1610809349)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern CustomXMLParts SelectByNamespace([MarshalAs(UnmanagedType.BStr)] [In] string NamespaceURI);

		// Token: 0x06000A79 RID: 2681
		[TypeLibFunc(1024)]
		[DispId(-4)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		public virtual extern IEnumerator GetEnumerator();

		// Token: 0x14000011 RID: 17
		// (add) Token: 0x06000A7A RID: 2682
		// (remove) Token: 0x06000A7B RID: 2683
		public virtual extern event _CustomXMLPartsEvents_PartAfterAddEventHandler PartAfterAdd;

		// Token: 0x14000012 RID: 18
		// (add) Token: 0x06000A7C RID: 2684
		// (remove) Token: 0x06000A7D RID: 2685
		public virtual extern event _CustomXMLPartsEvents_PartBeforeDeleteEventHandler PartBeforeDelete;

		// Token: 0x14000013 RID: 19
		// (add) Token: 0x06000A7E RID: 2686
		// (remove) Token: 0x06000A7F RID: 2687
		public virtual extern event _CustomXMLPartsEvents_PartAfterLoadEventHandler PartAfterLoad;
	}
}
