using System;
using System.Collections.Generic;
using System.IO;
using System.Xml;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Spreadsheet
{
	// Token: 0x02000530 RID: 1328
	[XmlType(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main")]
	[Serializable]
	public class CT_ProtectedRanges
	{
		// Token: 0x060034EF RID: 13551 RVA: 0x00084A30 File Offset: 0x00082C30
		public static CT_ProtectedRanges Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_ProtectedRanges ct_ProtectedRanges = new CT_ProtectedRanges();
			ct_ProtectedRanges.protectedRange = new List<CT_ProtectedRange>();
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "protectedRange")
				{
					ct_ProtectedRanges.protectedRange.Add(CT_ProtectedRange.Parse(xmlNode, namespaceManager));
				}
			}
			return ct_ProtectedRanges;
		}

		// Token: 0x060034F0 RID: 13552 RVA: 0x00084AC0 File Offset: 0x00082CC0
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<{0}", nodeName));
			sw.Write(">");
			if (this.protectedRange != null)
			{
				foreach (CT_ProtectedRange ct_ProtectedRange in this.protectedRange)
				{
					ct_ProtectedRange.Write(sw, "protectedRange");
				}
			}
			sw.Write(string.Format("</{0}>", nodeName));
		}

		// Token: 0x17001374 RID: 4980
		// (get) Token: 0x060034F2 RID: 13554 RVA: 0x00084B58 File Offset: 0x00082D58
		// (set) Token: 0x060034F3 RID: 13555 RVA: 0x00084B60 File Offset: 0x00082D60
		public List<CT_ProtectedRange> protectedRange
		{
			get
			{
				return this.protectedRangeField;
			}
			set
			{
				this.protectedRangeField = value;
			}
		}

		// Token: 0x0400219B RID: 8603
		private List<CT_ProtectedRange> protectedRangeField;
	}
}
