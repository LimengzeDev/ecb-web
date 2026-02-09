using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Microsoft.Office.Core;

namespace Excel
{
	// Token: 0x02000004 RID: 4
	[DefaultMember("RGB")]
	[Guid("000C0312-0000-0000-C000-000000000046")]
	[TypeLibType(4288)]
	[ComImport]
	public interface ColorFormat : _IMsoDispObj
	{
		// Token: 0x17000013 RID: 19
		// (get) Token: 0x0600001E RID: 30
		[DispId(1610743808)]
		object Application { [DispId(1610743808)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000014 RID: 20
		// (get) Token: 0x0600001F RID: 31
		[DispId(1610743809)]
		int Creator { [DispId(1610743809)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000015 RID: 21
		// (get) Token: 0x06000020 RID: 32
		[DispId(1)]
		object Parent { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000016 RID: 22
		// (get) Token: 0x06000021 RID: 33
		// (set) Token: 0x06000022 RID: 34
		[DispId(0)]
		[ComAliasName("Microsoft.Office.Core.MsoRGBType")]
		[IndexerName("RGB")]
		int RGB { [DispId(0)] [MethodImpl(MethodImplOptions.InternalCall)] [return: ComAliasName("Microsoft.Office.Core.MsoRGBType")] get; [DispId(0)] [MethodImpl(MethodImplOptions.InternalCall)] [param: ComAliasName("Microsoft.Office.Core.MsoRGBType")] [param: In] set; }

		// Token: 0x17000017 RID: 23
		// (get) Token: 0x06000023 RID: 35
		// (set) Token: 0x06000024 RID: 36
		[DispId(100)]
		int SchemeColor { [DispId(100)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(100)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000018 RID: 24
		// (get) Token: 0x06000025 RID: 37
		[DispId(101)]
		MsoColorType Type { [DispId(101)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000019 RID: 25
		// (get) Token: 0x06000026 RID: 38
		// (set) Token: 0x06000027 RID: 39
		[DispId(102)]
		float TintAndShade { [DispId(102)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(102)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }
	}
}
