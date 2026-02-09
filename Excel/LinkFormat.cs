using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Excel
{
	// Token: 0x02000272 RID: 626
	[InterfaceType(2)]
	[Guid("00024442-0000-0000-C000-000000000046")]
	[TypeLibType(4096)]
	[ComImport]
	public interface LinkFormat
	{
		// Token: 0x17001ADA RID: 6874
		// (get) Token: 0x0600360E RID: 13838
		[DispId(148)]
		Application Application { [DispId(148)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001ADB RID: 6875
		// (get) Token: 0x0600360F RID: 13839
		[DispId(149)]
		XlCreator Creator { [DispId(149)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001ADC RID: 6876
		// (get) Token: 0x06003610 RID: 13840
		[DispId(150)]
		object Parent { [DispId(150)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17001ADD RID: 6877
		// (get) Token: 0x06003611 RID: 13841
		// (set) Token: 0x06003612 RID: 13842
		[DispId(1048)]
		bool AutoUpdate { [DispId(1048)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(1048)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001ADE RID: 6878
		// (get) Token: 0x06003613 RID: 13843
		// (set) Token: 0x06003614 RID: 13844
		[DispId(269)]
		bool Locked { [DispId(269)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(269)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06003615 RID: 13845
		[DispId(680)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void Update();
	}
}
