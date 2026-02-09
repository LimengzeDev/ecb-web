using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Core
{
	// Token: 0x02000092 RID: 146
	[InterfaceType(2)]
	[Guid("000C0354-0000-0000-C000-000000000046")]
	[TypeLibType(4112)]
	[ComImport]
	public interface _CommandBarComboBoxEvents
	{
		// Token: 0x060005B2 RID: 1458
		[DispId(1)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void Change([MarshalAs(UnmanagedType.Interface)] [In] CommandBarComboBox Ctrl);
	}
}
