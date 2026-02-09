using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Core
{
	// Token: 0x02000128 RID: 296
	[TypeLibType(4112)]
	[Guid("000CDB07-0000-0000-C000-000000000046")]
	[InterfaceType(2)]
	[ComImport]
	public interface _CustomXMLPartEvents
	{
		// Token: 0x06000A39 RID: 2617
		[DispId(1)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void NodeAfterInsert([MarshalAs(UnmanagedType.Interface)] [In] CustomXMLNode NewNode, [In] bool InUndoRedo);

		// Token: 0x06000A3A RID: 2618
		[DispId(2)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void NodeAfterDelete([MarshalAs(UnmanagedType.Interface)] [In] CustomXMLNode OldNode, [MarshalAs(UnmanagedType.Interface)] [In] CustomXMLNode OldParentNode, [MarshalAs(UnmanagedType.Interface)] [In] CustomXMLNode OldNextSibling, [In] bool InUndoRedo);

		// Token: 0x06000A3B RID: 2619
		[DispId(3)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void NodeAfterReplace([MarshalAs(UnmanagedType.Interface)] [In] CustomXMLNode OldNode, [MarshalAs(UnmanagedType.Interface)] [In] CustomXMLNode NewNode, [In] bool InUndoRedo);
	}
}
