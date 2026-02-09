using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Core
{
	// Token: 0x02000127 RID: 295
	[Guid("000CDB06-0000-0000-C000-000000000046")]
	[TypeLibType(4304)]
	[ComImport]
	public interface ICustomXMLPartEvents
	{
		// Token: 0x06000A36 RID: 2614
		[DispId(1)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void NodeAfterInsert([MarshalAs(UnmanagedType.Interface)] [In] CustomXMLNode NewNode, [In] bool InUndoRedo);

		// Token: 0x06000A37 RID: 2615
		[DispId(2)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void NodeAfterDelete([MarshalAs(UnmanagedType.Interface)] [In] CustomXMLNode OldNode, [MarshalAs(UnmanagedType.Interface)] [In] CustomXMLNode OldParentNode, [MarshalAs(UnmanagedType.Interface)] [In] CustomXMLNode OldNextSibling, [In] bool InUndoRedo);

		// Token: 0x06000A38 RID: 2616
		[DispId(3)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void NodeAfterReplace([MarshalAs(UnmanagedType.Interface)] [In] CustomXMLNode OldNode, [MarshalAs(UnmanagedType.Interface)] [In] CustomXMLNode NewNode, [In] bool InUndoRedo);
	}
}
