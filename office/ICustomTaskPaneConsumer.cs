using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Core
{
	// Token: 0x0200016B RID: 363
	[TypeLibType(4288)]
	[Guid("000C033E-0000-0000-C000-000000000046")]
	[ComImport]
	public interface ICustomTaskPaneConsumer
	{
		// Token: 0x06000BC7 RID: 3015
		[DispId(1)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void CTPFactoryAvailable([MarshalAs(UnmanagedType.Interface)] [In] ICTPFactory CTPFactoryInst);
	}
}
