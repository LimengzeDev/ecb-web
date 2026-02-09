using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Core
{
	// Token: 0x02000131 RID: 305
	[InterfaceType(2)]
	[Guid("000CDB0B-0000-0000-C000-000000000046")]
	[TypeLibType(4112)]
	[ComImport]
	public interface _CustomXMLPartsEvents
	{
		// Token: 0x06000A6D RID: 2669
		[DispId(1)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void PartAfterAdd([MarshalAs(UnmanagedType.Interface)] [In] CustomXMLPart NewPart);

		// Token: 0x06000A6E RID: 2670
		[DispId(2)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void PartBeforeDelete([MarshalAs(UnmanagedType.Interface)] [In] CustomXMLPart OldPart);

		// Token: 0x06000A6F RID: 2671
		[DispId(3)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void PartAfterLoad([MarshalAs(UnmanagedType.Interface)] [In] CustomXMLPart Part);
	}
}
