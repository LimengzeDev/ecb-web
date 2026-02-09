using System;
using System.Collections;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using stdole;

namespace Microsoft.Office.Core
{
	// Token: 0x0200004E RID: 78
	[Guid("000C0302-0000-0000-C000-000000000046")]
	[TypeLibType(4288)]
	[ComImport]
	public interface _CommandBars : _IMsoDispObj, IEnumerable
	{
		// Token: 0x17000021 RID: 33
		// (get) Token: 0x0600002F RID: 47
		[DispId(1610743808)]
		object Application { [DispId(1610743808)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000022 RID: 34
		// (get) Token: 0x06000030 RID: 48
		[DispId(1610743809)]
		int Creator { [DispId(1610743809)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000023 RID: 35
		// (get) Token: 0x06000031 RID: 49
		[DispId(1610809344)]
		CommandBarControl ActionControl { [DispId(1610809344)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000024 RID: 36
		// (get) Token: 0x06000032 RID: 50
		[DispId(1610809345)]
		CommandBar ActiveMenuBar { [DispId(1610809345)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06000033 RID: 51
		[DispId(1610809346)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		CommandBar Add([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Name, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Position, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object MenuBar, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Temporary);

		// Token: 0x17000025 RID: 37
		// (get) Token: 0x06000034 RID: 52
		[DispId(1610809347)]
		int Count { [DispId(1610809347)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000026 RID: 38
		// (get) Token: 0x06000035 RID: 53
		// (set) Token: 0x06000036 RID: 54
		[DispId(1610809348)]
		bool DisplayTooltips { [DispId(1610809348)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610809348)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000027 RID: 39
		// (get) Token: 0x06000037 RID: 55
		// (set) Token: 0x06000038 RID: 56
		[DispId(1610809350)]
		bool DisplayKeysInTooltips { [DispId(1610809350)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610809350)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06000039 RID: 57
		[DispId(1610809352)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		CommandBarControl FindControl([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Type, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Id, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Tag, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Visible);

		// Token: 0x17000028 RID: 40
		[DispId(0)]
		CommandBar this[[MarshalAs(UnmanagedType.Struct)] [In] object Index]
		{
			[DispId(0)]
			[MethodImpl(MethodImplOptions.InternalCall)]
			[return: MarshalAs(UnmanagedType.Interface)]
			get;
		}

		// Token: 0x17000029 RID: 41
		// (get) Token: 0x0600003B RID: 59
		// (set) Token: 0x0600003C RID: 60
		[DispId(1610809354)]
		bool LargeButtons { [DispId(1610809354)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610809354)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700002A RID: 42
		// (get) Token: 0x0600003D RID: 61
		// (set) Token: 0x0600003E RID: 62
		[DispId(1610809356)]
		MsoMenuAnimation MenuAnimationStyle { [DispId(1610809356)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610809356)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x0600003F RID: 63
		[TypeLibFunc(1024)]
		[DispId(-4)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();

		// Token: 0x1700002B RID: 43
		// (get) Token: 0x06000040 RID: 64
		[DispId(1610809359)]
		object Parent { [DispId(1610809359)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x06000041 RID: 65
		[DispId(1610809360)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ReleaseFocus();

		// Token: 0x1700002C RID: 44
		// (get) Token: 0x06000042 RID: 66
		[DispId(1610809361)]
		int IdsString { [DispId(1610809361)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700002D RID: 45
		// (get) Token: 0x06000043 RID: 67
		[DispId(1610809362)]
		int TmcGetName { [TypeLibFunc(64)] [DispId(1610809362)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700002E RID: 46
		// (get) Token: 0x06000044 RID: 68
		// (set) Token: 0x06000045 RID: 69
		[DispId(1610809363)]
		bool AdaptiveMenus { [DispId(1610809363)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610809363)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06000046 RID: 70
		[DispId(1610809365)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		CommandBarControls FindControls([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Type, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Id, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Tag, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Visible);

		// Token: 0x06000047 RID: 71
		[DispId(1610809366)]
		[TypeLibFunc(64)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		CommandBar AddEx([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object TbidOrName, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Position, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object MenuBar, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Temporary, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object TbtrProtection);

		// Token: 0x1700002F RID: 47
		// (get) Token: 0x06000048 RID: 72
		// (set) Token: 0x06000049 RID: 73
		[DispId(1610809367)]
		bool DisplayFonts { [DispId(1610809367)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610809367)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000030 RID: 48
		// (get) Token: 0x0600004A RID: 74
		// (set) Token: 0x0600004B RID: 75
		[DispId(1610809369)]
		bool DisableCustomize { [DispId(1610809369)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610809369)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000031 RID: 49
		// (get) Token: 0x0600004C RID: 76
		// (set) Token: 0x0600004D RID: 77
		[DispId(1610809371)]
		bool DisableAskAQuestionDropdown { [DispId(1610809371)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610809371)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x0600004E RID: 78
		[DispId(1610809373)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ExecuteMso([MarshalAs(UnmanagedType.BStr)] [In] string idMso);

		// Token: 0x0600004F RID: 79
		[DispId(1610809374)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		bool GetEnabledMso([MarshalAs(UnmanagedType.BStr)] [In] string idMso);

		// Token: 0x06000050 RID: 80
		[DispId(1610809375)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		bool GetVisibleMso([MarshalAs(UnmanagedType.BStr)] [In] string idMso);

		// Token: 0x06000051 RID: 81
		[DispId(1610809376)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		bool GetPressedMso([MarshalAs(UnmanagedType.BStr)] [In] string idMso);

		// Token: 0x06000052 RID: 82
		[DispId(1610809377)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		string GetLabelMso([MarshalAs(UnmanagedType.BStr)] [In] string idMso);

		// Token: 0x06000053 RID: 83
		[DispId(1610809378)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		string GetScreentipMso([MarshalAs(UnmanagedType.BStr)] [In] string idMso);

		// Token: 0x06000054 RID: 84
		[DispId(1610809379)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		string GetSupertipMso([MarshalAs(UnmanagedType.BStr)] [In] string idMso);

		// Token: 0x06000055 RID: 85
		[DispId(1610809380)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: ComAliasName("stdole.IPictureDisp")]
		[return: MarshalAs(UnmanagedType.Interface)]
		IPictureDisp GetImageMso([MarshalAs(UnmanagedType.BStr)] [In] string idMso, [In] int Width, [In] int Height);

		// Token: 0x06000056 RID: 86
		[DispId(1610809381)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void CommitRenderingTransaction([In] int hwnd);
	}
}
