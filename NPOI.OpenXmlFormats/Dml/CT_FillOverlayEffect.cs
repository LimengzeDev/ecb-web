using System;
using System.IO;
using System.Xml;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Dml
{
	// Token: 0x02000448 RID: 1096
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main", IsNullable = true)]
	[Serializable]
	public class CT_FillOverlayEffect
	{
		// Token: 0x06002B89 RID: 11145 RVA: 0x00073B90 File Offset: 0x00071D90
		public static CT_FillOverlayEffect Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_FillOverlayEffect ct_FillOverlayEffect = new CT_FillOverlayEffect();
			if (node.Attributes["blend"] != null)
			{
				ct_FillOverlayEffect.blend = (ST_BlendMode)Enum.Parse(typeof(ST_BlendMode), node.Attributes["blend"].Value);
			}
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "noFill")
				{
					ct_FillOverlayEffect.noFill = new CT_NoFillProperties();
				}
				else if (xmlNode.LocalName == "solidFill")
				{
					ct_FillOverlayEffect.solidFill = CT_SolidColorFillProperties.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "gradFill")
				{
					ct_FillOverlayEffect.gradFill = CT_GradientFillProperties.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "blipFill")
				{
					ct_FillOverlayEffect.blipFill = CT_BlipFillProperties.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "pattFill")
				{
					ct_FillOverlayEffect.pattFill = CT_PatternFillProperties.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "grpFill")
				{
					ct_FillOverlayEffect.grpFill = new CT_GroupFillProperties();
				}
			}
			return ct_FillOverlayEffect;
		}

		// Token: 0x06002B8A RID: 11146 RVA: 0x00073CFC File Offset: 0x00071EFC
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<a:{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "blend", this.blend.ToString());
			sw.Write(">");
			if (this.noFill != null)
			{
				sw.Write("<a:noFill/>");
			}
			if (this.solidFill != null)
			{
				this.solidFill.Write(sw, "solidFill");
			}
			if (this.gradFill != null)
			{
				this.gradFill.Write(sw, "gradFill");
			}
			if (this.blipFill != null)
			{
				this.blipFill.Write(sw, "a:blipFill");
			}
			if (this.pattFill != null)
			{
				this.pattFill.Write(sw, "pattFill");
			}
			if (this.grpFill != null)
			{
				sw.Write("<a:grpFill/>");
			}
			sw.Write(string.Format("</a:{0}>", nodeName));
		}

		// Token: 0x17000FB5 RID: 4021
		// (get) Token: 0x06002B8C RID: 11148 RVA: 0x00073DE3 File Offset: 0x00071FE3
		// (set) Token: 0x06002B8D RID: 11149 RVA: 0x00073DEB File Offset: 0x00071FEB
		[XmlElement(Order = 0)]
		public CT_NoFillProperties noFill
		{
			get
			{
				return this.noFillField;
			}
			set
			{
				this.noFillField = value;
			}
		}

		// Token: 0x17000FB6 RID: 4022
		// (get) Token: 0x06002B8E RID: 11150 RVA: 0x00073DF4 File Offset: 0x00071FF4
		// (set) Token: 0x06002B8F RID: 11151 RVA: 0x00073DFC File Offset: 0x00071FFC
		[XmlElement(Order = 1)]
		public CT_SolidColorFillProperties solidFill
		{
			get
			{
				return this.solidFillField;
			}
			set
			{
				this.solidFillField = value;
			}
		}

		// Token: 0x17000FB7 RID: 4023
		// (get) Token: 0x06002B90 RID: 11152 RVA: 0x00073E05 File Offset: 0x00072005
		// (set) Token: 0x06002B91 RID: 11153 RVA: 0x00073E0D File Offset: 0x0007200D
		[XmlElement(Order = 2)]
		public CT_GradientFillProperties gradFill
		{
			get
			{
				return this.gradFillField;
			}
			set
			{
				this.gradFillField = value;
			}
		}

		// Token: 0x17000FB8 RID: 4024
		// (get) Token: 0x06002B92 RID: 11154 RVA: 0x00073E16 File Offset: 0x00072016
		// (set) Token: 0x06002B93 RID: 11155 RVA: 0x00073E1E File Offset: 0x0007201E
		[XmlElement(Order = 3)]
		public CT_BlipFillProperties blipFill
		{
			get
			{
				return this.blipFillField;
			}
			set
			{
				this.blipFillField = value;
			}
		}

		// Token: 0x17000FB9 RID: 4025
		// (get) Token: 0x06002B94 RID: 11156 RVA: 0x00073E27 File Offset: 0x00072027
		// (set) Token: 0x06002B95 RID: 11157 RVA: 0x00073E2F File Offset: 0x0007202F
		[XmlElement(Order = 4)]
		public CT_PatternFillProperties pattFill
		{
			get
			{
				return this.pattFillField;
			}
			set
			{
				this.pattFillField = value;
			}
		}

		// Token: 0x17000FBA RID: 4026
		// (get) Token: 0x06002B96 RID: 11158 RVA: 0x00073E38 File Offset: 0x00072038
		// (set) Token: 0x06002B97 RID: 11159 RVA: 0x00073E40 File Offset: 0x00072040
		[XmlElement(Order = 5)]
		public CT_GroupFillProperties grpFill
		{
			get
			{
				return this.grpFillField;
			}
			set
			{
				this.grpFillField = value;
			}
		}

		// Token: 0x17000FBB RID: 4027
		// (get) Token: 0x06002B98 RID: 11160 RVA: 0x00073E49 File Offset: 0x00072049
		// (set) Token: 0x06002B99 RID: 11161 RVA: 0x00073E51 File Offset: 0x00072051
		[XmlAttribute]
		public ST_BlendMode blend
		{
			get
			{
				return this.blendField;
			}
			set
			{
				this.blendField = value;
			}
		}

		// Token: 0x04001BD8 RID: 7128
		private CT_NoFillProperties noFillField;

		// Token: 0x04001BD9 RID: 7129
		private CT_SolidColorFillProperties solidFillField;

		// Token: 0x04001BDA RID: 7130
		private CT_GradientFillProperties gradFillField;

		// Token: 0x04001BDB RID: 7131
		private CT_BlipFillProperties blipFillField;

		// Token: 0x04001BDC RID: 7132
		private CT_PatternFillProperties pattFillField;

		// Token: 0x04001BDD RID: 7133
		private CT_GroupFillProperties grpFillField;

		// Token: 0x04001BDE RID: 7134
		private ST_BlendMode blendField;
	}
}
