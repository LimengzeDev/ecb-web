using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Xml;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Dml.Chart
{
	// Token: 0x020000D9 RID: 217
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/chart")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/chart", IsNullable = true)]
	[DesignerCategory("code")]
	[Serializable]
	public class CT_ErrBars
	{
		// Token: 0x06000847 RID: 2119 RVA: 0x00013868 File Offset: 0x00011A68
		public static CT_ErrBars Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_ErrBars ct_ErrBars = new CT_ErrBars();
			ct_ErrBars.extLst = new List<CT_Extension>();
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "errDir")
				{
					ct_ErrBars.errDir = CT_ErrDir.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "errBarType")
				{
					ct_ErrBars.errBarType = CT_ErrBarType.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "errValType")
				{
					ct_ErrBars.errValType = CT_ErrValType.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "noEndCap")
				{
					ct_ErrBars.noEndCap = CT_Boolean.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "plus")
				{
					ct_ErrBars.plus = CT_NumDataSource.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "minus")
				{
					ct_ErrBars.minus = CT_NumDataSource.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "val")
				{
					ct_ErrBars.val = CT_Double.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "spPr")
				{
					ct_ErrBars.spPr = CT_ShapeProperties.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "extLst")
				{
					ct_ErrBars.extLst.Add(CT_Extension.Parse(xmlNode, namespaceManager));
				}
			}
			return ct_ErrBars;
		}

		// Token: 0x06000848 RID: 2120 RVA: 0x00013A20 File Offset: 0x00011C20
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<c:{0}", nodeName));
			sw.Write(">");
			if (this.errDir != null)
			{
				this.errDir.Write(sw, "errDir");
			}
			if (this.errBarType != null)
			{
				this.errBarType.Write(sw, "errBarType");
			}
			if (this.errValType != null)
			{
				this.errValType.Write(sw, "errValType");
			}
			if (this.noEndCap != null)
			{
				this.noEndCap.Write(sw, "noEndCap");
			}
			if (this.plus != null)
			{
				this.plus.Write(sw, "plus");
			}
			if (this.minus != null)
			{
				this.minus.Write(sw, "minus");
			}
			if (this.val != null)
			{
				this.val.Write(sw, "val");
			}
			if (this.spPr != null)
			{
				this.spPr.Write(sw, "spPr");
			}
			if (this.extLst != null)
			{
				foreach (CT_Extension ct_Extension in this.extLst)
				{
					ct_Extension.Write(sw, "extLst");
				}
			}
			sw.Write(string.Format("</c:{0}>", nodeName));
		}

		// Token: 0x1700033F RID: 831
		// (get) Token: 0x06000849 RID: 2121 RVA: 0x00013B78 File Offset: 0x00011D78
		// (set) Token: 0x0600084A RID: 2122 RVA: 0x00013B80 File Offset: 0x00011D80
		[XmlElement(Order = 0)]
		public CT_ErrDir errDir
		{
			get
			{
				return this.errDirField;
			}
			set
			{
				this.errDirField = value;
			}
		}

		// Token: 0x17000340 RID: 832
		// (get) Token: 0x0600084B RID: 2123 RVA: 0x00013B89 File Offset: 0x00011D89
		// (set) Token: 0x0600084C RID: 2124 RVA: 0x00013B91 File Offset: 0x00011D91
		[XmlElement(Order = 1)]
		public CT_ErrBarType errBarType
		{
			get
			{
				return this.errBarTypeField;
			}
			set
			{
				this.errBarTypeField = value;
			}
		}

		// Token: 0x17000341 RID: 833
		// (get) Token: 0x0600084D RID: 2125 RVA: 0x00013B9A File Offset: 0x00011D9A
		// (set) Token: 0x0600084E RID: 2126 RVA: 0x00013BA2 File Offset: 0x00011DA2
		[XmlElement(Order = 2)]
		public CT_ErrValType errValType
		{
			get
			{
				return this.errValTypeField;
			}
			set
			{
				this.errValTypeField = value;
			}
		}

		// Token: 0x17000342 RID: 834
		// (get) Token: 0x0600084F RID: 2127 RVA: 0x00013BAB File Offset: 0x00011DAB
		// (set) Token: 0x06000850 RID: 2128 RVA: 0x00013BB3 File Offset: 0x00011DB3
		[XmlElement(Order = 3)]
		public CT_Boolean noEndCap
		{
			get
			{
				return this.noEndCapField;
			}
			set
			{
				this.noEndCapField = value;
			}
		}

		// Token: 0x17000343 RID: 835
		// (get) Token: 0x06000851 RID: 2129 RVA: 0x00013BBC File Offset: 0x00011DBC
		// (set) Token: 0x06000852 RID: 2130 RVA: 0x00013BC4 File Offset: 0x00011DC4
		[XmlElement(Order = 4)]
		public CT_NumDataSource plus
		{
			get
			{
				return this.plusField;
			}
			set
			{
				this.plusField = value;
			}
		}

		// Token: 0x17000344 RID: 836
		// (get) Token: 0x06000853 RID: 2131 RVA: 0x00013BCD File Offset: 0x00011DCD
		// (set) Token: 0x06000854 RID: 2132 RVA: 0x00013BD5 File Offset: 0x00011DD5
		[XmlElement(Order = 5)]
		public CT_NumDataSource minus
		{
			get
			{
				return this.minusField;
			}
			set
			{
				this.minusField = value;
			}
		}

		// Token: 0x17000345 RID: 837
		// (get) Token: 0x06000855 RID: 2133 RVA: 0x00013BDE File Offset: 0x00011DDE
		// (set) Token: 0x06000856 RID: 2134 RVA: 0x00013BE6 File Offset: 0x00011DE6
		[XmlElement(Order = 6)]
		public CT_Double val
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

		// Token: 0x17000346 RID: 838
		// (get) Token: 0x06000857 RID: 2135 RVA: 0x00013BEF File Offset: 0x00011DEF
		// (set) Token: 0x06000858 RID: 2136 RVA: 0x00013BF7 File Offset: 0x00011DF7
		[XmlElement(Order = 7)]
		public CT_ShapeProperties spPr
		{
			get
			{
				return this.spPrField;
			}
			set
			{
				this.spPrField = value;
			}
		}

		// Token: 0x17000347 RID: 839
		// (get) Token: 0x06000859 RID: 2137 RVA: 0x00013C00 File Offset: 0x00011E00
		// (set) Token: 0x0600085A RID: 2138 RVA: 0x00013C08 File Offset: 0x00011E08
		[XmlElement(Order = 8)]
		public List<CT_Extension> extLst
		{
			get
			{
				return this.extLstField;
			}
			set
			{
				this.extLstField = value;
			}
		}

		// Token: 0x04000499 RID: 1177
		private CT_ErrDir errDirField;

		// Token: 0x0400049A RID: 1178
		private CT_ErrBarType errBarTypeField;

		// Token: 0x0400049B RID: 1179
		private CT_ErrValType errValTypeField;

		// Token: 0x0400049C RID: 1180
		private CT_Boolean noEndCapField;

		// Token: 0x0400049D RID: 1181
		private CT_NumDataSource plusField;

		// Token: 0x0400049E RID: 1182
		private CT_NumDataSource minusField;

		// Token: 0x0400049F RID: 1183
		private CT_Double valField;

		// Token: 0x040004A0 RID: 1184
		private CT_ShapeProperties spPrField;

		// Token: 0x040004A1 RID: 1185
		private List<CT_Extension> extLstField;
	}
}
