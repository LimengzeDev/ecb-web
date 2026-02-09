using System;
using System.Collections.Generic;
using System.IO;
using System.Xml;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Spreadsheet
{
	// Token: 0x02000291 RID: 657
	[XmlType(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main")]
	[Serializable]
	public class CT_DefinedNames
	{
		// Token: 0x06001E18 RID: 7704 RVA: 0x000479F4 File Offset: 0x00045BF4
		public static CT_DefinedNames Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_DefinedNames ct_DefinedNames = new CT_DefinedNames();
			ct_DefinedNames.definedName = new List<CT_DefinedName>();
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "definedName")
				{
					ct_DefinedNames.definedName.Add(CT_DefinedName.Parse(xmlNode, namespaceManager));
				}
			}
			return ct_DefinedNames;
		}

		// Token: 0x06001E19 RID: 7705 RVA: 0x00047A84 File Offset: 0x00045C84
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<{0}", nodeName));
			sw.Write(">");
			if (this.definedName != null)
			{
				foreach (CT_DefinedName ct_DefinedName in this.definedName)
				{
					ct_DefinedName.Write(sw, "definedName");
				}
			}
			sw.Write(string.Format("</{0}>", nodeName));
		}

		// Token: 0x06001E1A RID: 7706 RVA: 0x00047B14 File Offset: 0x00045D14
		public CT_DefinedName AddNewDefinedName()
		{
			if (this.definedNameField == null)
			{
				this.definedNameField = new List<CT_DefinedName>();
			}
			CT_DefinedName ct_DefinedName = new CT_DefinedName();
			this.definedNameField.Add(ct_DefinedName);
			return ct_DefinedName;
		}

		// Token: 0x06001E1B RID: 7707 RVA: 0x00047B47 File Offset: 0x00045D47
		public void SetDefinedNameArray(List<CT_DefinedName> array)
		{
			this.definedNameField = array;
		}

		// Token: 0x17000B28 RID: 2856
		// (get) Token: 0x06001E1C RID: 7708 RVA: 0x00047B50 File Offset: 0x00045D50
		// (set) Token: 0x06001E1D RID: 7709 RVA: 0x00047B58 File Offset: 0x00045D58
		[XmlElement]
		public List<CT_DefinedName> definedName
		{
			get
			{
				return this.definedNameField;
			}
			set
			{
				this.definedNameField = value;
			}
		}

		// Token: 0x04000F5D RID: 3933
		private List<CT_DefinedName> definedNameField;
	}
}
