using System;
using System.Collections;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Microsoft.Office.Core;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x02000154 RID: 340
	[TypeLibType(4288)]
	[Guid("0002099F-0000-0000-C000-000000000046")]
	[ComImport]
	public interface Shapes : IEnumerable
	{
		// Token: 0x170007E7 RID: 2023
		// (get) Token: 0x06000E6E RID: 3694
		[DispId(8000)]
		Application Application { [DispId(8000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170007E8 RID: 2024
		// (get) Token: 0x06000E6F RID: 3695
		[DispId(8001)]
		int Creator { [DispId(8001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170007E9 RID: 2025
		// (get) Token: 0x06000E70 RID: 3696
		[DispId(1)]
		object Parent { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x170007EA RID: 2026
		// (get) Token: 0x06000E71 RID: 3697
		[DispId(2)]
		int Count { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x06000E72 RID: 3698
		[DispId(-4)]
		[TypeLibFunc(1024)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();

		// Token: 0x170007EB RID: 2027
		[DispId(0)]
		Shape this[[MarshalAs(UnmanagedType.Struct)] [In] ref object Index]
		{
			[DispId(0)]
			[MethodImpl(MethodImplOptions.InternalCall)]
			[return: MarshalAs(UnmanagedType.Interface)]
			get;
		}

		// Token: 0x06000E74 RID: 3700
		[DispId(10)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Shape AddCallout([In] MsoCalloutType Type, [In] float Left, [In] float Top, [In] float Width, [In] float Height, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Anchor);

		// Token: 0x06000E75 RID: 3701
		[DispId(11)]
		[TypeLibFunc(64)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Shape AddConnector([In] MsoConnectorType Type, [In] float BeginX, [In] float BeginY, [In] float EndX, [In] float EndY);

		// Token: 0x06000E76 RID: 3702
		[DispId(12)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Shape AddCurve([MarshalAs(UnmanagedType.Struct)] [In] ref object SafeArrayOfPoints, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Anchor);

		// Token: 0x06000E77 RID: 3703
		[DispId(13)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Shape AddLabel([In] MsoTextOrientation Orientation, [In] float Left, [In] float Top, [In] float Width, [In] float Height, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Anchor);

		// Token: 0x06000E78 RID: 3704
		[DispId(14)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Shape AddLine([In] float BeginX, [In] float BeginY, [In] float EndX, [In] float EndY, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Anchor);

		// Token: 0x06000E79 RID: 3705
		[DispId(15)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Shape AddPicture([MarshalAs(UnmanagedType.BStr)] [In] string FileName, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object LinkToFile, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object SaveWithDocument, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Left, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Top, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Width, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Height, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Anchor);

		// Token: 0x06000E7A RID: 3706
		[DispId(16)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Shape AddPolyline([MarshalAs(UnmanagedType.Struct)] [In] ref object SafeArrayOfPoints, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Anchor);

		// Token: 0x06000E7B RID: 3707
		[DispId(17)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Shape AddShape([In] int Type, [In] float Left, [In] float Top, [In] float Width, [In] float Height, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Anchor);

		// Token: 0x06000E7C RID: 3708
		[DispId(18)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Shape AddTextEffect([In] MsoPresetTextEffect PresetTextEffect, [MarshalAs(UnmanagedType.BStr)] [In] string Text, [MarshalAs(UnmanagedType.BStr)] [In] string FontName, [In] float FontSize, [In] MsoTriState FontBold, [In] MsoTriState FontItalic, [In] float Left, [In] float Top, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Anchor);

		// Token: 0x06000E7D RID: 3709
		[DispId(19)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Shape AddTextbox([In] MsoTextOrientation Orientation, [In] float Left, [In] float Top, [In] float Width, [In] float Height, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Anchor);

		// Token: 0x06000E7E RID: 3710
		[DispId(20)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		FreeformBuilder BuildFreeform([In] MsoEditingType EditingType, [In] float X1, [In] float Y1);

		// Token: 0x06000E7F RID: 3711
		[DispId(21)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		ShapeRange Range([MarshalAs(UnmanagedType.Struct)] [In] ref object Index);

		// Token: 0x06000E80 RID: 3712
		[DispId(22)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SelectAll();

		// Token: 0x06000E81 RID: 3713
		[DispId(24)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Shape AddOLEObject([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ClassType, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object FileName, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object LinkToFile, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object DisplayAsIcon, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object IconFileName, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object IconIndex, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object IconLabel, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Left, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Top, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Width, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Height, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Anchor);

		// Token: 0x06000E82 RID: 3714
		[DispId(102)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Shape AddOLEControl([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ClassType, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Left, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Top, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Width, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Height, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Anchor);

		// Token: 0x06000E83 RID: 3715
		[DispId(23)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Shape AddDiagram([In] MsoDiagramType Type, [In] float Left, [In] float Top, [In] float Width, [In] float Height, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Anchor);

		// Token: 0x06000E84 RID: 3716
		[DispId(25)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Shape AddCanvas([In] float Left, [In] float Top, [In] float Width, [In] float Height, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Anchor);
	}
}
