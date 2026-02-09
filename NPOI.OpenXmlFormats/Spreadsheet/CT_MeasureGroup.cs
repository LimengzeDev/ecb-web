using System;
using System.IO;
using System.Xml;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Spreadsheet
{
	// Token: 0x02000222 RID: 546
	[XmlType(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main", IsNullable = true)]
	public class CT_MeasureGroup
	{
		// Token: 0x0600157C RID: 5500 RVA: 0x00033708 File Offset: 0x00031908
		public static CT_MeasureGroup Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			return new CT_MeasureGroup
			{
				name = XmlHelper.ReadString(node.Attributes["name"]),
				caption = XmlHelper.ReadString(node.Attributes["caption"])
			};
		}

		// Token: 0x0600157D RID: 5501 RVA: 0x00033758 File Offset: 0x00031958
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "name", this.name);
			XmlHelper.WriteAttribute(sw, "caption", this.caption);
			sw.Write(">");
			sw.Write(string.Format("</{0}>", nodeName));
		}

		// Token: 0x1700081F RID: 2079
		// (get) Token: 0x0600157E RID: 5502 RVA: 0x000337B4 File Offset: 0x000319B4
		// (set) Token: 0x0600157F RID: 5503 RVA: 0x000337BC File Offset: 0x000319BC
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

		// Token: 0x17000820 RID: 2080
		// (get) Token: 0x06001580 RID: 5504 RVA: 0x000337C5 File Offset: 0x000319C5
		// (set) Token: 0x06001581 RID: 5505 RVA: 0x000337CD File Offset: 0x000319CD
		[XmlAttribute]
		public string caption
		{
			get
			{
				return this.captionField;
			}
			set
			{
				this.captionField = value;
			}
		}

		// Token: 0x04000BA4 RID: 2980
		private string nameField;

		// Token: 0x04000BA5 RID: 2981
		private string captionField;
	}
}
