using System;
using System.Collections.Generic;
using NPOI.OpenXmlFormats.Spreadsheet;
using NPOI.XSSF.Model;
using NPOI.XSSF.UserModel.Helpers;

namespace NPOI.XSSF.UserModel
{
	// Token: 0x0200006A RID: 106
	public class XSSFMap
	{
		// Token: 0x06000691 RID: 1681 RVA: 0x0001919F File Offset: 0x0001739F
		public XSSFMap(CT_Map ctMap, MapInfo mapInfo)
		{
			this.ctMap = ctMap;
			this.mapInfo = mapInfo;
		}

		// Token: 0x06000692 RID: 1682 RVA: 0x000191B5 File Offset: 0x000173B5
		public CT_Map GetCTMap()
		{
			return this.ctMap;
		}

		// Token: 0x06000693 RID: 1683 RVA: 0x000191C0 File Offset: 0x000173C0
		public CT_Schema GetCTSchema()
		{
			string schemaID = this.ctMap.SchemaID;
			return this.mapInfo.GetCTSchemaById(schemaID);
		}

		// Token: 0x06000694 RID: 1684 RVA: 0x000191E8 File Offset: 0x000173E8
		public string GetSchema()
		{
			CT_Schema ctschema = this.GetCTSchema();
			return ctschema.InnerXml;
		}

		// Token: 0x06000695 RID: 1685 RVA: 0x00019204 File Offset: 0x00017404
		public List<XSSFSingleXmlCell> GetRelatedSingleXMLCell()
		{
			List<XSSFSingleXmlCell> list = new List<XSSFSingleXmlCell>();
			int numberOfSheets = this.mapInfo.Workbook.NumberOfSheets;
			for (int i = 0; i < numberOfSheets; i++)
			{
				XSSFSheet xssfsheet = (XSSFSheet)this.mapInfo.Workbook.GetSheetAt(i);
				foreach (POIXMLDocumentPart poixmldocumentPart in xssfsheet.GetRelations())
				{
					if (poixmldocumentPart is SingleXmlCells)
					{
						SingleXmlCells singleXmlCells = (SingleXmlCells)poixmldocumentPart;
						foreach (XSSFSingleXmlCell xssfsingleXmlCell in singleXmlCells.GetAllSimpleXmlCell())
						{
							if (xssfsingleXmlCell.GetMapId() == (long)((ulong)this.ctMap.ID))
							{
								list.Add(xssfsingleXmlCell);
							}
						}
					}
				}
			}
			return list;
		}

		// Token: 0x06000696 RID: 1686 RVA: 0x00019300 File Offset: 0x00017500
		public List<XSSFTable> GetRelatedTables()
		{
			List<XSSFTable> list = new List<XSSFTable>();
			int numberOfSheets = this.mapInfo.Workbook.NumberOfSheets;
			for (int i = 0; i < numberOfSheets; i++)
			{
				XSSFSheet xssfsheet = (XSSFSheet)this.mapInfo.Workbook.GetSheetAt(i);
				foreach (POIXMLDocumentPart poixmldocumentPart in xssfsheet.GetRelations())
				{
					if (poixmldocumentPart.GetPackageRelationship().RelationshipType.Equals(XSSFRelation.TABLE.Relation))
					{
						XSSFTable xssftable = (XSSFTable)poixmldocumentPart;
						if (xssftable.MapsTo((long)((ulong)this.ctMap.ID)))
						{
							list.Add(xssftable);
						}
					}
				}
			}
			return list;
		}

		// Token: 0x0400016C RID: 364
		private CT_Map ctMap;

		// Token: 0x0400016D RID: 365
		private MapInfo mapInfo;
	}
}
