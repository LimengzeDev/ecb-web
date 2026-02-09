using System;
using System.Xml;

namespace FredCK.FCKeditorV2
{
	// Token: 0x0200000B RID: 11
	internal sealed class XmlUtil
	{
		// Token: 0x06000060 RID: 96 RVA: 0x00003D70 File Offset: 0x00002D70
		private XmlUtil()
		{
		}

		// Token: 0x06000061 RID: 97 RVA: 0x00003D78 File Offset: 0x00002D78
		public static XmlNode AppendElement(XmlNode node, string newElementName)
		{
			return XmlUtil.AppendElement(node, newElementName, null);
		}

		// Token: 0x06000062 RID: 98 RVA: 0x00003D84 File Offset: 0x00002D84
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

		// Token: 0x06000063 RID: 99 RVA: 0x00003DD8 File Offset: 0x00002DD8
		public static XmlAttribute CreateAttribute(XmlDocument xmlDocument, string name, string value)
		{
			XmlAttribute xmlAttribute = xmlDocument.CreateAttribute(name);
			xmlAttribute.Value = value;
			return xmlAttribute;
		}

		// Token: 0x06000064 RID: 100 RVA: 0x00003DF5 File Offset: 0x00002DF5
		public static void SetAttribute(XmlNode node, string attributeName, string attributeValue)
		{
			if (node.Attributes[attributeName] != null)
			{
				node.Attributes[attributeName].Value = attributeValue;
				return;
			}
			node.Attributes.Append(XmlUtil.CreateAttribute(node.OwnerDocument, attributeName, attributeValue));
		}
	}
}
