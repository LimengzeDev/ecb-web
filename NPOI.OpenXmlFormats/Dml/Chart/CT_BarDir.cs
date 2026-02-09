using System;
using System.ComponentModel;
using System.IO;
using System.Xml;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Dml.Chart
{
	// Token: 0x0200001B RID: 27
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/chart")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/chart", IsNullable = true)]
	[DesignerCategory("code")]
	[Serializable]
	public class CT_BarDir
	{
		// Token: 0x06000111 RID: 273 RVA: 0x00004782 File Offset: 0x00002982
		public CT_BarDir()
		{
			this.valField = ST_BarDir.col;
		}

		// Token: 0x06000112 RID: 274 RVA: 0x00004794 File Offset: 0x00002994
		public static CT_BarDir Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_BarDir ct_BarDir = new CT_BarDir();
			if (node.Attributes["val"] != null)
			{
				ct_BarDir.val = (ST_BarDir)Enum.Parse(typeof(ST_BarDir), node.Attributes["val"].Value);
			}
			return ct_BarDir;
		}

		// Token: 0x06000113 RID: 275 RVA: 0x000047F0 File Offset: 0x000029F0
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<c:{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "val", this.val.ToString());
			sw.Write(">");
			sw.Write(string.Format("</c:{0}>", nodeName));
		}

		// Token: 0x17000071 RID: 113
		// (get) Token: 0x06000114 RID: 276 RVA: 0x00004845 File Offset: 0x00002A45
		// (set) Token: 0x06000115 RID: 277 RVA: 0x0000484D File Offset: 0x00002A4D
		[DefaultValue(ST_BarDir.col)]
		[XmlAttribute]
		public ST_BarDir val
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

		// Token: 0x04000075 RID: 117
		private ST_BarDir valField;
	}
}
