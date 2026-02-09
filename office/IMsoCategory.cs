using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Core
{
	// Token: 0x02000207 RID: 519
	[TypeLibType(4112)]
	[Guid("000C1733-0000-0000-C000-000000000046")]
	[ComImport]
	public interface IMsoCategory
	{
		// Token: 0x170009D1 RID: 2513
		// (get) Token: 0x0600119A RID: 4506
		[DispId(150)]
		object Parent { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x170009D2 RID: 2514
		// (get) Token: 0x0600119B RID: 4507
		[DispId(110)]
		string Name { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x170009D3 RID: 2515
		// (get) Token: 0x0600119C RID: 4508
		// (set) Token: 0x0600119D RID: 4509
		[DispId(2887)]
		bool IsFiltered { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }
	}
}
