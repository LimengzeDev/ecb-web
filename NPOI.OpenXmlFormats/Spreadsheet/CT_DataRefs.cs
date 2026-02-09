using System;
using System.Collections.Generic;
using System.IO;
using System.Xml;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Spreadsheet
{
	// Token: 0x020004F5 RID: 1269
	[XmlType(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main")]
	[Serializable]
	public class CT_DataRefs
	{
		// Token: 0x06003220 RID: 12832 RVA: 0x0007E161 File Offset: 0x0007C361
		public CT_DataRefs()
		{
			this.dataRefField = new List<CT_DataRef>();
		}

		// Token: 0x17001254 RID: 4692
		// (get) Token: 0x06003221 RID: 12833 RVA: 0x0007E174 File Offset: 0x0007C374
		// (set) Token: 0x06003222 RID: 12834 RVA: 0x0007E17C File Offset: 0x0007C37C
		public List<CT_DataRef> dataRef
		{
			get
			{
				return this.dataRefField;
			}
			set
			{
				this.dataRefField = value;
			}
		}

		// Token: 0x17001255 RID: 4693
		// (get) Token: 0x06003223 RID: 12835 RVA: 0x0007E185 File Offset: 0x0007C385
		// (set) Token: 0x06003224 RID: 12836 RVA: 0x0007E18D File Offset: 0x0007C38D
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

		// Token: 0x17001256 RID: 4694
		// (get) Token: 0x06003225 RID: 12837 RVA: 0x0007E196 File Offset: 0x0007C396
		// (set) Token: 0x06003226 RID: 12838 RVA: 0x0007E19E File Offset: 0x0007C39E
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

		// Token: 0x06003227 RID: 12839 RVA: 0x0007E1A8 File Offset: 0x0007C3A8
		public static CT_DataRefs Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_DataRefs ct_DataRefs = new CT_DataRefs();
			ct_DataRefs.count = XmlHelper.ReadUInt(node.Attributes["count"]);
			ct_DataRefs.dataRef = new List<CT_DataRef>();
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "dataRef")
				{
					ct_DataRefs.dataRef.Add(CT_DataRef.Parse(xmlNode, namespaceManager));
				}
			}
			return ct_DataRefs;
		}

		// Token: 0x06003228 RID: 12840 RVA: 0x0007E250 File Offset: 0x0007C450
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "count", this.count);
			sw.Write(">");
			if (this.dataRef != null)
			{
				foreach (CT_DataRef ct_DataRef in this.dataRef)
				{
					ct_DataRef.Write(sw, "dataRef");
				}
			}
			sw.Write(string.Format("</{0}>", nodeName));
		}

		// Token: 0x04002008 RID: 8200
		private List<CT_DataRef> dataRefField;

		// Token: 0x04002009 RID: 8201
		private uint countField;

		// Token: 0x0400200A RID: 8202
		private bool countFieldSpecified;
	}
}
