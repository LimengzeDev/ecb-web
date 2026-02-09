using System;
using NPOI.OpenXml4Net.OPC;
using NPOI.OpenXmlFormats.Dml;
using NPOI.OpenXmlFormats.Dml.Spreadsheet;

namespace NPOI.XSSF.UserModel
{
	// Token: 0x0200007A RID: 122
	public class XSSFShapeGroup : XSSFShape
	{
		// Token: 0x060007A3 RID: 1955 RVA: 0x0001D028 File Offset: 0x0001B228
		public XSSFShapeGroup(XSSFDrawing drawing, CT_GroupShape ctGroup)
		{
			this.drawing = drawing;
			this.ctGroup = ctGroup;
		}

		// Token: 0x060007A4 RID: 1956 RVA: 0x0001D040 File Offset: 0x0001B240
		internal static CT_GroupShape Prototype()
		{
			CT_GroupShape ct_GroupShape = new CT_GroupShape();
			CT_GroupShapeNonVisual ct_GroupShapeNonVisual = ct_GroupShape.AddNewNvGrpSpPr();
			NPOI.OpenXmlFormats.Dml.Spreadsheet.CT_NonVisualDrawingProps ct_NonVisualDrawingProps = ct_GroupShapeNonVisual.AddNewCNvPr();
			ct_NonVisualDrawingProps.id = 0U;
			ct_NonVisualDrawingProps.name = "Group 0";
			ct_GroupShapeNonVisual.AddNewCNvGrpSpPr();
			CT_GroupShapeProperties ct_GroupShapeProperties = ct_GroupShape.AddNewGrpSpPr();
			CT_GroupTransform2D ct_GroupTransform2D = ct_GroupShapeProperties.AddNewXfrm();
			CT_PositiveSize2D ct_PositiveSize2D = ct_GroupTransform2D.AddNewExt();
			ct_PositiveSize2D.cx = 0L;
			ct_PositiveSize2D.cy = 0L;
			CT_Point2D ct_Point2D = ct_GroupTransform2D.AddNewOff();
			ct_Point2D.x = 0L;
			ct_Point2D.y = 0L;
			CT_PositiveSize2D ct_PositiveSize2D2 = ct_GroupTransform2D.AddNewChExt();
			ct_PositiveSize2D2.cx = 0L;
			ct_PositiveSize2D2.cy = 0L;
			CT_Point2D ct_Point2D2 = ct_GroupTransform2D.AddNewChOff();
			ct_Point2D2.x = 0L;
			ct_Point2D2.y = 0L;
			XSSFShapeGroup.prototype = ct_GroupShape;
			return XSSFShapeGroup.prototype;
		}

		// Token: 0x060007A5 RID: 1957 RVA: 0x0001D100 File Offset: 0x0001B300
		public XSSFTextBox CreateTextbox(XSSFChildAnchor anchor)
		{
			CT_Shape ct_Shape = this.ctGroup.AddNewSp();
			ct_Shape.Set(XSSFSimpleShape.GetPrototype());
			XSSFTextBox xssftextBox = new XSSFTextBox(base.GetDrawing(), ct_Shape);
			xssftextBox.parent = this;
			xssftextBox.anchor = anchor;
			xssftextBox.GetCTShape().spPr.xfrm = anchor.GetCTTransform2D();
			return xssftextBox;
		}

		// Token: 0x060007A6 RID: 1958 RVA: 0x0001D158 File Offset: 0x0001B358
		public XSSFSimpleShape CreateSimpleShape(XSSFChildAnchor anchor)
		{
			CT_Shape ct_Shape = this.ctGroup.AddNewSp();
			ct_Shape.Set(XSSFSimpleShape.GetPrototype());
			XSSFSimpleShape xssfsimpleShape = new XSSFSimpleShape(base.GetDrawing(), ct_Shape);
			xssfsimpleShape.parent = this;
			xssfsimpleShape.anchor = anchor;
			xssfsimpleShape.GetCTShape().spPr.xfrm = anchor.GetCTTransform2D();
			return xssfsimpleShape;
		}

		// Token: 0x060007A7 RID: 1959 RVA: 0x0001D1B0 File Offset: 0x0001B3B0
		public XSSFConnector CreateConnector(XSSFChildAnchor anchor)
		{
			CT_Connector ct_Connector = this.ctGroup.AddNewCxnSp();
			ct_Connector.Set(XSSFConnector.Prototype());
			XSSFConnector xssfconnector = new XSSFConnector(base.GetDrawing(), ct_Connector);
			xssfconnector.parent = this;
			xssfconnector.anchor = anchor;
			xssfconnector.GetCTConnector().spPr.xfrm = anchor.GetCTTransform2D();
			return xssfconnector;
		}

		// Token: 0x060007A8 RID: 1960 RVA: 0x0001D208 File Offset: 0x0001B408
		public XSSFPicture CreatePicture(XSSFClientAnchor anchor, int pictureIndex)
		{
			PackageRelationship pictureReference = base.GetDrawing().AddPictureReference(pictureIndex);
			CT_Picture ct_Picture = this.ctGroup.AddNewPic();
			ct_Picture.Set(XSSFPicture.Prototype());
			XSSFPicture xssfpicture = new XSSFPicture(base.GetDrawing(), ct_Picture);
			xssfpicture.parent = this;
			xssfpicture.anchor = anchor;
			xssfpicture.SetPictureReference(pictureReference);
			return xssfpicture;
		}

		// Token: 0x060007A9 RID: 1961 RVA: 0x0001D25C File Offset: 0x0001B45C
		public CT_GroupShape GetCTGroupShape()
		{
			return this.ctGroup;
		}

		// Token: 0x060007AA RID: 1962 RVA: 0x0001D264 File Offset: 0x0001B464
		public void SetCoordinates(int x1, int y1, int x2, int y2)
		{
			CT_GroupTransform2D xfrm = this.ctGroup.grpSpPr.xfrm;
			CT_Point2D off = xfrm.off;
			off.x = (long)x1;
			off.y = (long)y1;
			CT_PositiveSize2D ext = xfrm.ext;
			ext.cx = (long)x2;
			ext.cy = (long)y2;
			CT_Point2D chOff = xfrm.chOff;
			chOff.x = (long)x1;
			chOff.y = (long)y1;
			CT_PositiveSize2D chExt = xfrm.chExt;
			chExt.cx = (long)x2;
			chExt.cy = (long)y2;
		}

		// Token: 0x060007AB RID: 1963 RVA: 0x0001D2E3 File Offset: 0x0001B4E3
		protected internal override NPOI.OpenXmlFormats.Dml.Spreadsheet.CT_ShapeProperties GetShapeProperties()
		{
			throw new InvalidOperationException("Not supported for shape group");
		}

		// Token: 0x040001C3 RID: 451
		private static CT_GroupShape prototype;

		// Token: 0x040001C4 RID: 452
		private CT_GroupShape ctGroup;
	}
}
