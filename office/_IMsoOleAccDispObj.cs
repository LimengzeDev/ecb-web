using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Core
{
	// Token: 0x0200004D RID: 77
	[TypeLibType(4304)]
	[Guid("000C0301-0000-0000-C000-000000000046")]
	[ComImport]
	public interface _IMsoOleAccDispObj : IAccessible
	{
		// Token: 0x17000011 RID: 17
		// (get) Token: 0x06000018 RID: 24
		[DispId(-5000)]
		object accParent { [DispId(-5000)] [TypeLibFunc(1088)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000012 RID: 18
		// (get) Token: 0x06000019 RID: 25
		[DispId(-5001)]
		int accChildCount { [TypeLibFunc(1088)] [DispId(-5001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000013 RID: 19
		// (get) Token: 0x0600001A RID: 26
		[DispId(-5002)]
		object accChild { [TypeLibFunc(1088)] [DispId(-5002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000014 RID: 20
		// (get) Token: 0x0600001B RID: 27
		// (set) Token: 0x0600002B RID: 43
		[DispId(-5003)]
		string accName { [TypeLibFunc(1088)] [DispId(-5003)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [TypeLibFunc(1088)] [DispId(-5003)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] [param: Optional] set; }

		// Token: 0x17000015 RID: 21
		// (get) Token: 0x0600001C RID: 28
		// (set) Token: 0x0600002C RID: 44
		[DispId(-5004)]
		string accValue { [DispId(-5004)] [TypeLibFunc(1088)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(-5004)] [TypeLibFunc(1088)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] [param: Optional] set; }

		// Token: 0x17000016 RID: 22
		// (get) Token: 0x0600001D RID: 29
		[DispId(-5005)]
		string accDescription { [TypeLibFunc(1088)] [DispId(-5005)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000017 RID: 23
		// (get) Token: 0x0600001E RID: 30
		[DispId(-5006)]
		object accRole { [DispId(-5006)] [TypeLibFunc(1088)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; }

		// Token: 0x17000018 RID: 24
		// (get) Token: 0x0600001F RID: 31
		[DispId(-5007)]
		object accState { [TypeLibFunc(1088)] [DispId(-5007)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; }

		// Token: 0x17000019 RID: 25
		// (get) Token: 0x06000020 RID: 32
		[DispId(-5008)]
		string accHelp { [TypeLibFunc(1088)] [DispId(-5008)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x1700001A RID: 26
		// (get) Token: 0x06000021 RID: 33
		[DispId(-5009)]
		int accHelpTopic { [DispId(-5009)] [TypeLibFunc(1088)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700001B RID: 27
		// (get) Token: 0x06000022 RID: 34
		[DispId(-5010)]
		string accKeyboardShortcut { [DispId(-5010)] [TypeLibFunc(1088)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x1700001C RID: 28
		// (get) Token: 0x06000023 RID: 35
		[DispId(-5011)]
		object accFocus { [TypeLibFunc(1088)] [DispId(-5011)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; }

		// Token: 0x1700001D RID: 29
		// (get) Token: 0x06000024 RID: 36
		[DispId(-5012)]
		object accSelection { [DispId(-5012)] [TypeLibFunc(1088)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; }

		// Token: 0x1700001E RID: 30
		// (get) Token: 0x06000025 RID: 37
		[DispId(-5013)]
		string accDefaultAction { [DispId(-5013)] [TypeLibFunc(1088)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x06000026 RID: 38
		[TypeLibFunc(1088)]
		[DispId(-5014)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void accSelect([In] int flagsSelect, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object varChild);

		// Token: 0x06000027 RID: 39
		[TypeLibFunc(1088)]
		[DispId(-5015)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void accLocation(out int pxLeft, out int pyTop, out int pcxWidth, out int pcyHeight, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object varChild);

		// Token: 0x06000028 RID: 40
		[DispId(-5016)]
		[TypeLibFunc(1088)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object accNavigate([In] int navDir, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object varStart);

		// Token: 0x06000029 RID: 41
		[DispId(-5017)]
		[TypeLibFunc(1088)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object accHitTest([In] int xLeft, [In] int yTop);

		// Token: 0x0600002A RID: 42
		[DispId(-5018)]
		[TypeLibFunc(1088)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void accDoDefaultAction([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object varChild);

		// Token: 0x1700001F RID: 31
		// (get) Token: 0x0600002D RID: 45
		[DispId(1610809344)]
		object Application { [DispId(1610809344)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000020 RID: 32
		// (get) Token: 0x0600002E RID: 46
		[DispId(1610809345)]
		int Creator { [DispId(1610809345)] [MethodImpl(MethodImplOptions.InternalCall)] get; }
	}
}
