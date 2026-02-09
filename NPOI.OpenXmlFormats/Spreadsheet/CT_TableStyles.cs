using System;
using System.Collections.Generic;
using System.IO;
using System.Xml;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Spreadsheet
{
	// Token: 0x02000259 RID: 601
	public class CT_TableStyles
	{
		// Token: 0x06001952 RID: 6482 RVA: 0x0003CC1C File Offset: 0x0003AE1C
		public static CT_TableStyles Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_TableStyles ct_TableStyles = new CT_TableStyles();
			ct_TableStyles.count = XmlHelper.ReadUInt(node.Attributes["count"]);
			ct_TableStyles.defaultTableStyle = XmlHelper.ReadString(node.Attributes["defaultTableStyle"]);
			ct_TableStyles.defaultPivotStyle = XmlHelper.ReadString(node.Attributes["defaultPivotStyle"]);
			ct_TableStyles.tableStyle = new List<CT_TableStyle>();
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "tableStyle")
				{
					ct_TableStyles.tableStyle.Add(CT_TableStyle.Parse(xmlNode, namespaceManager));
				}
			}
			return ct_TableStyles;
		}

		// Token: 0x06001953 RID: 6483 RVA: 0x0003CCFC File Offset: 0x0003AEFC
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "count", this.count, true);
			XmlHelper.WriteAttribute(sw, "defaultTableStyle", this.defaultTableStyle);
			XmlHelper.WriteAttribute(sw, "defaultPivotStyle", this.defaultPivotStyle);
			sw.Write(">");
			if (this.tableStyle != null)
			{
				foreach (CT_TableStyle ct_TableStyle in this.tableStyle)
				{
					ct_TableStyle.Write(sw, "tableStyle");
				}
			}
			sw.Write(string.Format("</{0}>", nodeName));
		}

		// Token: 0x170009B2 RID: 2482
		// (get) Token: 0x06001955 RID: 6485 RVA: 0x0003CDC8 File Offset: 0x0003AFC8
		// (set) Token: 0x06001956 RID: 6486 RVA: 0x0003CDD0 File Offset: 0x0003AFD0
		[XmlElement]
		public List<CT_TableStyle> tableStyle
		{
			get
			{
				return this.tableStyleField;
			}
			set
			{
				this.tableStyleField = value;
			}
		}

		// Token: 0x170009B3 RID: 2483
		// (get) Token: 0x06001957 RID: 6487 RVA: 0x0003CDD9 File Offset: 0x0003AFD9
		// (set) Token: 0x06001958 RID: 6488 RVA: 0x0003CDE1 File Offset: 0x0003AFE1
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

		// Token: 0x170009B4 RID: 2484
		// (get) Token: 0x06001959 RID: 6489 RVA: 0x0003CDEA File Offset: 0x0003AFEA
		// (set) Token: 0x0600195A RID: 6490 RVA: 0x0003CDF2 File Offset: 0x0003AFF2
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

		// Token: 0x170009B5 RID: 2485
		// (get) Token: 0x0600195B RID: 6491 RVA: 0x0003CDFB File Offset: 0x0003AFFB
		// (set) Token: 0x0600195C RID: 6492 RVA: 0x0003CE03 File Offset: 0x0003B003
		public string defaultTableStyle
		{
			get
			{
				return this.defaultTableStyleField;
			}
			set
			{
				this.defaultTableStyleField = value;
			}
		}

		// Token: 0x170009B6 RID: 2486
		// (get) Token: 0x0600195D RID: 6493 RVA: 0x0003CE0C File Offset: 0x0003B00C
		// (set) Token: 0x0600195E RID: 6494 RVA: 0x0003CE14 File Offset: 0x0003B014
		public string defaultPivotStyle
		{
			get
			{
				return this.defaultPivotStyleField;
			}
			set
			{
				this.defaultPivotStyleField = value;
			}
		}

		// Token: 0x04000DA6 RID: 3494
		private List<CT_TableStyle> tableStyleField;

		// Token: 0x04000DA7 RID: 3495
		private uint countField;

		// Token: 0x04000DA8 RID: 3496
		private bool countFieldSpecified;

		// Token: 0x04000DA9 RID: 3497
		private string defaultTableStyleField;

		// Token: 0x04000DAA RID: 3498
		private string defaultPivotStyleField;
	}
}
