using System;
using System.IO;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Spreadsheet
{
	// Token: 0x02000573 RID: 1395
	public class SingleXmlCellsDocument
	{
		// Token: 0x0600377E RID: 14206 RVA: 0x00086D99 File Offset: 0x00084F99
		public SingleXmlCellsDocument()
		{
		}

		// Token: 0x0600377F RID: 14207 RVA: 0x00086DA1 File Offset: 0x00084FA1
		public SingleXmlCellsDocument(CT_SingleXmlCells cells)
		{
			this.cells = cells;
		}

		// Token: 0x06003780 RID: 14208 RVA: 0x00086DB0 File Offset: 0x00084FB0
		public static SingleXmlCellsDocument Parse(Stream stream)
		{
			CT_SingleXmlCells ct_SingleXmlCells = (CT_SingleXmlCells)SingleXmlCellsDocument.serializer.Deserialize(stream);
			return new SingleXmlCellsDocument(ct_SingleXmlCells);
		}

		// Token: 0x06003781 RID: 14209 RVA: 0x00086DD4 File Offset: 0x00084FD4
		public CT_SingleXmlCells GetSingleXmlCells()
		{
			return this.cells;
		}

		// Token: 0x06003782 RID: 14210 RVA: 0x00086DDC File Offset: 0x00084FDC
		public void SetSingleXmlCells(CT_SingleXmlCells cells)
		{
			this.cells = cells;
		}

		// Token: 0x06003783 RID: 14211 RVA: 0x00086DE5 File Offset: 0x00084FE5
		public void Save(Stream stream)
		{
			SingleXmlCellsDocument.serializer.Serialize(stream, this.cells);
		}

		// Token: 0x04002335 RID: 9013
		private static XmlSerializer serializer = new XmlSerializer(typeof(CT_SingleXmlCells));

		// Token: 0x04002336 RID: 9014
		private CT_SingleXmlCells cells;
	}
}
