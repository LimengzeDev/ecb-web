using System;
using System.Collections.Generic;
using System.IO;
using System.Xml;
using System.Xml.XPath;
using NPOI.OpenXml4Net.Exceptions;
using NPOI.Util;

namespace NPOI.OpenXml4Net.OPC.Internal
{
	// Token: 0x0200000B RID: 11
	public abstract class ContentTypeManager
	{
		// Token: 0x0600001B RID: 27 RVA: 0x000026CC File Offset: 0x000008CC
		public ContentTypeManager(Stream in1, OPCPackage pkg)
		{
			this.container = pkg;
			this.defaultContentType = new SortedList<string, string>();
			if (in1 != null)
			{
				try
				{
					this.ParseContentTypesFile(in1);
				}
				catch (InvalidFormatException innerException)
				{
					throw new InvalidFormatException("Can't read content types part !", innerException);
				}
			}
		}

		// Token: 0x0600001C RID: 28 RVA: 0x0000271C File Offset: 0x0000091C
		public void AddContentType(PackagePartName partName, string contentType)
		{
			bool flag = false;
			string text = partName.Extension.ToLower();
			if (text.Length == 0 || (this.defaultContentType.ContainsKey(text) && !(flag = this.defaultContentType.ContainsValue(contentType))))
			{
				this.AddOverrideContentType(partName, contentType);
				return;
			}
			if (!flag)
			{
				this.AddDefaultContentType(text, contentType);
			}
		}

		// Token: 0x0600001D RID: 29 RVA: 0x00002771 File Offset: 0x00000971
		private void AddOverrideContentType(PackagePartName partName, string contentType)
		{
			if (this.overrideContentType == null)
			{
				this.overrideContentType = new SortedList<PackagePartName, string>();
			}
			if (!this.overrideContentType.ContainsKey(partName))
			{
				this.overrideContentType.Add(partName, contentType);
				return;
			}
			this.overrideContentType[partName] = contentType;
		}

		// Token: 0x0600001E RID: 30 RVA: 0x000027AF File Offset: 0x000009AF
		private void AddDefaultContentType(string extension, string contentType)
		{
			this.defaultContentType.Add(extension.ToLower(), contentType);
		}

		// Token: 0x0600001F RID: 31 RVA: 0x000027C4 File Offset: 0x000009C4
		public void RemoveContentType(PackagePartName partName)
		{
			if (partName == null)
			{
				throw new ArgumentException("partName");
			}
			if (this.overrideContentType != null && this.overrideContentType.ContainsKey(partName))
			{
				this.overrideContentType.Remove(partName);
				return;
			}
			string extension = partName.Extension;
			bool flag = true;
			if (this.container != null)
			{
				try
				{
					foreach (PackagePart packagePart in this.container.GetParts())
					{
						if (!packagePart.PartName.Equals(partName) && packagePart.PartName.Extension.Equals(extension, StringComparison.InvariantCultureIgnoreCase))
						{
							flag = false;
							break;
						}
					}
				}
				catch (InvalidFormatException ex)
				{
					throw new InvalidOperationException(ex.Message);
				}
			}
			if (flag)
			{
				this.defaultContentType.Remove(extension);
			}
			if (this.container != null)
			{
				try
				{
					foreach (PackagePart packagePart2 in this.container.GetParts())
					{
						if (!packagePart2.PartName.Equals(partName) && this.GetContentType(packagePart2.PartName) == null)
						{
							throw new InvalidOperationException("Rule M2.4 is not respected: Nor a default element or override element is associated with the part: " + packagePart2.PartName.Name);
						}
					}
				}
				catch (InvalidFormatException ex2)
				{
					throw new InvalidOperationException(ex2.Message);
				}
			}
		}

		// Token: 0x06000020 RID: 32 RVA: 0x00002950 File Offset: 0x00000B50
		public bool IsContentTypeRegister(string contentType)
		{
			if (contentType == null)
			{
				throw new ArgumentException("contentType");
			}
			return this.defaultContentType.Values.Contains(contentType) || (this.overrideContentType != null && this.overrideContentType.Values.Contains(contentType));
		}

		// Token: 0x06000021 RID: 33 RVA: 0x00002990 File Offset: 0x00000B90
		public string GetContentType(PackagePartName partName)
		{
			if (partName == null)
			{
				throw new ArgumentException("partName");
			}
			if (this.overrideContentType != null && this.overrideContentType.ContainsKey(partName))
			{
				return this.overrideContentType[partName];
			}
			string key = partName.Extension.ToLower();
			if (this.defaultContentType.ContainsKey(key))
			{
				return this.defaultContentType[key];
			}
			if (this.container != null && this.container.GetPart(partName) != null)
			{
				throw new OpenXml4NetException("Rule M2.4 exception : this error should NEVER happen, if so please send a mail to the developers team, thanks !");
			}
			return null;
		}

		// Token: 0x06000022 RID: 34 RVA: 0x00002A17 File Offset: 0x00000C17
		public void ClearAll()
		{
			this.defaultContentType.Clear();
			if (this.overrideContentType != null)
			{
				this.overrideContentType.Clear();
			}
		}

		// Token: 0x06000023 RID: 35 RVA: 0x00002A37 File Offset: 0x00000C37
		public void ClearOverrideContentTypes()
		{
			if (this.overrideContentType != null)
			{
				this.overrideContentType.Clear();
			}
		}

		// Token: 0x06000024 RID: 36 RVA: 0x00002A4C File Offset: 0x00000C4C
		private void ParseContentTypesFile(Stream in1)
		{
			try
			{
				XPathDocument xpathDocument = DocumentHelper.ReadDocument(in1);
				XPathNavigator xpathNavigator = xpathDocument.CreateNavigator();
				XmlNamespaceManager xmlNamespaceManager = new XmlNamespaceManager(xpathNavigator.NameTable);
				xmlNamespaceManager.AddNamespace("x", "http://schemas.openxmlformats.org/package/2006/content-types");
				XPathNodeIterator xpathNodeIterator = xpathNavigator.Select("//x:Default", xmlNamespaceManager);
				while (xpathNodeIterator.MoveNext())
				{
					XPathNavigator xpathNavigator2 = xpathNodeIterator.Current;
					string attribute = xpathNavigator2.GetAttribute("Extension", xpathNavigator.NamespaceURI);
					string attribute2 = xpathNodeIterator.Current.GetAttribute("ContentType", xpathNavigator.NamespaceURI);
					this.AddDefaultContentType(attribute, attribute2);
				}
				xpathNodeIterator = xpathNavigator.Select("//x:Override", xmlNamespaceManager);
				while (xpathNodeIterator.MoveNext())
				{
					XPathNavigator xpathNavigator3 = xpathNodeIterator.Current;
					Uri partUri = PackagingUriHelper.ParseUri(xpathNavigator3.GetAttribute("PartName", xpathNavigator.NamespaceURI), UriKind.RelativeOrAbsolute);
					PackagePartName partName = PackagingUriHelper.CreatePartName(partUri);
					string attribute3 = xpathNodeIterator.Current.GetAttribute("ContentType", xpathNavigator.NamespaceURI);
					this.AddOverrideContentType(partName, attribute3);
				}
			}
			catch (UriFormatException ex)
			{
				throw new InvalidFormatException(ex.Message);
			}
		}

		// Token: 0x06000025 RID: 37 RVA: 0x00002B58 File Offset: 0x00000D58
		public bool Save(Stream outStream)
		{
			XmlDocument xmlDocument = new XmlDocument();
			XmlNamespaceManager xmlNamespaceManager = new XmlNamespaceManager(xmlDocument.NameTable);
			xmlNamespaceManager.AddNamespace("x", "http://schemas.openxmlformats.org/package/2006/content-types");
			XmlElement xmlElement = xmlDocument.CreateElement("Types", "http://schemas.openxmlformats.org/package/2006/content-types");
			xmlDocument.AppendChild(xmlElement);
			foreach (KeyValuePair<string, string> entry in this.defaultContentType)
			{
				this.AppendDefaultType(xmlDocument, xmlElement, entry);
			}
			if (this.overrideContentType != null)
			{
				foreach (KeyValuePair<PackagePartName, string> entry2 in this.overrideContentType)
				{
					this.AppendSpecificTypes(xmlDocument, xmlElement, entry2);
				}
			}
			xmlDocument.Normalize();
			return this.SaveImpl(xmlDocument, outStream);
		}

		// Token: 0x06000026 RID: 38 RVA: 0x00002C04 File Offset: 0x00000E04
		private void AppendSpecificTypes(XmlDocument xmldoc, XmlElement root, KeyValuePair<PackagePartName, string> entry)
		{
			XmlElement xmlElement = xmldoc.CreateElement("Override", "http://schemas.openxmlformats.org/package/2006/content-types");
			root.AppendChild(xmlElement);
			xmlElement.SetAttribute("PartName", entry.Key.Name);
			xmlElement.SetAttribute("ContentType", entry.Value);
		}

		// Token: 0x06000027 RID: 39 RVA: 0x00002C54 File Offset: 0x00000E54
		private void AppendDefaultType(XmlDocument xmldoc, XmlElement root, KeyValuePair<string, string> entry)
		{
			XmlElement xmlElement = xmldoc.CreateElement("Default", "http://schemas.openxmlformats.org/package/2006/content-types");
			root.AppendChild(xmlElement);
			xmlElement.SetAttribute("Extension", entry.Key);
			xmlElement.SetAttribute("ContentType", entry.Value);
		}

		// Token: 0x06000028 RID: 40
		public abstract bool SaveImpl(XmlDocument content, Stream out1);

		// Token: 0x0400002B RID: 43
		public const string CONTENT_TYPES_PART_NAME = "[Content_Types].xml";

		// Token: 0x0400002C RID: 44
		public const string TYPES_NAMESPACE_URI = "http://schemas.openxmlformats.org/package/2006/content-types";

		// Token: 0x0400002D RID: 45
		private const string TYPES_TAG_NAME = "Types";

		// Token: 0x0400002E RID: 46
		private const string DEFAULT_TAG_NAME = "Default";

		// Token: 0x0400002F RID: 47
		private const string EXTENSION_ATTRIBUTE_NAME = "Extension";

		// Token: 0x04000030 RID: 48
		private const string CONTENT_TYPE_ATTRIBUTE_NAME = "ContentType";

		// Token: 0x04000031 RID: 49
		private const string OVERRIDE_TAG_NAME = "Override";

		// Token: 0x04000032 RID: 50
		private const string PART_NAME_ATTRIBUTE_NAME = "PartName";

		// Token: 0x04000033 RID: 51
		protected OPCPackage container;

		// Token: 0x04000034 RID: 52
		private SortedList<string, string> defaultContentType;

		// Token: 0x04000035 RID: 53
		private SortedList<PackagePartName, string> overrideContentType;
	}
}
