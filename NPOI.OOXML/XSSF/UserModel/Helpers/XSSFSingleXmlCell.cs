using System;
using NPOI.OpenXmlFormats.Spreadsheet;
using NPOI.SS.UserModel;
using NPOI.SS.Util;
using NPOI.XSSF.Model;

namespace NPOI.XSSF.UserModel.Helpers
{
	// Token: 0x02000038 RID: 56
	public class XSSFSingleXmlCell
	{
		// Token: 0x06000288 RID: 648 RVA: 0x0000C725 File Offset: 0x0000A925
		public XSSFSingleXmlCell(CT_SingleXmlCell SingleXmlCell, SingleXmlCells parent)
		{
			this.SingleXmlCell = SingleXmlCell;
			this.parent = parent;
		}

		// Token: 0x06000289 RID: 649 RVA: 0x0000C73C File Offset: 0x0000A93C
		public ICell GetReferencedCell()
		{
			CellReference cellReference = new CellReference(this.SingleXmlCell.r);
			IRow row = this.parent.GetXSSFSheet().GetRow(cellReference.Row);
			if (row == null)
			{
				row = this.parent.GetXSSFSheet().CreateRow(cellReference.Row);
			}
			ICell cell = row.GetCell((int)cellReference.Col);
			if (cell == null)
			{
				cell = row.CreateCell((int)cellReference.Col);
			}
			return cell;
		}

		// Token: 0x0600028A RID: 650 RVA: 0x0000C7AC File Offset: 0x0000A9AC
		public string GetXpath()
		{
			CT_XmlCellPr xmlCellPr = this.SingleXmlCell.xmlCellPr;
			CT_XmlPr xmlPr = xmlCellPr.xmlPr;
			return xmlPr.xpath;
		}

		// Token: 0x0600028B RID: 651 RVA: 0x0000C7D4 File Offset: 0x0000A9D4
		public long GetMapId()
		{
			return (long)((ulong)this.SingleXmlCell.xmlCellPr.xmlPr.mapId);
		}

		// Token: 0x0600028C RID: 652 RVA: 0x0000C7EC File Offset: 0x0000A9EC
		public ST_XmlDataType GetXmlDataType()
		{
			CT_XmlCellPr xmlCellPr = this.SingleXmlCell.xmlCellPr;
			CT_XmlPr xmlPr = xmlCellPr.xmlPr;
			return xmlPr.xmlDataType;
		}

		// Token: 0x040000C4 RID: 196
		private CT_SingleXmlCell SingleXmlCell;

		// Token: 0x040000C5 RID: 197
		private SingleXmlCells parent;
	}
}
