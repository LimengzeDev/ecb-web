using System;
using System.Collections;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Microsoft.Office.Core;

namespace Excel
{
	// Token: 0x02000182 RID: 386
	[Guid("0002443B-0001-0000-C000-000000000046")]
	[TypeLibType(4112)]
	[DefaultMember("_Default")]
	[ComImport]
	public interface IShapeRange : IEnumerable
	{
		// Token: 0x17000D43 RID: 3395
		// (get) Token: 0x06001B4C RID: 6988
		[DispId(148)]
		Application Application { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000D44 RID: 3396
		// (get) Token: 0x06001B4D RID: 6989
		[DispId(149)]
		XlCreator Creator { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000D45 RID: 3397
		// (get) Token: 0x06001B4E RID: 6990
		[DispId(150)]
		object Parent { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000D46 RID: 3398
		// (get) Token: 0x06001B4F RID: 6991
		[DispId(118)]
		int Count { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x06001B50 RID: 6992
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Shape Item([MarshalAs(UnmanagedType.Struct)] [In] object Index);

		// Token: 0x06001B51 RID: 6993
		[TypeLibFunc(1024)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Shape _Default([MarshalAs(UnmanagedType.Struct)] [In] object Index);

		// Token: 0x06001B52 RID: 6994
		[TypeLibFunc(1024)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();

		// Token: 0x06001B53 RID: 6995
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Align([In] MsoAlignCmd AlignCmd, [In] MsoTriState RelativeTo);

		// Token: 0x06001B54 RID: 6996
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Apply();

		// Token: 0x06001B55 RID: 6997
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Delete();

		// Token: 0x06001B56 RID: 6998
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Distribute([In] MsoDistributeCmd DistributeCmd, [In] MsoTriState RelativeTo);

		// Token: 0x06001B57 RID: 6999
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		ShapeRange Duplicate();

		// Token: 0x06001B58 RID: 7000
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Flip([In] MsoFlipCmd FlipCmd);

		// Token: 0x06001B59 RID: 7001
		[MethodImpl(MethodImplOptions.InternalCall)]
		void IncrementLeft([In] float Increment);

		// Token: 0x06001B5A RID: 7002
		[MethodImpl(MethodImplOptions.InternalCall)]
		void IncrementRotation([In] float Increment);

		// Token: 0x06001B5B RID: 7003
		[MethodImpl(MethodImplOptions.InternalCall)]
		void IncrementTop([In] float Increment);

		// Token: 0x06001B5C RID: 7004
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Shape Group();

		// Token: 0x06001B5D RID: 7005
		[MethodImpl(MethodImplOptions.InternalCall)]
		void PickUp();

		// Token: 0x06001B5E RID: 7006
		[MethodImpl(MethodImplOptions.InternalCall)]
		void RerouteConnections();

		// Token: 0x06001B5F RID: 7007
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Shape Regroup();

		// Token: 0x06001B60 RID: 7008
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ScaleHeight([In] float Factor, [In] MsoTriState RelativeToOriginalSize, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Scale);

		// Token: 0x06001B61 RID: 7009
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ScaleWidth([In] float Factor, [In] MsoTriState RelativeToOriginalSize, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Scale);

		// Token: 0x06001B62 RID: 7010
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Select([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Replace);

		// Token: 0x06001B63 RID: 7011
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SetShapesDefaultProperties();

		// Token: 0x06001B64 RID: 7012
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		ShapeRange Ungroup();

		// Token: 0x06001B65 RID: 7013
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ZOrder([In] MsoZOrderCmd ZOrderCmd);

		// Token: 0x17000D47 RID: 3399
		// (get) Token: 0x06001B66 RID: 7014
		[DispId(1691)]
		Adjustments Adjustments { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000D48 RID: 3400
		// (get) Token: 0x06001B67 RID: 7015
		[DispId(1692)]
		TextFrame TextFrame { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000D49 RID: 3401
		// (get) Token: 0x06001B68 RID: 7016
		// (set) Token: 0x06001B69 RID: 7017
		[DispId(1693)]
		MsoAutoShapeType AutoShapeType { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000D4A RID: 3402
		// (get) Token: 0x06001B6A RID: 7018
		[DispId(1694)]
		CalloutFormat Callout { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000D4B RID: 3403
		// (get) Token: 0x06001B6B RID: 7019
		[DispId(1695)]
		int ConnectionSiteCount { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000D4C RID: 3404
		// (get) Token: 0x06001B6C RID: 7020
		[DispId(1696)]
		MsoTriState Connector { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000D4D RID: 3405
		// (get) Token: 0x06001B6D RID: 7021
		[DispId(1697)]
		ConnectorFormat ConnectorFormat { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000D4E RID: 3406
		// (get) Token: 0x06001B6E RID: 7022
		[DispId(1663)]
		FillFormat Fill { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000D4F RID: 3407
		// (get) Token: 0x06001B6F RID: 7023
		[DispId(1698)]
		GroupShapes GroupItems { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000D50 RID: 3408
		// (get) Token: 0x06001B70 RID: 7024
		// (set) Token: 0x06001B71 RID: 7025
		[DispId(123)]
		float Height { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000D51 RID: 3409
		// (get) Token: 0x06001B72 RID: 7026
		[DispId(1699)]
		MsoTriState HorizontalFlip { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000D52 RID: 3410
		// (get) Token: 0x06001B73 RID: 7027
		// (set) Token: 0x06001B74 RID: 7028
		[DispId(127)]
		float Left { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000D53 RID: 3411
		// (get) Token: 0x06001B75 RID: 7029
		[DispId(817)]
		LineFormat Line { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000D54 RID: 3412
		// (get) Token: 0x06001B76 RID: 7030
		// (set) Token: 0x06001B77 RID: 7031
		[DispId(1700)]
		MsoTriState LockAspectRatio { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000D55 RID: 3413
		// (get) Token: 0x06001B78 RID: 7032
		// (set) Token: 0x06001B79 RID: 7033
		[DispId(110)]
		string Name { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000D56 RID: 3414
		// (get) Token: 0x06001B7A RID: 7034
		[DispId(1701)]
		ShapeNodes Nodes { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000D57 RID: 3415
		// (get) Token: 0x06001B7B RID: 7035
		// (set) Token: 0x06001B7C RID: 7036
		[DispId(59)]
		float Rotation { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000D58 RID: 3416
		// (get) Token: 0x06001B7D RID: 7037
		[DispId(1631)]
		PictureFormat PictureFormat { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000D59 RID: 3417
		// (get) Token: 0x06001B7E RID: 7038
		[DispId(103)]
		ShadowFormat Shadow { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000D5A RID: 3418
		// (get) Token: 0x06001B7F RID: 7039
		[DispId(1702)]
		TextEffectFormat TextEffect { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000D5B RID: 3419
		// (get) Token: 0x06001B80 RID: 7040
		[DispId(1703)]
		ThreeDFormat ThreeD { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000D5C RID: 3420
		// (get) Token: 0x06001B81 RID: 7041
		// (set) Token: 0x06001B82 RID: 7042
		[DispId(126)]
		float Top { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000D5D RID: 3421
		// (get) Token: 0x06001B83 RID: 7043
		[DispId(108)]
		MsoShapeType Type { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000D5E RID: 3422
		// (get) Token: 0x06001B84 RID: 7044
		[DispId(1704)]
		MsoTriState VerticalFlip { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000D5F RID: 3423
		// (get) Token: 0x06001B85 RID: 7045
		[DispId(621)]
		object Vertices { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; }

		// Token: 0x17000D60 RID: 3424
		// (get) Token: 0x06001B86 RID: 7046
		// (set) Token: 0x06001B87 RID: 7047
		[DispId(558)]
		MsoTriState Visible { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000D61 RID: 3425
		// (get) Token: 0x06001B88 RID: 7048
		// (set) Token: 0x06001B89 RID: 7049
		[DispId(122)]
		float Width { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000D62 RID: 3426
		// (get) Token: 0x06001B8A RID: 7050
		[DispId(1705)]
		int ZOrderPosition { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000D63 RID: 3427
		// (get) Token: 0x06001B8B RID: 7051
		// (set) Token: 0x06001B8C RID: 7052
		[DispId(1707)]
		MsoBlackWhiteMode BlackWhiteMode { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000D64 RID: 3428
		// (get) Token: 0x06001B8D RID: 7053
		// (set) Token: 0x06001B8E RID: 7054
		[DispId(1891)]
		string AlternativeText { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000D65 RID: 3429
		// (get) Token: 0x06001B8F RID: 7055
		[DispId(2165)]
		DiagramNode DiagramNode { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000D66 RID: 3430
		// (get) Token: 0x06001B90 RID: 7056
		[DispId(2166)]
		MsoTriState HasDiagramNode { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000D67 RID: 3431
		// (get) Token: 0x06001B91 RID: 7057
		[DispId(2167)]
		Diagram Diagram { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000D68 RID: 3432
		// (get) Token: 0x06001B92 RID: 7058
		[DispId(2168)]
		MsoTriState HasDiagram { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000D69 RID: 3433
		// (get) Token: 0x06001B93 RID: 7059
		[DispId(2169)]
		MsoTriState Child { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000D6A RID: 3434
		// (get) Token: 0x06001B94 RID: 7060
		[DispId(2170)]
		Shape ParentGroup { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000D6B RID: 3435
		// (get) Token: 0x06001B95 RID: 7061
		[DispId(2171)]
		CanvasShapes CanvasItems { [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000D6C RID: 3436
		// (get) Token: 0x06001B96 RID: 7062
		[DispId(570)]
		int ID { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x06001B97 RID: 7063
		[TypeLibFunc(64)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void CanvasCropLeft([In] float Increment);

		// Token: 0x06001B98 RID: 7064
		[TypeLibFunc(64)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void CanvasCropTop([In] float Increment);

		// Token: 0x06001B99 RID: 7065
		[TypeLibFunc(64)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void CanvasCropRight([In] float Increment);

		// Token: 0x06001B9A RID: 7066
		[TypeLibFunc(64)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void CanvasCropBottom([In] float Increment);
	}
}
