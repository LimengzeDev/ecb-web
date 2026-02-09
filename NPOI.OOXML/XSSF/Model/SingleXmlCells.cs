using System;
using System.Collections.Generic;
using System.IO;
using System.Xml;
using NPOI.OpenXml4Net.OPC;
using NPOI.OpenXmlFormats.Spreadsheet;
using NPOI.XSSF.UserModel;
using NPOI.XSSF.UserModel.Helpers;

namespace NPOI.XSSF.Model
{
	// Token: 0x0200001F RID: 31
	public class SingleXmlCells : POIXMLDocumentPart
	{
		// Token: 0x0600014E RID: 334 RVA: 0x00008448 File Offset: 0x00006648
		public SingleXmlCells()
		{
			this.SingleXMLCells = new CT_SingleXmlCells();
		}

		// Token: 0x0600014F RID: 335 RVA: 0x0000845B File Offset: 0x0000665B
		internal SingleXmlCells(PackagePart part, PackageRelationship rel) : base(part, rel)
		{
			this.ReadFrom(part.GetInputStream());
		}

		// Token: 0x06000150 RID: 336 RVA: 0x00008474 File Offset: 0x00006674
		public void ReadFrom(Stream is1)
		{
			try
			{
				SingleXmlCellsDocument singleXmlCellsDocument = SingleXmlCellsDocument.Parse(is1);
				this.SingleXMLCells = singleXmlCellsDocument.GetSingleXmlCells();
			}
			catch (XmlException ex)
			{
				throw new IOException(ex.Message);
			}
		}

		// Token: 0x06000151 RID: 337 RVA: 0x000084B4 File Offset: 0x000066B4
		public XSSFSheet GetXSSFSheet()
		{
			return (XSSFSheet)base.GetParent();
		}

		// Token: 0x06000152 RID: 338 RVA: 0x000084C4 File Offset: 0x000066C4
		protected void WriteTo(Stream out1)
		{
			SingleXmlCellsDocument singleXmlCellsDocument = new SingleXmlCellsDocument();
			singleXmlCellsDocument.SetSingleXmlCells(this.SingleXMLCells);
			singleXmlCellsDocument.Save(out1);
		}

		// Token: 0x06000153 RID: 339 RVA: 0x000084EC File Offset: 0x000066EC
		protected internal override void Commit()
		{
			PackagePart packagePart = base.GetPackagePart();
			Stream outputStream = packagePart.GetOutputStream();
			this.WriteTo(outputStream);
			outputStream.Close();
		}

		// Token: 0x06000154 RID: 340 RVA: 0x00008514 File Offset: 0x00006714
		public CT_SingleXmlCells GetCTSingleXMLCells()
		{
			return this.SingleXMLCells;
		}

		// Token: 0x06000155 RID: 341 RVA: 0x0000851C File Offset: 0x0000671C
		public List<XSSFSingleXmlCell> GetAllSimpleXmlCell()
		{
			List<XSSFSingleXmlCell> list = new List<XSSFSingleXmlCell>();
			foreach (CT_SingleXmlCell singleXmlCell in this.SingleXMLCells.singleXmlCell)
			{
				list.Add(new XSSFSingleXmlCell(singleXmlCell, this));
			}
			return list;
		}

		// Token: 0x04000085 RID: 133
		private CT_SingleXmlCells SingleXMLCells;
	}
}
