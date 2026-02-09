using System;
using System.Collections.Generic;
using System.IO;
using System.Xml;
using NPOI.OpenXml4Net.OPC;
using NPOI.OpenXmlFormats.Spreadsheet;
using NPOI.SS.UserModel;
using NPOI.SS.Util;

namespace NPOI.XSSF.UserModel
{
	// Token: 0x02000075 RID: 117
	public class XSSFPivotTable : POIXMLDocumentPart
	{
		// Token: 0x0600070B RID: 1803 RVA: 0x0001A595 File Offset: 0x00018795
		public XSSFPivotTable()
		{
			this.pivotTableDefinition = new CT_PivotTableDefinition();
			this.pivotCache = new XSSFPivotCache();
			this.pivotCacheDefinition = new XSSFPivotCacheDefinition();
			this.pivotCacheRecords = new XSSFPivotCacheRecords();
		}

		// Token: 0x0600070C RID: 1804 RVA: 0x0001A5C9 File Offset: 0x000187C9
		protected XSSFPivotTable(PackagePart part, PackageRelationship rel) : base(part, rel)
		{
			this.ReadFrom(part.GetInputStream());
		}

		// Token: 0x0600070D RID: 1805 RVA: 0x0001A5E0 File Offset: 0x000187E0
		public void ReadFrom(Stream is1)
		{
			try
			{
				XmlDocument xmlDocument = POIXMLDocumentPart.ConvertStreamToXml(is1);
				this.pivotTableDefinition = CT_PivotTableDefinition.Parse(xmlDocument.DocumentElement, POIXMLDocumentPart.NamespaceManager);
			}
			catch (XmlException ex)
			{
				throw new IOException(ex.Message);
			}
		}

		// Token: 0x0600070E RID: 1806 RVA: 0x0001A62C File Offset: 0x0001882C
		public void SetPivotCache(XSSFPivotCache pivotCache)
		{
			this.pivotCache = pivotCache;
		}

		// Token: 0x0600070F RID: 1807 RVA: 0x0001A635 File Offset: 0x00018835
		public XSSFPivotCache GetPivotCache()
		{
			return this.pivotCache;
		}

		// Token: 0x06000710 RID: 1808 RVA: 0x0001A63D File Offset: 0x0001883D
		public ISheet GetParentSheet()
		{
			return this.parentSheet;
		}

		// Token: 0x06000711 RID: 1809 RVA: 0x0001A645 File Offset: 0x00018845
		public void SetParentSheet(XSSFSheet parentSheet)
		{
			this.parentSheet = parentSheet;
		}

		// Token: 0x06000712 RID: 1810 RVA: 0x0001A64E File Offset: 0x0001884E
		public CT_PivotTableDefinition GetCTPivotTableDefinition()
		{
			return this.pivotTableDefinition;
		}

		// Token: 0x06000713 RID: 1811 RVA: 0x0001A656 File Offset: 0x00018856
		public void SetCTPivotTableDefinition(CT_PivotTableDefinition pivotTableDefinition)
		{
			this.pivotTableDefinition = pivotTableDefinition;
		}

		// Token: 0x06000714 RID: 1812 RVA: 0x0001A65F File Offset: 0x0001885F
		public XSSFPivotCacheDefinition GetPivotCacheDefinition()
		{
			return this.pivotCacheDefinition;
		}

		// Token: 0x06000715 RID: 1813 RVA: 0x0001A667 File Offset: 0x00018867
		public void SetPivotCacheDefinition(XSSFPivotCacheDefinition pivotCacheDefinition)
		{
			this.pivotCacheDefinition = pivotCacheDefinition;
		}

		// Token: 0x06000716 RID: 1814 RVA: 0x0001A670 File Offset: 0x00018870
		public XSSFPivotCacheRecords GetPivotCacheRecords()
		{
			return this.pivotCacheRecords;
		}

		// Token: 0x06000717 RID: 1815 RVA: 0x0001A678 File Offset: 0x00018878
		public void SetPivotCacheRecords(XSSFPivotCacheRecords pivotCacheRecords)
		{
			this.pivotCacheRecords = pivotCacheRecords;
		}

		// Token: 0x06000718 RID: 1816 RVA: 0x0001A681 File Offset: 0x00018881
		public ISheet GetDataSheet()
		{
			return this.dataSheet;
		}

		// Token: 0x06000719 RID: 1817 RVA: 0x0001A689 File Offset: 0x00018889
		private void SetDataSheet(ISheet dataSheet)
		{
			this.dataSheet = dataSheet;
		}

		// Token: 0x0600071A RID: 1818 RVA: 0x0001A694 File Offset: 0x00018894
		protected internal override void Commit()
		{
			PackagePart packagePart = base.GetPackagePart();
			Stream outputStream = packagePart.GetOutputStream();
			this.pivotTableDefinition.Save(outputStream);
			outputStream.Close();
		}

		// Token: 0x0600071B RID: 1819 RVA: 0x0001A6C4 File Offset: 0x000188C4
		protected internal void SetDefaultPivotTableDefinition()
		{
			this.pivotTableDefinition.multipleFieldFilters = false;
			this.pivotTableDefinition.indent = 0U;
			this.pivotTableDefinition.createdVersion = (byte)XSSFPivotTable.CREATED_VERSION;
			this.pivotTableDefinition.minRefreshableVersion = (byte)XSSFPivotTable.MIN_REFRESHABLE_VERSION;
			this.pivotTableDefinition.updatedVersion = (byte)XSSFPivotTable.UPDATED_VERSION;
			this.pivotTableDefinition.itemPrintTitles = true;
			this.pivotTableDefinition.useAutoFormatting = true;
			this.pivotTableDefinition.applyNumberFormats = false;
			this.pivotTableDefinition.applyWidthHeightFormats = true;
			this.pivotTableDefinition.applyAlignmentFormats = false;
			this.pivotTableDefinition.applyPatternFormats = false;
			this.pivotTableDefinition.applyFontFormats = false;
			this.pivotTableDefinition.applyBorderFormats = false;
			this.pivotTableDefinition.cacheId = this.pivotCache.GetCTPivotCache().cacheId;
			this.pivotTableDefinition.name = "PivotTable" + this.pivotTableDefinition.cacheId;
			this.pivotTableDefinition.dataCaption = "Values";
			CT_PivotTableStyle ct_PivotTableStyle = this.pivotTableDefinition.AddNewPivotTableStyleInfo();
			ct_PivotTableStyle.name = "PivotStyleLight16";
			ct_PivotTableStyle.showLastColumn = true;
			ct_PivotTableStyle.showColStripes = false;
			ct_PivotTableStyle.showRowStripes = false;
			ct_PivotTableStyle.showColHeaders = true;
			ct_PivotTableStyle.showRowHeaders = true;
		}

		// Token: 0x0600071C RID: 1820 RVA: 0x0001A808 File Offset: 0x00018A08
		protected AreaReference GetPivotArea()
		{
			return new AreaReference(this.GetPivotCacheDefinition().GetCTPivotCacheDefInition().cacheSource.worksheetSource.@ref);
		}

		// Token: 0x0600071D RID: 1821 RVA: 0x0001A838 File Offset: 0x00018A38
		public void AddRowLabel(int columnIndex)
		{
			AreaReference pivotArea = this.GetPivotArea();
			int num = pivotArea.LastCell.Row - pivotArea.FirstCell.Row;
			int num2 = (int)(pivotArea.LastCell.Col - pivotArea.FirstCell.Col);
			if (columnIndex > num2)
			{
				throw new IndexOutOfRangeException();
			}
			CT_PivotFields pivotFields = this.pivotTableDefinition.pivotFields;
			CT_PivotField ct_PivotField = new CT_PivotField();
			CT_Items ct_Items = ct_PivotField.AddNewItems();
			ct_PivotField.axis = ST_Axis.axisRow;
			ct_PivotField.showAll = false;
			for (int i = 0; i <= num; i++)
			{
				ct_Items.AddNewItem().t = ST_ItemType.@default;
			}
			ct_Items.count = ct_Items.SizeOfItemArray();
			pivotFields.SetPivotFieldArray(columnIndex, ct_PivotField);
			CT_RowFields ct_RowFields;
			if (this.pivotTableDefinition.rowFields != null)
			{
				ct_RowFields = this.pivotTableDefinition.rowFields;
			}
			else
			{
				ct_RowFields = this.pivotTableDefinition.AddNewRowFields();
			}
			ct_RowFields.AddNewField().x = columnIndex;
			ct_RowFields.count = ct_RowFields.SizeOfFieldArray();
		}

		// Token: 0x0600071E RID: 1822 RVA: 0x0001A92C File Offset: 0x00018B2C
		public IList<int> GetRowLabelColumns()
		{
			if (this.pivotTableDefinition.rowFields != null)
			{
				List<int> list = new List<int>();
				foreach (CT_Field ct_Field in this.pivotTableDefinition.rowFields.GetFieldArray())
				{
					list.Add(ct_Field.x);
				}
				return list;
			}
			return new List<int>();
		}

		// Token: 0x0600071F RID: 1823 RVA: 0x0001A9A8 File Offset: 0x00018BA8
		public void AddColumnLabel(DataConsolidateFunction function, int columnIndex, string valueFieldName)
		{
			AreaReference pivotArea = this.GetPivotArea();
			int num = (int)(pivotArea.LastCell.Col - pivotArea.FirstCell.Col);
			if (columnIndex > num && columnIndex < 0)
			{
				throw new IndexOutOfRangeException();
			}
			this.AddDataColumn(columnIndex, true);
			this.AddDataField(function, columnIndex, valueFieldName);
			if (this.pivotTableDefinition.dataFields.count == 2U)
			{
				CT_ColFields ct_ColFields;
				if (this.pivotTableDefinition.colFields != null)
				{
					ct_ColFields = this.pivotTableDefinition.colFields;
				}
				else
				{
					ct_ColFields = this.pivotTableDefinition.AddNewColFields();
				}
				ct_ColFields.AddNewField().x = -2;
				ct_ColFields.count = ct_ColFields.SizeOfFieldArray();
			}
		}

		// Token: 0x06000720 RID: 1824 RVA: 0x0001AA46 File Offset: 0x00018C46
		public void AddColumnLabel(DataConsolidateFunction function, int columnIndex)
		{
			this.AddColumnLabel(function, columnIndex, function.Name);
		}

		// Token: 0x06000721 RID: 1825 RVA: 0x0001AA58 File Offset: 0x00018C58
		private void AddDataField(DataConsolidateFunction function, int columnIndex, string valueFieldName)
		{
			AreaReference pivotArea = this.GetPivotArea();
			int num = (int)(pivotArea.LastCell.Col - pivotArea.FirstCell.Col);
			if (columnIndex > num && columnIndex < 0)
			{
				throw new IndexOutOfRangeException();
			}
			CT_DataFields ct_DataFields;
			if (this.pivotTableDefinition.dataFields != null)
			{
				ct_DataFields = this.pivotTableDefinition.dataFields;
			}
			else
			{
				ct_DataFields = this.pivotTableDefinition.AddNewDataFields();
			}
			CT_DataField ct_DataField = ct_DataFields.AddNewDataField();
			ct_DataField.subtotal = (ST_DataConsolidateFunction)function.Value;
			ICell cell = this.GetDataSheet().GetRow(pivotArea.FirstCell.Row).GetCell(columnIndex);
			cell.SetCellType(CellType.STRING);
			ct_DataField.name = valueFieldName;
			ct_DataField.fld = (uint)columnIndex;
			ct_DataFields.count = ct_DataFields.SizeOfDataFieldArray();
		}

		// Token: 0x06000722 RID: 1826 RVA: 0x0001AB0C File Offset: 0x00018D0C
		public void AddDataColumn(int columnIndex, bool isDataField)
		{
			AreaReference pivotArea = this.GetPivotArea();
			int num = (int)(pivotArea.LastCell.Col - pivotArea.FirstCell.Col);
			if (columnIndex > num && columnIndex < 0)
			{
				throw new IndexOutOfRangeException();
			}
			CT_PivotFields pivotFields = this.pivotTableDefinition.pivotFields;
			pivotFields.SetPivotFieldArray(columnIndex, new CT_PivotField
			{
				dataField = isDataField,
				showAll = false
			});
		}

		// Token: 0x06000723 RID: 1827 RVA: 0x0001AB70 File Offset: 0x00018D70
		public void AddReportFilter(int columnIndex)
		{
			AreaReference pivotArea = this.GetPivotArea();
			int num = (int)(pivotArea.LastCell.Col - pivotArea.FirstCell.Col);
			int num2 = pivotArea.LastCell.Row - pivotArea.FirstCell.Row;
			if (columnIndex > num && columnIndex < 0)
			{
				throw new IndexOutOfRangeException();
			}
			CT_PivotFields pivotFields = this.pivotTableDefinition.pivotFields;
			CT_PivotField ct_PivotField = new CT_PivotField();
			CT_Items ct_Items = ct_PivotField.AddNewItems();
			ct_PivotField.axis = ST_Axis.axisPage;
			ct_PivotField.showAll = false;
			for (int i = 0; i <= num2; i++)
			{
				ct_Items.AddNewItem().t = ST_ItemType.@default;
			}
			ct_Items.count = ct_Items.SizeOfItemArray();
			pivotFields.SetPivotFieldArray(columnIndex, ct_PivotField);
			CT_PageFields ct_PageFields;
			if (this.pivotTableDefinition.pageFields != null)
			{
				ct_PageFields = this.pivotTableDefinition.pageFields;
				this.pivotTableDefinition.multipleFieldFilters = true;
			}
			else
			{
				ct_PageFields = this.pivotTableDefinition.AddNewPageFields();
			}
			CT_PageField ct_PageField = ct_PageFields.AddNewPageField();
			ct_PageField.hier = -1;
			ct_PageField.fld = columnIndex;
			ct_PageFields.count = ct_PageFields.SizeOfPageFieldArray();
			this.pivotTableDefinition.location.colPageCount = ct_PageFields.count;
		}

		// Token: 0x06000724 RID: 1828 RVA: 0x0001AC98 File Offset: 0x00018E98
		protected internal void CreateSourceReferences(AreaReference source, CellReference position, ISheet sourceSheet)
		{
			AreaReference areaReference = new AreaReference(position, new CellReference(position.Row + 1, (int)(position.Col + 1)));
			CT_Location ct_Location;
			if (this.pivotTableDefinition.location == null)
			{
				ct_Location = this.pivotTableDefinition.AddNewLocation();
				ct_Location.firstDataCol = 1U;
				ct_Location.firstDataRow = 1U;
				ct_Location.firstHeaderRow = 1U;
			}
			else
			{
				ct_Location = this.pivotTableDefinition.location;
			}
			ct_Location.@ref = areaReference.FormatAsString();
			this.pivotTableDefinition.location = ct_Location;
			CT_PivotCacheDefinition ctpivotCacheDefInition = this.GetPivotCacheDefinition().GetCTPivotCacheDefInition();
			CT_CacheSource ct_CacheSource = ctpivotCacheDefInition.AddNewCacheSource();
			ct_CacheSource.type = ST_SourceType.worksheet;
			CT_WorksheetSource ct_WorksheetSource = ct_CacheSource.AddNewWorksheetSource();
			ct_WorksheetSource.sheet = sourceSheet.SheetName;
			this.SetDataSheet(sourceSheet);
			string[] cellRefParts = source.FirstCell.CellRefParts;
			string[] cellRefParts2 = source.LastCell.CellRefParts;
			ct_WorksheetSource.@ref = string.Concat(new object[]
			{
				cellRefParts[2],
				cellRefParts[1],
				':',
				cellRefParts2[2],
				cellRefParts2[1]
			});
		}

		// Token: 0x06000725 RID: 1829 RVA: 0x0001ADA8 File Offset: 0x00018FA8
		protected internal void CreateDefaultDataColumns()
		{
			CT_PivotFields ct_PivotFields;
			if (this.pivotTableDefinition.pivotFields != null)
			{
				ct_PivotFields = this.pivotTableDefinition.pivotFields;
			}
			else
			{
				ct_PivotFields = this.pivotTableDefinition.AddNewPivotFields();
			}
			AreaReference pivotArea = this.GetPivotArea();
			int col = (int)pivotArea.FirstCell.Col;
			int col2 = (int)pivotArea.LastCell.Col;
			for (int i = 0; i <= col2 - col; i++)
			{
				CT_PivotField ct_PivotField = ct_PivotFields.AddNewPivotField();
				ct_PivotField.dataField = false;
				ct_PivotField.showAll = false;
			}
			ct_PivotFields.count = ct_PivotFields.SizeOfPivotFieldArray();
		}

		// Token: 0x04000184 RID: 388
		protected internal static short CREATED_VERSION = 3;

		// Token: 0x04000185 RID: 389
		protected internal static short MIN_REFRESHABLE_VERSION = 3;

		// Token: 0x04000186 RID: 390
		protected internal static short UPDATED_VERSION = 3;

		// Token: 0x04000187 RID: 391
		private CT_PivotTableDefinition pivotTableDefinition;

		// Token: 0x04000188 RID: 392
		private XSSFPivotCacheDefinition pivotCacheDefinition;

		// Token: 0x04000189 RID: 393
		private XSSFPivotCache pivotCache;

		// Token: 0x0400018A RID: 394
		private XSSFPivotCacheRecords pivotCacheRecords;

		// Token: 0x0400018B RID: 395
		private ISheet parentSheet;

		// Token: 0x0400018C RID: 396
		private ISheet dataSheet;
	}
}
