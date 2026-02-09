using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Vbe.Interop
{
	// Token: 0x0200003D RID: 61
	[TypeLibType(2)]
	[ClassInterface(0)]
	[Guid("BE39F3DA-1B13-11D0-887F-00A0C90F2744")]
	[ComImport]
	public class VBComponentClass : _VBComponent, VBComponent
	{
		// Token: 0x06000124 RID: 292
		[MethodImpl(MethodImplOptions.InternalCall)]
		public extern VBComponentClass();

		// Token: 0x17000095 RID: 149
		// (get) Token: 0x06000125 RID: 293
		[DispId(10)]
		public virtual extern bool Saved { [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000096 RID: 150
		// (get) Token: 0x06000126 RID: 294
		// (set) Token: 0x06000127 RID: 295
		[DispId(48)]
		public virtual extern string Name { [DispId(48)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(48)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000097 RID: 151
		// (get) Token: 0x06000128 RID: 296
		[DispId(49)]
		public virtual extern object Designer { [DispId(49)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000098 RID: 152
		// (get) Token: 0x06000129 RID: 297
		[DispId(50)]
		public virtual extern CodeModule CodeModule { [DispId(50)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000099 RID: 153
		// (get) Token: 0x0600012A RID: 298
		[DispId(51)]
		public virtual extern vbext_ComponentType Type { [DispId(51)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x0600012B RID: 299
		[DispId(52)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void Export([MarshalAs(UnmanagedType.BStr)] [In] string FileName);

		// Token: 0x1700009A RID: 154
		// (get) Token: 0x0600012C RID: 300
		[DispId(53)]
		public virtual extern VBE VBE { [DispId(53)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700009B RID: 155
		// (get) Token: 0x0600012D RID: 301
		[DispId(54)]
		public virtual extern VBComponents Collection { [DispId(54)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700009C RID: 156
		// (get) Token: 0x0600012E RID: 302
		[DispId(55)]
		public virtual extern bool HasOpenDesigner { [DispId(55)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700009D RID: 157
		// (get) Token: 0x0600012F RID: 303
		[DispId(56)]
		public virtual extern Properties Properties { [DispId(56)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06000130 RID: 304
		[DispId(57)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern Window DesignerWindow();

		// Token: 0x06000131 RID: 305
		[DispId(60)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void Activate();

		// Token: 0x1700009E RID: 158
		// (get) Token: 0x06000132 RID: 306
		[DispId(64)]
		public virtual extern string DesignerID { [DispId(64)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }
	}
}
