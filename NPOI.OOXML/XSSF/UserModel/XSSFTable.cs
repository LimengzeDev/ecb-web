using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Xml;
using NPOI.OpenXml4Net.OPC;
using NPOI.OpenXmlFormats.Spreadsheet;
using NPOI.SS.Util;
using NPOI.Util;
using NPOI.XSSF.UserModel.Helpers;

namespace NPOI.XSSF.UserModel
{
	// Token: 0x0200007D RID: 125
	public class XSSFTable : POIXMLDocumentPart
	{
		// Token: 0x060007E3 RID: 2019 RVA: 0x0001E860 File Offset: 0x0001CA60
		public XSSFTable()
		{
			this.ctTable = new CT_Table();
		}

		// Token: 0x060007E4 RID: 2020 RVA: 0x0001E874 File Offset: 0x0001CA74
		internal XSSFTable(PackagePart part, PackageRelationship rel) : base(part, rel)
		{
			XmlDocument xmlDoc = POIXMLDocumentPart.ConvertStreamToXml(part.GetInputStream());
			this.ReadFrom(xmlDoc);
		}

		// Token: 0x060007E5 RID: 2021 RVA: 0x0001E89C File Offset: 0x0001CA9C
		public void ReadFrom(XmlDocument xmlDoc)
		{
			try
			{
				TableDocument tableDocument = TableDocument.Parse(xmlDoc, POIXMLDocumentPart.NamespaceManager);
				this.ctTable = tableDocument.GetTable();
			}
			catch (XmlException ex)
			{
				throw new IOException(ex.Message);
			}
		}

		// Token: 0x060007E6 RID: 2022 RVA: 0x0001E8E0 File Offset: 0x0001CAE0
		public XSSFSheet GetXSSFSheet()
		{
			return (XSSFSheet)base.GetParent();
		}

		// Token: 0x060007E7 RID: 2023 RVA: 0x0001E8F0 File Offset: 0x0001CAF0
		public void WriteTo(Stream out1)
		{
			this.UpdateHeaders();
			TableDocument tableDocument = new TableDocument();
			tableDocument.SetTable(this.ctTable);
			tableDocument.Save(out1);
		}

		// Token: 0x060007E8 RID: 2024 RVA: 0x0001E91C File Offset: 0x0001CB1C
		protected internal override void Commit()
		{
			PackagePart packagePart = base.GetPackagePart();
			Stream outputStream = packagePart.GetOutputStream();
			this.WriteTo(outputStream);
			outputStream.Close();
		}

		// Token: 0x060007E9 RID: 2025 RVA: 0x0001E944 File Offset: 0x0001CB44
		public CT_Table GetCTTable()
		{
			return this.ctTable;
		}

		// Token: 0x060007EA RID: 2026 RVA: 0x0001E94C File Offset: 0x0001CB4C
		public bool MapsTo(long id)
		{
			bool result = false;
			List<XSSFXmlColumnPr> xmlColumnPrs = this.GetXmlColumnPrs();
			foreach (XSSFXmlColumnPr xssfxmlColumnPr in xmlColumnPrs)
			{
				if (xssfxmlColumnPr.GetMapId() == id)
				{
					result = true;
					break;
				}
			}
			return result;
		}

		// Token: 0x060007EB RID: 2027 RVA: 0x0001E9AC File Offset: 0x0001CBAC
		public string GetCommonXpath()
		{
			if (this.commonXPath == null)
			{
				Array array = null;
				foreach (CT_TableColumn ct_TableColumn in this.ctTable.tableColumns.tableColumn)
				{
					if (ct_TableColumn.xmlColumnPr != null)
					{
						string xpath = ct_TableColumn.xmlColumnPr.xpath;
						string[] array2 = xpath.Split(new char[]
						{
							'/'
						});
						if (array == null)
						{
							array = array2;
						}
						else
						{
							int num = (array.Length > array2.Length) ? array2.Length : array.Length;
							for (int i = 0; i < num; i++)
							{
								if (!array.GetValue(i).Equals(array2[i]))
								{
									ArrayList range = Arrays.AsList(array).GetRange(0, i);
									array = range.ToArray(typeof(string));
									break;
								}
							}
						}
					}
				}
				this.commonXPath = "";
				for (int j = 1; j < array.Length; j++)
				{
					this.commonXPath = this.commonXPath + "/" + array.GetValue(j);
				}
			}
			return this.commonXPath;
		}

		// Token: 0x060007EC RID: 2028 RVA: 0x0001EAF0 File Offset: 0x0001CCF0
		public List<XSSFXmlColumnPr> GetXmlColumnPrs()
		{
			if (this.xmlColumnPr == null)
			{
				this.xmlColumnPr = new List<XSSFXmlColumnPr>();
				foreach (CT_TableColumn ct_TableColumn in this.ctTable.tableColumns.tableColumn)
				{
					if (ct_TableColumn.xmlColumnPr != null)
					{
						XSSFXmlColumnPr item = new XSSFXmlColumnPr(this, ct_TableColumn, ct_TableColumn.xmlColumnPr);
						this.xmlColumnPr.Add(item);
					}
				}
			}
			return this.xmlColumnPr;
		}

		// Token: 0x170001E9 RID: 489
		// (get) Token: 0x060007ED RID: 2029 RVA: 0x0001EB84 File Offset: 0x0001CD84
		// (set) Token: 0x060007EE RID: 2030 RVA: 0x0001EB91 File Offset: 0x0001CD91
		public string Name
		{
			get
			{
				return this.ctTable.name;
			}
			set
			{
				this.ctTable.name = value;
			}
		}

		// Token: 0x170001EA RID: 490
		// (get) Token: 0x060007EF RID: 2031 RVA: 0x0001EB9F File Offset: 0x0001CD9F
		// (set) Token: 0x060007F0 RID: 2032 RVA: 0x0001EBAC File Offset: 0x0001CDAC
		public string DisplayName
		{
			get
			{
				return this.ctTable.displayName;
			}
			set
			{
				this.ctTable.displayName = value;
			}
		}

		// Token: 0x170001EB RID: 491
		// (get) Token: 0x060007F1 RID: 2033 RVA: 0x0001EBBA File Offset: 0x0001CDBA
		public long NumberOfMappedColumns
		{
			get
			{
				return (long)((ulong)this.ctTable.tableColumns.count);
			}
		}

		// Token: 0x060007F2 RID: 2034 RVA: 0x0001EBD0 File Offset: 0x0001CDD0
		public CellReference GetStartCellReference()
		{
			if (this.startCellReference == null)
			{
				string @ref = this.ctTable.@ref;
				if (@ref != null)
				{
					string[] array = @ref.Split(":".ToCharArray());
					string cellRef = array[0];
					this.startCellReference = new CellReference(cellRef);
				}
			}
			return this.startCellReference;
		}

		// Token: 0x060007F3 RID: 2035 RVA: 0x0001EC1C File Offset: 0x0001CE1C
		public CellReference GetEndCellReference()
		{
			if (this.endCellReference == null)
			{
				string @ref = this.ctTable.@ref;
				string[] array = @ref.Split(new char[]
				{
					':'
				});
				string cellRef = array[1];
				this.endCellReference = new CellReference(cellRef);
			}
			return this.endCellReference;
		}

		// Token: 0x170001EC RID: 492
		// (get) Token: 0x060007F4 RID: 2036 RVA: 0x0001EC68 File Offset: 0x0001CE68
		public int RowCount
		{
			get
			{
				CellReference cellReference = this.GetStartCellReference();
				CellReference cellReference2 = this.GetEndCellReference();
				int result = -1;
				if (cellReference != null && cellReference2 != null)
				{
					result = cellReference2.Row - cellReference.Row;
				}
				return result;
			}
		}

		// Token: 0x060007F5 RID: 2037 RVA: 0x0001EC9C File Offset: 0x0001CE9C
		public void UpdateHeaders()
		{
			XSSFSheet xssfsheet = (XSSFSheet)base.GetParent();
			CellReference cellReference = this.GetStartCellReference();
			if (cellReference == null)
			{
				return;
			}
			int row = cellReference.Row;
			int col = (int)cellReference.Col;
			XSSFRow xssfrow = xssfsheet.GetRow(row) as XSSFRow;
			if (xssfrow != null && xssfrow.GetCTRow() != null)
			{
				int num = col;
				foreach (CT_TableColumn ct_TableColumn in this.GetCTTable().tableColumns.tableColumn)
				{
					XSSFCell xssfcell = xssfrow.GetCell(num) as XSSFCell;
					if (xssfcell != null)
					{
						ct_TableColumn.name = xssfcell.StringCellValue;
					}
					num++;
				}
			}
		}

		// Token: 0x040001CB RID: 459
		private CT_Table ctTable;

		// Token: 0x040001CC RID: 460
		private List<XSSFXmlColumnPr> xmlColumnPr;

		// Token: 0x040001CD RID: 461
		private CellReference startCellReference;

		// Token: 0x040001CE RID: 462
		private CellReference endCellReference;

		// Token: 0x040001CF RID: 463
		private string commonXPath;
	}
}
