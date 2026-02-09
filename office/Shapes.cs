using System;
using System.Collections;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Core
{
	// Token: 0x02000068 RID: 104
	[DefaultMember("Item")]
	[Guid("000C031E-0000-0000-C000-000000000046")]
	[TypeLibType(4304)]
	[ComImport]
	public interface Shapes : _IMsoDispObj, IEnumerable
	{
		// Token: 0x17000239 RID: 569
		// (get) Token: 0x060003F3 RID: 1011
		[DispId(1610743808)]
		object Application { [DispId(1610743808)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x1700023A RID: 570
		// (get) Token: 0x060003F4 RID: 1012
		[DispId(1610743809)]
		int Creator { [DispId(1610743809)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700023B RID: 571
		// (get) Token: 0x060003F5 RID: 1013
		[DispId(1)]
		object Parent { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x1700023C RID: 572
		// (get) Token: 0x060003F6 RID: 1014
		[DispId(2)]
		int Count { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x060003F7 RID: 1015
		[DispId(0)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Shape Item([MarshalAs(UnmanagedType.Struct)] [In] object Index);

		// Token: 0x060003F8 RID: 1016
		[TypeLibFunc(1024)]
		[DispId(-4)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();

		// Token: 0x060003F9 RID: 1017
		[DispId(10)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Shape AddCallout([In] MsoCalloutType Type, [In] float Left, [In] float Top, [In] float Width, [In] float Height);

		// Token: 0x060003FA RID: 1018
		[DispId(11)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Shape AddConnector([In] MsoConnectorType Type, [In] float BeginX, [In] float BeginY, [In] float EndX, [In] float EndY);

		// Token: 0x060003FB RID: 1019
		[DispId(12)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Shape AddCurve([MarshalAs(UnmanagedType.Struct)] [In] object SafeArrayOfPoints);

		// Token: 0x060003FC RID: 1020
		[DispId(13)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Shape AddLabel([In] MsoTextOrientation Orientation, [In] float Left, [In] float Top, [In] float Width, [In] float Height);

		// Token: 0x060003FD RID: 1021
		[DispId(14)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Shape AddLine([In] float BeginX, [In] float BeginY, [In] float EndX, [In] float EndY);

		// Token: 0x060003FE RID: 1022
		[DispId(15)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Shape AddPicture([MarshalAs(UnmanagedType.BStr)] [In] string FileName, [In] MsoTriState LinkToFile, [In] MsoTriState SaveWithDocument, [In] float Left, [In] float Top, [In] float Width = -1f, [In] float Height = -1f);

		// Token: 0x060003FF RID: 1023
		[DispId(16)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Shape AddPolyline([MarshalAs(UnmanagedType.Struct)] [In] object SafeArrayOfPoints);

		// Token: 0x06000400 RID: 1024
		[DispId(17)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Shape AddShape([In] MsoAutoShapeType Type, [In] float Left, [In] float Top, [In] float Width, [In] float Height);

		// Token: 0x06000401 RID: 1025
		[DispId(18)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Shape AddTextEffect([In] MsoPresetTextEffect PresetTextEffect, [MarshalAs(UnmanagedType.BStr)] [In] string Text, [MarshalAs(UnmanagedType.BStr)] [In] string FontName, [In] float FontSize, [In] MsoTriState FontBold, [In] MsoTriState FontItalic, [In] float Left, [In] float Top);

		// Token: 0x06000402 RID: 1026
		[DispId(19)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Shape AddTextbox([In] MsoTextOrientation Orientation, [In] float Left, [In] float Top, [In] float Width, [In] float Height);

		// Token: 0x06000403 RID: 1027
		[DispId(20)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		FreeformBuilder BuildFreeform([In] MsoEditingType EditingType, [In] float X1, [In] float Y1);

		// Token: 0x06000404 RID: 1028
		[DispId(21)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		ShapeRange Range([MarshalAs(UnmanagedType.Struct)] [In] object Index);

		// Token: 0x06000405 RID: 1029
		[DispId(22)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SelectAll();

		// Token: 0x1700023D RID: 573
		// (get) Token: 0x06000406 RID: 1030
		[DispId(100)]
		Shape Background { [DispId(100)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700023E RID: 574
		// (get) Token: 0x06000407 RID: 1031
		[DispId(101)]
		Shape Default { [DispId(101)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06000408 RID: 1032
		[DispId(23)]
		[TypeLibFunc(64)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Shape AddDiagram([In] MsoDiagramType Type, [In] float Left, [In] float Top, [In] float Width, [In] float Height);

		// Token: 0x06000409 RID: 1033
		[TypeLibFunc(64)]
		[DispId(25)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Shape AddCanvas([In] float Left, [In] float Top, [In] float Width, [In] float Height);

		// Token: 0x0600040A RID: 1034
		[DispId(26)]
		[TypeLibFunc(64)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Shape AddChart([In] XlChartType Type = (XlChartType)(-1), [In] float Left = -1f, [In] float Top = -1f, [In] float Width = -1f, [In] float Height = -1f);

		// Token: 0x0600040B RID: 1035
		[DispId(27)]
		[TypeLibFunc(64)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Shape AddTable([In] int NumRows, [In] int NumColumns, [In] float Left, [In] float Top, [In] float Width, [In] float Height);

		// Token: 0x0600040C RID: 1036
		[DispId(28)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Shape AddSmartArt([MarshalAs(UnmanagedType.Interface)] [In] SmartArtLayout Layout, [In] float Left = -1f, [In] float Top = -1f, [In] float Width = -1f, [In] float Height = -1f);

		// Token: 0x0600040D RID: 1037
		[DispId(29)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Shape AddChart2([In] int Style = -1, [In] XlChartType Type = (XlChartType)(-1), [In] float Left = -1f, [In] float Top = -1f, [In] float Width = -1f, [In] float Height = -1f, [In] bool NewLayout = true);

		// Token: 0x0600040E RID: 1038
		[DispId(30)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Shape AddPicture2([MarshalAs(UnmanagedType.BStr)] [In] string FileName, [In] MsoTriState LinkToFile, [In] MsoTriState SaveWithDocument, [In] float Left, [In] float Top, [In] float Width = -1f, [In] float Height = -1f, [In] MsoPictureCompress Compress = MsoPictureCompress.msoPictureCompressDocDefault);
	}
}
