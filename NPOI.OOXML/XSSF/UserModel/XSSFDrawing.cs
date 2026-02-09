using System;
using System.Collections.Generic;
using System.IO;
using System.Xml;
using NPOI.OpenXml4Net.OPC;
using NPOI.OpenXmlFormats.Dml.Spreadsheet;
using NPOI.OpenXmlFormats.Vml;
using NPOI.SS.UserModel;
using NPOI.SS.Util;
using NPOI.Util;
using NPOI.XSSF.Model;

namespace NPOI.XSSF.UserModel
{
	// Token: 0x02000059 RID: 89
	public class XSSFDrawing : POIXMLDocumentPart, IDrawing
	{
		// Token: 0x060005AD RID: 1453 RVA: 0x00016891 File Offset: 0x00014A91
		public XSSFDrawing()
		{
			this.drawing = XSSFDrawing.NewDrawing();
		}

		// Token: 0x060005AE RID: 1454 RVA: 0x000168B0 File Offset: 0x00014AB0
		internal XSSFDrawing(PackagePart part, PackageRelationship rel) : base(part, rel)
		{
			XmlDocument xmldoc = POIXMLDocumentPart.ConvertStreamToXml(part.GetInputStream());
			this.drawing = CT_Drawing.Parse(xmldoc, POIXMLDocumentPart.NamespaceManager);
		}

		// Token: 0x060005AF RID: 1455 RVA: 0x000168ED File Offset: 0x00014AED
		private static CT_Drawing NewDrawing()
		{
			return new CT_Drawing();
		}

		// Token: 0x060005B0 RID: 1456 RVA: 0x000168F4 File Offset: 0x00014AF4
		public CT_Drawing GetCTDrawing()
		{
			return this.drawing;
		}

		// Token: 0x060005B1 RID: 1457 RVA: 0x000168FC File Offset: 0x00014AFC
		protected internal override void Commit()
		{
			PackagePart packagePart = base.GetPackagePart();
			Stream outputStream = packagePart.GetOutputStream();
			this.drawing.Save(outputStream);
			outputStream.Close();
		}

		// Token: 0x060005B2 RID: 1458 RVA: 0x00016929 File Offset: 0x00014B29
		public IClientAnchor CreateAnchor(int dx1, int dy1, int dx2, int dy2, int col1, int row1, int col2, int row2)
		{
			return new XSSFClientAnchor(dx1, dy1, dx2, dy2, col1, row1, col2, row2);
		}

		// Token: 0x060005B3 RID: 1459 RVA: 0x00016940 File Offset: 0x00014B40
		public XSSFTextBox CreateTextbox(IClientAnchor anchor)
		{
			long num = this.newShapeId();
			CT_TwoCellAnchor ct_TwoCellAnchor = this.CreateTwoCellAnchor(anchor);
			NPOI.OpenXmlFormats.Dml.Spreadsheet.CT_Shape ct_Shape = ct_TwoCellAnchor.AddNewSp();
			ct_Shape.Set(XSSFSimpleShape.GetPrototype());
			ct_Shape.nvSpPr.cNvPr.id = (uint)num;
			return new XSSFTextBox(this, ct_Shape)
			{
				anchor = (XSSFClientAnchor)anchor
			};
		}

		// Token: 0x060005B4 RID: 1460 RVA: 0x00016998 File Offset: 0x00014B98
		public IPicture CreatePicture(XSSFClientAnchor anchor, int pictureIndex)
		{
			PackageRelationship pictureReference = this.AddPictureReference(pictureIndex);
			long num = this.newShapeId();
			CT_TwoCellAnchor ct_TwoCellAnchor = this.CreateTwoCellAnchor(anchor);
			CT_Picture ct_Picture = ct_TwoCellAnchor.AddNewPic();
			ct_Picture.Set(XSSFPicture.Prototype());
			ct_Picture.nvPicPr.cNvPr.id = (uint)num;
			ct_Picture.nvPicPr.cNvPr.name = "Picture " + num;
			XSSFPicture xssfpicture = new XSSFPicture(this, ct_Picture);
			xssfpicture.anchor = anchor;
			xssfpicture.SetPictureReference(pictureReference);
			return xssfpicture;
		}

		// Token: 0x060005B5 RID: 1461 RVA: 0x00016A1B File Offset: 0x00014C1B
		public IPicture CreatePicture(IClientAnchor anchor, int pictureIndex)
		{
			return this.CreatePicture((XSSFClientAnchor)anchor, pictureIndex);
		}

		// Token: 0x060005B6 RID: 1462 RVA: 0x00016A2C File Offset: 0x00014C2C
		public IChart CreateChart(IClientAnchor anchor)
		{
			int idx = base.GetPackagePart().Package.GetPartsByContentType(XSSFRelation.CHART.ContentType).Count + 1;
			XSSFChart xssfchart = (XSSFChart)base.CreateRelationship(XSSFRelation.CHART, XSSFFactory.GetInstance(), idx);
			string id = xssfchart.GetPackageRelationship().Id;
			XSSFGraphicFrame xssfgraphicFrame = this.CreateGraphicFrame((XSSFClientAnchor)anchor);
			xssfgraphicFrame.SetChart(xssfchart, id);
			return xssfchart;
		}

		// Token: 0x060005B7 RID: 1463 RVA: 0x00016A94 File Offset: 0x00014C94
		internal PackageRelationship AddPictureReference(int pictureIndex)
		{
			XSSFWorkbook xssfworkbook = (XSSFWorkbook)base.GetParent().GetParent();
			XSSFPictureData xssfpictureData = (XSSFPictureData)xssfworkbook.GetAllPictures()[pictureIndex];
			PackagePartName partName = xssfpictureData.GetPackagePart().PartName;
			PackageRelationship packageRelationship = base.GetPackagePart().AddRelationship(partName, TargetMode.Internal, XSSFRelation.IMAGES.Relation);
			base.AddRelation(packageRelationship.Id, new XSSFPictureData(xssfpictureData.GetPackagePart(), packageRelationship));
			return packageRelationship;
		}

		// Token: 0x060005B8 RID: 1464 RVA: 0x00016B04 File Offset: 0x00014D04
		public XSSFSimpleShape CreateSimpleShape(XSSFClientAnchor anchor)
		{
			long num = this.newShapeId();
			CT_TwoCellAnchor ct_TwoCellAnchor = this.CreateTwoCellAnchor(anchor);
			NPOI.OpenXmlFormats.Dml.Spreadsheet.CT_Shape ct_Shape = ct_TwoCellAnchor.AddNewSp();
			ct_Shape.Set(XSSFSimpleShape.GetPrototype());
			ct_Shape.nvSpPr.cNvPr.id = (uint)num;
			return new XSSFSimpleShape(this, ct_Shape)
			{
				anchor = anchor
			};
		}

		// Token: 0x060005B9 RID: 1465 RVA: 0x00016B54 File Offset: 0x00014D54
		public XSSFConnector CreateConnector(XSSFClientAnchor anchor)
		{
			CT_TwoCellAnchor ct_TwoCellAnchor = this.CreateTwoCellAnchor(anchor);
			CT_Connector ct_Connector = ct_TwoCellAnchor.AddNewCxnSp();
			ct_Connector.Set(XSSFConnector.Prototype());
			return new XSSFConnector(this, ct_Connector)
			{
				anchor = anchor
			};
		}

		// Token: 0x060005BA RID: 1466 RVA: 0x00016B8C File Offset: 0x00014D8C
		public XSSFShapeGroup CreateGroup(XSSFClientAnchor anchor)
		{
			CT_TwoCellAnchor ct_TwoCellAnchor = this.CreateTwoCellAnchor(anchor);
			CT_GroupShape ct_GroupShape = ct_TwoCellAnchor.AddNewGrpSp();
			ct_GroupShape.Set(XSSFShapeGroup.Prototype());
			return new XSSFShapeGroup(this, ct_GroupShape)
			{
				anchor = anchor
			};
		}

		// Token: 0x060005BB RID: 1467 RVA: 0x00016BC4 File Offset: 0x00014DC4
		public IComment CreateCellComment(IClientAnchor anchor)
		{
			XSSFClientAnchor xssfclientAnchor = (XSSFClientAnchor)anchor;
			XSSFSheet xssfsheet = (XSSFSheet)base.GetParent();
			CommentsTable commentsTable = xssfsheet.GetCommentsTable(true);
			XSSFVMLDrawing vmldrawing = xssfsheet.GetVMLDrawing(true);
			NPOI.OpenXmlFormats.Vml.CT_Shape ct_Shape = vmldrawing.newCommentShape();
			if (xssfclientAnchor.IsSet())
			{
				int num = xssfclientAnchor.Dx1 / Units.EMU_PER_PIXEL;
				int num2 = xssfclientAnchor.Dy1 / Units.EMU_PER_PIXEL;
				int num3 = xssfclientAnchor.Dx2 / Units.EMU_PER_PIXEL;
				int num4 = xssfclientAnchor.Dy2 / Units.EMU_PER_PIXEL;
				string value = string.Concat(new object[]
				{
					xssfclientAnchor.Col1,
					", ",
					num,
					", ",
					xssfclientAnchor.Row1,
					", ",
					num2,
					", ",
					xssfclientAnchor.Col2,
					", ",
					num3,
					", ",
					xssfclientAnchor.Row2,
					", ",
					num4
				});
				ct_Shape.GetClientDataArray(0).SetAnchorArray(0, value);
			}
			string text = new CellReference(xssfclientAnchor.Row1, xssfclientAnchor.Col1).FormatAsString();
			if (commentsTable.FindCellComment(text) != null)
			{
				throw new ArgumentException("Multiple cell comments in one cell are not allowed, cell: " + text);
			}
			return new XSSFComment(commentsTable, commentsTable.NewComment(text), ct_Shape);
		}

		// Token: 0x060005BC RID: 1468 RVA: 0x00016D54 File Offset: 0x00014F54
		private XSSFGraphicFrame CreateGraphicFrame(XSSFClientAnchor anchor)
		{
			CT_TwoCellAnchor ct_TwoCellAnchor = this.CreateTwoCellAnchor(anchor);
			CT_GraphicalObjectFrame ct_GraphicalObjectFrame = ct_TwoCellAnchor.AddNewGraphicFrame();
			ct_GraphicalObjectFrame.Set(XSSFGraphicFrame.Prototype());
			long num;
			this.numOfGraphicFrames = (num = this.numOfGraphicFrames) + 1L;
			long num2 = num;
			return new XSSFGraphicFrame(this, ct_GraphicalObjectFrame)
			{
				Anchor = anchor,
				Id = num2,
				Name = "Diagramm" + num2
			};
		}

		// Token: 0x060005BD RID: 1469 RVA: 0x00016DC0 File Offset: 0x00014FC0
		public List<XSSFChart> GetCharts()
		{
			List<XSSFChart> list = new List<XSSFChart>();
			foreach (POIXMLDocumentPart poixmldocumentPart in base.GetRelations())
			{
				if (poixmldocumentPart is XSSFChart)
				{
					list.Add((XSSFChart)poixmldocumentPart);
				}
			}
			return list;
		}

		// Token: 0x060005BE RID: 1470 RVA: 0x00016E28 File Offset: 0x00015028
		private CT_TwoCellAnchor CreateTwoCellAnchor(IClientAnchor anchor)
		{
			CT_TwoCellAnchor ct_TwoCellAnchor = this.drawing.AddNewTwoCellAnchor();
			XSSFClientAnchor xssfclientAnchor = (XSSFClientAnchor)anchor;
			ct_TwoCellAnchor.from = xssfclientAnchor.From;
			ct_TwoCellAnchor.to = xssfclientAnchor.To;
			ct_TwoCellAnchor.AddNewClientData();
			xssfclientAnchor.To = ct_TwoCellAnchor.to;
			xssfclientAnchor.From = ct_TwoCellAnchor.from;
			NPOI.OpenXmlFormats.Dml.Spreadsheet.ST_EditAs editAs;
			switch (anchor.AnchorType)
			{
			case AnchorType.MOVE_AND_RESIZE:
				editAs = NPOI.OpenXmlFormats.Dml.Spreadsheet.ST_EditAs.twoCell;
				goto IL_77;
			case AnchorType.MOVE_DONT_RESIZE:
				editAs = NPOI.OpenXmlFormats.Dml.Spreadsheet.ST_EditAs.oneCell;
				goto IL_77;
			case AnchorType.DONT_MOVE_AND_RESIZE:
				editAs = NPOI.OpenXmlFormats.Dml.Spreadsheet.ST_EditAs.absolute;
				goto IL_77;
			}
			editAs = NPOI.OpenXmlFormats.Dml.Spreadsheet.ST_EditAs.oneCell;
			IL_77:
			ct_TwoCellAnchor.editAs = editAs;
			ct_TwoCellAnchor.editAsSpecified = true;
			return ct_TwoCellAnchor;
		}

		// Token: 0x060005BF RID: 1471 RVA: 0x00016EBB File Offset: 0x000150BB
		private long newShapeId()
		{
			return (long)(this.drawing.SizeOfTwoCellAnchorArray() + 1);
		}

		// Token: 0x060005C0 RID: 1472 RVA: 0x00016ECB File Offset: 0x000150CB
		public bool ContainsChart()
		{
			throw new NotImplementedException();
		}

		// Token: 0x060005C1 RID: 1473 RVA: 0x00016ED4 File Offset: 0x000150D4
		public List<XSSFShape> GetShapes()
		{
			List<XSSFShape> list = new List<XSSFShape>();
			foreach (IEG_Anchor ieg_Anchor in this.drawing.CellAnchors)
			{
				XSSFShape xssfshape = null;
				if (ieg_Anchor.picture != null)
				{
					xssfshape = new XSSFPicture(this, ieg_Anchor.picture);
				}
				else if (ieg_Anchor.connector != null)
				{
					xssfshape = new XSSFConnector(this, ieg_Anchor.connector);
				}
				else if (ieg_Anchor.groupShape != null)
				{
					xssfshape = new XSSFShapeGroup(this, ieg_Anchor.groupShape);
				}
				else if (ieg_Anchor.graphicFrame != null)
				{
					xssfshape = new XSSFGraphicFrame(this, ieg_Anchor.graphicFrame);
				}
				else if (ieg_Anchor.sp != null)
				{
					xssfshape = new XSSFSimpleShape(this, ieg_Anchor.sp);
				}
				if (xssfshape != null)
				{
					xssfshape.anchor = this.GetAnchorFromIEGAnchor(ieg_Anchor);
					list.Add(xssfshape);
				}
			}
			return list;
		}

		// Token: 0x060005C2 RID: 1474 RVA: 0x00016FBC File Offset: 0x000151BC
		private XSSFAnchor GetAnchorFromIEGAnchor(IEG_Anchor ctAnchor)
		{
			CT_Marker cell = null;
			CT_Marker cell2 = null;
			if (ctAnchor is CT_TwoCellAnchor)
			{
				cell = ((CT_TwoCellAnchor)ctAnchor).from;
				cell2 = ((CT_TwoCellAnchor)ctAnchor).to;
			}
			else if (ctAnchor is CT_OneCellAnchor)
			{
				cell = ((CT_OneCellAnchor)ctAnchor).from;
			}
			return new XSSFClientAnchor(cell, cell2);
		}

		// Token: 0x060005C3 RID: 1475 RVA: 0x0001700C File Offset: 0x0001520C
		private XSSFAnchor GetAnchorFromParent(XmlNode obj)
		{
			XmlNode parentNode = obj.ParentNode;
			XmlNode xmlNode = parentNode.SelectSingleNode("xdr:from", POIXMLDocumentPart.NamespaceManager);
			if (xmlNode == null)
			{
				throw new InvalidDataException("xdr:from node is missing");
			}
			CT_Marker cell = CT_Marker.Parse(xmlNode, POIXMLDocumentPart.NamespaceManager);
			XmlNode xmlNode2 = parentNode.SelectSingleNode("xdr:to", POIXMLDocumentPart.NamespaceManager);
			CT_Marker cell2 = null;
			if (xmlNode2 != null)
			{
				cell2 = CT_Marker.Parse(xmlNode2, POIXMLDocumentPart.NamespaceManager);
			}
			return new XSSFClientAnchor(cell, cell2);
		}

		// Token: 0x0400014E RID: 334
		public const string NAMESPACE_A = "http://schemas.openxmlformats.org/drawingml/2006/main";

		// Token: 0x0400014F RID: 335
		public const string NAMESPACE_C = "http://schemas.openxmlformats.org/drawingml/2006/chart";

		// Token: 0x04000150 RID: 336
		private CT_Drawing drawing = XSSFDrawing.NewDrawing();

		// Token: 0x04000151 RID: 337
		private long numOfGraphicFrames;
	}
}
