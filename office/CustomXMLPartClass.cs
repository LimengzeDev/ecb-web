using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Core
{
	// Token: 0x02000129 RID: 297
	[ClassInterface(0)]
	[ComSourceInterfaces("Microsoft.Office.Core._CustomXMLPartEvents\0\0")]
	[Guid("000CDB08-0000-0000-C000-000000000046")]
	[ComImport]
	public class CustomXMLPartClass : _CustomXMLPart, CustomXMLPart, _CustomXMLPartEvents_Event
	{
		// Token: 0x06000A3C RID: 2620
		[MethodImpl(MethodImplOptions.InternalCall)]
		internal extern CustomXMLPartClass();

		// Token: 0x170005A0 RID: 1440
		// (get) Token: 0x06000A3D RID: 2621
		[DispId(1610743808)]
		public virtual extern object Application { [DispId(1610743808)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x170005A1 RID: 1441
		// (get) Token: 0x06000A3E RID: 2622
		[DispId(1610743809)]
		public virtual extern int Creator { [DispId(1610743809)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170005A2 RID: 1442
		// (get) Token: 0x06000A3F RID: 2623
		[DispId(1610809344)]
		public virtual extern object Parent { [DispId(1610809344)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x170005A3 RID: 1443
		// (get) Token: 0x06000A40 RID: 2624
		[DispId(1610809345)]
		public virtual extern CustomXMLNode DocumentElement { [DispId(1610809345)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170005A4 RID: 1444
		// (get) Token: 0x06000A41 RID: 2625
		[DispId(1610809346)]
		public virtual extern string Id { [DispId(1610809346)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x170005A5 RID: 1445
		// (get) Token: 0x06000A42 RID: 2626
		[DispId(1610809347)]
		public virtual extern string NamespaceURI { [DispId(1610809347)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x170005A6 RID: 1446
		// (get) Token: 0x06000A43 RID: 2627
		// (set) Token: 0x06000A44 RID: 2628
		[DispId(1610809348)]
		public virtual extern CustomXMLSchemaCollection SchemaCollection { [DispId(1610809348)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; [DispId(1610809348)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Interface)] [param: In] set; }

		// Token: 0x170005A7 RID: 1447
		// (get) Token: 0x06000A45 RID: 2629
		[DispId(1610809350)]
		public virtual extern CustomXMLPrefixMappings NamespaceManager { [DispId(1610809350)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170005A8 RID: 1448
		// (get) Token: 0x06000A46 RID: 2630
		[DispId(1610809351)]
		public virtual extern string XML { [DispId(1610809351)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x06000A47 RID: 2631
		[DispId(1610809352)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void AddNode([MarshalAs(UnmanagedType.Interface)] [In] CustomXMLNode Parent, [MarshalAs(UnmanagedType.BStr)] [In] string Name = "", [MarshalAs(UnmanagedType.BStr)] [In] string NamespaceURI = "", [MarshalAs(UnmanagedType.Interface)] [In] CustomXMLNode NextSibling = null, [In] MsoCustomXMLNodeType NodeType = MsoCustomXMLNodeType.msoCustomXMLNodeElement, [MarshalAs(UnmanagedType.BStr)] [In] string NodeValue = "");

		// Token: 0x06000A48 RID: 2632
		[DispId(1610809353)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void Delete();

		// Token: 0x06000A49 RID: 2633
		[DispId(1610809354)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern bool Load([MarshalAs(UnmanagedType.BStr)] [In] string FilePath);

		// Token: 0x06000A4A RID: 2634
		[DispId(1610809355)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern bool LoadXML([MarshalAs(UnmanagedType.BStr)] [In] string XML);

		// Token: 0x06000A4B RID: 2635
		[DispId(1610809356)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern CustomXMLNodes SelectNodes([MarshalAs(UnmanagedType.BStr)] [In] string XPath);

		// Token: 0x06000A4C RID: 2636
		[DispId(1610809357)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern CustomXMLNode SelectSingleNode([MarshalAs(UnmanagedType.BStr)] [In] string XPath);

		// Token: 0x170005A9 RID: 1449
		// (get) Token: 0x06000A4D RID: 2637
		[DispId(1610809358)]
		public virtual extern CustomXMLValidationErrors Errors { [DispId(1610809358)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170005AA RID: 1450
		// (get) Token: 0x06000A4E RID: 2638
		[DispId(1610809359)]
		public virtual extern bool BuiltIn { [DispId(1610809359)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1400000B RID: 11
		// (add) Token: 0x06000A4F RID: 2639
		// (remove) Token: 0x06000A50 RID: 2640
		public virtual extern event _CustomXMLPartEvents_NodeAfterInsertEventHandler NodeAfterInsert;

		// Token: 0x1400000C RID: 12
		// (add) Token: 0x06000A51 RID: 2641
		// (remove) Token: 0x06000A52 RID: 2642
		public virtual extern event _CustomXMLPartEvents_NodeAfterDeleteEventHandler NodeAfterDelete;

		// Token: 0x1400000D RID: 13
		// (add) Token: 0x06000A53 RID: 2643
		// (remove) Token: 0x06000A54 RID: 2644
		public virtual extern event _CustomXMLPartEvents_NodeAfterReplaceEventHandler NodeAfterReplace;
	}
}
