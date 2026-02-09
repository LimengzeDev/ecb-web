using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x0200025C RID: 604
	[TypeLibType(4288)]
	[Guid("09760240-0B89-49F7-A79D-479F24723F56")]
	[DefaultMember("BaseName")]
	[ComImport]
	public interface XMLNode
	{
		// Token: 0x17000DED RID: 3565
		// (get) Token: 0x06001B4D RID: 6989
		[DispId(0)]
		[IndexerName("BaseName")]
		string BaseName { [DispId(0)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000DEE RID: 3566
		// (get) Token: 0x06001B4E RID: 6990
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000DEF RID: 3567
		// (get) Token: 0x06001B4F RID: 6991
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000DF0 RID: 3568
		// (get) Token: 0x06001B50 RID: 6992
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000DF1 RID: 3569
		// (get) Token: 0x06001B51 RID: 6993
		[DispId(1)]
		Range Range { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000DF2 RID: 3570
		// (get) Token: 0x06001B52 RID: 6994
		// (set) Token: 0x06001B53 RID: 6995
		[DispId(2)]
		string Text { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000DF3 RID: 3571
		// (get) Token: 0x06001B54 RID: 6996
		[DispId(4)]
		string NamespaceURI { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000DF4 RID: 3572
		// (get) Token: 0x06001B55 RID: 6997
		[DispId(5)]
		string XML { [DispId(5)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000DF5 RID: 3573
		// (get) Token: 0x06001B56 RID: 6998
		[DispId(6)]
		XMLNode NextSibling { [DispId(6)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000DF6 RID: 3574
		// (get) Token: 0x06001B57 RID: 6999
		[DispId(7)]
		XMLNode PreviousSibling { [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000DF7 RID: 3575
		// (get) Token: 0x06001B58 RID: 7000
		[DispId(8)]
		XMLNode ParentNode { [DispId(8)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000DF8 RID: 3576
		// (get) Token: 0x06001B59 RID: 7001
		[DispId(9)]
		XMLNode FirstChild { [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000DF9 RID: 3577
		// (get) Token: 0x06001B5A RID: 7002
		[DispId(10)]
		XMLNode LastChild { [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000DFA RID: 3578
		// (get) Token: 0x06001B5B RID: 7003
		[DispId(11)]
		Document OwnerDocument { [DispId(11)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000DFB RID: 3579
		// (get) Token: 0x06001B5C RID: 7004
		[DispId(12)]
		WdXMLNodeType NodeType { [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000DFC RID: 3580
		// (get) Token: 0x06001B5D RID: 7005
		[DispId(13)]
		XMLNodes ChildNodes { [DispId(13)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000DFD RID: 3581
		// (get) Token: 0x06001B5E RID: 7006
		[DispId(15)]
		XMLNodes Attributes { [DispId(15)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000DFE RID: 3582
		// (get) Token: 0x06001B5F RID: 7007
		// (set) Token: 0x06001B60 RID: 7008
		[DispId(16)]
		string NodeValue { [DispId(16)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(16)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000DFF RID: 3583
		// (get) Token: 0x06001B61 RID: 7009
		[DispId(17)]
		bool HasChildNodes { [DispId(17)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x06001B62 RID: 7010
		[DispId(18)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		XMLNode SelectSingleNode([MarshalAs(UnmanagedType.BStr)] [In] string XPath, [MarshalAs(UnmanagedType.BStr)] [In] string PrefixMapping = "", [In] bool FastSearchSkippingTextNodes = true);

		// Token: 0x06001B63 RID: 7011
		[DispId(19)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		XMLNodes SelectNodes([MarshalAs(UnmanagedType.BStr)] [In] string XPath, [MarshalAs(UnmanagedType.BStr)] [In] string PrefixMapping = "", [In] bool FastSearchSkippingTextNodes = true);

		// Token: 0x17000E00 RID: 3584
		// (get) Token: 0x06001B64 RID: 7012
		[DispId(20)]
		XMLChildNodeSuggestions ChildNodeSuggestions { [DispId(20)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000E01 RID: 3585
		// (get) Token: 0x06001B65 RID: 7013
		[DispId(21)]
		WdXMLNodeLevel Level { [DispId(21)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000E02 RID: 3586
		// (get) Token: 0x06001B66 RID: 7014
		[DispId(22)]
		WdXMLValidationStatus ValidationStatus { [DispId(22)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000E03 RID: 3587
		// (get) Token: 0x06001B67 RID: 7015
		[DispId(23)]
		SmartTag SmartTag { [DispId(23)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000E04 RID: 3588
		// (get) Token: 0x06001B68 RID: 7016
		[DispId(24)]
		string ValidationErrorText { [DispId(24)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000E05 RID: 3589
		// (get) Token: 0x06001B69 RID: 7017
		// (set) Token: 0x06001B6A RID: 7018
		[DispId(25)]
		string PlaceholderText { [DispId(25)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(25)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x06001B6B RID: 7019
		[DispId(100)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Delete();

		// Token: 0x06001B6C RID: 7020
		[DispId(101)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Copy();

		// Token: 0x06001B6D RID: 7021
		[DispId(102)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void RemoveChild([MarshalAs(UnmanagedType.Interface)] [In] XMLNode ChildElement);

		// Token: 0x06001B6E RID: 7022
		[DispId(103)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Cut();

		// Token: 0x06001B6F RID: 7023
		[DispId(104)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Validate();

		// Token: 0x06001B70 RID: 7024
		[DispId(105)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SetValidationError([In] WdXMLValidationStatus Status, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ErrorText, [In] bool ClearedAutomatically = true);
	}
}
