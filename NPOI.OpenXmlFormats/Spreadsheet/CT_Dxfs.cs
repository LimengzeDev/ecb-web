using System;
using System.Collections.Generic;
using System.IO;
using System.Xml;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Spreadsheet
{
	// Token: 0x02000251 RID: 593
	public class CT_Dxfs
	{
		// Token: 0x0600188C RID: 6284 RVA: 0x0003B1C4 File Offset: 0x000393C4
		public static CT_Dxfs Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_Dxfs ct_Dxfs = new CT_Dxfs();
			ct_Dxfs.count = XmlHelper.ReadUInt(node.Attributes["count"]);
			ct_Dxfs.dxf = new List<CT_Dxf>();
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "dxf")
				{
					ct_Dxfs.dxf.Add(CT_Dxf.Parse(xmlNode, namespaceManager));
				}
			}
			return ct_Dxfs;
		}

		// Token: 0x0600188D RID: 6285 RVA: 0x0003B26C File Offset: 0x0003946C
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "count", this.count, true);
			sw.Write(">");
			if (this.dxf != null)
			{
				foreach (CT_Dxf ct_Dxf in this.dxf)
				{
					ct_Dxf.Write(sw, "dxf");
				}
			}
			sw.Write(string.Format("</{0}>", nodeName));
		}

		// Token: 0x1700095E RID: 2398
		// (get) Token: 0x0600188F RID: 6287 RVA: 0x0003B318 File Offset: 0x00039518
		// (set) Token: 0x06001890 RID: 6288 RVA: 0x0003B320 File Offset: 0x00039520
		[XmlElement]
		public List<CT_Dxf> dxf
		{
			get
			{
				return this.dxfField;
			}
			set
			{
				this.dxfField = value;
			}
		}

		// Token: 0x1700095F RID: 2399
		// (get) Token: 0x06001891 RID: 6289 RVA: 0x0003B329 File Offset: 0x00039529
		// (set) Token: 0x06001892 RID: 6290 RVA: 0x0003B331 File Offset: 0x00039531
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

		// Token: 0x17000960 RID: 2400
		// (get) Token: 0x06001893 RID: 6291 RVA: 0x0003B33A File Offset: 0x0003953A
		// (set) Token: 0x06001894 RID: 6292 RVA: 0x0003B342 File Offset: 0x00039542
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

		// Token: 0x04000D52 RID: 3410
		private List<CT_Dxf> dxfField;

		// Token: 0x04000D53 RID: 3411
		private uint countField;

		// Token: 0x04000D54 RID: 3412
		private bool countFieldSpecified;
	}
}
