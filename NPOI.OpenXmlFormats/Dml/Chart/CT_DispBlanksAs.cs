using System;
using System.ComponentModel;
using System.IO;
using System.Xml;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Dml.Chart
{
	// Token: 0x02000091 RID: 145
	[DesignerCategory("code")]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/chart")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/chart", IsNullable = true)]
	[Serializable]
	public class CT_DispBlanksAs
	{
		// Token: 0x0600057B RID: 1403 RVA: 0x0000C936 File Offset: 0x0000AB36
		public CT_DispBlanksAs()
		{
			this.valField = ST_DispBlanksAs.zero;
		}

		// Token: 0x0600057C RID: 1404 RVA: 0x0000C948 File Offset: 0x0000AB48
		public static CT_DispBlanksAs Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_DispBlanksAs ct_DispBlanksAs = new CT_DispBlanksAs();
			if (node.Attributes["val"] != null)
			{
				ct_DispBlanksAs.val = (ST_DispBlanksAs)Enum.Parse(typeof(ST_DispBlanksAs), node.Attributes["val"].Value);
			}
			return ct_DispBlanksAs;
		}

		// Token: 0x0600057D RID: 1405 RVA: 0x0000C9A2 File Offset: 0x0000ABA2
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<c:{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "val", this.val.ToString());
			sw.Write("/>");
		}

		// Token: 0x1700024A RID: 586
		// (get) Token: 0x0600057E RID: 1406 RVA: 0x0000C9DB File Offset: 0x0000ABDB
		// (set) Token: 0x0600057F RID: 1407 RVA: 0x0000C9E3 File Offset: 0x0000ABE3
		[XmlAttribute]
		[DefaultValue(ST_DispBlanksAs.zero)]
		public ST_DispBlanksAs val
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

		// Token: 0x04000348 RID: 840
		private ST_DispBlanksAs valField;
	}
}
