using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Excel
{
	// Token: 0x02000159 RID: 345
	[Guid("000208D4-0001-0000-C000-000000000046")]
	[TypeLibType(4112)]
	[ComImport]
	public interface IAutoCorrect
	{
		// Token: 0x17000B15 RID: 2837
		// (get) Token: 0x06001786 RID: 6022
		[DispId(148)]
		Application Application { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000B16 RID: 2838
		// (get) Token: 0x06001787 RID: 6023
		[DispId(149)]
		XlCreator Creator { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000B17 RID: 2839
		// (get) Token: 0x06001788 RID: 6024
		[DispId(150)]
		object Parent { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x06001789 RID: 6025
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object AddReplacement([MarshalAs(UnmanagedType.BStr)] [In] string What, [MarshalAs(UnmanagedType.BStr)] [In] string Replacement);

		// Token: 0x17000B18 RID: 2840
		// (get) Token: 0x0600178A RID: 6026
		// (set) Token: 0x0600178B RID: 6027
		[DispId(1150)]
		bool CapitalizeNamesOfDays { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x0600178C RID: 6028
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object DeleteReplacement([MarshalAs(UnmanagedType.BStr)] [In] string What);

		// Token: 0x17000B19 RID: 2841
		// (get) Token: 0x0600178D RID: 6029
		// (set) Token: 0x0600178E RID: 6030
		[DispId(1151)]
		object ReplacementList { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] [param: Optional] set; }

		// Token: 0x17000B1A RID: 2842
		// (get) Token: 0x0600178F RID: 6031
		// (set) Token: 0x06001790 RID: 6032
		[DispId(1148)]
		bool ReplaceText { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000B1B RID: 2843
		// (get) Token: 0x06001791 RID: 6033
		// (set) Token: 0x06001792 RID: 6034
		[DispId(1149)]
		bool TwoInitialCapitals { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000B1C RID: 2844
		// (get) Token: 0x06001793 RID: 6035
		// (set) Token: 0x06001794 RID: 6036
		[DispId(1619)]
		bool CorrectSentenceCap { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000B1D RID: 2845
		// (get) Token: 0x06001795 RID: 6037
		// (set) Token: 0x06001796 RID: 6038
		[DispId(1620)]
		bool CorrectCapsLock { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000B1E RID: 2846
		// (get) Token: 0x06001797 RID: 6039
		// (set) Token: 0x06001798 RID: 6040
		[DispId(1926)]
		bool DisplayAutoCorrectOptions { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000B1F RID: 2847
		// (get) Token: 0x06001799 RID: 6041
		// (set) Token: 0x0600179A RID: 6042
		[DispId(2294)]
		bool AutoExpandListRange { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }
	}
}
