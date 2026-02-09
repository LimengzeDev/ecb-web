using System;
using System.Collections.Generic;
using System.IO;
using System.Xml;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Spreadsheet
{
	// Token: 0x0200028F RID: 655
	[XmlType(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main")]
	[Serializable]
	public class CT_ExternalReferences
	{
		// Token: 0x06001DE9 RID: 7657 RVA: 0x000473D0 File Offset: 0x000455D0
		public static CT_ExternalReferences Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_ExternalReferences ct_ExternalReferences = new CT_ExternalReferences();
			ct_ExternalReferences.externalReference = new List<CT_ExternalReference>();
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "externalReference")
				{
					ct_ExternalReferences.externalReference.Add(CT_ExternalReference.Parse(xmlNode, namespaceManager));
				}
			}
			return ct_ExternalReferences;
		}

		// Token: 0x06001DEA RID: 7658 RVA: 0x00047460 File Offset: 0x00045660
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<{0}", nodeName));
			sw.Write(">");
			if (this.externalReference != null)
			{
				foreach (CT_ExternalReference ct_ExternalReference in this.externalReference)
				{
					ct_ExternalReference.Write(sw, "externalReference");
				}
			}
			sw.Write(string.Format("</{0}>", nodeName));
		}

		// Token: 0x17000B15 RID: 2837
		// (get) Token: 0x06001DEC RID: 7660 RVA: 0x000474F8 File Offset: 0x000456F8
		// (set) Token: 0x06001DED RID: 7661 RVA: 0x00047500 File Offset: 0x00045700
		[XmlElement]
		public List<CT_ExternalReference> externalReference
		{
			get
			{
				return this.externalReferenceField;
			}
			set
			{
				this.externalReferenceField = value;
			}
		}

		// Token: 0x04000F4A RID: 3914
		private List<CT_ExternalReference> externalReferenceField;
	}
}
