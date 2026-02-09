using System;
using NPOI.OpenXmlFormats;
using NPOI.OpenXmlFormats.Dml;
using NPOI.OpenXmlFormats.Dml.Spreadsheet;

namespace NPOI.XSSF.UserModel
{
	// Token: 0x02000067 RID: 103
	public class XSSFGraphicFrame : XSSFShape
	{
		// Token: 0x06000660 RID: 1632 RVA: 0x00018A2A File Offset: 0x00016C2A
		public XSSFGraphicFrame(XSSFDrawing Drawing, CT_GraphicalObjectFrame ctGraphicFrame)
		{
			this.drawing = Drawing;
			this.graphicFrame = ctGraphicFrame;
		}

		// Token: 0x06000661 RID: 1633 RVA: 0x00018A40 File Offset: 0x00016C40
		internal CT_GraphicalObjectFrame GetCTGraphicalObjectFrame()
		{
			return this.graphicFrame;
		}

		// Token: 0x06000662 RID: 1634 RVA: 0x00018A48 File Offset: 0x00016C48
		public static CT_GraphicalObjectFrame Prototype()
		{
			CT_GraphicalObjectFrame ct_GraphicalObjectFrame = new CT_GraphicalObjectFrame();
			CT_GraphicalObjectFrameNonVisual ct_GraphicalObjectFrameNonVisual = ct_GraphicalObjectFrame.AddNewNvGraphicFramePr();
			NPOI.OpenXmlFormats.Dml.Spreadsheet.CT_NonVisualDrawingProps ct_NonVisualDrawingProps = ct_GraphicalObjectFrameNonVisual.AddNewCNvPr();
			ct_NonVisualDrawingProps.id = 0U;
			ct_NonVisualDrawingProps.name = "Diagramm 1";
			ct_GraphicalObjectFrameNonVisual.AddNewCNvGraphicFramePr();
			CT_Transform2D ct_Transform2D = ct_GraphicalObjectFrame.AddNewXfrm();
			CT_PositiveSize2D ct_PositiveSize2D = ct_Transform2D.AddNewExt();
			CT_Point2D ct_Point2D = ct_Transform2D.AddNewOff();
			ct_PositiveSize2D.cx = 0L;
			ct_PositiveSize2D.cy = 0L;
			ct_Point2D.x = 0L;
			ct_Point2D.y = 0L;
			ct_GraphicalObjectFrame.AddNewGraphic();
			XSSFGraphicFrame.prototype = ct_GraphicalObjectFrame;
			return XSSFGraphicFrame.prototype;
		}

		// Token: 0x06000663 RID: 1635 RVA: 0x00018ACF File Offset: 0x00016CCF
		public void SetMacro(string macro)
		{
			this.graphicFrame.macro = macro;
		}

		// Token: 0x17000182 RID: 386
		// (get) Token: 0x06000664 RID: 1636 RVA: 0x00018ADD File Offset: 0x00016CDD
		// (set) Token: 0x06000665 RID: 1637 RVA: 0x00018AEA File Offset: 0x00016CEA
		public string Name
		{
			get
			{
				return this.GetNonVisualProperties().name;
			}
			set
			{
				this.GetNonVisualProperties().name = value;
			}
		}

		// Token: 0x06000666 RID: 1638 RVA: 0x00018AF8 File Offset: 0x00016CF8
		private NPOI.OpenXmlFormats.Dml.Spreadsheet.CT_NonVisualDrawingProps GetNonVisualProperties()
		{
			CT_GraphicalObjectFrameNonVisual nvGraphicFramePr = this.graphicFrame.nvGraphicFramePr;
			return nvGraphicFramePr.cNvPr;
		}

		// Token: 0x17000183 RID: 387
		// (get) Token: 0x06000667 RID: 1639 RVA: 0x00018B17 File Offset: 0x00016D17
		// (set) Token: 0x06000668 RID: 1640 RVA: 0x00018B1F File Offset: 0x00016D1F
		public XSSFClientAnchor Anchor
		{
			get
			{
				return this.anchor;
			}
			set
			{
				this.anchor = value;
			}
		}

		// Token: 0x06000669 RID: 1641 RVA: 0x00018B28 File Offset: 0x00016D28
		internal void SetChart(XSSFChart chart, string relId)
		{
			CT_GraphicalObjectData data = this.graphicFrame.graphic.AddNewGraphicData();
			this.AppendChartElement(data, relId);
			chart.SetGraphicFrame(this);
		}

		// Token: 0x17000184 RID: 388
		// (get) Token: 0x0600066A RID: 1642 RVA: 0x00018B55 File Offset: 0x00016D55
		// (set) Token: 0x0600066B RID: 1643 RVA: 0x00018B6D File Offset: 0x00016D6D
		public long Id
		{
			get
			{
				return (long)((ulong)this.graphicFrame.nvGraphicFramePr.cNvPr.id);
			}
			set
			{
				this.graphicFrame.nvGraphicFramePr.cNvPr.id = (uint)value;
			}
		}

		// Token: 0x0600066C RID: 1644 RVA: 0x00018B88 File Offset: 0x00016D88
		private void AppendChartElement(CT_GraphicalObjectData data, string id)
		{
			string namespaceURI = ST_RelationshipId.NamespaceURI;
			string text = "http://schemas.openxmlformats.org/drawingml/2006/chart";
			string el = string.Format("<c:chart xmlns:c=\"{1}\" xmlns:r=\"{2}\" r:id=\"{0}\"/>", id, text, namespaceURI);
			data.AddChartElement(el);
			data.uri = text;
		}

		// Token: 0x0600066D RID: 1645 RVA: 0x00018BBD File Offset: 0x00016DBD
		protected internal override NPOI.OpenXmlFormats.Dml.Spreadsheet.CT_ShapeProperties GetShapeProperties()
		{
			return null;
		}

		// Token: 0x04000165 RID: 357
		private static CT_GraphicalObjectFrame prototype;

		// Token: 0x04000166 RID: 358
		private CT_GraphicalObjectFrame graphicFrame;

		// Token: 0x04000167 RID: 359
		private new XSSFDrawing drawing;

		// Token: 0x04000168 RID: 360
		private new XSSFClientAnchor anchor;
	}
}
