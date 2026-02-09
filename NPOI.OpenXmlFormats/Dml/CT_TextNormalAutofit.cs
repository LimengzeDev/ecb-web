using System;
using System.ComponentModel;
using System.IO;
using System.Xml;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Dml
{
	// Token: 0x02000434 RID: 1076
	[DesignerCategory("code")]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main", IsNullable = true)]
	[Serializable]
	public class CT_TextNormalAutofit
	{
		// Token: 0x06002A46 RID: 10822 RVA: 0x00071544 File Offset: 0x0006F744
		public CT_TextNormalAutofit()
		{
			this.fontScaleField = 100000;
			this.lnSpcReductionField = 0;
		}

		// Token: 0x06002A47 RID: 10823 RVA: 0x00071560 File Offset: 0x0006F760
		public static CT_TextNormalAutofit Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			return new CT_TextNormalAutofit
			{
				fontScale = XmlHelper.ReadInt(node.Attributes["fontScale"]),
				lnSpcReduction = XmlHelper.ReadInt(node.Attributes["lnSpcReduction"])
			};
		}

		// Token: 0x06002A48 RID: 10824 RVA: 0x000715B0 File Offset: 0x0006F7B0
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<a:{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "fontScale", this.fontScale);
			XmlHelper.WriteAttribute(sw, "lnSpcReduction", this.lnSpcReduction);
			sw.Write(">");
			sw.Write(string.Format("</a:{0}>", nodeName));
		}

		// Token: 0x17000F37 RID: 3895
		// (get) Token: 0x06002A49 RID: 10825 RVA: 0x0007160C File Offset: 0x0006F80C
		// (set) Token: 0x06002A4A RID: 10826 RVA: 0x00071614 File Offset: 0x0006F814
		[XmlAttribute]
		[DefaultValue(100000)]
		public int fontScale
		{
			get
			{
				return this.fontScaleField;
			}
			set
			{
				this.fontScaleField = value;
			}
		}

		// Token: 0x17000F38 RID: 3896
		// (get) Token: 0x06002A4B RID: 10827 RVA: 0x0007161D File Offset: 0x0006F81D
		// (set) Token: 0x06002A4C RID: 10828 RVA: 0x00071625 File Offset: 0x0006F825
		[DefaultValue(0)]
		[XmlAttribute]
		public int lnSpcReduction
		{
			get
			{
				return this.lnSpcReductionField;
			}
			set
			{
				this.lnSpcReductionField = value;
			}
		}

		// Token: 0x04001B45 RID: 6981
		private int fontScaleField;

		// Token: 0x04001B46 RID: 6982
		private int lnSpcReductionField;
	}
}
