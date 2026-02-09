using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Xml;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Spreadsheet
{
	// Token: 0x0200023A RID: 570
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main", IsNullable = true)]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main")]
	public class CT_Formats
	{
		// Token: 0x0600178F RID: 6031 RVA: 0x00038938 File Offset: 0x00036B38
		public static CT_Formats Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_Formats ct_Formats = new CT_Formats();
			if (node.Attributes["count"] != null)
			{
				ct_Formats.count = XmlHelper.ReadUInt(node.Attributes["count"]);
			}
			ct_Formats.format = new List<CT_Format>();
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "format")
				{
					ct_Formats.format.Add(CT_Format.Parse(xmlNode, namespaceManager));
				}
			}
			return ct_Formats;
		}

		// Token: 0x06001790 RID: 6032 RVA: 0x000389F4 File Offset: 0x00036BF4
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "count", this.count);
			sw.Write(">");
			if (this.format != null)
			{
				foreach (CT_Format ct_Format in this.format)
				{
					ct_Format.Write(sw, "format");
				}
			}
			sw.Write(string.Format("</{0}>", nodeName));
		}

		// Token: 0x06001791 RID: 6033 RVA: 0x00038A94 File Offset: 0x00036C94
		public CT_Formats()
		{
			this.formatField = new List<CT_Format>();
			this.countField = 0U;
		}

		// Token: 0x170008FC RID: 2300
		// (get) Token: 0x06001792 RID: 6034 RVA: 0x00038AAE File Offset: 0x00036CAE
		// (set) Token: 0x06001793 RID: 6035 RVA: 0x00038AB6 File Offset: 0x00036CB6
		[XmlElement("format", Order = 0)]
		public List<CT_Format> format
		{
			get
			{
				return this.formatField;
			}
			set
			{
				this.formatField = value;
			}
		}

		// Token: 0x170008FD RID: 2301
		// (get) Token: 0x06001794 RID: 6036 RVA: 0x00038ABF File Offset: 0x00036CBF
		// (set) Token: 0x06001795 RID: 6037 RVA: 0x00038AC7 File Offset: 0x00036CC7
		[XmlAttribute]
		[DefaultValue(typeof(uint), "0")]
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

		// Token: 0x04000C9F RID: 3231
		private List<CT_Format> formatField;

		// Token: 0x04000CA0 RID: 3232
		private uint countField;
	}
}
