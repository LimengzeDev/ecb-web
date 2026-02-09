using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Core
{
	// Token: 0x020001D9 RID: 473
	[InterfaceType(1)]
	[TypeLibType(256)]
	[Guid("000C03D6-0000-0000-C000-000000000046")]
	[ComImport]
	public interface IConverterUICallback
	{
		// Token: 0x060010CE RID: 4302
		[MethodImpl(MethodImplOptions.InternalCall)]
		void HrReportProgress([In] uint uPercentComplete);

		// Token: 0x060010CF RID: 4303
		[MethodImpl(MethodImplOptions.InternalCall)]
		void HrMessageBox([MarshalAs(UnmanagedType.BStr)] [In] string bstrText, [MarshalAs(UnmanagedType.BStr)] [In] string bstrCaption, [In] uint uType, out int pidResult);

		// Token: 0x060010D0 RID: 4304
		[MethodImpl(MethodImplOptions.InternalCall)]
		void HrInputBox([MarshalAs(UnmanagedType.BStr)] [In] string bstrText, [MarshalAs(UnmanagedType.BStr)] [In] string bstrCaption, [MarshalAs(UnmanagedType.BStr)] out string pbstrInput, [In] int fPassword);
	}
}
