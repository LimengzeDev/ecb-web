using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x02000260 RID: 608
	[Guid("A87E00E9-3AC3-4B53-ABE3-7379653D0E82")]
	[DefaultMember("BaseName")]
	[TypeLibType(4288)]
	[ComImport]
	public interface XMLChildNodeSuggestion
	{
		// Token: 0x17000E1A RID: 3610
		// (get) Token: 0x06001B91 RID: 7057
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000E1B RID: 3611
		// (get) Token: 0x06001B92 RID: 7058
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000E1C RID: 3612
		// (get) Token: 0x06001B93 RID: 7059
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000E1D RID: 3613
		// (get) Token: 0x06001B94 RID: 7060
		[DispId(0)]
		[IndexerName("BaseName")]
		string BaseName { [DispId(0)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000E1E RID: 3614
		// (get) Token: 0x06001B95 RID: 7061
		[DispId(3)]
		string NamespaceURI { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000E1F RID: 3615
		// (get) Token: 0x06001B96 RID: 7062
		[DispId(4)]
		XMLSchemaReference XMLSchemaReference { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06001B97 RID: 7063
		[DispId(100)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		XMLNode Insert([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Range);
	}
}
