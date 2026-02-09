using System;
using System.Data;
using System.IO;
using System.Text;
using System.Xml;

namespace XueYun.Common
{
	// Token: 0x0200003A RID: 58
	public class XmlUtility
	{
		// Token: 0x060001DB RID: 475 RVA: 0x00013CCC File Offset: 0x00011ECC
		public XmlUtility(string XmlFile)
		{
			try
			{
				if (!File.Exists(XmlFile))
				{
					this.CreatXmlFile(XmlFile);
				}
				this.objXmlDoc.Load(XmlFile);
			}
			catch (Exception ex)
			{
				throw ex;
			}
			this.strXmlFile = XmlFile;
		}

		// Token: 0x060001DC RID: 476 RVA: 0x00013D30 File Offset: 0x00011F30
		protected void CreatXmlFile(string file)
		{
			XmlTextWriter xmlTextWriter = new XmlTextWriter(file, Encoding.UTF8);
			xmlTextWriter.WriteStartDocument();
			xmlTextWriter.WriteStartElement("Root");
			xmlTextWriter.WriteEndElement();
			xmlTextWriter.WriteEndDocument();
			xmlTextWriter.Close();
		}

		// Token: 0x060001DD RID: 477 RVA: 0x00013D74 File Offset: 0x00011F74
		public DataSet GetData(string XmlPathNode)
		{
			DataSet dataSet = new DataSet();
			foreach (object obj in this.objXmlDoc.SelectNodes(XmlPathNode))
			{
				XmlNode xmlNode = (XmlNode)obj;
				StringReader reader = new StringReader(xmlNode.OuterXml);
				dataSet.ReadXml(reader);
			}
			return dataSet;
		}

		// Token: 0x060001DE RID: 478 RVA: 0x00013E04 File Offset: 0x00012004
		public DataSet GetDataSingle(string XmlPathNode)
		{
			DataSet dataSet = new DataSet();
			StringReader reader = new StringReader(this.objXmlDoc.SelectSingleNode(XmlPathNode).OuterXml);
			dataSet.ReadXml(reader);
			return dataSet;
		}

		// Token: 0x060001DF RID: 479 RVA: 0x00013E3C File Offset: 0x0001203C
		public void Replace(string XmlPathNode, string Content)
		{
			this.objXmlDoc.SelectSingleNode(XmlPathNode).InnerText = Content;
		}

		// Token: 0x060001E0 RID: 480 RVA: 0x00013E54 File Offset: 0x00012054
		public void Delete(string Node)
		{
			string xpath = Node.Substring(0, Node.LastIndexOf("/"));
			this.objXmlDoc.SelectSingleNode(xpath).RemoveChild(this.objXmlDoc.SelectSingleNode(Node));
		}

		// Token: 0x060001E1 RID: 481 RVA: 0x00013E94 File Offset: 0x00012094
		public void InsertNode(string MainNode, string ChildNode, string Element, string Content)
		{
			XmlNode xmlNode = this.objXmlDoc.SelectSingleNode(MainNode);
			XmlElement xmlElement = this.objXmlDoc.CreateElement(ChildNode);
			xmlNode.AppendChild(xmlElement);
			XmlElement xmlElement2 = this.objXmlDoc.CreateElement(Element);
			xmlElement2.InnerText = Content;
			xmlElement.AppendChild(xmlElement2);
		}

		// Token: 0x060001E2 RID: 482 RVA: 0x00013EE4 File Offset: 0x000120E4
		public void InsertElement(string MainNode, string Element, string Attrib, string AttribContent, string Content)
		{
			XmlNode xmlNode = this.objXmlDoc.SelectSingleNode(MainNode);
			XmlElement xmlElement = this.objXmlDoc.CreateElement(Element);
			xmlElement.SetAttribute(Attrib, AttribContent);
			xmlElement.InnerText = Content;
			xmlNode.AppendChild(xmlElement);
		}

		// Token: 0x060001E3 RID: 483 RVA: 0x00013F28 File Offset: 0x00012128
		public void InsertElement(string MainNode, string Element, string Content)
		{
			XmlNode xmlNode = this.objXmlDoc.SelectSingleNode(MainNode);
			XmlElement xmlElement = this.objXmlDoc.CreateElement(Element);
			xmlElement.InnerText = Content;
			xmlNode.AppendChild(xmlElement);
		}

		// Token: 0x060001E4 RID: 484 RVA: 0x00013F60 File Offset: 0x00012160
		public void Save()
		{
			try
			{
				this.objXmlDoc.Save(this.strXmlFile);
			}
			catch (Exception ex)
			{
				throw ex;
			}
			this.objXmlDoc = null;
		}

		// Token: 0x040000D3 RID: 211
		protected string strXmlFile;

		// Token: 0x040000D4 RID: 212
		protected XmlDocument objXmlDoc = new XmlDocument();
	}
}
