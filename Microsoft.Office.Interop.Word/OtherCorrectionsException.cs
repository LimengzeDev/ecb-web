using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x0200021B RID: 539
	[Guid("000209E1-0000-0000-C000-000000000046")]
	[TypeLibType(4288)]
	[ComImport]
	public interface OtherCorrectionsException
	{
		// Token: 0x17000CDC RID: 3292
		// (get) Token: 0x06001999 RID: 6553
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000CDD RID: 3293
		// (get) Token: 0x0600199A RID: 6554
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000CDE RID: 3294
		// (get) Token: 0x0600199B RID: 6555
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000CDF RID: 3295
		// (get) Token: 0x0600199C RID: 6556
		[DispId(1)]
		int Index { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000CE0 RID: 3296
		// (get) Token: 0x0600199D RID: 6557
		[DispId(2)]
		string Name { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x0600199E RID: 6558
		[DispId(101)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Delete();
	}
}
