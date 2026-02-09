using System;
using System.Xml;

namespace YunEdu.Common
{
	// Token: 0x0200003D RID: 61
	public class XMLDoc
	{
		// Token: 0x1700002E RID: 46
		// (set) Token: 0x0600020C RID: 524 RVA: 0x0001691B File Offset: 0x0001591B
		public string FilePath
		{
			set
			{
				this.xmlFileName = value;
			}
		}

		// Token: 0x0600020D RID: 525 RVA: 0x00016925 File Offset: 0x00015925
		public void OpenXML()
		{
			this.xmlDoc.Load(this.xmlFileName);
		}

		// Token: 0x0600020E RID: 526 RVA: 0x0001693C File Offset: 0x0001593C
		public string GetXmlNodeValue(string strNode, string strAttribute)
		{
			string result = "";
			try
			{
				XmlNode xmlNode = this.xmlDoc.SelectSingleNode(strNode);
				XmlAttributeCollection attributes = xmlNode.Attributes;
				for (int i = 0; i < attributes.Count; i++)
				{
					bool flag = attributes.Item(i).Name == strAttribute;
					if (flag)
					{
						result = attributes.Item(i).Value;
					}
				}
			}
			catch (XmlException ex)
			{
				throw ex;
			}
			return result;
		}

		// Token: 0x0600020F RID: 527 RVA: 0x000169C4 File Offset: 0x000159C4
		public string GetXmlNodeValue(string strNode)
		{
			string result = string.Empty;
			try
			{
				XmlNode xmlNode = this.xmlDoc.SelectSingleNode(strNode);
				result = xmlNode.InnerText;
			}
			catch (XmlException ex)
			{
				Console.WriteLine(ex.Message);
			}
			return result;
		}

		// Token: 0x06000210 RID: 528 RVA: 0x00016A18 File Offset: 0x00015A18
		public void SetXmlNodeValue(string xmlNodePath, string xmlNodeValue)
		{
			try
			{
				XmlNode xmlNode = this.xmlDoc.SelectSingleNode(xmlNodePath);
				xmlNode.InnerText = xmlNodeValue;
			}
			catch (XmlException ex)
			{
				throw ex;
			}
		}

		// Token: 0x06000211 RID: 529 RVA: 0x00016A54 File Offset: 0x00015A54
		public void SetXmlNodeValue(string xmlNodePath, string xmlNodeAttribute, string xmlNodeAttributeValue)
		{
			try
			{
				XmlNode xmlNode = this.xmlDoc.SelectSingleNode(xmlNodePath);
				XmlAttributeCollection attributes = xmlNode.Attributes;
				for (int i = 0; i < attributes.Count; i++)
				{
					bool flag = attributes.Item(i).Name == xmlNodeAttribute;
					if (flag)
					{
						attributes.Item(i).Value = xmlNodeAttributeValue;
						break;
					}
				}
			}
			catch (XmlException ex)
			{
				throw ex;
			}
		}

		// Token: 0x06000212 RID: 530 RVA: 0x00016AD0 File Offset: 0x00015AD0
		public XmlNode GetXmlRoot()
		{
			return this.xmlDoc.DocumentElement;
		}

		// Token: 0x06000213 RID: 531 RVA: 0x00016AF0 File Offset: 0x00015AF0
		public void AddParentNode(string parentNode)
		{
			XmlNode xmlRoot = this.GetXmlRoot();
			XmlNode newChild = this.xmlDoc.CreateElement(parentNode);
			xmlRoot.AppendChild(newChild);
		}

		// Token: 0x06000214 RID: 532 RVA: 0x00016B1C File Offset: 0x00015B1C
		public void AddChildNode(string parentNodePath, string childNodePath)
		{
			XmlNode xmlNode = this.xmlDoc.SelectSingleNode(parentNodePath);
			XmlNode newChild = this.xmlDoc.CreateElement(childNodePath);
			xmlNode.AppendChild(newChild);
		}

		// Token: 0x06000215 RID: 533 RVA: 0x00016B4C File Offset: 0x00015B4C
		public void AddAttribute(string NodePath, string NodeAttribute)
		{
			XmlAttribute node = this.xmlDoc.CreateAttribute(NodeAttribute);
			XmlNode xmlNode = this.xmlDoc.SelectSingleNode(NodePath);
			xmlNode.Attributes.Append(node);
		}

		// Token: 0x06000216 RID: 534 RVA: 0x00016B84 File Offset: 0x00015B84
		public void DeleteAttribute(string NodePath, string NodeAttribute, string NodeAttributeValue)
		{
			XmlNodeList childNodes = this.xmlDoc.SelectSingleNode(NodePath).ChildNodes;
			foreach (object obj in childNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				XmlElement xmlElement = (XmlElement)xmlNode;
				bool flag = xmlElement.GetAttribute(NodeAttribute) == NodeAttributeValue;
				if (flag)
				{
					xmlElement.RemoveAttribute(NodeAttribute);
				}
			}
		}

		// Token: 0x06000217 RID: 535 RVA: 0x00016C10 File Offset: 0x00015C10
		public void DeleteXmlNode(string tempXmlNode)
		{
			XmlNode xmlNode = this.xmlDoc.SelectSingleNode(tempXmlNode);
			xmlNode.ParentNode.RemoveChild(xmlNode);
		}

		// Token: 0x06000218 RID: 536 RVA: 0x00016C38 File Offset: 0x00015C38
		public void SaveXmlDocument()
		{
			try
			{
				this.xmlDoc.Save(this.xmlFileName);
			}
			catch (XmlException ex)
			{
				throw ex;
			}
		}

		// Token: 0x06000219 RID: 537 RVA: 0x00016C70 File Offset: 0x00015C70
		public void SaveXmlDocument(string tempXMLFilePath)
		{
			try
			{
				this.xmlDoc.Save(tempXMLFilePath);
			}
			catch (XmlException ex)
			{
				throw ex;
			}
		}

		// Token: 0x04000099 RID: 153
		private XmlDocument xmlDoc = new XmlDocument();

		// Token: 0x0400009A RID: 154
		private string xmlFileName = null;
	}
}
