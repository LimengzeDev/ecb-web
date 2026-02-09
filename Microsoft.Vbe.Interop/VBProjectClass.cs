using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Vbe.Interop
{
	// Token: 0x02000029 RID: 41
	[TypeLibType(2)]
	[ClassInterface(0)]
	[Guid("0002E169-0000-0000-C000-000000000046")]
	[ComImport]
	public class VBProjectClass : _VBProject, VBProject
	{
		// Token: 0x06000099 RID: 153
		[MethodImpl(MethodImplOptions.InternalCall)]
		public extern VBProjectClass();

		// Token: 0x1700004D RID: 77
		// (get) Token: 0x0600009A RID: 154
		[DispId(1)]
		public virtual extern Application Application { [DispId(1)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700004E RID: 78
		// (get) Token: 0x0600009B RID: 155
		[DispId(2)]
		public virtual extern Application Parent { [DispId(2)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700004F RID: 79
		// (get) Token: 0x0600009C RID: 156
		// (set) Token: 0x0600009D RID: 157
		[DispId(116)]
		public virtual extern string HelpFile { [DispId(116)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(116)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000050 RID: 80
		// (get) Token: 0x0600009E RID: 158
		// (set) Token: 0x0600009F RID: 159
		[DispId(117)]
		public virtual extern int HelpContextID { [DispId(117)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(117)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000051 RID: 81
		// (get) Token: 0x060000A0 RID: 160
		// (set) Token: 0x060000A1 RID: 161
		[DispId(118)]
		public virtual extern string Description { [DispId(118)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(118)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000052 RID: 82
		// (get) Token: 0x060000A2 RID: 162
		[DispId(119)]
		public virtual extern vbext_VBAMode Mode { [DispId(119)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000053 RID: 83
		// (get) Token: 0x060000A3 RID: 163
		[DispId(120)]
		public virtual extern References References { [DispId(120)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000054 RID: 84
		// (get) Token: 0x060000A4 RID: 164
		// (set) Token: 0x060000A5 RID: 165
		[DispId(121)]
		public virtual extern string Name { [DispId(121)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(121)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000055 RID: 85
		// (get) Token: 0x060000A6 RID: 166
		[DispId(122)]
		public virtual extern VBE VBE { [DispId(122)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000056 RID: 86
		// (get) Token: 0x060000A7 RID: 167
		[DispId(123)]
		public virtual extern VBProjects Collection { [DispId(123)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000057 RID: 87
		// (get) Token: 0x060000A8 RID: 168
		[DispId(131)]
		public virtual extern vbext_ProjectProtection Protection { [DispId(131)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000058 RID: 88
		// (get) Token: 0x060000A9 RID: 169
		[DispId(133)]
		public virtual extern bool Saved { [DispId(133)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000059 RID: 89
		// (get) Token: 0x060000AA RID: 170
		[DispId(135)]
		public virtual extern VBComponents VBComponents { [DispId(135)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x060000AB RID: 171
		[DispId(138)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void SaveAs([MarshalAs(UnmanagedType.BStr)] [In] string FileName);

		// Token: 0x060000AC RID: 172
		[DispId(139)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void MakeCompiledFile();

		// Token: 0x1700005A RID: 90
		// (get) Token: 0x060000AD RID: 173
		[DispId(140)]
		public virtual extern vbext_ProjectType Type { [DispId(140)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700005B RID: 91
		// (get) Token: 0x060000AE RID: 174
		[DispId(141)]
		public virtual extern string FileName { [DispId(141)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x1700005C RID: 92
		// (get) Token: 0x060000AF RID: 175
		// (set) Token: 0x060000B0 RID: 176
		[DispId(142)]
		public virtual extern string BuildFileName { [DispId(142)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(142)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }
	}
}
