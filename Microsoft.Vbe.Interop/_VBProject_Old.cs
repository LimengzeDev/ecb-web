using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Vbe.Interop
{
	// Token: 0x02000027 RID: 39
	[Guid("0002E160-0000-0000-C000-000000000046")]
	[TypeLibType(4176)]
	[ComImport]
	public interface _VBProject_Old : _ProjectTemplate
	{
		// Token: 0x17000030 RID: 48
		// (get) Token: 0x06000071 RID: 113
		[DispId(1)]
		Application Application { [TypeLibFunc(64)] [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000031 RID: 49
		// (get) Token: 0x06000072 RID: 114
		[DispId(2)]
		Application Parent { [TypeLibFunc(64)] [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000032 RID: 50
		// (get) Token: 0x06000073 RID: 115
		// (set) Token: 0x06000074 RID: 116
		[DispId(116)]
		string HelpFile { [DispId(116)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(116)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000033 RID: 51
		// (get) Token: 0x06000075 RID: 117
		// (set) Token: 0x06000076 RID: 118
		[DispId(117)]
		int HelpContextID { [DispId(117)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(117)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000034 RID: 52
		// (get) Token: 0x06000077 RID: 119
		// (set) Token: 0x06000078 RID: 120
		[DispId(118)]
		string Description { [DispId(118)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(118)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000035 RID: 53
		// (get) Token: 0x06000079 RID: 121
		[DispId(119)]
		vbext_VBAMode Mode { [DispId(119)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000036 RID: 54
		// (get) Token: 0x0600007A RID: 122
		[DispId(120)]
		References References { [DispId(120)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000037 RID: 55
		// (get) Token: 0x0600007B RID: 123
		// (set) Token: 0x0600007C RID: 124
		[DispId(121)]
		string Name { [DispId(121)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(121)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000038 RID: 56
		// (get) Token: 0x0600007D RID: 125
		[DispId(122)]
		VBE VBE { [DispId(122)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000039 RID: 57
		// (get) Token: 0x0600007E RID: 126
		[DispId(123)]
		VBProjects Collection { [DispId(123)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700003A RID: 58
		// (get) Token: 0x0600007F RID: 127
		[DispId(131)]
		vbext_ProjectProtection Protection { [DispId(131)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700003B RID: 59
		// (get) Token: 0x06000080 RID: 128
		[DispId(133)]
		bool Saved { [DispId(133)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700003C RID: 60
		// (get) Token: 0x06000081 RID: 129
		[DispId(135)]
		VBComponents VBComponents { [DispId(135)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }
	}
}
