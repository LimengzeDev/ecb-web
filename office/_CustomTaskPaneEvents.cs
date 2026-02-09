using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Core
{
	// Token: 0x02000164 RID: 356
	[Guid("000C033C-0000-0000-C000-000000000046")]
	[InterfaceType(2)]
	[TypeLibType(4112)]
	[ComImport]
	public interface _CustomTaskPaneEvents
	{
		// Token: 0x06000BA8 RID: 2984
		[DispId(1)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void VisibleStateChange([MarshalAs(UnmanagedType.Interface)] [In] CustomTaskPane CustomTaskPaneInst);

		// Token: 0x06000BA9 RID: 2985
		[DispId(2)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void DockPositionStateChange([MarshalAs(UnmanagedType.Interface)] [In] CustomTaskPane CustomTaskPaneInst);
	}
}
