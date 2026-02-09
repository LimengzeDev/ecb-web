using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;
using System.Xml;
using NPOI.OpenXmlFormats.Spreadsheet;
using NPOI.SS.UserModel;
using NPOI.XSSF.UserModel;
using NPOI.XSSF.UserModel.Helpers;

namespace NPOI.XSSF.Extractor
{
	// Token: 0x02000016 RID: 22
	public class XSSFExportToXml : IComparer<string>
	{
		// Token: 0x060000F1 RID: 241 RVA: 0x00006D1A File Offset: 0x00004F1A
		public XSSFExportToXml(XSSFMap map)
		{
			this.map = map;
		}

		// Token: 0x060000F2 RID: 242 RVA: 0x00006D29 File Offset: 0x00004F29
		public void ExportToXML(Stream os, bool validate)
		{
			this.ExportToXML(os, "UTF-8", validate);
		}

		// Token: 0x060000F3 RID: 243 RVA: 0x00006D38 File Offset: 0x00004F38
		private XmlDocument GetEmptyDocument()
		{
			return new XmlDocument();
		}

		// Token: 0x060000F4 RID: 244 RVA: 0x00006D40 File Offset: 0x00004F40
		public void ExportToXML(Stream os, string encoding, bool validate)
		{
			List<XSSFSingleXmlCell> relatedSingleXMLCell = this.map.GetRelatedSingleXMLCell();
			List<XSSFTable> relatedTables = this.map.GetRelatedTables();
			string rootElement = this.map.GetCTMap().RootElement;
			XmlDocument emptyDocument = this.GetEmptyDocument();
			XmlElement newChild;
			if (this.IsNamespaceDeclared())
			{
				newChild = emptyDocument.CreateElement(rootElement, this.GetNamespace());
			}
			else
			{
				newChild = emptyDocument.CreateElement(rootElement);
			}
			emptyDocument.AppendChild(newChild);
			List<string> list = new List<string>();
			Dictionary<string, XSSFSingleXmlCell> dictionary = new Dictionary<string, XSSFSingleXmlCell>();
			Dictionary<string, XSSFTable> dictionary2 = new Dictionary<string, XSSFTable>();
			foreach (XSSFSingleXmlCell xssfsingleXmlCell in relatedSingleXMLCell)
			{
				list.Add(xssfsingleXmlCell.GetXpath());
				dictionary[xssfsingleXmlCell.GetXpath()] = xssfsingleXmlCell;
			}
			foreach (XSSFTable xssftable in relatedTables)
			{
				string commonXpath = xssftable.GetCommonXpath();
				list.Add(commonXpath);
				dictionary2[commonXpath] = xssftable;
			}
			list.Sort();
			foreach (string text in list)
			{
				XSSFSingleXmlCell xssfsingleXmlCell2;
				if (dictionary.ContainsKey(text))
				{
					xssfsingleXmlCell2 = dictionary[text];
				}
				else
				{
					xssfsingleXmlCell2 = null;
				}
				XSSFTable xssftable2;
				if (dictionary2.ContainsKey(text))
				{
					xssftable2 = dictionary2[text];
				}
				else
				{
					xssftable2 = null;
				}
				if (!Regex.IsMatch(text, ".*\\[.*"))
				{
					if (xssfsingleXmlCell2 != null)
					{
						XSSFCell xssfcell = (XSSFCell)xssfsingleXmlCell2.GetReferencedCell();
						if (xssfcell != null)
						{
							XmlNode nodeByXPath = this.GetNodeByXPath(text, emptyDocument.FirstChild, emptyDocument, false);
							ST_XmlDataType xmlDataType = xssfsingleXmlCell2.GetXmlDataType();
							this.mapCellOnNode(xssfcell, nodeByXPath, xmlDataType);
						}
					}
					if (xssftable2 != null)
					{
						List<XSSFXmlColumnPr> xmlColumnPrs = xssftable2.GetXmlColumnPrs();
						XSSFSheet xssfsheet = xssftable2.GetXSSFSheet();
						int num = xssftable2.GetStartCellReference().Row;
						num++;
						int row = xssftable2.GetEndCellReference().Row;
						for (int i = num; i <= row; i++)
						{
							XSSFRow xssfrow = (XSSFRow)xssfsheet.GetRow(i);
							XmlNode nodeByXPath2 = this.GetNodeByXPath(xssftable2.GetCommonXpath(), emptyDocument.FirstChild, emptyDocument, true);
							short col = xssftable2.GetStartCellReference().Col;
							for (int j = (int)col; j <= (int)xssftable2.GetEndCellReference().Col; j++)
							{
								XSSFCell xssfcell2 = (XSSFCell)xssfrow.GetCell(j);
								if (xssfcell2 != null)
								{
									XSSFXmlColumnPr xssfxmlColumnPr = xmlColumnPrs[j - (int)col];
									string localXPath = xssfxmlColumnPr.GetLocalXPath();
									XmlNode nodeByXPath3 = this.GetNodeByXPath(localXPath, nodeByXPath2, emptyDocument, false);
									ST_XmlDataType xmlDataType2 = xssfxmlColumnPr.GetXmlDataType();
									this.mapCellOnNode(xssfcell2, nodeByXPath3, xmlDataType2);
								}
							}
						}
					}
				}
			}
			bool flag = true;
			if (validate)
			{
				flag = this.IsValid(emptyDocument);
			}
			if (flag)
			{
				using (XmlWriter xmlWriter = XmlWriter.Create(os, new XmlWriterSettings
				{
					Indent = true,
					Encoding = Encoding.GetEncoding(encoding)
				}))
				{
					emptyDocument.WriteTo(xmlWriter);
				}
			}
		}

		// Token: 0x060000F5 RID: 245 RVA: 0x000070B8 File Offset: 0x000052B8
		private bool IsValid(XmlDocument xml)
		{
			return true;
		}

		// Token: 0x060000F6 RID: 246 RVA: 0x000070BC File Offset: 0x000052BC
		private void mapCellOnNode(XSSFCell cell, XmlNode node, ST_XmlDataType outputDataType)
		{
			string text = "";
			switch (cell.CellType)
			{
			case CellType.NUMERIC:
				text += cell.GetRawValue();
				break;
			case CellType.STRING:
				text = cell.StringCellValue;
				break;
			case CellType.FORMULA:
				text = cell.StringCellValue;
				break;
			case CellType.BOOLEAN:
				text += cell.BooleanCellValue;
				break;
			case CellType.ERROR:
				text = cell.ErrorCellString;
				break;
			}
			if (node is XmlElement)
			{
				XmlElement xmlElement = (XmlElement)node;
				xmlElement.InnerText = text;
				return;
			}
			node.Value = text;
		}

		// Token: 0x060000F7 RID: 247 RVA: 0x00007150 File Offset: 0x00005350
		private string RemoveNamespace(string elementName)
		{
			if (!Regex.IsMatch(elementName, ".*:.*"))
			{
				return elementName;
			}
			return elementName.Split(new char[]
			{
				':'
			})[1];
		}

		// Token: 0x060000F8 RID: 248 RVA: 0x00007184 File Offset: 0x00005384
		private XmlNode GetNodeByXPath(string xpath, XmlNode rootNode, XmlDocument doc, bool CreateMultipleInstances)
		{
			string[] array = xpath.Split(new char[]
			{
				'/'
			});
			XmlNode xmlNode = rootNode;
			for (int i = 2; i < array.Length; i++)
			{
				string text = this.RemoveNamespace(array[i]);
				if (!text.StartsWith("@"))
				{
					XmlNodeList childNodes = xmlNode.ChildNodes;
					XmlNode xmlNode2 = null;
					if (!CreateMultipleInstances || i != array.Length - 1)
					{
						xmlNode2 = this.selectNode(text, childNodes);
					}
					if (xmlNode2 == null)
					{
						xmlNode2 = this.CreateElement(doc, xmlNode, text);
					}
					xmlNode = xmlNode2;
				}
				else
				{
					XmlNode xmlNode3 = this.CreateAttribute(doc, xmlNode, text);
					xmlNode = xmlNode3;
				}
			}
			return xmlNode;
		}

		// Token: 0x060000F9 RID: 249 RVA: 0x00007214 File Offset: 0x00005414
		private XmlNode CreateAttribute(XmlDocument doc, XmlNode currentNode, string axisName)
		{
			string name = axisName.Substring(1);
			XmlAttributeCollection attributes = currentNode.Attributes;
			XmlNode xmlNode = attributes.GetNamedItem(name);
			if (xmlNode == null)
			{
				xmlNode = doc.CreateAttribute(name);
				attributes.SetNamedItem(xmlNode);
			}
			return xmlNode;
		}

		// Token: 0x060000FA RID: 250 RVA: 0x0000724C File Offset: 0x0000544C
		private XmlNode CreateElement(XmlDocument doc, XmlNode currentNode, string axisName)
		{
			XmlNode xmlNode;
			if (this.IsNamespaceDeclared())
			{
				xmlNode = doc.CreateElement(axisName, this.GetNamespace());
			}
			else
			{
				xmlNode = doc.CreateElement(axisName);
			}
			currentNode.AppendChild(xmlNode);
			return xmlNode;
		}

		// Token: 0x060000FB RID: 251 RVA: 0x00007284 File Offset: 0x00005484
		private XmlNode selectNode(string axisName, XmlNodeList list)
		{
			XmlNode result = null;
			for (int i = 0; i < list.Count; i++)
			{
				XmlNode xmlNode = list[i];
				if (xmlNode.Name.Equals(axisName))
				{
					result = xmlNode;
					break;
				}
			}
			return result;
		}

		// Token: 0x060000FC RID: 252 RVA: 0x000072C0 File Offset: 0x000054C0
		private bool IsNamespaceDeclared()
		{
			string @namespace = this.GetNamespace();
			return @namespace != null && !@namespace.Equals("");
		}

		// Token: 0x060000FD RID: 253 RVA: 0x000072E7 File Offset: 0x000054E7
		private string GetNamespace()
		{
			return this.map.GetCTSchema().Namespace;
		}

		// Token: 0x060000FE RID: 254 RVA: 0x000072FC File Offset: 0x000054FC
		public int Compare(string leftXpath, string rightXpath)
		{
			int result = 0;
			string schema = this.map.GetSchema();
			XmlDocument xmlDocument = new XmlDocument();
			xmlDocument.LoadXml(schema);
			string[] array = leftXpath.Split(new char[]
			{
				'/'
			});
			string[] array2 = rightXpath.Split(new char[]
			{
				'/'
			});
			int num = (array.Length < array2.Length) ? array.Length : array2.Length;
			XmlNode xmlNode = xmlDocument.DocumentElement;
			for (int i = 1; i < num; i++)
			{
				string text = array[i];
				string text2 = array2[i];
				if (text.Equals(text2))
				{
					XmlNode complexTypeForElement = this.GetComplexTypeForElement(text, xmlDocument.DocumentElement, xmlNode);
					xmlNode = complexTypeForElement;
				}
				else
				{
					int num2 = this.IndexOfElementInComplexType(text, xmlNode);
					int num3 = this.IndexOfElementInComplexType(text2, xmlNode);
					if (num2 != -1 && num3 != -1)
					{
						if (num2 < num3)
						{
							result = -1;
						}
						if (num2 > num3)
						{
							result = 1;
						}
					}
				}
			}
			return result;
		}

		// Token: 0x060000FF RID: 255 RVA: 0x000073E4 File Offset: 0x000055E4
		private int IndexOfElementInComplexType(string elementName, XmlNode complexType)
		{
			XmlNodeList childNodes = complexType.ChildNodes;
			int result = -1;
			for (int i = 0; i < childNodes.Count; i++)
			{
				XmlNode xmlNode = childNodes[i];
				if (xmlNode is XmlElement && xmlNode.LocalName.Equals("element"))
				{
					XmlNode namedItem = xmlNode.Attributes.GetNamedItem("name");
					if (namedItem.Value.Equals(this.RemoveNamespace(elementName)))
					{
						result = i;
						break;
					}
				}
			}
			return result;
		}

		// Token: 0x06000100 RID: 256 RVA: 0x0000745C File Offset: 0x0000565C
		private XmlNode GetComplexTypeForElement(string elementName, XmlNode xmlSchema, XmlNode localComplexTypeRootNode)
		{
			XmlNode xmlNode = null;
			string value = this.RemoveNamespace(elementName);
			XmlNodeList childNodes = localComplexTypeRootNode.ChildNodes;
			string value2 = "";
			for (int i = 0; i < childNodes.Count; i++)
			{
				XmlNode xmlNode2 = childNodes[i];
				if (xmlNode2 is XmlElement && xmlNode2.LocalName.Equals("element"))
				{
					XmlNode namedItem = xmlNode2.Attributes.GetNamedItem("name");
					if (namedItem.Value.Equals(value))
					{
						XmlNode namedItem2 = xmlNode2.Attributes.GetNamedItem("type");
						if (namedItem2 != null)
						{
							value2 = namedItem2.Value;
							break;
						}
					}
				}
			}
			if (!"".Equals(value2))
			{
				XmlNodeList childNodes2 = xmlSchema.ChildNodes;
				for (int j = 0; j < childNodes2.Count; j++)
				{
					XmlNode xmlNode3 = childNodes[j];
					if (xmlNode3 is XmlElement && xmlNode3.LocalName.Equals("complexType"))
					{
						XmlNode namedItem3 = xmlNode3.Attributes.GetNamedItem("name");
						if (namedItem3.Value.Equals(value2))
						{
							XmlNodeList childNodes3 = xmlNode3.ChildNodes;
							for (int k = 0; k < childNodes3.Count; k++)
							{
								XmlNode xmlNode4 = childNodes3[k];
								if (xmlNode4 is XmlElement && xmlNode4.LocalName.Equals("sequence"))
								{
									xmlNode = xmlNode4;
									break;
								}
							}
							if (xmlNode != null)
							{
								break;
							}
						}
					}
				}
			}
			return xmlNode;
		}

		// Token: 0x04000074 RID: 116
		private XSSFMap map;
	}
}
