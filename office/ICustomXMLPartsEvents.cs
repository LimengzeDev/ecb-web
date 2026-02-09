using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Core
{
	// Token: 0x02000130 RID: 304
	[TypeLibType(4304)]
	[Guid("000CDB0A-0000-0000-C000-000000000046")]
	[ComImport]
	public interface ICustomXMLPartsEvents
	{
		// Token: 0x06000A6A RID: 2666
		[DispId(1)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void PartAfterAdd([MarshalAs(UnmanagedType.Interface)] [In] CustomXMLPart NewPart);

		// Token: 0x06000A6B RID: 2667
		[DispId(2)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void PartBeforeDelete([MarshalAs(UnmanagedType.Interface)] [In] CustomXMLPart OldPart);

		// Token: 0x06000A6C RID: 2668
		[DispId(3)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void PartAfterLoad([MarshalAs(UnmanagedType.Interface)] [In] CustomXMLPart Part);
	}
}
