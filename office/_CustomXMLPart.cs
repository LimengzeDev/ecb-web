using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Core
{
	// Token: 0x02000126 RID: 294
	[Guid("000CDB05-0000-0000-C000-000000000046")]
	[TypeLibType(4304)]
	[ComImport]
	public interface _CustomXMLPart : _IMsoDispObj
	{
		// Token: 0x17000595 RID: 1429
		// (get) Token: 0x06000A24 RID: 2596
		[DispId(1610743808)]
		object Application { [DispId(1610743808)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000596 RID: 1430
		// (get) Token: 0x06000A25 RID: 2597
		[DispId(1610743809)]
		int Creator { [DispId(1610743809)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000597 RID: 1431
		// (get) Token: 0x06000A26 RID: 2598
		[DispId(1610809344)]
		object Parent { [DispId(1610809344)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000598 RID: 1432
		// (get) Token: 0x06000A27 RID: 2599
		[DispId(1610809345)]
		CustomXMLNode DocumentElement { [DispId(1610809345)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000599 RID: 1433
		// (get) Token: 0x06000A28 RID: 2600
		[DispId(1610809346)]
		string Id { [DispId(1610809346)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x1700059A RID: 1434
		// (get) Token: 0x06000A29 RID: 2601
		[DispId(1610809347)]
		string NamespaceURI { [DispId(1610809347)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x1700059B RID: 1435
		// (get) Token: 0x06000A2A RID: 2602
		// (set) Token: 0x06000A2B RID: 2603
		[DispId(1610809348)]
		CustomXMLSchemaCollection SchemaCollection { [DispId(1610809348)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; [DispId(1610809348)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Interface)] [param: In] set; }

		// Token: 0x1700059C RID: 1436
		// (get) Token: 0x06000A2C RID: 2604
		[DispId(1610809350)]
		CustomXMLPrefixMappings NamespaceManager { [DispId(1610809350)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700059D RID: 1437
		// (get) Token: 0x06000A2D RID: 2605
		[DispId(1610809351)]
		string XML { [DispId(1610809351)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x06000A2E RID: 2606
		[DispId(1610809352)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void AddNode([MarshalAs(UnmanagedType.Interface)] [In] CustomXMLNode Parent, [MarshalAs(UnmanagedType.BStr)] [In] string Name = "", [MarshalAs(UnmanagedType.BStr)] [In] string NamespaceURI = "", [MarshalAs(UnmanagedType.Interface)] [In] CustomXMLNode NextSibling = null, [In] MsoCustomXMLNodeType NodeType = MsoCustomXMLNodeType.msoCustomXMLNodeElement, [MarshalAs(UnmanagedType.BStr)] [In] string NodeValue = "");

		// Token: 0x06000A2F RID: 2607
		[DispId(1610809353)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Delete();

		// Token: 0x06000A30 RID: 2608
		[DispId(1610809354)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		bool Load([MarshalAs(UnmanagedType.BStr)] [In] string FilePath);

		// Token: 0x06000A31 RID: 2609
		[DispId(1610809355)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		bool LoadXML([MarshalAs(UnmanagedType.BStr)] [In] string XML);

		// Token: 0x06000A32 RID: 2610
		[DispId(1610809356)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		CustomXMLNodes SelectNodes([MarshalAs(UnmanagedType.BStr)] [In] string XPath);

		// Token: 0x06000A33 RID: 2611
		[DispId(1610809357)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		CustomXMLNode SelectSingleNode([MarshalAs(UnmanagedType.BStr)] [In] string XPath);

		// Token: 0x1700059E RID: 1438
		// (get) Token: 0x06000A34 RID: 2612
		[DispId(1610809358)]
		CustomXMLValidationErrors Errors { [DispId(1610809358)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700059F RID: 1439
		// (get) Token: 0x06000A35 RID: 2613
		[DispId(1610809359)]
		bool BuiltIn { [DispId(1610809359)] [MethodImpl(MethodImplOptions.InternalCall)] get; }
	}
}
