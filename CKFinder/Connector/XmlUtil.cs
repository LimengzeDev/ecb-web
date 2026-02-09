using System;
using System.Xml;

namespace CKFinder.Connector
{
	// Token: 0x02000018 RID: 24
	public sealed class XmlUtil
	{
		// Token: 0x0600008E RID: 142 RVA: 0x00005A1C File Offset: 0x00004A1C
		private XmlUtil()
		{
		}

		// Token: 0x0600008F RID: 143 RVA: 0x00005A28 File Offset: 0x00004A28
		public static XmlNode AppendElement(XmlNode node, string newElementName)
		{
			return XmlUtil.AppendElement(node, newElementName, null);
		}

		// Token: 0x06000090 RID: 144 RVA: 0x00005A44 File Offset: 0x00004A44
		public static XmlNode AppendElement(XmlNode node, string newElementName, string innerValue)
		{
			XmlNode xmlNode;
			if (node is XmlDocument)
			{
				xmlNode = node.AppendChild(((XmlDocument)node).CreateElement(newElementName));
			}
			else
			{
				xmlNode = node.AppendChild(node.OwnerDocument.CreateElement(newElementName));
			}
			if (innerValue != null)
			{
				xmlNode.AppendChild(node.OwnerDocument.CreateTextNode(innerValue));
			}
			return xmlNode;
		}

		// Token: 0x06000091 RID: 145 RVA: 0x00005AAC File Offset: 0x00004AAC
		public static XmlAttribute CreateAttribute(XmlDocument xmlDocument, string name, string value)
		{
			XmlAttribute xmlAttribute = xmlDocument.CreateAttribute(name);
			xmlAttribute.Value = value;
			return xmlAttribute;
		}

		// Token: 0x06000092 RID: 146 RVA: 0x00005AD0 File Offset: 0x00004AD0
		public static void SetAttribute(XmlNode node, string attributeName, string attributeValue)
		{
			if (node.Attributes[attributeName] != null)
			{
				node.Attributes[attributeName].Value = attributeValue;
			}
			else
			{
				node.Attributes.Append(XmlUtil.CreateAttribute(node.OwnerDocument, attributeName, attributeValue));
			}
		}

		// Token: 0x06000093 RID: 147 RVA: 0x00005B20 File Offset: 0x00004B20
		public static string GetAttribute(XmlNode node, string attributeName, string defaultValue)
		{
			XmlAttribute xmlAttribute = node.Attributes[attributeName];
			string result;
			if (xmlAttribute != null)
			{
				result = xmlAttribute.Value;
			}
			else
			{
				result = defaultValue;
			}
			return result;
		}

		// Token: 0x06000094 RID: 148 RVA: 0x00005B54 File Offset: 0x00004B54
		public static string GetNodeValue(XmlNode parentNode, string nodeXPath, string defaultValue)
		{
			XmlNode xmlNode = parentNode.SelectSingleNode(nodeXPath);
			string result;
			if (xmlNode.FirstChild != null)
			{
				result = xmlNode.FirstChild.Value;
			}
			else if (xmlNode != null)
			{
				result = xmlNode.Value;
			}
			else
			{
				result = defaultValue;
			}
			return result;
		}
	}
}
