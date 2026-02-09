using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Vbe.Interop
{
	// Token: 0x02000028 RID: 40
	[Guid("EEE00915-E393-11D1-BB03-00C04FB6C4A6")]
	[TypeLibType(4176)]
	[ComImport]
	public interface _VBProject : _VBProject_Old
	{
		// Token: 0x1700003D RID: 61
		// (get) Token: 0x06000082 RID: 130
		[DispId(1)]
		Application Application { [TypeLibFunc(64)] [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700003E RID: 62
		// (get) Token: 0x06000083 RID: 131
		[DispId(2)]
		Application Parent { [DispId(2)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700003F RID: 63
		// (get) Token: 0x06000084 RID: 132
		// (set) Token: 0x06000085 RID: 133
		[DispId(116)]
		string HelpFile { [DispId(116)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(116)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000040 RID: 64
		// (get) Token: 0x06000086 RID: 134
		// (set) Token: 0x06000087 RID: 135
		[DispId(117)]
		int HelpContextID { [DispId(117)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(117)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000041 RID: 65
		// (get) Token: 0x06000088 RID: 136
		// (set) Token: 0x06000089 RID: 137
		[DispId(118)]
		string Description { [DispId(118)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(118)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000042 RID: 66
		// (get) Token: 0x0600008A RID: 138
		[DispId(119)]
		vbext_VBAMode Mode { [DispId(119)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000043 RID: 67
		// (get) Token: 0x0600008B RID: 139
		[DispId(120)]
		References References { [DispId(120)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000044 RID: 68
		// (get) Token: 0x0600008C RID: 140
		// (set) Token: 0x0600008D RID: 141
		[DispId(121)]
		string Name { [DispId(121)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(121)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000045 RID: 69
		// (get) Token: 0x0600008E RID: 142
		[DispId(122)]
		VBE VBE { [DispId(122)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000046 RID: 70
		// (get) Token: 0x0600008F RID: 143
		[DispId(123)]
		VBProjects Collection { [DispId(123)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000047 RID: 71
		// (get) Token: 0x06000090 RID: 144
		[DispId(131)]
		vbext_ProjectProtection Protection { [DispId(131)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000048 RID: 72
		// (get) Token: 0x06000091 RID: 145
		[DispId(133)]
		bool Saved { [DispId(133)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000049 RID: 73
		// (get) Token: 0x06000092 RID: 146
		[DispId(135)]
		VBComponents VBComponents { [DispId(135)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06000093 RID: 147
		[DispId(138)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SaveAs([MarshalAs(UnmanagedType.BStr)] [In] string FileName);

		// Token: 0x06000094 RID: 148
		[DispId(139)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void MakeCompiledFile();

		// Token: 0x1700004A RID: 74
		// (get) Token: 0x06000095 RID: 149
		[DispId(140)]
		vbext_ProjectType Type { [DispId(140)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700004B RID: 75
		// (get) Token: 0x06000096 RID: 150
		[DispId(141)]
		string FileName { [DispId(141)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x1700004C RID: 76
		// (get) Token: 0x06000097 RID: 151
		// (set) Token: 0x06000098 RID: 152
		[DispId(142)]
		string BuildFileName { [DispId(142)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(142)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }
	}
}
