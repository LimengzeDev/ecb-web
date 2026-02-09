using System;
using System.ComponentModel;
using System.IO;
using System.Xml;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Dml
{
	// Token: 0x020003D3 RID: 979
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main", IsNullable = true)]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main")]
	[Serializable]
	public class CT_Transform2D
	{
		// Token: 0x0600266A RID: 9834 RVA: 0x00068E24 File Offset: 0x00067024
		public static CT_Transform2D Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_Transform2D ct_Transform2D = new CT_Transform2D();
			ct_Transform2D.rot = XmlHelper.ReadInt(node.Attributes["rot"]);
			ct_Transform2D.flipH = XmlHelper.ReadBool(node.Attributes["flipH"]);
			ct_Transform2D.flipV = XmlHelper.ReadBool(node.Attributes["flipV"]);
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "off")
				{
					ct_Transform2D.off = CT_Point2D.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "ext")
				{
					ct_Transform2D.ext = CT_PositiveSize2D.Parse(xmlNode, namespaceManager);
				}
			}
			return ct_Transform2D;
		}

		// Token: 0x0600266B RID: 9835 RVA: 0x00068F14 File Offset: 0x00067114
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "rot", this.rot);
			XmlHelper.WriteAttribute(sw, "flipH", this.flipH, false);
			XmlHelper.WriteAttribute(sw, "flipV", this.flipV, false);
			sw.Write(">");
			if (this.off != null)
			{
				this.off.Write(sw, "off");
			}
			if (this.ext != null)
			{
				this.ext.Write(sw, "a:ext");
			}
			sw.Write(string.Format("</{0}>", nodeName));
		}

		// Token: 0x0600266C RID: 9836 RVA: 0x00068FB5 File Offset: 0x000671B5
		public CT_PositiveSize2D AddNewExt()
		{
			this.extField = new CT_PositiveSize2D();
			return this.extField;
		}

		// Token: 0x0600266D RID: 9837 RVA: 0x00068FC8 File Offset: 0x000671C8
		public CT_Point2D AddNewOff()
		{
			this.offField = new CT_Point2D();
			return this.offField;
		}

		// Token: 0x17000DCF RID: 3535
		// (get) Token: 0x0600266E RID: 9838 RVA: 0x00068FDB File Offset: 0x000671DB
		// (set) Token: 0x0600266F RID: 9839 RVA: 0x00068FE3 File Offset: 0x000671E3
		[XmlElement(Order = 0)]
		public CT_Point2D off
		{
			get
			{
				return this.offField;
			}
			set
			{
				this.offField = value;
			}
		}

		// Token: 0x17000DD0 RID: 3536
		// (get) Token: 0x06002670 RID: 9840 RVA: 0x00068FEC File Offset: 0x000671EC
		// (set) Token: 0x06002671 RID: 9841 RVA: 0x00068FF4 File Offset: 0x000671F4
		[XmlElement(Order = 1)]
		public CT_PositiveSize2D ext
		{
			get
			{
				return this.extField;
			}
			set
			{
				this.extField = value;
			}
		}

		// Token: 0x17000DD1 RID: 3537
		// (get) Token: 0x06002672 RID: 9842 RVA: 0x00068FFD File Offset: 0x000671FD
		// (set) Token: 0x06002673 RID: 9843 RVA: 0x00069019 File Offset: 0x00067219
		[DefaultValue(0)]
		[XmlAttribute]
		public int rot
		{
			get
			{
				if (this.rotField != null)
				{
					return this.rotField.Value;
				}
				return 0;
			}
			set
			{
				this.rotField = new int?(value);
			}
		}

		// Token: 0x17000DD2 RID: 3538
		// (get) Token: 0x06002674 RID: 9844 RVA: 0x00069027 File Offset: 0x00067227
		// (set) Token: 0x06002675 RID: 9845 RVA: 0x00069043 File Offset: 0x00067243
		[XmlAttribute]
		[DefaultValue(false)]
		public bool flipH
		{
			get
			{
				return this.flipHField != null && this.flipHField.Value;
			}
			set
			{
				this.flipHField = new bool?(value);
			}
		}

		// Token: 0x17000DD3 RID: 3539
		// (get) Token: 0x06002676 RID: 9846 RVA: 0x00069051 File Offset: 0x00067251
		// (set) Token: 0x06002677 RID: 9847 RVA: 0x0006906D File Offset: 0x0006726D
		[DefaultValue(false)]
		[XmlAttribute]
		public bool flipV
		{
			get
			{
				return this.flipVField != null && this.flipVField.Value;
			}
			set
			{
				this.flipVField = new bool?(value);
			}
		}

		// Token: 0x0400187A RID: 6266
		private CT_Point2D offField;

		// Token: 0x0400187B RID: 6267
		private CT_PositiveSize2D extField;

		// Token: 0x0400187C RID: 6268
		private int? rotField = null;

		// Token: 0x0400187D RID: 6269
		private bool? flipHField = null;

		// Token: 0x0400187E RID: 6270
		private bool? flipVField = null;
	}
}
