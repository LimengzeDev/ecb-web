using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Vbe.Interop
{
	// Token: 0x0200003C RID: 60
	[Guid("EEE00921-E393-11D1-BB03-00C04FB6C4A6")]
	[TypeLibType(4160)]
	[ComImport]
	public interface _VBComponent : _VBComponent_Old
	{
		// Token: 0x1700008B RID: 139
		// (get) Token: 0x06000116 RID: 278
		[DispId(10)]
		bool Saved { [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700008C RID: 140
		// (get) Token: 0x06000117 RID: 279
		// (set) Token: 0x06000118 RID: 280
		[DispId(48)]
		string Name { [DispId(48)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(48)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x1700008D RID: 141
		// (get) Token: 0x06000119 RID: 281
		[DispId(49)]
		object Designer { [DispId(49)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x1700008E RID: 142
		// (get) Token: 0x0600011A RID: 282
		[DispId(50)]
		CodeModule CodeModule { [DispId(50)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700008F RID: 143
		// (get) Token: 0x0600011B RID: 283
		[DispId(51)]
		vbext_ComponentType Type { [DispId(51)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x0600011C RID: 284
		[DispId(52)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Export([MarshalAs(UnmanagedType.BStr)] [In] string FileName);

		// Token: 0x17000090 RID: 144
		// (get) Token: 0x0600011D RID: 285
		[DispId(53)]
		VBE VBE { [DispId(53)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000091 RID: 145
		// (get) Token: 0x0600011E RID: 286
		[DispId(54)]
		VBComponents Collection { [DispId(54)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000092 RID: 146
		// (get) Token: 0x0600011F RID: 287
		[DispId(55)]
		bool HasOpenDesigner { [DispId(55)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000093 RID: 147
		// (get) Token: 0x06000120 RID: 288
		[DispId(56)]
		Properties Properties { [DispId(56)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06000121 RID: 289
		[DispId(57)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Window DesignerWindow();

		// Token: 0x06000122 RID: 290
		[DispId(60)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Activate();

		// Token: 0x17000094 RID: 148
		// (get) Token: 0x06000123 RID: 291
		[DispId(64)]
		string DesignerID { [DispId(64)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }
	}
}
