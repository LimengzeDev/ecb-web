using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x02000104 RID: 260
	[TypeLibType(4176)]
	[Guid("000209A4-0000-0000-C000-000000000046")]
	[ComImport]
	public interface _OLEControl
	{
		// Token: 0x170004DB RID: 1243
		// (get) Token: 0x0600090D RID: 2317
		// (set) Token: 0x0600090E RID: 2318
		[DispId(-2147417853)]
		float Left { [DispId(-2147417853)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(-2147417853)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170004DC RID: 1244
		// (get) Token: 0x0600090F RID: 2319
		// (set) Token: 0x06000910 RID: 2320
		[DispId(-2147417852)]
		float Top { [DispId(-2147417852)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(-2147417852)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170004DD RID: 1245
		// (get) Token: 0x06000911 RID: 2321
		// (set) Token: 0x06000912 RID: 2322
		[DispId(-2147417851)]
		float Height { [DispId(-2147417851)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(-2147417851)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170004DE RID: 1246
		// (get) Token: 0x06000913 RID: 2323
		// (set) Token: 0x06000914 RID: 2324
		[DispId(-2147417850)]
		float Width { [DispId(-2147417850)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(-2147417850)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170004DF RID: 1247
		// (get) Token: 0x06000915 RID: 2325
		// (set) Token: 0x06000916 RID: 2326
		[DispId(-2147418112)]
		string Name { [DispId(-2147418112)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(-2147418112)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170004E0 RID: 1248
		// (get) Token: 0x06000917 RID: 2327
		[DispId(-2147417849)]
		object Automation { [DispId(-2147417849)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x06000918 RID: 2328
		[DispId(-2147417568)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Select();

		// Token: 0x06000919 RID: 2329
		[DispId(-2147417560)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Copy();

		// Token: 0x0600091A RID: 2330
		[DispId(-2147417559)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Cut();

		// Token: 0x0600091B RID: 2331
		[DispId(-2147417520)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Delete();

		// Token: 0x0600091C RID: 2332
		[DispId(-2147417519)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Activate();

		// Token: 0x170004E1 RID: 1249
		// (get) Token: 0x0600091D RID: 2333
		// (set) Token: 0x0600091E RID: 2334
		[DispId(-2147415101)]
		string AltHTML { [DispId(-2147415101)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(-2147415101)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }
	}
}
