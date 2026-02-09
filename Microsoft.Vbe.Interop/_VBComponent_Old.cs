using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Vbe.Interop
{
	// Token: 0x0200003B RID: 59
	[TypeLibType(4176)]
	[Guid("0002E164-0000-0000-C000-000000000046")]
	[ComImport]
	public interface _VBComponent_Old
	{
		// Token: 0x17000082 RID: 130
		// (get) Token: 0x06000109 RID: 265
		[DispId(10)]
		bool Saved { [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000083 RID: 131
		// (get) Token: 0x0600010A RID: 266
		// (set) Token: 0x0600010B RID: 267
		[DispId(48)]
		string Name { [DispId(48)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(48)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000084 RID: 132
		// (get) Token: 0x0600010C RID: 268
		[DispId(49)]
		object Designer { [DispId(49)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000085 RID: 133
		// (get) Token: 0x0600010D RID: 269
		[DispId(50)]
		CodeModule CodeModule { [DispId(50)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000086 RID: 134
		// (get) Token: 0x0600010E RID: 270
		[DispId(51)]
		vbext_ComponentType Type { [DispId(51)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x0600010F RID: 271
		[DispId(52)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Export([MarshalAs(UnmanagedType.BStr)] [In] string FileName);

		// Token: 0x17000087 RID: 135
		// (get) Token: 0x06000110 RID: 272
		[DispId(53)]
		VBE VBE { [DispId(53)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000088 RID: 136
		// (get) Token: 0x06000111 RID: 273
		[DispId(54)]
		VBComponents Collection { [DispId(54)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000089 RID: 137
		// (get) Token: 0x06000112 RID: 274
		[DispId(55)]
		bool HasOpenDesigner { [DispId(55)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700008A RID: 138
		// (get) Token: 0x06000113 RID: 275
		[DispId(56)]
		Properties Properties { [DispId(56)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06000114 RID: 276
		[DispId(57)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Window DesignerWindow();

		// Token: 0x06000115 RID: 277
		[DispId(60)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Activate();
	}
}
