using System;
using System.Collections.Generic;
using System.IO;
using System.Xml;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Spreadsheet
{
	// Token: 0x02000221 RID: 545
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main", IsNullable = true)]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main")]
	public class CT_MeasureGroups
	{
		// Token: 0x06001573 RID: 5491 RVA: 0x00033564 File Offset: 0x00031764
		public static CT_MeasureGroups Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_MeasureGroups ct_MeasureGroups = new CT_MeasureGroups();
			if (node.Attributes["count"] != null)
			{
				ct_MeasureGroups.count = XmlHelper.ReadUInt(node.Attributes["count"]);
			}
			ct_MeasureGroups.measureGroup = new List<CT_MeasureGroup>();
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "measureGroup")
				{
					ct_MeasureGroups.measureGroup.Add(CT_MeasureGroup.Parse(xmlNode, namespaceManager));
				}
			}
			return ct_MeasureGroups;
		}

		// Token: 0x06001574 RID: 5492 RVA: 0x00033620 File Offset: 0x00031820
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "count", this.count);
			sw.Write(">");
			if (this.measureGroup != null)
			{
				foreach (CT_MeasureGroup ct_MeasureGroup in this.measureGroup)
				{
					ct_MeasureGroup.Write(sw, "measureGroup");
				}
			}
			sw.Write(string.Format("</{0}>", nodeName));
		}

		// Token: 0x06001575 RID: 5493 RVA: 0x000336C0 File Offset: 0x000318C0
		public CT_MeasureGroups()
		{
			this.measureGroupField = new List<CT_MeasureGroup>();
		}

		// Token: 0x1700081C RID: 2076
		// (get) Token: 0x06001576 RID: 5494 RVA: 0x000336D3 File Offset: 0x000318D3
		// (set) Token: 0x06001577 RID: 5495 RVA: 0x000336DB File Offset: 0x000318DB
		[XmlElement("measureGroup", Order = 0)]
		public List<CT_MeasureGroup> measureGroup
		{
			get
			{
				return this.measureGroupField;
			}
			set
			{
				this.measureGroupField = value;
			}
		}

		// Token: 0x1700081D RID: 2077
		// (get) Token: 0x06001578 RID: 5496 RVA: 0x000336E4 File Offset: 0x000318E4
		// (set) Token: 0x06001579 RID: 5497 RVA: 0x000336EC File Offset: 0x000318EC
		[XmlAttribute]
		public uint count
		{
			get
			{
				return this.countField;
			}
			set
			{
				this.countField = value;
			}
		}

		// Token: 0x1700081E RID: 2078
		// (get) Token: 0x0600157A RID: 5498 RVA: 0x000336F5 File Offset: 0x000318F5
		// (set) Token: 0x0600157B RID: 5499 RVA: 0x000336FD File Offset: 0x000318FD
		[XmlIgnore]
		public bool countSpecified
		{
			get
			{
				return this.countFieldSpecified;
			}
			set
			{
				this.countFieldSpecified = value;
			}
		}

		// Token: 0x04000BA1 RID: 2977
		private List<CT_MeasureGroup> measureGroupField;

		// Token: 0x04000BA2 RID: 2978
		private uint countField;

		// Token: 0x04000BA3 RID: 2979
		private bool countFieldSpecified;
	}
}
