using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Core
{
	// Token: 0x020001EF RID: 495
	[Guid("000C03E6-0000-0000-C000-000000000046")]
	[TypeLibType(4288)]
	[ComImport]
	public interface PickerDialog : _IMsoDispObj
	{
		// Token: 0x170009A3 RID: 2467
		// (get) Token: 0x06001153 RID: 4435
		[DispId(1610743808)]
		object Application { [DispId(1610743808)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x170009A4 RID: 2468
		// (get) Token: 0x06001154 RID: 4436
		[DispId(1610743809)]
		int Creator { [DispId(1610743809)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170009A5 RID: 2469
		// (get) Token: 0x06001155 RID: 4437
		// (set) Token: 0x06001156 RID: 4438
		[DispId(1)]
		string DataHandlerId { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170009A6 RID: 2470
		// (get) Token: 0x06001157 RID: 4439
		// (set) Token: 0x06001158 RID: 4440
		[DispId(2)]
		string Title { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170009A7 RID: 2471
		// (get) Token: 0x06001159 RID: 4441
		[DispId(3)]
		PickerProperties Properties { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x0600115A RID: 4442
		[DispId(4)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		PickerResults CreatePickerResults();

		// Token: 0x0600115B RID: 4443
		[DispId(5)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		PickerResults Show([In] bool IsMultiSelect = true, [MarshalAs(UnmanagedType.Interface)] [In] PickerResults ExistingResults = null);

		// Token: 0x0600115C RID: 4444
		[DispId(6)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		PickerResults Resolve([MarshalAs(UnmanagedType.BStr)] [In] string TokenText, [In] int duplicateDlgMode);
	}
}
