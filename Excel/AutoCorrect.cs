using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Excel
{
	// Token: 0x02000242 RID: 578
	[Guid("000208D4-0000-0000-C000-000000000046")]
	[TypeLibType(4096)]
	[InterfaceType(2)]
	[ComImport]
	public interface AutoCorrect
	{
		// Token: 0x1700184B RID: 6219
		// (get) Token: 0x06003199 RID: 12697
		[DispId(148)]
		Application Application { [DispId(148)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700184C RID: 6220
		// (get) Token: 0x0600319A RID: 12698
		[DispId(149)]
		XlCreator Creator { [DispId(149)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700184D RID: 6221
		// (get) Token: 0x0600319B RID: 12699
		[DispId(150)]
		object Parent { [DispId(150)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x0600319C RID: 12700
		[DispId(1146)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object AddReplacement([MarshalAs(UnmanagedType.BStr)] [In] string What, [MarshalAs(UnmanagedType.BStr)] [In] string Replacement);

		// Token: 0x1700184E RID: 6222
		// (get) Token: 0x0600319D RID: 12701
		// (set) Token: 0x0600319E RID: 12702
		[DispId(1150)]
		bool CapitalizeNamesOfDays { [DispId(1150)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(1150)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x0600319F RID: 12703
		[DispId(1147)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object DeleteReplacement([MarshalAs(UnmanagedType.BStr)] [In] string What);

		// Token: 0x1700184F RID: 6223
		// (get) Token: 0x060031A0 RID: 12704
		// (set) Token: 0x060031A1 RID: 12705
		[DispId(1151)]
		object ReplacementList { [DispId(1151)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(1151)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] [param: Optional] set; }

		// Token: 0x17001850 RID: 6224
		// (get) Token: 0x060031A2 RID: 12706
		// (set) Token: 0x060031A3 RID: 12707
		[DispId(1148)]
		bool ReplaceText { [DispId(1148)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(1148)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001851 RID: 6225
		// (get) Token: 0x060031A4 RID: 12708
		// (set) Token: 0x060031A5 RID: 12709
		[DispId(1149)]
		bool TwoInitialCapitals { [DispId(1149)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(1149)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001852 RID: 6226
		// (get) Token: 0x060031A6 RID: 12710
		// (set) Token: 0x060031A7 RID: 12711
		[DispId(1619)]
		bool CorrectSentenceCap { [DispId(1619)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(1619)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001853 RID: 6227
		// (get) Token: 0x060031A8 RID: 12712
		// (set) Token: 0x060031A9 RID: 12713
		[DispId(1620)]
		bool CorrectCapsLock { [DispId(1620)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(1620)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001854 RID: 6228
		// (get) Token: 0x060031AA RID: 12714
		// (set) Token: 0x060031AB RID: 12715
		[DispId(1926)]
		bool DisplayAutoCorrectOptions { [DispId(1926)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(1926)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001855 RID: 6229
		// (get) Token: 0x060031AC RID: 12716
		// (set) Token: 0x060031AD RID: 12717
		[DispId(2294)]
		bool AutoExpandListRange { [DispId(2294)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(2294)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }
	}
}
