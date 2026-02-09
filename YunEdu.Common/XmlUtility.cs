using System;
using System.Data;
using System.IO;
using System.Text;
using System.Xml;

namespace YunEdu.Common
{
	// Token: 0x02000045 RID: 69
	public class XmlUtility
	{
		// Token: 0x06000278 RID: 632 RVA: 0x00019FD0 File Offset: 0x00018FD0
		public XmlUtility(string XmlFile)
		{
			try
			{
				bool flag = !File.Exists(XmlFile);
				if (flag)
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

		// Token: 0x06000279 RID: 633 RVA: 0x0001A034 File Offset: 0x00019034
		protected void CreatXmlFile(string file)
		{
			XmlTextWriter xmlTextWriter = new XmlTextWriter(file, Encoding.UTF8);
			xmlTextWriter.WriteStartDocument();
			xmlTextWriter.WriteStartElement("Root");
			xmlTextWriter.WriteEndElement();
			xmlTextWriter.WriteEndDocument();
			xmlTextWriter.Close();
		}

		// Token: 0x0600027A RID: 634 RVA: 0x0001A078 File Offset: 0x00019078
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

		// Token: 0x0600027B RID: 635 RVA: 0x0001A0FC File Offset: 0x000190FC
		public DataSet GetDataSingle(string XmlPathNode)
		{
			DataSet dataSet = new DataSet();
			StringReader reader = new StringReader(this.objXmlDoc.SelectSingleNode(XmlPathNode).OuterXml);
			dataSet.ReadXml(reader);
			return dataSet;
		}

		// Token: 0x0600027C RID: 636 RVA: 0x0001A134 File Offset: 0x00019134
		public void Replace(string XmlPathNode, string Content)
		{
			this.objXmlDoc.SelectSingleNode(XmlPathNode).InnerText = Content;
		}

		// Token: 0x0600027D RID: 637 RVA: 0x0001A14C File Offset: 0x0001914C
		public void Delete(string Node)
		{
			string xpath = Node.Substring(0, Node.LastIndexOf("/"));
			this.objXmlDoc.SelectSingleNode(xpath).RemoveChild(this.objXmlDoc.SelectSingleNode(Node));
		}

		// Token: 0x0600027E RID: 638 RVA: 0x0001A18C File Offset: 0x0001918C
		public void InsertNode(string MainNode, string ChildNode, string Element, string Content)
		{
			XmlNode xmlNode = this.objXmlDoc.SelectSingleNode(MainNode);
			XmlElement xmlElement = this.objXmlDoc.CreateElement(ChildNode);
			xmlNode.AppendChild(xmlElement);
			XmlElement xmlElement2 = this.objXmlDoc.CreateElement(Element);
			xmlElement2.InnerText = Content;
			xmlElement.AppendChild(xmlElement2);
		}

		// Token: 0x0600027F RID: 639 RVA: 0x0001A1DC File Offset: 0x000191DC
		public void InsertElement(string MainNode, string Element, string Attrib, string AttribContent, string Content)
		{
			XmlNode xmlNode = this.objXmlDoc.SelectSingleNode(MainNode);
			XmlElement xmlElement = this.objXmlDoc.CreateElement(Element);
			xmlElement.SetAttribute(Attrib, AttribContent);
			xmlElement.InnerText = Content;
			xmlNode.AppendChild(xmlElement);
		}

		// Token: 0x06000280 RID: 640 RVA: 0x0001A220 File Offset: 0x00019220
		public void InsertElement(string MainNode, string Element, string Content)
		{
			XmlNode xmlNode = this.objXmlDoc.SelectSingleNode(MainNode);
			XmlElement xmlElement = this.objXmlDoc.CreateElement(Element);
			xmlElement.InnerText = Content;
			xmlNode.AppendChild(xmlElement);
		}

		// Token: 0x06000281 RID: 641 RVA: 0x0001A258 File Offset: 0x00019258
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

		// Token: 0x040000A4 RID: 164
		protected string strXmlFile;

		// Token: 0x040000A5 RID: 165
		protected XmlDocument objXmlDoc = new XmlDocument();
	}
}
