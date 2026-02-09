using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Core
{
	// Token: 0x02000123 RID: 291
	[Guid("000CDB04-0000-0000-C000-000000000046")]
	[TypeLibType(4288)]
	[ComImport]
	public interface CustomXMLNode : _IMsoDispObj
	{
		// Token: 0x17000575 RID: 1397
		// (get) Token: 0x060009F4 RID: 2548
		[DispId(1610743808)]
		object Application { [DispId(1610743808)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000576 RID: 1398
		// (get) Token: 0x060009F5 RID: 2549
		[DispId(1610743809)]
		int Creator { [DispId(1610743809)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000577 RID: 1399
		// (get) Token: 0x060009F6 RID: 2550
		[DispId(1610809344)]
		object Parent { [DispId(1610809344)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000578 RID: 1400
		// (get) Token: 0x060009F7 RID: 2551
		[DispId(1610809345)]
		CustomXMLNodes Attributes { [DispId(1610809345)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000579 RID: 1401
		// (get) Token: 0x060009F8 RID: 2552
		[DispId(1610809346)]
		string BaseName { [DispId(1610809346)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x1700057A RID: 1402
		// (get) Token: 0x060009F9 RID: 2553
		[DispId(1610809347)]
		CustomXMLNodes ChildNodes { [DispId(1610809347)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700057B RID: 1403
		// (get) Token: 0x060009FA RID: 2554
		[DispId(1610809348)]
		CustomXMLNode FirstChild { [DispId(1610809348)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700057C RID: 1404
		// (get) Token: 0x060009FB RID: 2555
		[DispId(1610809349)]
		CustomXMLNode LastChild { [DispId(1610809349)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700057D RID: 1405
		// (get) Token: 0x060009FC RID: 2556
		[DispId(1610809350)]
		string NamespaceURI { [DispId(1610809350)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x1700057E RID: 1406
		// (get) Token: 0x060009FD RID: 2557
		[DispId(1610809351)]
		CustomXMLNode NextSibling { [DispId(1610809351)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700057F RID: 1407
		// (get) Token: 0x060009FE RID: 2558
		[DispId(1610809352)]
		MsoCustomXMLNodeType NodeType { [DispId(1610809352)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000580 RID: 1408
		// (get) Token: 0x060009FF RID: 2559
		// (set) Token: 0x06000A00 RID: 2560
		[DispId(1610809353)]
		string NodeValue { [DispId(1610809353)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(1610809353)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000581 RID: 1409
		// (get) Token: 0x06000A01 RID: 2561
		[DispId(1610809355)]
		object OwnerDocument { [DispId(1610809355)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000582 RID: 1410
		// (get) Token: 0x06000A02 RID: 2562
		[DispId(1610809356)]
		CustomXMLPart OwnerPart { [DispId(1610809356)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000583 RID: 1411
		// (get) Token: 0x06000A03 RID: 2563
		[DispId(1610809357)]
		CustomXMLNode PreviousSibling { [DispId(1610809357)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000584 RID: 1412
		// (get) Token: 0x06000A04 RID: 2564
		[DispId(1610809358)]
		CustomXMLNode ParentNode { [DispId(1610809358)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000585 RID: 1413
		// (get) Token: 0x06000A05 RID: 2565
		// (set) Token: 0x06000A06 RID: 2566
		[DispId(1610809359)]
		string Text { [DispId(1610809359)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(1610809359)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000586 RID: 1414
		// (get) Token: 0x06000A07 RID: 2567
		[DispId(1610809361)]
		string XPath { [DispId(1610809361)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000587 RID: 1415
		// (get) Token: 0x06000A08 RID: 2568
		[DispId(1610809362)]
		string XML { [DispId(1610809362)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x06000A09 RID: 2569
		[DispId(1610809363)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void AppendChildNode([MarshalAs(UnmanagedType.BStr)] [In] string Name = "", [MarshalAs(UnmanagedType.BStr)] [In] string NamespaceURI = "", [In] MsoCustomXMLNodeType NodeType = MsoCustomXMLNodeType.msoCustomXMLNodeElement, [MarshalAs(UnmanagedType.BStr)] [In] string NodeValue = "");

		// Token: 0x06000A0A RID: 2570
		[DispId(1610809364)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void AppendChildSubtree([MarshalAs(UnmanagedType.BStr)] [In] string XML);

		// Token: 0x06000A0B RID: 2571
		[DispId(1610809365)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Delete();

		// Token: 0x06000A0C RID: 2572
		[DispId(1610809366)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		bool HasChildNodes();

		// Token: 0x06000A0D RID: 2573
		[DispId(1610809367)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void InsertNodeBefore([MarshalAs(UnmanagedType.BStr)] [In] string Name = "", [MarshalAs(UnmanagedType.BStr)] [In] string NamespaceURI = "", [In] MsoCustomXMLNodeType NodeType = MsoCustomXMLNodeType.msoCustomXMLNodeElement, [MarshalAs(UnmanagedType.BStr)] [In] string NodeValue = "", [MarshalAs(UnmanagedType.Interface)] [In] CustomXMLNode NextSibling = null);

		// Token: 0x06000A0E RID: 2574
		[DispId(1610809368)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void InsertSubtreeBefore([MarshalAs(UnmanagedType.BStr)] [In] string XML, [MarshalAs(UnmanagedType.Interface)] [In] CustomXMLNode NextSibling = null);

		// Token: 0x06000A0F RID: 2575
		[DispId(1610809369)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void RemoveChild([MarshalAs(UnmanagedType.Interface)] [In] CustomXMLNode Child);

		// Token: 0x06000A10 RID: 2576
		[DispId(1610809370)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ReplaceChildNode([MarshalAs(UnmanagedType.Interface)] [In] CustomXMLNode OldNode, [MarshalAs(UnmanagedType.BStr)] [In] string Name = "", [MarshalAs(UnmanagedType.BStr)] [In] string NamespaceURI = "", [In] MsoCustomXMLNodeType NodeType = MsoCustomXMLNodeType.msoCustomXMLNodeElement, [MarshalAs(UnmanagedType.BStr)] [In] string NodeValue = "");

		// Token: 0x06000A11 RID: 2577
		[DispId(1610809371)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ReplaceChildSubtree([MarshalAs(UnmanagedType.BStr)] [In] string XML, [MarshalAs(UnmanagedType.Interface)] [In] CustomXMLNode OldNode);

		// Token: 0x06000A12 RID: 2578
		[DispId(1610809372)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		CustomXMLNodes SelectNodes([MarshalAs(UnmanagedType.BStr)] [In] string XPath);

		// Token: 0x06000A13 RID: 2579
		[DispId(1610809373)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		CustomXMLNode SelectSingleNode([MarshalAs(UnmanagedType.BStr)] [In] string XPath);
	}
}
