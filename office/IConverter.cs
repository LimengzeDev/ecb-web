using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Core
{
	// Token: 0x020001DA RID: 474
	[InterfaceType(1)]
	[Guid("000C03D7-0000-0000-C000-000000000046")]
	[TypeLibType(256)]
	[ComImport]
	public interface IConverter
	{
		// Token: 0x060010D1 RID: 4305
		[MethodImpl(MethodImplOptions.InternalCall)]
		void HrInitConverter([MarshalAs(UnmanagedType.Interface)] [In] IConverterApplicationPreferences pcap, [MarshalAs(UnmanagedType.Interface)] out IConverterPreferences ppcp, [MarshalAs(UnmanagedType.Interface)] [In] IConverterUICallback pcuic);

		// Token: 0x060010D2 RID: 4306
		[MethodImpl(MethodImplOptions.InternalCall)]
		void HrUninitConverter([MarshalAs(UnmanagedType.Interface)] [In] IConverterUICallback pcuic);

		// Token: 0x060010D3 RID: 4307
		[MethodImpl(MethodImplOptions.InternalCall)]
		void HrImport([MarshalAs(UnmanagedType.BStr)] [In] string bstrSourcePath, [MarshalAs(UnmanagedType.BStr)] [In] string bstrDestPath, [MarshalAs(UnmanagedType.Interface)] [In] IConverterApplicationPreferences pcap, [MarshalAs(UnmanagedType.Interface)] out IConverterPreferences ppcp, [MarshalAs(UnmanagedType.Interface)] [In] IConverterUICallback pcuic);

		// Token: 0x060010D4 RID: 4308
		[MethodImpl(MethodImplOptions.InternalCall)]
		void HrExport([MarshalAs(UnmanagedType.BStr)] [In] string bstrSourcePath, [MarshalAs(UnmanagedType.BStr)] [In] string bstrDestPath, [MarshalAs(UnmanagedType.BStr)] [In] string bstrClass, [MarshalAs(UnmanagedType.Interface)] [In] IConverterApplicationPreferences pcap, [MarshalAs(UnmanagedType.Interface)] out IConverterPreferences ppcp, [MarshalAs(UnmanagedType.Interface)] [In] IConverterUICallback pcuic);

		// Token: 0x060010D5 RID: 4309
		[MethodImpl(MethodImplOptions.InternalCall)]
		void HrGetFormat([MarshalAs(UnmanagedType.BStr)] [In] string bstrPath, [MarshalAs(UnmanagedType.BStr)] out string pbstrClass, [MarshalAs(UnmanagedType.Interface)] [In] IConverterApplicationPreferences pcap, [MarshalAs(UnmanagedType.Interface)] out IConverterPreferences ppcp, [MarshalAs(UnmanagedType.Interface)] [In] IConverterUICallback pcuic);

		// Token: 0x060010D6 RID: 4310
		[MethodImpl(MethodImplOptions.InternalCall)]
		void HrGetErrorString([In] int hrErr, [MarshalAs(UnmanagedType.BStr)] out string pbstrErrorMsg, [MarshalAs(UnmanagedType.Interface)] [In] IConverterApplicationPreferences pcap);
	}
}
