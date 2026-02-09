using System;
using System.IO;
using System.Xml;
using NPOI.OpenXml4Net.OPC;
using NPOI.OpenXmlFormats.Spreadsheet;
using NPOI.SS.UserModel;
using NPOI.SS.Util;

namespace NPOI.XSSF.UserModel
{
	// Token: 0x02000073 RID: 115
	public class XSSFPivotCacheDefinition : POIXMLDocumentPart
	{
		// Token: 0x060006FF RID: 1791 RVA: 0x0001A2E0 File Offset: 0x000184E0
		public XSSFPivotCacheDefinition()
		{
			this.ctPivotCacheDefinition = new CT_PivotCacheDefinition();
			this.CreateDefaultValues();
		}

		// Token: 0x06000700 RID: 1792 RVA: 0x0001A2F9 File Offset: 0x000184F9
		protected XSSFPivotCacheDefinition(PackagePart part, PackageRelationship rel) : base(part, rel)
		{
			this.ReadFrom(part.GetInputStream());
		}

		// Token: 0x06000701 RID: 1793 RVA: 0x0001A310 File Offset: 0x00018510
		public void ReadFrom(Stream is1)
		{
			try
			{
				XmlDocument xmlDocument = POIXMLDocumentPart.ConvertStreamToXml(is1);
				this.ctPivotCacheDefinition = CT_PivotCacheDefinition.Parse(xmlDocument.DocumentElement, POIXMLDocumentPart.NamespaceManager);
			}
			catch (XmlException ex)
			{
				throw new IOException(ex.Message);
			}
		}

		// Token: 0x06000702 RID: 1794 RVA: 0x0001A35C File Offset: 0x0001855C
		public CT_PivotCacheDefinition GetCTPivotCacheDefInition()
		{
			return this.ctPivotCacheDefinition;
		}

		// Token: 0x06000703 RID: 1795 RVA: 0x0001A364 File Offset: 0x00018564
		private void CreateDefaultValues()
		{
			this.ctPivotCacheDefinition.createdVersion = (byte)XSSFPivotTable.CREATED_VERSION;
			this.ctPivotCacheDefinition.minRefreshableVersion = (byte)XSSFPivotTable.MIN_REFRESHABLE_VERSION;
			this.ctPivotCacheDefinition.refreshedVersion = (byte)XSSFPivotTable.UPDATED_VERSION;
			this.ctPivotCacheDefinition.refreshedBy = "NPOI";
			this.ctPivotCacheDefinition.refreshedDate = DateTime.Now.ToOADate();
			this.ctPivotCacheDefinition.refreshOnLoad = true;
		}

		// Token: 0x06000704 RID: 1796 RVA: 0x0001A3D8 File Offset: 0x000185D8
		protected internal override void Commit()
		{
			PackagePart packagePart = base.GetPackagePart();
			Stream outputStream = packagePart.GetOutputStream();
			this.ctPivotCacheDefinition.Save(outputStream);
			outputStream.Close();
		}

		// Token: 0x06000705 RID: 1797 RVA: 0x0001A408 File Offset: 0x00018608
		protected internal void CreateCacheFields(ISheet sheet)
		{
			AreaReference areaReference = new AreaReference(this.ctPivotCacheDefinition.cacheSource.worksheetSource.@ref);
			CellReference firstCell = areaReference.FirstCell;
			CellReference lastCell = areaReference.LastCell;
			int col = (int)firstCell.Col;
			int col2 = (int)lastCell.Col;
			IRow row = sheet.GetRow(firstCell.Row);
			CT_CacheFields ct_CacheFields;
			if (this.ctPivotCacheDefinition.cacheFields != null)
			{
				ct_CacheFields = this.ctPivotCacheDefinition.cacheFields;
			}
			else
			{
				ct_CacheFields = this.ctPivotCacheDefinition.AddNewCacheFields();
			}
			for (int i = col; i <= col2; i++)
			{
				CT_CacheField ct_CacheField = ct_CacheFields.AddNewCacheField();
				if (i == col2)
				{
					ct_CacheFields.count = ct_CacheFields.SizeOfCacheFieldArray();
				}
				ct_CacheField.numFmtId = 0U;
				ICell cell = row.GetCell(i);
				cell.SetCellType(CellType.STRING);
				ct_CacheField.name = row.GetCell(i).StringCellValue;
				ct_CacheField.AddNewSharedItems();
			}
		}

		// Token: 0x04000182 RID: 386
		private CT_PivotCacheDefinition ctPivotCacheDefinition;
	}
}
