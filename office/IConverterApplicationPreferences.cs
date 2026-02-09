using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Core
{
	// Token: 0x020001D8 RID: 472
	[Guid("000C03D5-0000-0000-C000-000000000046")]
	[TypeLibType(256)]
	[InterfaceType(1)]
	[ComImport]
	public interface IConverterApplicationPreferences
	{
		// Token: 0x060010CA RID: 4298
		[MethodImpl(MethodImplOptions.InternalCall)]
		void HrGetLcid(out uint plcid);

		// Token: 0x060010CB RID: 4299
		[MethodImpl(MethodImplOptions.InternalCall)]
		void HrGetHwnd(out int phwnd);

		// Token: 0x060010CC RID: 4300
		[MethodImpl(MethodImplOptions.InternalCall)]
		void HrGetApplication([MarshalAs(UnmanagedType.BStr)] out string pbstrApplication);

		// Token: 0x060010CD RID: 4301
		[MethodImpl(MethodImplOptions.InternalCall)]
		void HrCheckFormat(out int pFormat);
	}
}
