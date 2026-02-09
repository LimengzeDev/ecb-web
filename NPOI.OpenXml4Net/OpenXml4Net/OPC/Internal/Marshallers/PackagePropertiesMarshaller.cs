using System;
using System.IO;
using System.Xml;

namespace NPOI.OpenXml4Net.OPC.Internal.Marshallers
{
	// Token: 0x0200000F RID: 15
	public class PackagePropertiesMarshaller : PartMarshaller
	{
		// Token: 0x06000030 RID: 48 RVA: 0x00002D18 File Offset: 0x00000F18
		public virtual bool Marshall(PackagePart part, Stream out1)
		{
			if (!(part is PackagePropertiesPart))
			{
				throw new ArgumentException("'part' must be a PackagePropertiesPart instance.");
			}
			this.propsPart = (PackagePropertiesPart)part;
			this.xmlDoc = new XmlDocument();
			XmlElement xmlElement = this.xmlDoc.CreateElement("coreProperties", PackagePropertiesMarshaller.namespaceCoreProperties);
			this.nsmgr = new XmlNamespaceManager(this.xmlDoc.NameTable);
			this.nsmgr.AddNamespace("cp", PackagePropertiesPart.NAMESPACE_CP_URI);
			this.nsmgr.AddNamespace("dc", PackagePropertiesPart.NAMESPACE_DC_URI);
			this.nsmgr.AddNamespace("dcterms", PackagePropertiesPart.NAMESPACE_DCTERMS_URI);
			this.nsmgr.AddNamespace("xsi", PackagePropertiesPart.NAMESPACE_XSI_URI);
			xmlElement.SetAttribute("xmlns:cp", PackagePropertiesPart.NAMESPACE_CP_URI);
			xmlElement.SetAttribute("xmlns:dc", PackagePropertiesPart.NAMESPACE_DC_URI);
			xmlElement.SetAttribute("xmlns:dcterms", PackagePropertiesPart.NAMESPACE_DCTERMS_URI);
			xmlElement.SetAttribute("xmlns:xsi", PackagePropertiesPart.NAMESPACE_XSI_URI);
			this.xmlDoc.AppendChild(xmlElement);
			this.AddCategory();
			this.AddContentStatus();
			this.AddContentType();
			this.AddCreated();
			this.AddCreator();
			this.AddDescription();
			this.AddIdentifier();
			this.AddKeywords();
			this.AddLanguage();
			this.AddLastModifiedBy();
			this.AddLastPrinted();
			this.AddModified();
			this.AddRevision();
			this.AddSubject();
			this.AddTitle();
			this.AddVersion();
			return true;
		}

		// Token: 0x06000031 RID: 49 RVA: 0x00002E80 File Offset: 0x00001080
		private void AddCategory()
		{
			if (this.propsPart.GetCategoryProperty() == null)
			{
				return;
			}
			XmlNodeList elementsByTagName = this.xmlDoc.DocumentElement.GetElementsByTagName(PackagePropertiesMarshaller.KEYWORD_CATEGORY, PackagePropertiesMarshaller.namespaceCoreProperties);
			XmlNode xmlNode;
			if (elementsByTagName.Count == 0)
			{
				xmlNode = this.xmlDoc.CreateElement("cp", PackagePropertiesMarshaller.KEYWORD_CATEGORY, PackagePropertiesMarshaller.namespaceCoreProperties);
				this.xmlDoc.DocumentElement.AppendChild(xmlNode);
			}
			else
			{
				xmlNode = elementsByTagName[0];
				xmlNode.InnerXml = "";
			}
			xmlNode.InnerText = this.propsPart.GetCategoryProperty();
		}

		// Token: 0x06000032 RID: 50 RVA: 0x00002F14 File Offset: 0x00001114
		private void AddContentStatus()
		{
			if (this.propsPart.GetContentStatusProperty() == null)
			{
				return;
			}
			XmlNodeList elementsByTagName = this.xmlDoc.DocumentElement.GetElementsByTagName(PackagePropertiesMarshaller.KEYWORD_CONTENT_STATUS, PackagePropertiesMarshaller.namespaceCoreProperties);
			XmlNode xmlNode;
			if (elementsByTagName.Count == 0)
			{
				xmlNode = this.xmlDoc.CreateElement("cp", PackagePropertiesMarshaller.KEYWORD_CONTENT_STATUS, PackagePropertiesMarshaller.namespaceCoreProperties);
				this.xmlDoc.DocumentElement.AppendChild(xmlNode);
			}
			else
			{
				xmlNode = elementsByTagName[0];
				xmlNode.InnerXml = "";
			}
			xmlNode.InnerText = this.propsPart.GetContentStatusProperty();
		}

		// Token: 0x06000033 RID: 51 RVA: 0x00002FA8 File Offset: 0x000011A8
		private void AddContentType()
		{
			if (this.propsPart.GetContentTypeProperty() == null)
			{
				return;
			}
			XmlNodeList elementsByTagName = this.xmlDoc.DocumentElement.GetElementsByTagName(PackagePropertiesMarshaller.KEYWORD_CONTENT_TYPE, PackagePropertiesMarshaller.namespaceCoreProperties);
			XmlNode xmlNode;
			if (elementsByTagName.Count == 0)
			{
				xmlNode = this.xmlDoc.CreateElement("cp", PackagePropertiesMarshaller.KEYWORD_CONTENT_TYPE, PackagePropertiesMarshaller.namespaceCoreProperties);
				this.xmlDoc.DocumentElement.AppendChild(xmlNode);
			}
			else
			{
				xmlNode = elementsByTagName[0];
				xmlNode.InnerXml = "";
			}
			xmlNode.InnerText = this.propsPart.GetContentTypeProperty();
		}

		// Token: 0x06000034 RID: 52 RVA: 0x0000303C File Offset: 0x0000123C
		private void AddCreated()
		{
			if (this.propsPart.GetCreatedProperty() == null)
			{
				return;
			}
			XmlNodeList elementsByTagName = this.xmlDoc.DocumentElement.GetElementsByTagName(PackagePropertiesMarshaller.KEYWORD_CREATED, PackagePropertiesMarshaller.namespaceDcTerms);
			XmlElement xmlElement;
			if (elementsByTagName.Count == 0)
			{
				xmlElement = this.xmlDoc.CreateElement("dcterms", PackagePropertiesMarshaller.KEYWORD_CREATED, PackagePropertiesMarshaller.namespaceDcTerms);
				this.xmlDoc.DocumentElement.AppendChild(xmlElement);
			}
			else
			{
				xmlElement = (XmlElement)elementsByTagName[0];
				xmlElement.InnerXml = "";
			}
			xmlElement.SetAttribute("type", PackagePropertiesMarshaller.namespaceXSI, "dcterms:W3CDTF");
			xmlElement.InnerText = this.propsPart.GetCreatedPropertyString();
		}

		// Token: 0x06000035 RID: 53 RVA: 0x000030F4 File Offset: 0x000012F4
		private void AddCreator()
		{
			if (this.propsPart.GetCreatorProperty() == null)
			{
				return;
			}
			XmlNodeList elementsByTagName = this.xmlDoc.DocumentElement.GetElementsByTagName(PackagePropertiesMarshaller.KEYWORD_CREATOR, PackagePropertiesMarshaller.namespaceDC);
			XmlElement xmlElement;
			if (elementsByTagName.Count == 0)
			{
				xmlElement = this.xmlDoc.CreateElement("dc", PackagePropertiesMarshaller.KEYWORD_CREATOR, PackagePropertiesMarshaller.namespaceDC);
				this.xmlDoc.DocumentElement.AppendChild(xmlElement);
			}
			else
			{
				xmlElement = (XmlElement)elementsByTagName[0];
				xmlElement.InnerXml = "";
			}
			xmlElement.InnerText = this.propsPart.GetCreatorProperty();
		}

		// Token: 0x06000036 RID: 54 RVA: 0x0000318C File Offset: 0x0000138C
		private void AddDescription()
		{
			if (this.propsPart.GetDescriptionProperty() == null)
			{
				return;
			}
			XmlNodeList elementsByTagName = this.xmlDoc.DocumentElement.GetElementsByTagName(PackagePropertiesMarshaller.KEYWORD_DESCRIPTION, PackagePropertiesMarshaller.namespaceDC);
			XmlElement xmlElement;
			if (elementsByTagName.Count == 0)
			{
				xmlElement = this.xmlDoc.CreateElement("dc", PackagePropertiesMarshaller.KEYWORD_DESCRIPTION, PackagePropertiesMarshaller.namespaceDC);
				this.xmlDoc.DocumentElement.AppendChild(xmlElement);
			}
			else
			{
				xmlElement = (XmlElement)elementsByTagName[0];
				xmlElement.InnerXml = "";
			}
			xmlElement.InnerText = this.propsPart.GetDescriptionProperty();
		}

		// Token: 0x06000037 RID: 55 RVA: 0x00003224 File Offset: 0x00001424
		private void AddIdentifier()
		{
			if (this.propsPart.GetIdentifierProperty() == null)
			{
				return;
			}
			XmlNodeList elementsByTagName = this.xmlDoc.DocumentElement.GetElementsByTagName(PackagePropertiesMarshaller.KEYWORD_IDENTIFIER, PackagePropertiesMarshaller.namespaceDC);
			XmlElement xmlElement;
			if (elementsByTagName.Count == 0)
			{
				xmlElement = this.xmlDoc.CreateElement("dc", PackagePropertiesMarshaller.KEYWORD_IDENTIFIER, PackagePropertiesMarshaller.namespaceDC);
				this.xmlDoc.DocumentElement.AppendChild(xmlElement);
			}
			else
			{
				xmlElement = (XmlElement)elementsByTagName[0];
				xmlElement.InnerXml = "";
			}
			xmlElement.InnerText = this.propsPart.GetIdentifierProperty();
		}

		// Token: 0x06000038 RID: 56 RVA: 0x000032BC File Offset: 0x000014BC
		private void AddKeywords()
		{
			if (this.propsPart.GetKeywordsProperty() == null)
			{
				return;
			}
			XmlNodeList elementsByTagName = this.xmlDoc.DocumentElement.GetElementsByTagName(PackagePropertiesMarshaller.KEYWORD_KEYWORDS, PackagePropertiesMarshaller.namespaceCoreProperties);
			XmlElement xmlElement;
			if (elementsByTagName.Count == 0)
			{
				xmlElement = this.xmlDoc.CreateElement("cp", PackagePropertiesMarshaller.KEYWORD_KEYWORDS, PackagePropertiesMarshaller.namespaceCoreProperties);
				this.xmlDoc.DocumentElement.AppendChild(xmlElement);
			}
			else
			{
				xmlElement = (XmlElement)elementsByTagName[0];
				xmlElement.InnerXml = "";
			}
			xmlElement.InnerText = this.propsPart.GetKeywordsProperty();
		}

		// Token: 0x06000039 RID: 57 RVA: 0x00003354 File Offset: 0x00001554
		private void AddLanguage()
		{
			if (this.propsPart.GetLanguageProperty() == null)
			{
				return;
			}
			XmlNodeList elementsByTagName = this.xmlDoc.DocumentElement.GetElementsByTagName(PackagePropertiesMarshaller.KEYWORD_LANGUAGE, PackagePropertiesMarshaller.namespaceDC);
			XmlElement xmlElement;
			if (elementsByTagName.Count == 0)
			{
				xmlElement = this.xmlDoc.CreateElement("dc", PackagePropertiesMarshaller.KEYWORD_LANGUAGE, PackagePropertiesMarshaller.namespaceDC);
				this.xmlDoc.DocumentElement.AppendChild(xmlElement);
			}
			else
			{
				xmlElement = (XmlElement)elementsByTagName[0];
				xmlElement.InnerXml = "";
			}
			xmlElement.InnerText = this.propsPart.GetLanguageProperty();
		}

		// Token: 0x0600003A RID: 58 RVA: 0x000033EC File Offset: 0x000015EC
		private void AddLastModifiedBy()
		{
			if (this.propsPart.GetLastModifiedByProperty() == null)
			{
				return;
			}
			XmlNodeList elementsByTagName = this.xmlDoc.DocumentElement.GetElementsByTagName(PackagePropertiesMarshaller.KEYWORD_LAST_MODIFIED_BY, PackagePropertiesMarshaller.namespaceCoreProperties);
			XmlElement xmlElement;
			if (elementsByTagName.Count == 0)
			{
				xmlElement = this.xmlDoc.CreateElement("cp", PackagePropertiesMarshaller.KEYWORD_LAST_MODIFIED_BY, PackagePropertiesMarshaller.namespaceCoreProperties);
				this.xmlDoc.DocumentElement.AppendChild(xmlElement);
			}
			else
			{
				xmlElement = (XmlElement)elementsByTagName[0];
				xmlElement.InnerXml = "";
			}
			xmlElement.InnerText = this.propsPart.GetLastModifiedByProperty();
		}

		// Token: 0x0600003B RID: 59 RVA: 0x00003484 File Offset: 0x00001684
		private void AddLastPrinted()
		{
			if (this.propsPart.GetLastPrintedProperty() == null)
			{
				return;
			}
			XmlNodeList elementsByTagName = this.xmlDoc.DocumentElement.GetElementsByTagName(PackagePropertiesMarshaller.KEYWORD_LAST_PRINTED, PackagePropertiesMarshaller.namespaceCoreProperties);
			XmlElement xmlElement;
			if (elementsByTagName.Count == 0)
			{
				xmlElement = this.xmlDoc.CreateElement("cp", PackagePropertiesMarshaller.KEYWORD_LAST_PRINTED, PackagePropertiesMarshaller.namespaceCoreProperties);
				this.xmlDoc.DocumentElement.AppendChild(xmlElement);
			}
			else
			{
				xmlElement = (XmlElement)elementsByTagName[0];
				xmlElement.InnerXml = "";
			}
			xmlElement.InnerText = this.propsPart.GetLastPrintedPropertyString();
		}

		// Token: 0x0600003C RID: 60 RVA: 0x00003524 File Offset: 0x00001724
		private void AddModified()
		{
			if (this.propsPart.GetModifiedProperty() == null)
			{
				return;
			}
			XmlNodeList elementsByTagName = this.xmlDoc.DocumentElement.GetElementsByTagName(PackagePropertiesMarshaller.KEYWORD_MODIFIED, PackagePropertiesMarshaller.namespaceDcTerms);
			XmlElement xmlElement;
			if (elementsByTagName.Count == 0)
			{
				xmlElement = this.xmlDoc.CreateElement("dcterms", PackagePropertiesMarshaller.KEYWORD_MODIFIED, PackagePropertiesMarshaller.namespaceDcTerms);
				this.xmlDoc.DocumentElement.AppendChild(xmlElement);
			}
			else
			{
				xmlElement = (XmlElement)elementsByTagName[0];
				xmlElement.InnerXml = "";
			}
			xmlElement.InnerText = this.propsPart.GetModifiedPropertyString();
			xmlElement.SetAttribute("type", PackagePropertiesMarshaller.namespaceXSI, "dcterms:W3CDTF");
		}

		// Token: 0x0600003D RID: 61 RVA: 0x000035DC File Offset: 0x000017DC
		private void AddRevision()
		{
			if (this.propsPart.GetRevisionProperty() == null)
			{
				return;
			}
			XmlNodeList elementsByTagName = this.xmlDoc.DocumentElement.GetElementsByTagName(PackagePropertiesMarshaller.KEYWORD_REVISION, PackagePropertiesMarshaller.namespaceCoreProperties);
			XmlElement xmlElement;
			if (elementsByTagName.Count == 0)
			{
				xmlElement = this.xmlDoc.CreateElement("cp", PackagePropertiesMarshaller.KEYWORD_REVISION, PackagePropertiesMarshaller.namespaceCoreProperties);
				this.xmlDoc.DocumentElement.AppendChild(xmlElement);
			}
			else
			{
				xmlElement = (XmlElement)elementsByTagName[0];
				xmlElement.InnerXml = "";
			}
			xmlElement.InnerText = this.propsPart.GetRevisionProperty();
		}

		// Token: 0x0600003E RID: 62 RVA: 0x00003674 File Offset: 0x00001874
		private void AddSubject()
		{
			if (this.propsPart.GetSubjectProperty() == null)
			{
				return;
			}
			XmlNodeList elementsByTagName = this.xmlDoc.DocumentElement.GetElementsByTagName(PackagePropertiesMarshaller.KEYWORD_SUBJECT, PackagePropertiesMarshaller.namespaceDC);
			XmlElement xmlElement;
			if (elementsByTagName.Count == 0)
			{
				xmlElement = this.xmlDoc.CreateElement("dc", PackagePropertiesMarshaller.KEYWORD_SUBJECT, PackagePropertiesMarshaller.namespaceDC);
				this.xmlDoc.DocumentElement.AppendChild(xmlElement);
			}
			else
			{
				xmlElement = (XmlElement)elementsByTagName[0];
				xmlElement.InnerXml = "";
			}
			xmlElement.InnerText = this.propsPart.GetSubjectProperty();
		}

		// Token: 0x0600003F RID: 63 RVA: 0x0000370C File Offset: 0x0000190C
		private void AddTitle()
		{
			if (this.propsPart.GetTitleProperty() == null)
			{
				return;
			}
			XmlNodeList elementsByTagName = this.xmlDoc.DocumentElement.GetElementsByTagName(PackagePropertiesMarshaller.KEYWORD_TITLE, PackagePropertiesMarshaller.namespaceDC);
			XmlElement xmlElement;
			if (elementsByTagName.Count == 0)
			{
				xmlElement = this.xmlDoc.CreateElement("dc", PackagePropertiesMarshaller.KEYWORD_TITLE, PackagePropertiesMarshaller.namespaceDC);
				this.xmlDoc.DocumentElement.AppendChild(xmlElement);
			}
			else
			{
				xmlElement = (XmlElement)elementsByTagName[0];
				xmlElement.InnerXml = "";
			}
			xmlElement.InnerText = this.propsPart.GetTitleProperty();
		}

		// Token: 0x06000040 RID: 64 RVA: 0x000037A4 File Offset: 0x000019A4
		private void AddVersion()
		{
			if (this.propsPart.GetVersionProperty() == null)
			{
				return;
			}
			XmlNodeList elementsByTagName = this.xmlDoc.DocumentElement.GetElementsByTagName(PackagePropertiesMarshaller.KEYWORD_VERSION, PackagePropertiesMarshaller.namespaceCoreProperties);
			XmlElement xmlElement;
			if (elementsByTagName.Count == 0)
			{
				xmlElement = this.xmlDoc.CreateElement("cp", PackagePropertiesMarshaller.KEYWORD_VERSION, PackagePropertiesMarshaller.namespaceCoreProperties);
				this.xmlDoc.DocumentElement.AppendChild(xmlElement);
			}
			else
			{
				xmlElement = (XmlElement)elementsByTagName[0];
				xmlElement.InnerXml = "";
			}
			xmlElement.InnerText = this.propsPart.GetVersionProperty();
		}

		// Token: 0x04000036 RID: 54
		private static string namespaceDC = PackagePropertiesPart.NAMESPACE_DC_URI;

		// Token: 0x04000037 RID: 55
		private static string namespaceCoreProperties = PackagePropertiesPart.NAMESPACE_CP_URI;

		// Token: 0x04000038 RID: 56
		private static string namespaceDcTerms = PackagePropertiesPart.NAMESPACE_DCTERMS_URI;

		// Token: 0x04000039 RID: 57
		private static string namespaceXSI = PackagePropertiesPart.NAMESPACE_XSI_URI;

		// Token: 0x0400003A RID: 58
		protected static string KEYWORD_CATEGORY = "category";

		// Token: 0x0400003B RID: 59
		protected static string KEYWORD_CONTENT_STATUS = "contentStatus";

		// Token: 0x0400003C RID: 60
		protected static string KEYWORD_CONTENT_TYPE = "contentType";

		// Token: 0x0400003D RID: 61
		protected static string KEYWORD_CREATED = "created";

		// Token: 0x0400003E RID: 62
		protected static string KEYWORD_CREATOR = "creator";

		// Token: 0x0400003F RID: 63
		protected static string KEYWORD_DESCRIPTION = "description";

		// Token: 0x04000040 RID: 64
		protected static string KEYWORD_IDENTIFIER = "identifier";

		// Token: 0x04000041 RID: 65
		protected static string KEYWORD_KEYWORDS = "keywords";

		// Token: 0x04000042 RID: 66
		protected static string KEYWORD_LANGUAGE = "language";

		// Token: 0x04000043 RID: 67
		protected static string KEYWORD_LAST_MODIFIED_BY = "lastModifiedBy";

		// Token: 0x04000044 RID: 68
		protected static string KEYWORD_LAST_PRINTED = "lastPrinted";

		// Token: 0x04000045 RID: 69
		protected static string KEYWORD_MODIFIED = "modified";

		// Token: 0x04000046 RID: 70
		protected static string KEYWORD_REVISION = "revision";

		// Token: 0x04000047 RID: 71
		protected static string KEYWORD_SUBJECT = "subject";

		// Token: 0x04000048 RID: 72
		protected static string KEYWORD_TITLE = "title";

		// Token: 0x04000049 RID: 73
		protected static string KEYWORD_VERSION = "version";

		// Token: 0x0400004A RID: 74
		private PackagePropertiesPart propsPart;

		// Token: 0x0400004B RID: 75
		protected XmlDocument xmlDoc;

		// Token: 0x0400004C RID: 76
		protected XmlNamespaceManager nsmgr;
	}
}
