using System;
using System.ComponentModel;
using System.IO;
using System.Xml;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Dml.Chart
{
	// Token: 0x02000015 RID: 21
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/chart", IsNullable = true)]
	[DesignerCategory("code")]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/chart")]
	[Serializable]
	public class CT_SizeRepresents
	{
		// Token: 0x060000BC RID: 188 RVA: 0x000036E7 File Offset: 0x000018E7
		public CT_SizeRepresents()
		{
			this.valField = ST_SizeRepresents.area;
		}

		// Token: 0x060000BD RID: 189 RVA: 0x000036F8 File Offset: 0x000018F8
		public static CT_SizeRepresents Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_SizeRepresents ct_SizeRepresents = new CT_SizeRepresents();
			if (node.Attributes["val"] != null)
			{
				ct_SizeRepresents.val = (ST_SizeRepresents)Enum.Parse(typeof(ST_SizeRepresents), node.Attributes["val"].Value);
			}
			return ct_SizeRepresents;
		}

		// Token: 0x060000BE RID: 190 RVA: 0x00003754 File Offset: 0x00001954
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<c:{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "val", this.val.ToString());
			sw.Write(">");
			sw.Write(string.Format("</c:{0}>", nodeName));
		}

		// Token: 0x1700004E RID: 78
		// (get) Token: 0x060000BF RID: 191 RVA: 0x000037A9 File Offset: 0x000019A9
		// (set) Token: 0x060000C0 RID: 192 RVA: 0x000037B1 File Offset: 0x000019B1
		[DefaultValue(ST_SizeRepresents.area)]
		[XmlAttribute]
		public ST_SizeRepresents val
		{
			get
			{
				return this.valField;
			}
			set
			{
				this.valField = value;
			}
		}

		// Token: 0x0400004F RID: 79
		private ST_SizeRepresents valField;
	}
}
