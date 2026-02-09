using System;
using System.Collections.Generic;
using System.IO;
using System.Xml;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Spreadsheet
{
	// Token: 0x0200029A RID: 666
	[XmlType(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main")]
	[Serializable]
	public class CT_WebPublishObjects
	{
		// Token: 0x06001E65 RID: 7781 RVA: 0x000485D0 File Offset: 0x000467D0
		public static CT_WebPublishObjects Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_WebPublishObjects ct_WebPublishObjects = new CT_WebPublishObjects();
			ct_WebPublishObjects.count = XmlHelper.ReadUInt(node.Attributes["count"]);
			ct_WebPublishObjects.countSpecified = (node.Attributes["count"] != null);
			ct_WebPublishObjects.webPublishObject = new List<CT_WebPublishObject>();
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "webPublishObject")
				{
					ct_WebPublishObjects.webPublishObject.Add(CT_WebPublishObject.Parse(xmlNode, namespaceManager));
				}
			}
			return ct_WebPublishObjects;
		}

		// Token: 0x06001E66 RID: 7782 RVA: 0x00048694 File Offset: 0x00046894
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "count", this.count);
			sw.Write(">");
			if (this.webPublishObject != null)
			{
				foreach (CT_WebPublishObject ct_WebPublishObject in this.webPublishObject)
				{
					ct_WebPublishObject.Write(sw, "webPublishObject");
				}
			}
			sw.Write(string.Format("</{0}>", nodeName));
		}

		// Token: 0x17000B41 RID: 2881
		// (get) Token: 0x06001E68 RID: 7784 RVA: 0x0004873C File Offset: 0x0004693C
		// (set) Token: 0x06001E69 RID: 7785 RVA: 0x00048744 File Offset: 0x00046944
		[XmlElement]
		public List<CT_WebPublishObject> webPublishObject
		{
			get
			{
				return this.webPublishObjectField;
			}
			set
			{
				this.webPublishObjectField = value;
			}
		}

		// Token: 0x17000B42 RID: 2882
		// (get) Token: 0x06001E6A RID: 7786 RVA: 0x0004874D File Offset: 0x0004694D
		// (set) Token: 0x06001E6B RID: 7787 RVA: 0x00048755 File Offset: 0x00046955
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

		// Token: 0x17000B43 RID: 2883
		// (get) Token: 0x06001E6C RID: 7788 RVA: 0x0004875E File Offset: 0x0004695E
		// (set) Token: 0x06001E6D RID: 7789 RVA: 0x00048766 File Offset: 0x00046966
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

		// Token: 0x04000F82 RID: 3970
		private List<CT_WebPublishObject> webPublishObjectField;

		// Token: 0x04000F83 RID: 3971
		private uint countField;

		// Token: 0x04000F84 RID: 3972
		private bool countFieldSpecified;
	}
}
