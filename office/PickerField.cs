using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Core
{
	// Token: 0x020001E9 RID: 489
	[Guid("000C03E0-0000-0000-C000-000000000046")]
	[TypeLibType(4288)]
	[ComImport]
	public interface PickerField : _IMsoDispObj
	{
		// Token: 0x17000983 RID: 2435
		// (get) Token: 0x06001127 RID: 4391
		[DispId(1610743808)]
		object Application { [DispId(1610743808)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000984 RID: 2436
		// (get) Token: 0x06001128 RID: 4392
		[DispId(1610743809)]
		int Creator { [DispId(1610743809)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000985 RID: 2437
		// (get) Token: 0x06001129 RID: 4393
		[DispId(1)]
		string Name { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000986 RID: 2438
		// (get) Token: 0x0600112A RID: 4394
		[DispId(2)]
		MsoPickerField Type { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000987 RID: 2439
		// (get) Token: 0x0600112B RID: 4395
		[DispId(3)]
		bool IsHidden { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] get; }
	}
}
