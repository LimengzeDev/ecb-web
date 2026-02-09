using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Microsoft.Office.Core;

namespace Excel
{
	// Token: 0x02000003 RID: 3
	[TypeLibType(4288)]
	[Guid("000C0311-0000-0000-C000-000000000046")]
	[ComImport]
	public interface CalloutFormat : _IMsoDispObj
	{
		// Token: 0x17000006 RID: 6
		// (get) Token: 0x06000007 RID: 7
		[DispId(1610743808)]
		object Application { [DispId(1610743808)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000007 RID: 7
		// (get) Token: 0x06000008 RID: 8
		[DispId(1610743809)]
		int Creator { [DispId(1610743809)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000008 RID: 8
		// (get) Token: 0x06000009 RID: 9
		[DispId(1)]
		object Parent { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x0600000A RID: 10
		[DispId(10)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void AutomaticLength();

		// Token: 0x0600000B RID: 11
		[DispId(11)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void CustomDrop([In] float Drop);

		// Token: 0x0600000C RID: 12
		[DispId(12)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void CustomLength([In] float Length);

		// Token: 0x0600000D RID: 13
		[DispId(13)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void PresetDrop([In] MsoCalloutDropType DropType);

		// Token: 0x17000009 RID: 9
		// (get) Token: 0x0600000E RID: 14
		// (set) Token: 0x0600000F RID: 15
		[DispId(100)]
		MsoTriState Accent { [DispId(100)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(100)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700000A RID: 10
		// (get) Token: 0x06000010 RID: 16
		// (set) Token: 0x06000011 RID: 17
		[DispId(101)]
		MsoCalloutAngleType Angle { [DispId(101)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(101)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700000B RID: 11
		// (get) Token: 0x06000012 RID: 18
		// (set) Token: 0x06000013 RID: 19
		[DispId(102)]
		MsoTriState AutoAttach { [DispId(102)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(102)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700000C RID: 12
		// (get) Token: 0x06000014 RID: 20
		[DispId(103)]
		MsoTriState AutoLength { [DispId(103)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700000D RID: 13
		// (get) Token: 0x06000015 RID: 21
		// (set) Token: 0x06000016 RID: 22
		[DispId(104)]
		MsoTriState Border { [DispId(104)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(104)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700000E RID: 14
		// (get) Token: 0x06000017 RID: 23
		[DispId(105)]
		float Drop { [DispId(105)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700000F RID: 15
		// (get) Token: 0x06000018 RID: 24
		[DispId(106)]
		MsoCalloutDropType DropType { [DispId(106)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000010 RID: 16
		// (get) Token: 0x06000019 RID: 25
		// (set) Token: 0x0600001A RID: 26
		[DispId(107)]
		float Gap { [DispId(107)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(107)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000011 RID: 17
		// (get) Token: 0x0600001B RID: 27
		[DispId(108)]
		float Length { [DispId(108)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000012 RID: 18
		// (get) Token: 0x0600001C RID: 28
		// (set) Token: 0x0600001D RID: 29
		[DispId(109)]
		MsoCalloutType Type { [DispId(109)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(109)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }
	}
}
