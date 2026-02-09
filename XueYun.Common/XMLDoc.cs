using System;
using System.Xml;

namespace XueYun.Common
{
	// Token: 0x02000039 RID: 57
	public class XMLDoc
	{
		// Token: 0x17000023 RID: 35
		// (set) Token: 0x060001CC RID: 460 RVA: 0x0001390A File Offset: 0x00011B0A
		public string FilePath
		{
			set
			{
				this.xmlFileName = value;
			}
		}

		// Token: 0x060001CD RID: 461 RVA: 0x00013914 File Offset: 0x00011B14
		public void OpenXML()
		{
			this.xmlDoc.Load(this.xmlFileName);
		}

		// Token: 0x060001CE RID: 462 RVA: 0x0001392C File Offset: 0x00011B2C
		public string GetXmlNodeValue(string strNode, string strAttribute)
		{
			string result = "";
			try
			{
				XmlNode xmlNode = this.xmlDoc.SelectSingleNode(strNode);
				XmlAttributeCollection attributes = xmlNode.Attributes;
				for (int i = 0; i < attributes.Count; i++)
				{
					if (attributes.Item(i).Name == strAttribute)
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

		// Token: 0x060001CF RID: 463 RVA: 0x000139B8 File Offset: 0x00011BB8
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

		// Token: 0x060001D0 RID: 464 RVA: 0x00013A0C File Offset: 0x00011C0C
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

		// Token: 0x060001D1 RID: 465 RVA: 0x00013A48 File Offset: 0x00011C48
		public void SetXmlNodeValue(string xmlNodePath, string xmlNodeAttribute, string xmlNodeAttributeValue)
		{
			try
			{
				XmlNode xmlNode = this.xmlDoc.SelectSingleNode(xmlNodePath);
				XmlAttributeCollection attributes = xmlNode.Attributes;
				for (int i = 0; i < attributes.Count; i++)
				{
					if (attributes.Item(i).Name == xmlNodeAttribute)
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

		// Token: 0x060001D2 RID: 466 RVA: 0x00013AC8 File Offset: 0x00011CC8
		public XmlNode GetXmlRoot()
		{
			return this.xmlDoc.DocumentElement;
		}

		// Token: 0x060001D3 RID: 467 RVA: 0x00013AE8 File Offset: 0x00011CE8
		public void AddParentNode(string parentNode)
		{
			XmlNode xmlRoot = this.GetXmlRoot();
			XmlNode newChild = this.xmlDoc.CreateElement(parentNode);
			xmlRoot.AppendChild(newChild);
		}

		// Token: 0x060001D4 RID: 468 RVA: 0x00013B14 File Offset: 0x00011D14
		public void AddChildNode(string parentNodePath, string childNodePath)
		{
			XmlNode xmlNode = this.xmlDoc.SelectSingleNode(parentNodePath);
			XmlNode newChild = this.xmlDoc.CreateElement(childNodePath);
			xmlNode.AppendChild(newChild);
		}

		// Token: 0x060001D5 RID: 469 RVA: 0x00013B44 File Offset: 0x00011D44
		public void AddAttribute(string NodePath, string NodeAttribute)
		{
			XmlAttribute node = this.xmlDoc.CreateAttribute(NodeAttribute);
			XmlNode xmlNode = this.xmlDoc.SelectSingleNode(NodePath);
			xmlNode.Attributes.Append(node);
		}

		// Token: 0x060001D6 RID: 470 RVA: 0x00013B7C File Offset: 0x00011D7C
		public void DeleteAttribute(string NodePath, string NodeAttribute, string NodeAttributeValue)
		{
			XmlNodeList childNodes = this.xmlDoc.SelectSingleNode(NodePath).ChildNodes;
			foreach (object obj in childNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				XmlElement xmlElement = (XmlElement)xmlNode;
				if (xmlElement.GetAttribute(NodeAttribute) == NodeAttributeValue)
				{
					xmlElement.RemoveAttribute(NodeAttribute);
				}
			}
		}

		// Token: 0x060001D7 RID: 471 RVA: 0x00013C18 File Offset: 0x00011E18
		public void DeleteXmlNode(string tempXmlNode)
		{
			XmlNode xmlNode = this.xmlDoc.SelectSingleNode(tempXmlNode);
			xmlNode.ParentNode.RemoveChild(xmlNode);
		}

		// Token: 0x060001D8 RID: 472 RVA: 0x00013C40 File Offset: 0x00011E40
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

		// Token: 0x060001D9 RID: 473 RVA: 0x00013C7C File Offset: 0x00011E7C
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

		// Token: 0x040000D1 RID: 209
		private XmlDocument xmlDoc = new XmlDocument();

		// Token: 0x040000D2 RID: 210
		private string xmlFileName = null;
	}
}
