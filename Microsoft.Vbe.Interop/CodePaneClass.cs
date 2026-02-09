using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Vbe.Interop
{
	// Token: 0x02000050 RID: 80
	[TypeLibType(2)]
	[ClassInterface(0)]
	[Guid("0002E178-0000-0000-C000-000000000046")]
	[ComImport]
	public class CodePaneClass : _CodePane, CodePane
	{
		// Token: 0x060001A4 RID: 420
		[MethodImpl(MethodImplOptions.InternalCall)]
		public extern CodePaneClass();

		// Token: 0x170000E2 RID: 226
		// (get) Token: 0x060001A5 RID: 421
		[DispId(1610743808)]
		public virtual extern CodePanes Collection { [DispId(1610743808)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170000E3 RID: 227
		// (get) Token: 0x060001A6 RID: 422
		[DispId(1610743809)]
		public virtual extern VBE VBE { [DispId(1610743809)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170000E4 RID: 228
		// (get) Token: 0x060001A7 RID: 423
		[DispId(1610743810)]
		public virtual extern Window Window { [DispId(1610743810)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x060001A8 RID: 424
		[DispId(1610743811)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void GetSelection(out int StartLine, out int StartColumn, out int EndLine, out int EndColumn);

		// Token: 0x060001A9 RID: 425
		[DispId(1610743812)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void SetSelection([In] int StartLine, [In] int StartColumn, [In] int EndLine, [In] int EndColumn);

		// Token: 0x170000E5 RID: 229
		// (get) Token: 0x060001AA RID: 426
		// (set) Token: 0x060001AB RID: 427
		[DispId(1610743813)]
		public virtual extern int TopLine { [DispId(1610743813)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610743813)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170000E6 RID: 230
		// (get) Token: 0x060001AC RID: 428
		[DispId(1610743815)]
		public virtual extern int CountOfVisibleLines { [DispId(1610743815)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170000E7 RID: 231
		// (get) Token: 0x060001AD RID: 429
		[DispId(1610743816)]
		public virtual extern CodeModule CodeModule { [DispId(1610743816)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x060001AE RID: 430
		[DispId(1610743817)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void Show();

		// Token: 0x170000E8 RID: 232
		// (get) Token: 0x060001AF RID: 431
		[DispId(1610743818)]
		public virtual extern vbext_CodePaneview CodePaneView { [DispId(1610743818)] [MethodImpl(MethodImplOptions.InternalCall)] get; }
	}
}
