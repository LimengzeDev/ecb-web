using System;
using System.Collections.Generic;
using System.IO;
using System.Xml;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Spreadsheet
{
	// Token: 0x02000294 RID: 660
	[XmlType(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main")]
	[Serializable]
	public class CT_SmartTagTypes
	{
		// Token: 0x06001E2D RID: 7725 RVA: 0x00047DE4 File Offset: 0x00045FE4
		public static CT_SmartTagTypes Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_SmartTagTypes ct_SmartTagTypes = new CT_SmartTagTypes();
			ct_SmartTagTypes.smartTagType = new List<CT_SmartTagType>();
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "smartTagType")
				{
					ct_SmartTagTypes.smartTagType.Add(CT_SmartTagType.Parse(xmlNode, namespaceManager));
				}
			}
			return ct_SmartTagTypes;
		}

		// Token: 0x06001E2E RID: 7726 RVA: 0x00047E74 File Offset: 0x00046074
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<{0}", nodeName));
			sw.Write(">");
			if (this.smartTagType != null)
			{
				foreach (CT_SmartTagType ct_SmartTagType in this.smartTagType)
				{
					ct_SmartTagType.Write(sw, "smartTagType");
				}
			}
			sw.Write(string.Format("</{0}>", nodeName));
		}

		// Token: 0x17000B2C RID: 2860
		// (get) Token: 0x06001E2F RID: 7727 RVA: 0x00047F04 File Offset: 0x00046104
		// (set) Token: 0x06001E30 RID: 7728 RVA: 0x00047F0C File Offset: 0x0004610C
		[XmlElement]
		public List<CT_SmartTagType> smartTagType
		{
			get
			{
				return this.smartTagTypeField;
			}
			set
			{
				this.smartTagTypeField = value;
			}
		}

		// Token: 0x04000F61 RID: 3937
		private List<CT_SmartTagType> smartTagTypeField;
	}
}
