using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Core
{
	// Token: 0x020000A4 RID: 164
	[DefaultMember("Name")]
	[Guid("000C0358-0000-0000-C000-000000000046")]
	[TypeLibType(4304)]
	[ComImport]
	public interface HTMLProjectItem : _IMsoDispObj
	{
		// Token: 0x17000392 RID: 914
		// (get) Token: 0x06000690 RID: 1680
		[DispId(1610743808)]
		object Application { [DispId(1610743808)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000393 RID: 915
		// (get) Token: 0x06000691 RID: 1681
		[DispId(1610743809)]
		int Creator { [DispId(1610743809)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000394 RID: 916
		// (get) Token: 0x06000692 RID: 1682
		[DispId(0)]
		[IndexerName("Name")]
		string Name { [DispId(0)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000395 RID: 917
		// (get) Token: 0x06000693 RID: 1683
		[DispId(4)]
		bool IsOpen { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x06000694 RID: 1684
		[DispId(5)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void LoadFromFile([MarshalAs(UnmanagedType.BStr)] [In] string FileName);

		// Token: 0x06000695 RID: 1685
		[DispId(6)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Open([In] MsoHTMLProjectOpen OpenKind = (MsoHTMLProjectOpen)0);

		// Token: 0x06000696 RID: 1686
		[DispId(7)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SaveCopyAs([MarshalAs(UnmanagedType.BStr)] [In] string FileName);

		// Token: 0x17000396 RID: 918
		// (get) Token: 0x06000697 RID: 1687
		// (set) Token: 0x06000698 RID: 1688
		[DispId(8)]
		string Text { [DispId(8)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(8)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000397 RID: 919
		// (get) Token: 0x06000699 RID: 1689
		[DispId(10)]
		object Parent { [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }
	}
}
