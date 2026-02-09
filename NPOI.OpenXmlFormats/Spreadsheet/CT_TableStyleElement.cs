using System;
using System.ComponentModel;
using System.IO;
using System.Xml;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Spreadsheet
{
	// Token: 0x0200025B RID: 603
	public class CT_TableStyleElement
	{
		// Token: 0x0600195F RID: 6495 RVA: 0x0003CE1D File Offset: 0x0003B01D
		public CT_TableStyleElement()
		{
			this.sizeField = 1U;
		}

		// Token: 0x06001960 RID: 6496 RVA: 0x0003CE2C File Offset: 0x0003B02C
		public static CT_TableStyleElement Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_TableStyleElement ct_TableStyleElement = new CT_TableStyleElement();
			if (node.Attributes["type"] != null)
			{
				ct_TableStyleElement.type = (ST_TableStyleType)Enum.Parse(typeof(ST_TableStyleType), node.Attributes["type"].Value);
			}
			ct_TableStyleElement.size = XmlHelper.ReadUInt(node.Attributes["size"]);
			ct_TableStyleElement.dxfId = XmlHelper.ReadUInt(node.Attributes["dxfId"]);
			return ct_TableStyleElement;
		}

		// Token: 0x06001961 RID: 6497 RVA: 0x0003CEBC File Offset: 0x0003B0BC
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "type", this.type.ToString());
			XmlHelper.WriteAttribute(sw, "size", this.size);
			XmlHelper.WriteAttribute(sw, "dxfId", this.dxfId);
			sw.Write(">");
			sw.Write(string.Format("</{0}>", nodeName));
		}

		// Token: 0x170009B7 RID: 2487
		// (get) Token: 0x06001962 RID: 6498 RVA: 0x0003CF33 File Offset: 0x0003B133
		// (set) Token: 0x06001963 RID: 6499 RVA: 0x0003CF3B File Offset: 0x0003B13B
		[XmlAttribute]
		public ST_TableStyleType type
		{
			get
			{
				return this.typeField;
			}
			set
			{
				this.typeField = value;
			}
		}

		// Token: 0x170009B8 RID: 2488
		// (get) Token: 0x06001964 RID: 6500 RVA: 0x0003CF44 File Offset: 0x0003B144
		// (set) Token: 0x06001965 RID: 6501 RVA: 0x0003CF4C File Offset: 0x0003B14C
		[DefaultValue(typeof(uint), "1")]
		public uint size
		{
			get
			{
				return this.sizeField;
			}
			set
			{
				this.sizeField = value;
			}
		}

		// Token: 0x170009B9 RID: 2489
		// (get) Token: 0x06001966 RID: 6502 RVA: 0x0003CF55 File Offset: 0x0003B155
		// (set) Token: 0x06001967 RID: 6503 RVA: 0x0003CF5D File Offset: 0x0003B15D
		[XmlAttribute]
		public uint dxfId
		{
			get
			{
				return this.dxfIdField;
			}
			set
			{
				this.dxfIdField = value;
			}
		}

		// Token: 0x170009BA RID: 2490
		// (get) Token: 0x06001968 RID: 6504 RVA: 0x0003CF66 File Offset: 0x0003B166
		// (set) Token: 0x06001969 RID: 6505 RVA: 0x0003CF6E File Offset: 0x0003B16E
		[XmlIgnore]
		public bool dxfIdSpecified
		{
			get
			{
				return this.dxfIdFieldSpecified;
			}
			set
			{
				this.dxfIdFieldSpecified = value;
			}
		}

		// Token: 0x04000DC8 RID: 3528
		private ST_TableStyleType typeField;

		// Token: 0x04000DC9 RID: 3529
		private uint sizeField;

		// Token: 0x04000DCA RID: 3530
		private uint dxfIdField;

		// Token: 0x04000DCB RID: 3531
		private bool dxfIdFieldSpecified;
	}
}
