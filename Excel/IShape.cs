using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Microsoft.Office.Core;

namespace Excel
{
	// Token: 0x02000180 RID: 384
	[Guid("00024439-0001-0000-C000-000000000046")]
	[TypeLibType(4112)]
	[ComImport]
	public interface IShape
	{
		// Token: 0x17000D09 RID: 3337
		// (get) Token: 0x06001ADB RID: 6875
		[DispId(148)]
		Application Application { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000D0A RID: 3338
		// (get) Token: 0x06001ADC RID: 6876
		[DispId(149)]
		XlCreator Creator { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000D0B RID: 3339
		// (get) Token: 0x06001ADD RID: 6877
		[DispId(150)]
		object Parent { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x06001ADE RID: 6878
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Apply();

		// Token: 0x06001ADF RID: 6879
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Delete();

		// Token: 0x06001AE0 RID: 6880
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Shape Duplicate();

		// Token: 0x06001AE1 RID: 6881
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Flip([In] MsoFlipCmd FlipCmd);

		// Token: 0x06001AE2 RID: 6882
		[MethodImpl(MethodImplOptions.InternalCall)]
		void IncrementLeft([In] float Increment);

		// Token: 0x06001AE3 RID: 6883
		[MethodImpl(MethodImplOptions.InternalCall)]
		void IncrementRotation([In] float Increment);

		// Token: 0x06001AE4 RID: 6884
		[MethodImpl(MethodImplOptions.InternalCall)]
		void IncrementTop([In] float Increment);

		// Token: 0x06001AE5 RID: 6885
		[MethodImpl(MethodImplOptions.InternalCall)]
		void PickUp();

		// Token: 0x06001AE6 RID: 6886
		[MethodImpl(MethodImplOptions.InternalCall)]
		void RerouteConnections();

		// Token: 0x06001AE7 RID: 6887
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ScaleHeight([In] float Factor, [In] MsoTriState RelativeToOriginalSize, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Scale);

		// Token: 0x06001AE8 RID: 6888
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ScaleWidth([In] float Factor, [In] MsoTriState RelativeToOriginalSize, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Scale);

		// Token: 0x06001AE9 RID: 6889
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Select([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Replace);

		// Token: 0x06001AEA RID: 6890
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SetShapesDefaultProperties();

		// Token: 0x06001AEB RID: 6891
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		ShapeRange Ungroup();

		// Token: 0x06001AEC RID: 6892
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ZOrder([In] MsoZOrderCmd ZOrderCmd);

		// Token: 0x17000D0C RID: 3340
		// (get) Token: 0x06001AED RID: 6893
		[DispId(1691)]
		Adjustments Adjustments { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000D0D RID: 3341
		// (get) Token: 0x06001AEE RID: 6894
		[DispId(1692)]
		TextFrame TextFrame { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000D0E RID: 3342
		// (get) Token: 0x06001AEF RID: 6895
		// (set) Token: 0x06001AF0 RID: 6896
		[DispId(1693)]
		MsoAutoShapeType AutoShapeType { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000D0F RID: 3343
		// (get) Token: 0x06001AF1 RID: 6897
		[DispId(1694)]
		CalloutFormat Callout { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000D10 RID: 3344
		// (get) Token: 0x06001AF2 RID: 6898
		[DispId(1695)]
		int ConnectionSiteCount { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000D11 RID: 3345
		// (get) Token: 0x06001AF3 RID: 6899
		[DispId(1696)]
		MsoTriState Connector { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000D12 RID: 3346
		// (get) Token: 0x06001AF4 RID: 6900
		[DispId(1697)]
		ConnectorFormat ConnectorFormat { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000D13 RID: 3347
		// (get) Token: 0x06001AF5 RID: 6901
		[DispId(1663)]
		FillFormat Fill { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000D14 RID: 3348
		// (get) Token: 0x06001AF6 RID: 6902
		[DispId(1698)]
		GroupShapes GroupItems { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000D15 RID: 3349
		// (get) Token: 0x06001AF7 RID: 6903
		// (set) Token: 0x06001AF8 RID: 6904
		[DispId(123)]
		float Height { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000D16 RID: 3350
		// (get) Token: 0x06001AF9 RID: 6905
		[DispId(1699)]
		MsoTriState HorizontalFlip { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000D17 RID: 3351
		// (get) Token: 0x06001AFA RID: 6906
		// (set) Token: 0x06001AFB RID: 6907
		[DispId(127)]
		float Left { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000D18 RID: 3352
		// (get) Token: 0x06001AFC RID: 6908
		[DispId(817)]
		LineFormat Line { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000D19 RID: 3353
		// (get) Token: 0x06001AFD RID: 6909
		// (set) Token: 0x06001AFE RID: 6910
		[DispId(1700)]
		MsoTriState LockAspectRatio { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000D1A RID: 3354
		// (get) Token: 0x06001AFF RID: 6911
		// (set) Token: 0x06001B00 RID: 6912
		[DispId(110)]
		string Name { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000D1B RID: 3355
		// (get) Token: 0x06001B01 RID: 6913
		[DispId(1701)]
		ShapeNodes Nodes { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000D1C RID: 3356
		// (get) Token: 0x06001B02 RID: 6914
		// (set) Token: 0x06001B03 RID: 6915
		[DispId(59)]
		float Rotation { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000D1D RID: 3357
		// (get) Token: 0x06001B04 RID: 6916
		[DispId(1631)]
		PictureFormat PictureFormat { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000D1E RID: 3358
		// (get) Token: 0x06001B05 RID: 6917
		[DispId(103)]
		ShadowFormat Shadow { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000D1F RID: 3359
		// (get) Token: 0x06001B06 RID: 6918
		[DispId(1702)]
		TextEffectFormat TextEffect { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000D20 RID: 3360
		// (get) Token: 0x06001B07 RID: 6919
		[DispId(1703)]
		ThreeDFormat ThreeD { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000D21 RID: 3361
		// (get) Token: 0x06001B08 RID: 6920
		// (set) Token: 0x06001B09 RID: 6921
		[DispId(126)]
		float Top { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000D22 RID: 3362
		// (get) Token: 0x06001B0A RID: 6922
		[DispId(108)]
		MsoShapeType Type { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000D23 RID: 3363
		// (get) Token: 0x06001B0B RID: 6923
		[DispId(1704)]
		MsoTriState VerticalFlip { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000D24 RID: 3364
		// (get) Token: 0x06001B0C RID: 6924
		[DispId(621)]
		object Vertices { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; }

		// Token: 0x17000D25 RID: 3365
		// (get) Token: 0x06001B0D RID: 6925
		// (set) Token: 0x06001B0E RID: 6926
		[DispId(558)]
		MsoTriState Visible { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000D26 RID: 3366
		// (get) Token: 0x06001B0F RID: 6927
		// (set) Token: 0x06001B10 RID: 6928
		[DispId(122)]
		float Width { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000D27 RID: 3367
		// (get) Token: 0x06001B11 RID: 6929
		[DispId(1705)]
		int ZOrderPosition { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000D28 RID: 3368
		// (get) Token: 0x06001B12 RID: 6930
		[DispId(1706)]
		Hyperlink Hyperlink { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000D29 RID: 3369
		// (get) Token: 0x06001B13 RID: 6931
		// (set) Token: 0x06001B14 RID: 6932
		[DispId(1707)]
		MsoBlackWhiteMode BlackWhiteMode { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000D2A RID: 3370
		// (get) Token: 0x06001B15 RID: 6933
		[DispId(1708)]
		object DrawingObject { [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000D2B RID: 3371
		// (get) Token: 0x06001B16 RID: 6934
		// (set) Token: 0x06001B17 RID: 6935
		[DispId(596)]
		string OnAction { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000D2C RID: 3372
		// (get) Token: 0x06001B18 RID: 6936
		// (set) Token: 0x06001B19 RID: 6937
		[DispId(269)]
		bool Locked { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000D2D RID: 3373
		// (get) Token: 0x06001B1A RID: 6938
		[DispId(620)]
		Range TopLeftCell { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000D2E RID: 3374
		// (get) Token: 0x06001B1B RID: 6939
		[DispId(615)]
		Range BottomRightCell { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000D2F RID: 3375
		// (get) Token: 0x06001B1C RID: 6940
		// (set) Token: 0x06001B1D RID: 6941
		[DispId(617)]
		XlPlacement Placement { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06001B1E RID: 6942
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Copy();

		// Token: 0x06001B1F RID: 6943
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Cut();

		// Token: 0x06001B20 RID: 6944
		[MethodImpl(MethodImplOptions.InternalCall)]
		void CopyPicture([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Appearance, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Format);

		// Token: 0x17000D30 RID: 3376
		// (get) Token: 0x06001B21 RID: 6945
		[DispId(1709)]
		ControlFormat ControlFormat { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000D31 RID: 3377
		// (get) Token: 0x06001B22 RID: 6946
		[DispId(1710)]
		LinkFormat LinkFormat { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000D32 RID: 3378
		// (get) Token: 0x06001B23 RID: 6947
		[DispId(1711)]
		OLEFormat OLEFormat { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000D33 RID: 3379
		// (get) Token: 0x06001B24 RID: 6948
		[DispId(1712)]
		XlFormControl FormControlType { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000D34 RID: 3380
		// (get) Token: 0x06001B25 RID: 6949
		// (set) Token: 0x06001B26 RID: 6950
		[DispId(1891)]
		string AlternativeText { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000D35 RID: 3381
		// (get) Token: 0x06001B27 RID: 6951
		[DispId(1892)]
		Script Script { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000D36 RID: 3382
		// (get) Token: 0x06001B28 RID: 6952
		[DispId(2165)]
		DiagramNode DiagramNode { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000D37 RID: 3383
		// (get) Token: 0x06001B29 RID: 6953
		[DispId(2166)]
		MsoTriState HasDiagramNode { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000D38 RID: 3384
		// (get) Token: 0x06001B2A RID: 6954
		[DispId(2167)]
		Diagram Diagram { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000D39 RID: 3385
		// (get) Token: 0x06001B2B RID: 6955
		[DispId(2168)]
		MsoTriState HasDiagram { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000D3A RID: 3386
		// (get) Token: 0x06001B2C RID: 6956
		[DispId(2169)]
		MsoTriState Child { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000D3B RID: 3387
		// (get) Token: 0x06001B2D RID: 6957
		[DispId(2170)]
		Shape ParentGroup { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000D3C RID: 3388
		// (get) Token: 0x06001B2E RID: 6958
		[DispId(2171)]
		CanvasShapes CanvasItems { [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000D3D RID: 3389
		// (get) Token: 0x06001B2F RID: 6959
		[DispId(570)]
		int ID { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x06001B30 RID: 6960
		[TypeLibFunc(64)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void CanvasCropLeft([In] float Increment);

		// Token: 0x06001B31 RID: 6961
		[TypeLibFunc(64)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void CanvasCropTop([In] float Increment);

		// Token: 0x06001B32 RID: 6962
		[TypeLibFunc(64)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void CanvasCropRight([In] float Increment);

		// Token: 0x06001B33 RID: 6963
		[TypeLibFunc(64)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void CanvasCropBottom([In] float Increment);
	}
}
