using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Xml;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Spreadsheet
{
	// Token: 0x02000257 RID: 599
	public class CT_TableStyle
	{
		// Token: 0x0600192E RID: 6446 RVA: 0x0003C7C4 File Offset: 0x0003A9C4
		public CT_TableStyle()
		{
			this.pivotField = true;
			this.tableField = true;
		}

		// Token: 0x0600192F RID: 6447 RVA: 0x0003C7DC File Offset: 0x0003A9DC
		public static CT_TableStyle Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_TableStyle ct_TableStyle = new CT_TableStyle();
			ct_TableStyle.name = XmlHelper.ReadString(node.Attributes["name"]);
			ct_TableStyle.pivot = XmlHelper.ReadBool(node.Attributes["pivot"]);
			ct_TableStyle.table = XmlHelper.ReadBool(node.Attributes["table"]);
			ct_TableStyle.count = XmlHelper.ReadUInt(node.Attributes["count"]);
			ct_TableStyle.tableStyleElement = new List<CT_TableStyleElement>();
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "tableStyleElement")
				{
					ct_TableStyle.tableStyleElement.Add(CT_TableStyleElement.Parse(xmlNode, namespaceManager));
				}
			}
			return ct_TableStyle;
		}

		// Token: 0x06001930 RID: 6448 RVA: 0x0003C8D8 File Offset: 0x0003AAD8
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "name", this.name);
			XmlHelper.WriteAttribute(sw, "pivot", this.pivot);
			XmlHelper.WriteAttribute(sw, "table", this.table);
			XmlHelper.WriteAttribute(sw, "count", this.count);
			sw.Write(">");
			if (this.tableStyleElement != null)
			{
				foreach (CT_TableStyleElement ct_TableStyleElement in this.tableStyleElement)
				{
					ct_TableStyleElement.Write(sw, "tableStyleElement");
				}
			}
			sw.Write(string.Format("</{0}>", nodeName));
		}

		// Token: 0x170009A3 RID: 2467
		// (get) Token: 0x06001931 RID: 6449 RVA: 0x0003C9AC File Offset: 0x0003ABAC
		// (set) Token: 0x06001932 RID: 6450 RVA: 0x0003C9B4 File Offset: 0x0003ABB4
		[XmlElement]
		public List<CT_TableStyleElement> tableStyleElement
		{
			get
			{
				return this.tableStyleElementField;
			}
			set
			{
				this.tableStyleElementField = value;
			}
		}

		// Token: 0x170009A4 RID: 2468
		// (get) Token: 0x06001933 RID: 6451 RVA: 0x0003C9BD File Offset: 0x0003ABBD
		// (set) Token: 0x06001934 RID: 6452 RVA: 0x0003C9C5 File Offset: 0x0003ABC5
		[XmlAttribute]
		public string name
		{
			get
			{
				return this.nameField;
			}
			set
			{
				this.nameField = value;
			}
		}

		// Token: 0x170009A5 RID: 2469
		// (get) Token: 0x06001935 RID: 6453 RVA: 0x0003C9CE File Offset: 0x0003ABCE
		// (set) Token: 0x06001936 RID: 6454 RVA: 0x0003C9D6 File Offset: 0x0003ABD6
		[XmlAttribute]
		[DefaultValue(true)]
		public bool pivot
		{
			get
			{
				return this.pivotField;
			}
			set
			{
				this.pivotField = value;
			}
		}

		// Token: 0x170009A6 RID: 2470
		// (get) Token: 0x06001937 RID: 6455 RVA: 0x0003C9DF File Offset: 0x0003ABDF
		// (set) Token: 0x06001938 RID: 6456 RVA: 0x0003C9E7 File Offset: 0x0003ABE7
		[XmlAttribute]
		[DefaultValue(true)]
		public bool table
		{
			get
			{
				return this.tableField;
			}
			set
			{
				this.tableField = value;
			}
		}

		// Token: 0x170009A7 RID: 2471
		// (get) Token: 0x06001939 RID: 6457 RVA: 0x0003C9F0 File Offset: 0x0003ABF0
		// (set) Token: 0x0600193A RID: 6458 RVA: 0x0003C9F8 File Offset: 0x0003ABF8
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

		// Token: 0x170009A8 RID: 2472
		// (get) Token: 0x0600193B RID: 6459 RVA: 0x0003CA01 File Offset: 0x0003AC01
		// (set) Token: 0x0600193C RID: 6460 RVA: 0x0003CA09 File Offset: 0x0003AC09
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

		// Token: 0x04000D97 RID: 3479
		private List<CT_TableStyleElement> tableStyleElementField;

		// Token: 0x04000D98 RID: 3480
		private string nameField;

		// Token: 0x04000D99 RID: 3481
		private bool pivotField;

		// Token: 0x04000D9A RID: 3482
		private bool tableField;

		// Token: 0x04000D9B RID: 3483
		private uint countField;

		// Token: 0x04000D9C RID: 3484
		private bool countFieldSpecified;
	}
}
