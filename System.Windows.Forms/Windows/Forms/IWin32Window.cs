using System;
using System.Runtime.InteropServices;

namespace System.Windows.Forms
{
	// Token: 0x0200029F RID: 671
	[Guid("458AB8A2-A1EA-4d7b-8EBE-DEE5D3D9442C")]
	[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
	[ComVisible(true)]
	public interface IWin32Window
	{
		// Token: 0x17000974 RID: 2420
		// (get) Token: 0x0600270B RID: 9995
		IntPtr Handle { get; }
	}
}
