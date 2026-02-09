using System;
using System.ComponentModel;
using System.IO;
using System.Xml;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Dml.Chart
{
	// Token: 0x020000F4 RID: 244
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/chart", IsNullable = true)]
	[DesignerCategory("code")]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/chart")]
	[Serializable]
	public class CT_DepthPercent
	{
		// Token: 0x06000928 RID: 2344 RVA: 0x0001663A File Offset: 0x0001483A
		public CT_DepthPercent()
		{
			this.valField = 100;
		}

		// Token: 0x17000388 RID: 904
		// (get) Token: 0x06000929 RID: 2345 RVA: 0x0001664A File Offset: 0x0001484A
		// (set) Token: 0x0600092A RID: 2346 RVA: 0x00016652 File Offset: 0x00014852
		[XmlAttribute]
		[DefaultValue(typeof(ushort), "100")]
		public ushort val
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

		// Token: 0x0600092B RID: 2347 RVA: 0x0001665C File Offset: 0x0001485C
		public static CT_DepthPercent Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_DepthPercent ct_DepthPercent = new CT_DepthPercent();
			if (node.Attributes["val"] != null)
			{
				ct_DepthPercent.val = XmlHelper.ReadUShort(node.Attributes["val"]);
			}
			return ct_DepthPercent;
		}

		// Token: 0x0600092C RID: 2348 RVA: 0x000166A4 File Offset: 0x000148A4
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<c:{0}", nodeName));
			if (this.valField != 100)
			{
				XmlHelper.WriteAttribute(sw, "val", (int)this.val);
			}
			sw.Write(">");
			sw.Write(string.Format("</c:{0}>", nodeName));
		}

		// Token: 0x04000500 RID: 1280
		private ushort valField;
	}
}
