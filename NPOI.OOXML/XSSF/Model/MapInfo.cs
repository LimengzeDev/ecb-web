using System;
using System.Collections.Generic;
using System.IO;
using System.Xml;
using NPOI.OpenXml4Net.OPC;
using NPOI.OpenXmlFormats.Spreadsheet;
using NPOI.XSSF.UserModel;

namespace NPOI.XSSF.Model
{
	// Token: 0x0200001B RID: 27
	public class MapInfo : POIXMLDocumentPart
	{
		// Token: 0x06000131 RID: 305 RVA: 0x00007E13 File Offset: 0x00006013
		public MapInfo()
		{
			this.mapInfo = new CT_MapInfo();
		}

		// Token: 0x06000132 RID: 306 RVA: 0x00007E26 File Offset: 0x00006026
		internal MapInfo(PackagePart part, PackageRelationship rel) : base(part, rel)
		{
			this.xml = POIXMLDocumentPart.ConvertStreamToXml(part.GetInputStream());
			this.ReadFrom(this.xml);
		}

		// Token: 0x06000133 RID: 307 RVA: 0x00007E50 File Offset: 0x00006050
		public void ReadFrom(XmlDocument xmldoc)
		{
			try
			{
				MapInfoDocument mapInfoDocument = MapInfoDocument.Parse(xmldoc, POIXMLDocumentPart.NamespaceManager);
				this.mapInfo = mapInfoDocument.GetMapInfo();
				this.maps = new Dictionary<int, XSSFMap>();
				foreach (CT_Map ct_Map in this.mapInfo.Map)
				{
					this.maps[(int)ct_Map.ID] = new XSSFMap(ct_Map, this);
				}
			}
			catch (XmlException ex)
			{
				throw new IOException(ex.Message);
			}
		}

		// Token: 0x17000049 RID: 73
		// (get) Token: 0x06000134 RID: 308 RVA: 0x00007EF8 File Offset: 0x000060F8
		public XSSFWorkbook Workbook
		{
			get
			{
				return (XSSFWorkbook)base.GetParent();
			}
		}

		// Token: 0x06000135 RID: 309 RVA: 0x00007F05 File Offset: 0x00006105
		public CT_MapInfo GetCTMapInfo()
		{
			return this.mapInfo;
		}

		// Token: 0x06000136 RID: 310 RVA: 0x00007F10 File Offset: 0x00006110
		public CT_Schema GetCTSchemaById(string schemaId)
		{
			CT_Schema result = null;
			foreach (CT_Schema ct_Schema in this.mapInfo.Schema)
			{
				if (ct_Schema.ID.Equals(schemaId))
				{
					result = ct_Schema;
					break;
				}
			}
			return result;
		}

		// Token: 0x06000137 RID: 311 RVA: 0x00007F78 File Offset: 0x00006178
		public XSSFMap GetXSSFMapById(int id)
		{
			return this.maps[id];
		}

		// Token: 0x06000138 RID: 312 RVA: 0x00007F88 File Offset: 0x00006188
		public XSSFMap GetXSSFMapByName(string name)
		{
			XSSFMap result = null;
			foreach (XSSFMap xssfmap in this.maps.Values)
			{
				if (xssfmap.GetCTMap().Name != null && xssfmap.GetCTMap().Name.Equals(name))
				{
					result = xssfmap;
				}
			}
			return result;
		}

		// Token: 0x06000139 RID: 313 RVA: 0x00008000 File Offset: 0x00006200
		public List<XSSFMap> GetAllXSSFMaps()
		{
			List<XSSFMap> list = new List<XSSFMap>();
			foreach (XSSFMap item in this.maps.Values)
			{
				list.Add(item);
			}
			return list;
		}

		// Token: 0x0600013A RID: 314 RVA: 0x00008060 File Offset: 0x00006260
		protected void WriteTo(Stream out1)
		{
			this.xml.Save(out1);
		}

		// Token: 0x0600013B RID: 315 RVA: 0x00008070 File Offset: 0x00006270
		protected internal override void Commit()
		{
			PackagePart packagePart = base.GetPackagePart();
			Stream outputStream = packagePart.GetOutputStream();
			this.WriteTo(outputStream);
			outputStream.Close();
		}

		// Token: 0x0400007B RID: 123
		private CT_MapInfo mapInfo;

		// Token: 0x0400007C RID: 124
		private Dictionary<int, XSSFMap> maps;

		// Token: 0x0400007D RID: 125
		private XmlDocument xml;
	}
}
