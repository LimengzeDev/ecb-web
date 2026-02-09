using System;

namespace System.Runtime.InteropServices.ComTypes
{
	// Token: 0x020003E0 RID: 992
	[Guid("0000010F-0000-0000-C000-000000000046")]
	[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
	[__DynamicallyInvokable]
	[ComImport]
	public interface IAdviseSink
	{
		// Token: 0x060025F7 RID: 9719
		[__DynamicallyInvokable]
		[PreserveSig]
		void OnDataChange([In] ref FORMATETC format, [In] ref STGMEDIUM stgmedium);

		// Token: 0x060025F8 RID: 9720
		[__DynamicallyInvokable]
		[PreserveSig]
		void OnViewChange(int aspect, int index);

		// Token: 0x060025F9 RID: 9721
		[__DynamicallyInvokable]
		[PreserveSig]
		void OnRename(IMoniker moniker);

		// Token: 0x060025FA RID: 9722
		[__DynamicallyInvokable]
		[PreserveSig]
		void OnSave();

		// Token: 0x060025FB RID: 9723
		[__DynamicallyInvokable]
		[PreserveSig]
		void OnClose();
	}
}
