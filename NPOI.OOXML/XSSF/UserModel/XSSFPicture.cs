using System;
using System.Drawing;
using System.IO;
using System.Xml;
using NPOI.OpenXml4Net.OPC;
using NPOI.OpenXmlFormats.Dml;
using NPOI.OpenXmlFormats.Dml.Spreadsheet;
using NPOI.SS.UserModel;
using NPOI.SS.Util;
using NPOI.Util;

namespace NPOI.XSSF.UserModel
{
	// Token: 0x02000070 RID: 112
	public class XSSFPicture : XSSFShape, IPicture
	{
		// Token: 0x060006D7 RID: 1751 RVA: 0x00019D06 File Offset: 0x00017F06
		public XSSFPicture(XSSFDrawing drawing, CT_Picture ctPicture)
		{
			this.drawing = drawing;
			this.ctPicture = ctPicture;
		}

		// Token: 0x060006D8 RID: 1752 RVA: 0x00019D1C File Offset: 0x00017F1C
		public XSSFPicture(XSSFDrawing drawing, XmlNode ctPicture)
		{
			this.drawing = drawing;
			this.ctPicture = CT_Picture.Parse(ctPicture, POIXMLDocumentPart.NamespaceManager);
		}

		// Token: 0x060006D9 RID: 1753 RVA: 0x00019D3C File Offset: 0x00017F3C
		internal static CT_Picture Prototype()
		{
			CT_Picture ct_Picture = new CT_Picture();
			CT_PictureNonVisual ct_PictureNonVisual = ct_Picture.AddNewNvPicPr();
			NPOI.OpenXmlFormats.Dml.Spreadsheet.CT_NonVisualDrawingProps ct_NonVisualDrawingProps = ct_PictureNonVisual.AddNewCNvPr();
			ct_NonVisualDrawingProps.id = 1U;
			ct_NonVisualDrawingProps.name = "Picture 1";
			ct_NonVisualDrawingProps.descr = "Picture";
			NPOI.OpenXmlFormats.Dml.Spreadsheet.CT_NonVisualPictureProperties ct_NonVisualPictureProperties = ct_PictureNonVisual.AddNewCNvPicPr();
			ct_NonVisualPictureProperties.AddNewPicLocks().noChangeAspect = true;
			NPOI.OpenXmlFormats.Dml.Spreadsheet.CT_BlipFillProperties ct_BlipFillProperties = ct_Picture.AddNewBlipFill();
			ct_BlipFillProperties.AddNewBlip().embed = "";
			ct_BlipFillProperties.AddNewStretch().AddNewFillRect();
			NPOI.OpenXmlFormats.Dml.Spreadsheet.CT_ShapeProperties ct_ShapeProperties = ct_Picture.AddNewSpPr();
			CT_Transform2D ct_Transform2D = ct_ShapeProperties.AddNewXfrm();
			CT_PositiveSize2D ct_PositiveSize2D = ct_Transform2D.AddNewExt();
			ct_PositiveSize2D.cx = 0L;
			ct_PositiveSize2D.cy = 0L;
			CT_Point2D ct_Point2D = ct_Transform2D.AddNewOff();
			ct_Point2D.x = 0L;
			ct_Point2D.y = 0L;
			CT_PresetGeometry2D ct_PresetGeometry2D = ct_ShapeProperties.AddNewPrstGeom();
			ct_PresetGeometry2D.prst = ST_ShapeType.rect;
			ct_PresetGeometry2D.AddNewAvLst();
			XSSFPicture.prototype = ct_Picture;
			return XSSFPicture.prototype;
		}

		// Token: 0x060006DA RID: 1754 RVA: 0x00019E1E File Offset: 0x0001801E
		internal void SetPictureReference(PackageRelationship rel)
		{
			this.ctPicture.blipFill.blip.embed = rel.Id;
		}

		// Token: 0x060006DB RID: 1755 RVA: 0x00019E3B File Offset: 0x0001803B
		internal CT_Picture GetCTPicture()
		{
			return this.ctPicture;
		}

		// Token: 0x060006DC RID: 1756 RVA: 0x00019E43 File Offset: 0x00018043
		public void Resize()
		{
			this.Resize(double.MaxValue);
		}

		// Token: 0x060006DD RID: 1757 RVA: 0x00019E54 File Offset: 0x00018054
		public void Resize(double scale)
		{
			this.Resize(scale, scale);
		}

		// Token: 0x060006DE RID: 1758 RVA: 0x00019E60 File Offset: 0x00018060
		public void Resize(double scaleX, double scaleY)
		{
			IClientAnchor clientAnchor = (XSSFClientAnchor)base.GetAnchor();
			IClientAnchor preferredSize = this.GetPreferredSize(scaleX, scaleY);
			int row = clientAnchor.Row1 + (preferredSize.Row2 - preferredSize.Row1);
			int col = clientAnchor.Col1 + (preferredSize.Col2 - preferredSize.Col1);
			clientAnchor.Col2 = col;
			clientAnchor.Dx2 = preferredSize.Dx2;
			clientAnchor.Row2 = row;
			clientAnchor.Dy2 = preferredSize.Dy2;
		}

		// Token: 0x060006DF RID: 1759 RVA: 0x00019ED2 File Offset: 0x000180D2
		public IClientAnchor GetPreferredSize()
		{
			return this.GetPreferredSize(1.0);
		}

		// Token: 0x060006E0 RID: 1760 RVA: 0x00019EE3 File Offset: 0x000180E3
		public IClientAnchor GetPreferredSize(double scale)
		{
			return this.GetPreferredSize(scale, scale);
		}

		// Token: 0x060006E1 RID: 1761 RVA: 0x00019EF0 File Offset: 0x000180F0
		public IClientAnchor GetPreferredSize(double scaleX, double scaleY)
		{
			Size size = ImageUtils.SetPreferredSize(this, scaleX, scaleY);
			CT_PositiveSize2D ext = this.ctPicture.spPr.xfrm.ext;
			ext.cx = (long)size.Width;
			ext.cy = (long)size.Height;
			return this.ClientAnchor;
		}

		// Token: 0x060006E2 RID: 1762 RVA: 0x00019F40 File Offset: 0x00018140
		protected static Size GetImageDimension(PackagePart part, PictureType type)
		{
			Size result;
			try
			{
				result = ImageUtils.GetImageDimension(part.GetInputStream());
			}
			catch (IOException exception)
			{
				XSSFPicture.logger.Log(5, exception);
				result = default(Size);
			}
			return result;
		}

		// Token: 0x060006E3 RID: 1763 RVA: 0x00019F88 File Offset: 0x00018188
		public Size GetImageDimension()
		{
			XSSFPictureData xssfpictureData = this.PictureData as XSSFPictureData;
			return XSSFPicture.GetImageDimension(xssfpictureData.GetPackagePart(), xssfpictureData.PictureType);
		}

		// Token: 0x060006E4 RID: 1764 RVA: 0x00019FB2 File Offset: 0x000181B2
		protected internal override NPOI.OpenXmlFormats.Dml.Spreadsheet.CT_ShapeProperties GetShapeProperties()
		{
			return this.ctPicture.spPr;
		}

		// Token: 0x170001AB RID: 427
		// (get) Token: 0x060006E5 RID: 1765 RVA: 0x00019FBF File Offset: 0x000181BF
		public new int CountOfAllChildren
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		// Token: 0x170001AC RID: 428
		// (get) Token: 0x060006E6 RID: 1766 RVA: 0x00019FC6 File Offset: 0x000181C6
		// (set) Token: 0x060006E7 RID: 1767 RVA: 0x00019FCD File Offset: 0x000181CD
		public new int FillColor
		{
			get
			{
				throw new NotImplementedException();
			}
			set
			{
				throw new NotImplementedException();
			}
		}

		// Token: 0x170001AD RID: 429
		// (get) Token: 0x060006E8 RID: 1768 RVA: 0x00019FD4 File Offset: 0x000181D4
		// (set) Token: 0x060006E9 RID: 1769 RVA: 0x00019FDB File Offset: 0x000181DB
		public new LineStyle LineStyle
		{
			get
			{
				throw new NotImplementedException();
			}
			set
			{
				base.LineStyle = value;
			}
		}

		// Token: 0x170001AE RID: 430
		// (get) Token: 0x060006EA RID: 1770 RVA: 0x00019FE4 File Offset: 0x000181E4
		public new int LineStyleColor
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		// Token: 0x170001AF RID: 431
		// (get) Token: 0x060006EB RID: 1771 RVA: 0x00019FEB File Offset: 0x000181EB
		// (set) Token: 0x060006EC RID: 1772 RVA: 0x00019FF2 File Offset: 0x000181F2
		public new int LineWidth
		{
			get
			{
				throw new NotImplementedException();
			}
			set
			{
				base.LineWidth = (double)value;
			}
		}

		// Token: 0x060006ED RID: 1773 RVA: 0x00019FFC File Offset: 0x000181FC
		public new void SetLineStyleColor(int lineStyleColor)
		{
			throw new NotImplementedException();
		}

		// Token: 0x170001B0 RID: 432
		// (get) Token: 0x060006EE RID: 1774 RVA: 0x0001A004 File Offset: 0x00018204
		public IPictureData PictureData
		{
			get
			{
				string embed = this.ctPicture.blipFill.blip.embed;
				return (XSSFPictureData)base.GetDrawing().GetRelationById(embed);
			}
		}

		// Token: 0x170001B1 RID: 433
		// (get) Token: 0x060006EF RID: 1775 RVA: 0x0001A038 File Offset: 0x00018238
		public IClientAnchor ClientAnchor
		{
			get
			{
				XSSFAnchor anchor = base.GetAnchor();
				if (!(anchor is XSSFClientAnchor))
				{
					return null;
				}
				return (XSSFClientAnchor)anchor;
			}
		}

		// Token: 0x170001B2 RID: 434
		// (get) Token: 0x060006F0 RID: 1776 RVA: 0x0001A05C File Offset: 0x0001825C
		public ISheet Sheet
		{
			get
			{
				return (XSSFSheet)base.GetDrawing().GetParent();
			}
		}

		// Token: 0x0400017D RID: 381
		private static POILogger logger = POILogFactory.GetLogger(typeof(XSSFPicture));

		// Token: 0x0400017E RID: 382
		private static CT_Picture prototype = null;

		// Token: 0x0400017F RID: 383
		private CT_Picture ctPicture;
	}
}
