using System;
using System.ComponentModel;
using System.IO;
using System.Xml;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Spreadsheet
{
	// Token: 0x02000220 RID: 544
	[XmlType(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main", IsNullable = true)]
	public class CT_PivotDimension
	{
		// Token: 0x06001568 RID: 5480 RVA: 0x000333F8 File Offset: 0x000315F8
		public static CT_PivotDimension Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_PivotDimension ct_PivotDimension = new CT_PivotDimension();
			if (node.Attributes["measure"] != null)
			{
				ct_PivotDimension.measure = XmlHelper.ReadBool(node.Attributes["measure"]);
			}
			ct_PivotDimension.name = XmlHelper.ReadString(node.Attributes["name"]);
			ct_PivotDimension.uniqueName = XmlHelper.ReadString(node.Attributes["uniqueName"]);
			ct_PivotDimension.caption = XmlHelper.ReadString(node.Attributes["caption"]);
			return ct_PivotDimension;
		}

		// Token: 0x06001569 RID: 5481 RVA: 0x00033490 File Offset: 0x00031690
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "measure", this.measure);
			XmlHelper.WriteAttribute(sw, "name", this.name);
			XmlHelper.WriteAttribute(sw, "uniqueName", this.uniqueName);
			XmlHelper.WriteAttribute(sw, "caption", this.caption);
			sw.Write(">");
			sw.Write(string.Format("</{0}>", nodeName));
		}

		// Token: 0x0600156A RID: 5482 RVA: 0x0003350E File Offset: 0x0003170E
		public CT_PivotDimension()
		{
			this.measureField = false;
		}

		// Token: 0x17000818 RID: 2072
		// (get) Token: 0x0600156B RID: 5483 RVA: 0x0003351D File Offset: 0x0003171D
		// (set) Token: 0x0600156C RID: 5484 RVA: 0x00033525 File Offset: 0x00031725
		[DefaultValue(false)]
		[XmlAttribute]
		public bool measure
		{
			get
			{
				return this.measureField;
			}
			set
			{
				this.measureField = value;
			}
		}

		// Token: 0x17000819 RID: 2073
		// (get) Token: 0x0600156D RID: 5485 RVA: 0x0003352E File Offset: 0x0003172E
		// (set) Token: 0x0600156E RID: 5486 RVA: 0x00033536 File Offset: 0x00031736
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

		// Token: 0x1700081A RID: 2074
		// (get) Token: 0x0600156F RID: 5487 RVA: 0x0003353F File Offset: 0x0003173F
		// (set) Token: 0x06001570 RID: 5488 RVA: 0x00033547 File Offset: 0x00031747
		[XmlAttribute]
		public string uniqueName
		{
			get
			{
				return this.uniqueNameField;
			}
			set
			{
				this.uniqueNameField = value;
			}
		}

		// Token: 0x1700081B RID: 2075
		// (get) Token: 0x06001571 RID: 5489 RVA: 0x00033550 File Offset: 0x00031750
		// (set) Token: 0x06001572 RID: 5490 RVA: 0x00033558 File Offset: 0x00031758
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

		// Token: 0x04000B9D RID: 2973
		private bool measureField;

		// Token: 0x04000B9E RID: 2974
		private string nameField;

		// Token: 0x04000B9F RID: 2975
		private string uniqueNameField;

		// Token: 0x04000BA0 RID: 2976
		private string captionField;
	}
}
