using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x0200024E RID: 590
	[DefaultMember("Name")]
	[Guid("DFB6AA6C-1068-420F-969D-01280FCC1630")]
	[TypeLibType(4288)]
	[ComImport]
	public interface SmartTagAction
	{
		// Token: 0x17000D8D RID: 3469
		// (get) Token: 0x06001ADB RID: 6875
		[DispId(0)]
		[IndexerName("Name")]
		string Name { [DispId(0)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000D8E RID: 3470
		// (get) Token: 0x06001ADC RID: 6876
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000D8F RID: 3471
		// (get) Token: 0x06001ADD RID: 6877
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000D90 RID: 3472
		// (get) Token: 0x06001ADE RID: 6878
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x06001ADF RID: 6879
		[DispId(1003)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Execute();

		// Token: 0x17000D91 RID: 3473
		// (get) Token: 0x06001AE0 RID: 6880
		[DispId(1004)]
		WdSmartTagControlType Type { [DispId(1004)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000D92 RID: 3474
		// (get) Token: 0x06001AE1 RID: 6881
		[DispId(1005)]
		bool PresentInPane { [DispId(1005)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000D93 RID: 3475
		// (get) Token: 0x06001AE2 RID: 6882
		// (set) Token: 0x06001AE3 RID: 6883
		[DispId(1006)]
		bool ExpandHelp { [DispId(1006)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1006)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000D94 RID: 3476
		// (get) Token: 0x06001AE4 RID: 6884
		// (set) Token: 0x06001AE5 RID: 6885
		[DispId(1007)]
		bool CheckboxState { [DispId(1007)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1007)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000D95 RID: 3477
		// (get) Token: 0x06001AE6 RID: 6886
		// (set) Token: 0x06001AE7 RID: 6887
		[DispId(1008)]
		string TextboxText { [DispId(1008)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(1008)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000D96 RID: 3478
		// (get) Token: 0x06001AE8 RID: 6888
		// (set) Token: 0x06001AE9 RID: 6889
		[DispId(1009)]
		int ListSelection { [DispId(1009)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1009)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000D97 RID: 3479
		// (get) Token: 0x06001AEA RID: 6890
		// (set) Token: 0x06001AEB RID: 6891
		[DispId(1010)]
		int RadioGroupSelection { [DispId(1010)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1010)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000D98 RID: 3480
		// (get) Token: 0x06001AEC RID: 6892
		// (set) Token: 0x06001AED RID: 6893
		[DispId(1011)]
		bool ExpandDocumentFragment { [DispId(1011)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1011)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000D99 RID: 3481
		// (get) Token: 0x06001AEE RID: 6894
		[DispId(1012)]
		object ActiveXControl { [DispId(1012)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }
	}
}
