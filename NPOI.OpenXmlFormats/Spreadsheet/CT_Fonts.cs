using System;
using System.Collections.Generic;
using System.IO;
using System.Xml;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Spreadsheet
{
	// Token: 0x02000274 RID: 628
	[XmlType(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main")]
	[XmlRoot(ElementName = "fonts", Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main", IsNullable = false)]
	public class CT_Fonts
	{
		// Token: 0x06001B5E RID: 7006 RVA: 0x00041968 File Offset: 0x0003FB68
		public static CT_Fonts Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_Fonts ct_Fonts = new CT_Fonts();
			ct_Fonts.count = XmlHelper.ReadUInt(node.Attributes["count"]);
			ct_Fonts.font = new List<CT_Font>();
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "font")
				{
					ct_Fonts.font.Add(CT_Font.Parse(xmlNode, namespaceManager));
				}
			}
			return ct_Fonts;
		}

		// Token: 0x06001B5F RID: 7007 RVA: 0x00041A10 File Offset: 0x0003FC10
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "count", this.count);
			sw.Write(">");
			if (this.font != null)
			{
				foreach (CT_Font ct_Font in this.font)
				{
					ct_Font.Write(sw, "font");
				}
			}
			sw.Write(string.Format("</{0}>", nodeName));
		}

		// Token: 0x06001B60 RID: 7008 RVA: 0x00041AB0 File Offset: 0x0003FCB0
		public void SetFontArray(List<CT_Font> array)
		{
			this.fontField = array;
		}

		// Token: 0x17000A44 RID: 2628
		// (get) Token: 0x06001B61 RID: 7009 RVA: 0x00041AB9 File Offset: 0x0003FCB9
		// (set) Token: 0x06001B62 RID: 7010 RVA: 0x00041AC1 File Offset: 0x0003FCC1
		[XmlElement]
		public List<CT_Font> font
		{
			get
			{
				return this.fontField;
			}
			set
			{
				this.fontField = value;
			}
		}

		// Token: 0x17000A45 RID: 2629
		// (get) Token: 0x06001B63 RID: 7011 RVA: 0x00041ACA File Offset: 0x0003FCCA
		// (set) Token: 0x06001B64 RID: 7012 RVA: 0x00041AD2 File Offset: 0x0003FCD2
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

		// Token: 0x17000A46 RID: 2630
		// (get) Token: 0x06001B65 RID: 7013 RVA: 0x00041ADB File Offset: 0x0003FCDB
		// (set) Token: 0x06001B66 RID: 7014 RVA: 0x00041AE3 File Offset: 0x0003FCE3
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

		// Token: 0x04000E63 RID: 3683
		private List<CT_Font> fontField;

		// Token: 0x04000E64 RID: 3684
		private uint countField;

		// Token: 0x04000E65 RID: 3685
		private bool countFieldSpecified;
	}
}
