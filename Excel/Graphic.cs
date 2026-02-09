using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Microsoft.Office.Core;

namespace Excel
{
	// Token: 0x02000282 RID: 642
	[InterfaceType(2)]
	[TypeLibType(4096)]
	[Guid("00024459-0000-0000-C000-000000000046")]
	[ComImport]
	public interface Graphic
	{
		// Token: 0x17001B6B RID: 7019
		// (get) Token: 0x060036DA RID: 14042
		[DispId(148)]
		Application Application { [DispId(148)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001B6C RID: 7020
		// (get) Token: 0x060036DB RID: 14043
		[DispId(149)]
		XlCreator Creator { [DispId(149)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001B6D RID: 7021
		// (get) Token: 0x060036DC RID: 14044
		[DispId(150)]
		object Parent { [DispId(150)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17001B6E RID: 7022
		// (get) Token: 0x060036DD RID: 14045
		// (set) Token: 0x060036DE RID: 14046
		[DispId(2194)]
		float Brightness { [DispId(2194)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(2194)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001B6F RID: 7023
		// (get) Token: 0x060036DF RID: 14047
		// (set) Token: 0x060036E0 RID: 14048
		[DispId(2195)]
		MsoPictureColorType ColorType { [DispId(2195)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(2195)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001B70 RID: 7024
		// (get) Token: 0x060036E1 RID: 14049
		// (set) Token: 0x060036E2 RID: 14050
		[DispId(2196)]
		float Contrast { [DispId(2196)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(2196)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001B71 RID: 7025
		// (get) Token: 0x060036E3 RID: 14051
		// (set) Token: 0x060036E4 RID: 14052
		[DispId(2197)]
		float CropBottom { [DispId(2197)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(2197)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001B72 RID: 7026
		// (get) Token: 0x060036E5 RID: 14053
		// (set) Token: 0x060036E6 RID: 14054
		[DispId(2198)]
		float CropLeft { [DispId(2198)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(2198)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001B73 RID: 7027
		// (get) Token: 0x060036E7 RID: 14055
		// (set) Token: 0x060036E8 RID: 14056
		[DispId(2199)]
		float CropRight { [DispId(2199)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(2199)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001B74 RID: 7028
		// (get) Token: 0x060036E9 RID: 14057
		// (set) Token: 0x060036EA RID: 14058
		[DispId(2200)]
		float CropTop { [DispId(2200)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(2200)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001B75 RID: 7029
		// (get) Token: 0x060036EB RID: 14059
		// (set) Token: 0x060036EC RID: 14060
		[DispId(1415)]
		string Filename { [DispId(1415)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(1415)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17001B76 RID: 7030
		// (get) Token: 0x060036ED RID: 14061
		// (set) Token: 0x060036EE RID: 14062
		[DispId(123)]
		float Height { [DispId(123)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(123)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001B77 RID: 7031
		// (get) Token: 0x060036EF RID: 14063
		// (set) Token: 0x060036F0 RID: 14064
		[DispId(1700)]
		MsoTriState LockAspectRatio { [DispId(1700)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(1700)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001B78 RID: 7032
		// (get) Token: 0x060036F1 RID: 14065
		// (set) Token: 0x060036F2 RID: 14066
		[DispId(122)]
		float Width { [DispId(122)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(122)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }
	}
}
