using System;
using System.Collections.Generic;
using System.IO;
using System.Xml;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Spreadsheet
{
	// Token: 0x020004B3 RID: 1203
	public class MapInfoDocument
	{
		// Token: 0x06002ECD RID: 11981 RVA: 0x00078C3F File Offset: 0x00076E3F
		public MapInfoDocument()
		{
		}

		// Token: 0x06002ECE RID: 11982 RVA: 0x00078C47 File Offset: 0x00076E47
		public MapInfoDocument(CT_MapInfo map)
		{
			this.map = map;
		}

		// Token: 0x06002ECF RID: 11983 RVA: 0x00078C56 File Offset: 0x00076E56
		public CT_MapInfo GetMapInfo()
		{
			return this.map;
		}

		// Token: 0x06002ED0 RID: 11984 RVA: 0x00078C5E File Offset: 0x00076E5E
		public void SetMapInfo(CT_MapInfo map)
		{
			this.map = map;
		}

		// Token: 0x06002ED1 RID: 11985 RVA: 0x00078C67 File Offset: 0x00076E67
		public void SetComments(CT_MapInfo map)
		{
			this.map = map;
		}

		// Token: 0x06002ED2 RID: 11986 RVA: 0x00078C70 File Offset: 0x00076E70
		public void Save(Stream stream)
		{
			using (StreamWriter streamWriter = new StreamWriter(stream))
			{
				streamWriter.Write("<MapInfo xmlns=\"http://schemas.openxmlformats.org/spreadsheetml/2006/main\" SelectionNamespaces=\"xmlns:ns1='http://schemas.openxmlformats.org/spreadsheetml/2006/main'\">");
				if (this.map.Schema != null)
				{
					foreach (CT_Schema ct_Schema in this.map.Schema)
					{
						streamWriter.Write(string.Format("<Schema ID=\"{0}\"", ct_Schema.ID));
						if (ct_Schema.Namespace != null)
						{
							streamWriter.Write(string.Format(" Namespace=\"{0}\"", ct_Schema.Namespace));
						}
						if (ct_Schema.SchemaRef != null)
						{
							streamWriter.Write(string.Format(" SchemaRef=\"{0}\"", ct_Schema.SchemaRef));
						}
						streamWriter.Write(">");
						streamWriter.Write(ct_Schema.InnerXml);
						streamWriter.Write("</Schema>");
					}
				}
				if (this.map.Map != null)
				{
					foreach (CT_Map ct_Map in this.map.Map)
					{
						streamWriter.Write(string.Format("<Map ID=\"{0}\"", ct_Map.ID));
						if (ct_Map.SchemaID != null)
						{
							streamWriter.Write(string.Format(" SchemaID=\"{0}\"", ct_Map.SchemaID));
						}
						if (ct_Map.RootElement != null)
						{
							streamWriter.Write(string.Format(" RootElement=\"{0}\"", ct_Map.RootElement));
						}
						if (ct_Map.Name != null)
						{
							streamWriter.Write(string.Format(" Name=\"{0}\"", ct_Map.Name));
						}
						if (ct_Map.PreserveFormat)
						{
							streamWriter.Write(" PreserveFormat=\"true\"");
						}
						if (ct_Map.PreserveSortAFLayout)
						{
							streamWriter.Write(" PreserveSortAFLayout=\"true\"");
						}
						if (ct_Map.ShowImportExportValidationErrors)
						{
							streamWriter.Write(" ShowImportExportValidationErrors=\"true\"");
						}
						if (ct_Map.Append)
						{
							streamWriter.Write(" Append=\"true\"");
						}
						if (ct_Map.AutoFit)
						{
							streamWriter.Write(" AutoFit=\"true\"");
						}
						streamWriter.Write(" />");
					}
				}
				streamWriter.Write("</MapInfo");
			}
		}

		// Token: 0x06002ED3 RID: 11987 RVA: 0x00078ED8 File Offset: 0x000770D8
		public static MapInfoDocument Parse(XmlDocument xmldoc, XmlNamespaceManager NameSpaceManager)
		{
			MapInfoDocument mapInfoDocument = new MapInfoDocument();
			mapInfoDocument.map = new CT_MapInfo();
			mapInfoDocument.map.Map = new List<CT_Map>();
			foreach (object obj in xmldoc.SelectNodes("d:MapInfo/d:Map", NameSpaceManager))
			{
				XmlElement xmlElement = (XmlElement)obj;
				CT_Map ct_Map = new CT_Map();
				ct_Map.ID = XmlHelper.ReadUInt(xmlElement.GetAttributeNode("ID"));
				ct_Map.Name = XmlHelper.ReadString(xmlElement.GetAttributeNode("Name"));
				ct_Map.RootElement = XmlHelper.ReadString(xmlElement.GetAttributeNode("RootElement"));
				ct_Map.SchemaID = XmlHelper.ReadString(xmlElement.GetAttributeNode("SchemaID"));
				ct_Map.ShowImportExportValidationErrors = XmlHelper.ReadBool(xmlElement.GetAttributeNode("ShowImportExportValidationErrors"));
				ct_Map.PreserveFormat = XmlHelper.ReadBool(xmlElement.GetAttributeNode("PreserveFormat"));
				ct_Map.PreserveSortAFLayout = XmlHelper.ReadBool(xmlElement.GetAttributeNode("PreserveSortAFLayout"));
				ct_Map.Append = XmlHelper.ReadBool(xmlElement.GetAttributeNode("Append"));
				ct_Map.AutoFit = XmlHelper.ReadBool(xmlElement.GetAttributeNode("AutoFit"));
				mapInfoDocument.map.Map.Add(ct_Map);
			}
			mapInfoDocument.map.Schema = new List<CT_Schema>();
			foreach (object obj2 in xmldoc.SelectNodes("d:MapInfo/d:Schema", NameSpaceManager))
			{
				XmlNode xmlNode = (XmlNode)obj2;
				CT_Schema ct_Schema = new CT_Schema();
				ct_Schema.ID = xmlNode.Attributes["ID"].Value;
				if (xmlNode.Attributes["Namespace"] != null)
				{
					ct_Schema.Namespace = xmlNode.Attributes["Namespace"].Value;
				}
				if (xmlNode.Attributes["SchemaRef"] != null)
				{
					ct_Schema.SchemaRef = xmlNode.Attributes["SchemaRef"].Value;
				}
				ct_Schema.InnerXml = xmlNode.InnerXml;
				mapInfoDocument.map.Schema.Add(ct_Schema);
			}
			return mapInfoDocument;
		}

		// Token: 0x04001E26 RID: 7718
		private CT_MapInfo map;
	}
}
