using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Microsoft.Office.Core;

namespace Excel
{
	// Token: 0x02000008 RID: 8
	[Guid("000C031A-0000-0000-C000-000000000046")]
	[TypeLibType(4288)]
	[ComImport]
	public interface PictureFormat : _IMsoDispObj
	{
		// Token: 0x17000035 RID: 53
		// (get) Token: 0x06000058 RID: 88
		[DispId(1610743808)]
		object Application { [DispId(1610743808)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000036 RID: 54
		// (get) Token: 0x06000059 RID: 89
		[DispId(1610743809)]
		int Creator { [DispId(1610743809)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000037 RID: 55
		// (get) Token: 0x0600005A RID: 90
		[DispId(1)]
		object Parent { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x0600005B RID: 91
		[DispId(10)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void IncrementBrightness([In] float Increment);

		// Token: 0x0600005C RID: 92
		[DispId(11)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void IncrementContrast([In] float Increment);

		// Token: 0x17000038 RID: 56
		// (get) Token: 0x0600005D RID: 93
		// (set) Token: 0x0600005E RID: 94
		[DispId(100)]
		float Brightness { [DispId(100)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(100)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000039 RID: 57
		// (get) Token: 0x0600005F RID: 95
		// (set) Token: 0x06000060 RID: 96
		[DispId(101)]
		MsoPictureColorType ColorType { [DispId(101)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(101)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700003A RID: 58
		// (get) Token: 0x06000061 RID: 97
		// (set) Token: 0x06000062 RID: 98
		[DispId(102)]
		float Contrast { [DispId(102)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(102)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700003B RID: 59
		// (get) Token: 0x06000063 RID: 99
		// (set) Token: 0x06000064 RID: 100
		[DispId(103)]
		float CropBottom { [DispId(103)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(103)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700003C RID: 60
		// (get) Token: 0x06000065 RID: 101
		// (set) Token: 0x06000066 RID: 102
		[DispId(104)]
		float CropLeft { [DispId(104)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(104)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700003D RID: 61
		// (get) Token: 0x06000067 RID: 103
		// (set) Token: 0x06000068 RID: 104
		[DispId(105)]
		float CropRight { [DispId(105)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(105)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700003E RID: 62
		// (get) Token: 0x06000069 RID: 105
		// (set) Token: 0x0600006A RID: 106
		[DispId(106)]
		float CropTop { [DispId(106)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(106)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700003F RID: 63
		// (get) Token: 0x0600006B RID: 107
		// (set) Token: 0x0600006C RID: 108
		[DispId(107)]
		[ComAliasName("Microsoft.Office.Core.MsoRGBType")]
		int TransparencyColor { [DispId(107)] [MethodImpl(MethodImplOptions.InternalCall)] [return: ComAliasName("Microsoft.Office.Core.MsoRGBType")] get; [DispId(107)] [MethodImpl(MethodImplOptions.InternalCall)] [param: ComAliasName("Microsoft.Office.Core.MsoRGBType")] [param: In] set; }

		// Token: 0x17000040 RID: 64
		// (get) Token: 0x0600006D RID: 109
		// (set) Token: 0x0600006E RID: 110
		[DispId(108)]
		MsoTriState TransparentBackground { [DispId(108)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(108)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }
	}
}
