using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Core
{
	// Token: 0x0200004B RID: 75
	[TypeLibType(4176)]
	[Guid("618736E0-3C3D-11CF-810C-00AA00389B71")]
	[ComImport]
	public interface IAccessible
	{
		// Token: 0x17000001 RID: 1
		// (get) Token: 0x06000001 RID: 1
		[DispId(-5000)]
		object accParent { [DispId(-5000)] [TypeLibFunc(1088)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000002 RID: 2
		// (get) Token: 0x06000002 RID: 2
		[DispId(-5001)]
		int accChildCount { [TypeLibFunc(1088)] [DispId(-5001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000003 RID: 3
		// (get) Token: 0x06000003 RID: 3
		[DispId(-5002)]
		object accChild { [TypeLibFunc(1088)] [DispId(-5002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000004 RID: 4
		// (get) Token: 0x06000004 RID: 4
		// (set) Token: 0x06000014 RID: 20
		[DispId(-5003)]
		string accName { [DispId(-5003)] [TypeLibFunc(1088)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(-5003)] [TypeLibFunc(1088)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] [param: Optional] set; }

		// Token: 0x17000005 RID: 5
		// (get) Token: 0x06000005 RID: 5
		// (set) Token: 0x06000015 RID: 21
		[DispId(-5004)]
		string accValue { [TypeLibFunc(1088)] [DispId(-5004)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [TypeLibFunc(1088)] [DispId(-5004)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] [param: Optional] set; }

		// Token: 0x17000006 RID: 6
		// (get) Token: 0x06000006 RID: 6
		[DispId(-5005)]
		string accDescription { [DispId(-5005)] [TypeLibFunc(1088)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000007 RID: 7
		// (get) Token: 0x06000007 RID: 7
		[DispId(-5006)]
		object accRole { [DispId(-5006)] [TypeLibFunc(1088)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; }

		// Token: 0x17000008 RID: 8
		// (get) Token: 0x06000008 RID: 8
		[DispId(-5007)]
		object accState { [TypeLibFunc(1088)] [DispId(-5007)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; }

		// Token: 0x17000009 RID: 9
		// (get) Token: 0x06000009 RID: 9
		[DispId(-5008)]
		string accHelp { [TypeLibFunc(1088)] [DispId(-5008)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x1700000A RID: 10
		// (get) Token: 0x0600000A RID: 10
		[DispId(-5009)]
		int accHelpTopic { [DispId(-5009)] [TypeLibFunc(1088)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700000B RID: 11
		// (get) Token: 0x0600000B RID: 11
		[DispId(-5010)]
		string accKeyboardShortcut { [TypeLibFunc(1088)] [DispId(-5010)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x1700000C RID: 12
		// (get) Token: 0x0600000C RID: 12
		[DispId(-5011)]
		object accFocus { [TypeLibFunc(1088)] [DispId(-5011)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; }

		// Token: 0x1700000D RID: 13
		// (get) Token: 0x0600000D RID: 13
		[DispId(-5012)]
		object accSelection { [DispId(-5012)] [TypeLibFunc(1088)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; }

		// Token: 0x1700000E RID: 14
		// (get) Token: 0x0600000E RID: 14
		[DispId(-5013)]
		string accDefaultAction { [TypeLibFunc(1088)] [DispId(-5013)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x0600000F RID: 15
		[DispId(-5014)]
		[TypeLibFunc(1088)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void accSelect([In] int flagsSelect, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object varChild);

		// Token: 0x06000010 RID: 16
		[DispId(-5015)]
		[TypeLibFunc(1088)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void accLocation(out int pxLeft, out int pyTop, out int pcxWidth, out int pcyHeight, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object varChild);

		// Token: 0x06000011 RID: 17
		[DispId(-5016)]
		[TypeLibFunc(1088)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object accNavigate([In] int navDir, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object varStart);

		// Token: 0x06000012 RID: 18
		[DispId(-5017)]
		[TypeLibFunc(1088)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object accHitTest([In] int xLeft, [In] int yTop);

		// Token: 0x06000013 RID: 19
		[DispId(-5018)]
		[TypeLibFunc(1088)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void accDoDefaultAction([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object varChild);
	}
}
