using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Core
{
	// Token: 0x02000163 RID: 355
	[TypeLibType(4304)]
	[Guid("8A64A872-FC6B-4D4A-926E-3A3689562C1C")]
	[ComImport]
	public interface CustomTaskPaneEvents
	{
		// Token: 0x06000BA6 RID: 2982
		[DispId(1)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void VisibleStateChange([MarshalAs(UnmanagedType.Interface)] [In] CustomTaskPane CustomTaskPaneInst);

		// Token: 0x06000BA7 RID: 2983
		[DispId(2)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void DockPositionStateChange([MarshalAs(UnmanagedType.Interface)] [In] CustomTaskPane CustomTaskPaneInst);
	}
}
