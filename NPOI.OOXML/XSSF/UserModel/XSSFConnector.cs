using System;
using NPOI.OpenXmlFormats.Dml;
using NPOI.OpenXmlFormats.Dml.Spreadsheet;

namespace NPOI.XSSF.UserModel
{
	// Token: 0x02000052 RID: 82
	public class XSSFConnector : XSSFShape
	{
		// Token: 0x060004EF RID: 1263 RVA: 0x00015845 File Offset: 0x00013A45
		public XSSFConnector(XSSFDrawing drawing, CT_Connector ctShape)
		{
			this.drawing = drawing;
			this.ctShape = ctShape;
		}

		// Token: 0x060004F0 RID: 1264 RVA: 0x0001585C File Offset: 0x00013A5C
		public static CT_Connector Prototype()
		{
			CT_Connector ct_Connector = new CT_Connector();
			CT_ConnectorNonVisual ct_ConnectorNonVisual = ct_Connector.AddNewNvCxnSpPr();
			NPOI.OpenXmlFormats.Dml.Spreadsheet.CT_NonVisualDrawingProps ct_NonVisualDrawingProps = ct_ConnectorNonVisual.AddNewCNvPr();
			ct_NonVisualDrawingProps.id = 1U;
			ct_NonVisualDrawingProps.name = "Shape 1";
			ct_ConnectorNonVisual.AddNewCNvCxnSpPr();
			NPOI.OpenXmlFormats.Dml.Spreadsheet.CT_ShapeProperties ct_ShapeProperties = ct_Connector.AddNewSpPr();
			CT_Transform2D ct_Transform2D = ct_ShapeProperties.AddNewXfrm();
			CT_PositiveSize2D ct_PositiveSize2D = ct_Transform2D.AddNewExt();
			ct_PositiveSize2D.cx = 0L;
			ct_PositiveSize2D.cy = 0L;
			CT_Point2D ct_Point2D = ct_Transform2D.AddNewOff();
			ct_Point2D.x = 0L;
			ct_Point2D.y = 0L;
			CT_PresetGeometry2D ct_PresetGeometry2D = ct_ShapeProperties.AddNewPrstGeom();
			ct_PresetGeometry2D.prst = ST_ShapeType.line;
			ct_PresetGeometry2D.AddNewAvLst();
			NPOI.OpenXmlFormats.Dml.Spreadsheet.CT_ShapeStyle ct_ShapeStyle = ct_Connector.AddNewStyle();
			CT_SchemeColor ct_SchemeColor = ct_ShapeStyle.AddNewLnRef().AddNewSchemeClr();
			ct_SchemeColor.val = ST_SchemeColorVal.accent1;
			ct_ShapeStyle.lnRef.idx = 1U;
			CT_StyleMatrixReference ct_StyleMatrixReference = ct_ShapeStyle.AddNewFillRef();
			ct_StyleMatrixReference.idx = 0U;
			ct_StyleMatrixReference.AddNewSchemeClr().val = ST_SchemeColorVal.accent1;
			CT_StyleMatrixReference ct_StyleMatrixReference2 = ct_ShapeStyle.AddNewEffectRef();
			ct_StyleMatrixReference2.idx = 0U;
			ct_StyleMatrixReference2.AddNewSchemeClr().val = ST_SchemeColorVal.accent1;
			CT_FontReference ct_FontReference = ct_ShapeStyle.AddNewFontRef();
			ct_FontReference.idx = ST_FontCollectionIndex.minor;
			ct_FontReference.AddNewSchemeClr().val = ST_SchemeColorVal.tx1;
			XSSFConnector.prototype = ct_Connector;
			return XSSFConnector.prototype;
		}

		// Token: 0x060004F1 RID: 1265 RVA: 0x00015983 File Offset: 0x00013B83
		public CT_Connector GetCTConnector()
		{
			return this.ctShape;
		}

		// Token: 0x17000123 RID: 291
		// (get) Token: 0x060004F2 RID: 1266 RVA: 0x0001598B File Offset: 0x00013B8B
		// (set) Token: 0x060004F3 RID: 1267 RVA: 0x000159A2 File Offset: 0x00013BA2
		public ST_ShapeType ShapeType
		{
			get
			{
				return this.ctShape.spPr.prstGeom.prst;
			}
			set
			{
				this.ctShape.spPr.prstGeom.prst = value;
			}
		}

		// Token: 0x060004F4 RID: 1268 RVA: 0x000159BA File Offset: 0x00013BBA
		protected internal override NPOI.OpenXmlFormats.Dml.Spreadsheet.CT_ShapeProperties GetShapeProperties()
		{
			return this.ctShape.spPr;
		}

		// Token: 0x0400013B RID: 315
		private static CT_Connector prototype;

		// Token: 0x0400013C RID: 316
		private CT_Connector ctShape;
	}
}
