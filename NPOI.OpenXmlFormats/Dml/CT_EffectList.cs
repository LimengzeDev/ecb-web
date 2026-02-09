using System;
using System.IO;
using System.Xml;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Dml
{
	// Token: 0x0200046C RID: 1132
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main", IsNullable = true)]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main")]
	[Serializable]
	public class CT_EffectList
	{
		// Token: 0x06002C9D RID: 11421 RVA: 0x00075790 File Offset: 0x00073990
		public static CT_EffectList Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_EffectList ct_EffectList = new CT_EffectList();
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "blur")
				{
					ct_EffectList.blur = CT_BlurEffect.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "fillOverlay")
				{
					ct_EffectList.fillOverlay = CT_FillOverlayEffect.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "glow")
				{
					ct_EffectList.glow = CT_GlowEffect.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "innerShdw")
				{
					ct_EffectList.innerShdw = CT_InnerShadowEffect.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "outerShdw")
				{
					ct_EffectList.outerShdw = CT_OuterShadowEffect.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "prstShdw")
				{
					ct_EffectList.prstShdw = CT_PresetShadowEffect.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "reflection")
				{
					ct_EffectList.reflection = CT_ReflectionEffect.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "softEdge")
				{
					ct_EffectList.softEdge = CT_SoftEdgesEffect.Parse(xmlNode, namespaceManager);
				}
			}
			return ct_EffectList;
		}

		// Token: 0x06002C9E RID: 11422 RVA: 0x00075914 File Offset: 0x00073B14
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<a:{0}", nodeName));
			sw.Write(">");
			if (this.blur != null)
			{
				this.blur.Write(sw, "blur");
			}
			if (this.fillOverlay != null)
			{
				this.fillOverlay.Write(sw, "fillOverlay");
			}
			if (this.glow != null)
			{
				this.glow.Write(sw, "glow");
			}
			if (this.innerShdw != null)
			{
				this.innerShdw.Write(sw, "innerShdw");
			}
			if (this.outerShdw != null)
			{
				this.outerShdw.Write(sw, "outerShdw");
			}
			if (this.prstShdw != null)
			{
				this.prstShdw.Write(sw, "prstShdw");
			}
			if (this.reflection != null)
			{
				this.reflection.Write(sw, "reflection");
			}
			if (this.softEdge != null)
			{
				this.softEdge.Write(sw, "softEdge");
			}
			sw.Write(string.Format("</a:{0}>", nodeName));
		}

		// Token: 0x1700101B RID: 4123
		// (get) Token: 0x06002CA0 RID: 11424 RVA: 0x00075A1E File Offset: 0x00073C1E
		// (set) Token: 0x06002CA1 RID: 11425 RVA: 0x00075A26 File Offset: 0x00073C26
		[XmlElement(Order = 0)]
		public CT_BlurEffect blur
		{
			get
			{
				return this.blurField;
			}
			set
			{
				this.blurField = value;
			}
		}

		// Token: 0x1700101C RID: 4124
		// (get) Token: 0x06002CA2 RID: 11426 RVA: 0x00075A2F File Offset: 0x00073C2F
		// (set) Token: 0x06002CA3 RID: 11427 RVA: 0x00075A37 File Offset: 0x00073C37
		[XmlElement(Order = 1)]
		public CT_FillOverlayEffect fillOverlay
		{
			get
			{
				return this.fillOverlayField;
			}
			set
			{
				this.fillOverlayField = value;
			}
		}

		// Token: 0x1700101D RID: 4125
		// (get) Token: 0x06002CA4 RID: 11428 RVA: 0x00075A40 File Offset: 0x00073C40
		// (set) Token: 0x06002CA5 RID: 11429 RVA: 0x00075A48 File Offset: 0x00073C48
		[XmlElement(Order = 2)]
		public CT_GlowEffect glow
		{
			get
			{
				return this.glowField;
			}
			set
			{
				this.glowField = value;
			}
		}

		// Token: 0x1700101E RID: 4126
		// (get) Token: 0x06002CA6 RID: 11430 RVA: 0x00075A51 File Offset: 0x00073C51
		// (set) Token: 0x06002CA7 RID: 11431 RVA: 0x00075A59 File Offset: 0x00073C59
		[XmlElement(Order = 3)]
		public CT_InnerShadowEffect innerShdw
		{
			get
			{
				return this.innerShdwField;
			}
			set
			{
				this.innerShdwField = value;
			}
		}

		// Token: 0x1700101F RID: 4127
		// (get) Token: 0x06002CA8 RID: 11432 RVA: 0x00075A62 File Offset: 0x00073C62
		// (set) Token: 0x06002CA9 RID: 11433 RVA: 0x00075A6A File Offset: 0x00073C6A
		[XmlElement(Order = 4)]
		public CT_OuterShadowEffect outerShdw
		{
			get
			{
				return this.outerShdwField;
			}
			set
			{
				this.outerShdwField = value;
			}
		}

		// Token: 0x17001020 RID: 4128
		// (get) Token: 0x06002CAA RID: 11434 RVA: 0x00075A73 File Offset: 0x00073C73
		// (set) Token: 0x06002CAB RID: 11435 RVA: 0x00075A7B File Offset: 0x00073C7B
		[XmlElement(Order = 5)]
		public CT_PresetShadowEffect prstShdw
		{
			get
			{
				return this.prstShdwField;
			}
			set
			{
				this.prstShdwField = value;
			}
		}

		// Token: 0x17001021 RID: 4129
		// (get) Token: 0x06002CAC RID: 11436 RVA: 0x00075A84 File Offset: 0x00073C84
		// (set) Token: 0x06002CAD RID: 11437 RVA: 0x00075A8C File Offset: 0x00073C8C
		[XmlElement(Order = 6)]
		public CT_ReflectionEffect reflection
		{
			get
			{
				return this.reflectionField;
			}
			set
			{
				this.reflectionField = value;
			}
		}

		// Token: 0x17001022 RID: 4130
		// (get) Token: 0x06002CAE RID: 11438 RVA: 0x00075A95 File Offset: 0x00073C95
		// (set) Token: 0x06002CAF RID: 11439 RVA: 0x00075A9D File Offset: 0x00073C9D
		[XmlElement(Order = 7)]
		public CT_SoftEdgesEffect softEdge
		{
			get
			{
				return this.softEdgeField;
			}
			set
			{
				this.softEdgeField = value;
			}
		}

		// Token: 0x04001C8D RID: 7309
		private CT_BlurEffect blurField;

		// Token: 0x04001C8E RID: 7310
		private CT_FillOverlayEffect fillOverlayField;

		// Token: 0x04001C8F RID: 7311
		private CT_GlowEffect glowField;

		// Token: 0x04001C90 RID: 7312
		private CT_InnerShadowEffect innerShdwField;

		// Token: 0x04001C91 RID: 7313
		private CT_OuterShadowEffect outerShdwField;

		// Token: 0x04001C92 RID: 7314
		private CT_PresetShadowEffect prstShdwField;

		// Token: 0x04001C93 RID: 7315
		private CT_ReflectionEffect reflectionField;

		// Token: 0x04001C94 RID: 7316
		private CT_SoftEdgesEffect softEdgeField;
	}
}
