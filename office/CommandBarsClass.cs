using System;
using System.Collections;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using stdole;

namespace Microsoft.Office.Core
{
	// Token: 0x0200008D RID: 141
	[Guid("55F88893-7708-11D1-ACEB-006008961DA5")]
	[ClassInterface(0)]
	[ComSourceInterfaces("Microsoft.Office.Core._CommandBarsEvents\0\0")]
	[ComImport]
	public class CommandBarsClass : _CommandBars, CommandBars, _CommandBarsEvents_Event, IEnumerable
	{
		// Token: 0x06000582 RID: 1410
		[MethodImpl(MethodImplOptions.InternalCall)]
		internal extern CommandBarsClass();

		// Token: 0x17000313 RID: 787
		// (get) Token: 0x06000583 RID: 1411
		[DispId(1610743808)]
		public virtual extern object Application { [DispId(1610743808)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000314 RID: 788
		// (get) Token: 0x06000584 RID: 1412
		[DispId(1610743809)]
		public virtual extern int Creator { [DispId(1610743809)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000315 RID: 789
		// (get) Token: 0x06000585 RID: 1413
		[DispId(1610809344)]
		public virtual extern CommandBarControl ActionControl { [DispId(1610809344)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000316 RID: 790
		// (get) Token: 0x06000586 RID: 1414
		[DispId(1610809345)]
		public virtual extern CommandBar ActiveMenuBar { [DispId(1610809345)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06000587 RID: 1415
		[DispId(1610809346)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern CommandBar Add([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Name, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Position, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object MenuBar, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Temporary);

		// Token: 0x17000317 RID: 791
		// (get) Token: 0x06000588 RID: 1416
		[DispId(1610809347)]
		public virtual extern int Count { [DispId(1610809347)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000318 RID: 792
		// (get) Token: 0x06000589 RID: 1417
		// (set) Token: 0x0600058A RID: 1418
		[DispId(1610809348)]
		public virtual extern bool DisplayTooltips { [DispId(1610809348)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610809348)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000319 RID: 793
		// (get) Token: 0x0600058B RID: 1419
		// (set) Token: 0x0600058C RID: 1420
		[DispId(1610809350)]
		public virtual extern bool DisplayKeysInTooltips { [DispId(1610809350)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610809350)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x0600058D RID: 1421
		[DispId(1610809352)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern CommandBarControl FindControl([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Type, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Id, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Tag, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Visible);

		// Token: 0x1700031A RID: 794
		[DispId(0)]
		public virtual extern CommandBar this[[MarshalAs(UnmanagedType.Struct)] [In] object Index]
		{
			[DispId(0)]
			[MethodImpl(MethodImplOptions.InternalCall)]
			[return: MarshalAs(UnmanagedType.Interface)]
			get;
		}

		// Token: 0x1700031B RID: 795
		// (get) Token: 0x0600058F RID: 1423
		// (set) Token: 0x06000590 RID: 1424
		[DispId(1610809354)]
		public virtual extern bool LargeButtons { [DispId(1610809354)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610809354)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700031C RID: 796
		// (get) Token: 0x06000591 RID: 1425
		// (set) Token: 0x06000592 RID: 1426
		[DispId(1610809356)]
		public virtual extern MsoMenuAnimation MenuAnimationStyle { [DispId(1610809356)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610809356)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06000593 RID: 1427
		[TypeLibFunc(1024)]
		[DispId(-4)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		public virtual extern IEnumerator GetEnumerator();

		// Token: 0x1700031D RID: 797
		// (get) Token: 0x06000594 RID: 1428
		[DispId(1610809359)]
		public virtual extern object Parent { [DispId(1610809359)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x06000595 RID: 1429
		[DispId(1610809360)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void ReleaseFocus();

		// Token: 0x1700031E RID: 798
		// (get) Token: 0x06000596 RID: 1430
		[DispId(1610809361)]
		public virtual extern int IdsString { [DispId(1610809361)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700031F RID: 799
		// (get) Token: 0x06000597 RID: 1431
		[DispId(1610809362)]
		public virtual extern int TmcGetName { [TypeLibFunc(64)] [DispId(1610809362)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000320 RID: 800
		// (get) Token: 0x06000598 RID: 1432
		// (set) Token: 0x06000599 RID: 1433
		[DispId(1610809363)]
		public virtual extern bool AdaptiveMenus { [DispId(1610809363)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610809363)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x0600059A RID: 1434
		[DispId(1610809365)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern CommandBarControls FindControls([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Type, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Id, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Tag, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Visible);

		// Token: 0x0600059B RID: 1435
		[DispId(1610809366)]
		[TypeLibFunc(64)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern CommandBar AddEx([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object TbidOrName, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Position, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object MenuBar, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Temporary, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object TbtrProtection);

		// Token: 0x17000321 RID: 801
		// (get) Token: 0x0600059C RID: 1436
		// (set) Token: 0x0600059D RID: 1437
		[DispId(1610809367)]
		public virtual extern bool DisplayFonts { [DispId(1610809367)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610809367)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000322 RID: 802
		// (get) Token: 0x0600059E RID: 1438
		// (set) Token: 0x0600059F RID: 1439
		[DispId(1610809369)]
		public virtual extern bool DisableCustomize { [DispId(1610809369)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610809369)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000323 RID: 803
		// (get) Token: 0x060005A0 RID: 1440
		// (set) Token: 0x060005A1 RID: 1441
		[DispId(1610809371)]
		public virtual extern bool DisableAskAQuestionDropdown { [DispId(1610809371)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610809371)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x060005A2 RID: 1442
		[DispId(1610809373)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void ExecuteMso([MarshalAs(UnmanagedType.BStr)] [In] string idMso);

		// Token: 0x060005A3 RID: 1443
		[DispId(1610809374)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern bool GetEnabledMso([MarshalAs(UnmanagedType.BStr)] [In] string idMso);

		// Token: 0x060005A4 RID: 1444
		[DispId(1610809375)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern bool GetVisibleMso([MarshalAs(UnmanagedType.BStr)] [In] string idMso);

		// Token: 0x060005A5 RID: 1445
		[DispId(1610809376)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern bool GetPressedMso([MarshalAs(UnmanagedType.BStr)] [In] string idMso);

		// Token: 0x060005A6 RID: 1446
		[DispId(1610809377)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		public virtual extern string GetLabelMso([MarshalAs(UnmanagedType.BStr)] [In] string idMso);

		// Token: 0x060005A7 RID: 1447
		[DispId(1610809378)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		public virtual extern string GetScreentipMso([MarshalAs(UnmanagedType.BStr)] [In] string idMso);

		// Token: 0x060005A8 RID: 1448
		[DispId(1610809379)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		public virtual extern string GetSupertipMso([MarshalAs(UnmanagedType.BStr)] [In] string idMso);

		// Token: 0x060005A9 RID: 1449
		[DispId(1610809380)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: ComAliasName("stdole.IPictureDisp")]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern IPictureDisp GetImageMso([MarshalAs(UnmanagedType.BStr)] [In] string idMso, [In] int Width, [In] int Height);

		// Token: 0x060005AA RID: 1450
		[DispId(1610809381)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void CommitRenderingTransaction([In] int hwnd);

		// Token: 0x14000001 RID: 1
		// (add) Token: 0x060005AB RID: 1451
		// (remove) Token: 0x060005AC RID: 1452
		public virtual extern event _CommandBarsEvents_OnUpdateEventHandler OnUpdate;
	}
}
