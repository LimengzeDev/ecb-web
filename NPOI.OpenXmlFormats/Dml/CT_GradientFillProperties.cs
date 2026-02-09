using System;
using System.IO;
using System.Xml;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Dml
{
	// Token: 0x0200044B RID: 1099
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main", IsNullable = true)]
	[Serializable]
	public class CT_GradientFillProperties
	{
		// Token: 0x06002BB7 RID: 11191 RVA: 0x00074170 File Offset: 0x00072370
		public static CT_GradientFillProperties Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_GradientFillProperties ct_GradientFillProperties = new CT_GradientFillProperties();
			if (node.Attributes["flip"] != null)
			{
				ct_GradientFillProperties.flip = (ST_TileFlipMode)Enum.Parse(typeof(ST_TileFlipMode), node.Attributes["flip"].Value);
			}
			ct_GradientFillProperties.rotWithShape = XmlHelper.ReadBool(node.Attributes["rotWithShape"]);
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "gsLst")
				{
					ct_GradientFillProperties.gsLst = CT_GradientStopList.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "lin")
				{
					ct_GradientFillProperties.lin = CT_LinearShadeProperties.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "path")
				{
					ct_GradientFillProperties.path = CT_PathShadeProperties.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "tileRect")
				{
					ct_GradientFillProperties.tileRect = CT_RelativeRect.Parse(xmlNode, namespaceManager);
				}
			}
			return ct_GradientFillProperties;
		}

		// Token: 0x06002BB8 RID: 11192 RVA: 0x000742B4 File Offset: 0x000724B4
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<a:{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "flip", this.flip.ToString());
			XmlHelper.WriteAttribute(sw, "rotWithShape", this.rotWithShape);
			sw.Write(">");
			if (this.gsLst != null)
			{
				this.gsLst.Write(sw, "gsLst");
			}
			if (this.lin != null)
			{
				this.lin.Write(sw, "lin");
			}
			if (this.path != null)
			{
				this.path.Write(sw, "path");
			}
			if (this.tileRect != null)
			{
				this.tileRect.Write(sw, "tileRect");
			}
			sw.Write(string.Format("</a:{0}>", nodeName));
		}

		// Token: 0x17000FC2 RID: 4034
		// (get) Token: 0x06002BB9 RID: 11193 RVA: 0x0007437E File Offset: 0x0007257E
		// (set) Token: 0x06002BBA RID: 11194 RVA: 0x00074386 File Offset: 0x00072586
		[XmlElement(Order = 0)]
		public CT_GradientStopList gsLst
		{
			get
			{
				return this.gsLstField;
			}
			set
			{
				this.gsLstField = value;
			}
		}

		// Token: 0x17000FC3 RID: 4035
		// (get) Token: 0x06002BBB RID: 11195 RVA: 0x0007438F File Offset: 0x0007258F
		// (set) Token: 0x06002BBC RID: 11196 RVA: 0x00074397 File Offset: 0x00072597
		[XmlElement(Order = 1)]
		public CT_LinearShadeProperties lin
		{
			get
			{
				return this.linField;
			}
			set
			{
				this.linField = value;
			}
		}

		// Token: 0x17000FC4 RID: 4036
		// (get) Token: 0x06002BBD RID: 11197 RVA: 0x000743A0 File Offset: 0x000725A0
		// (set) Token: 0x06002BBE RID: 11198 RVA: 0x000743A8 File Offset: 0x000725A8
		[XmlElement(Order = 2)]
		public CT_PathShadeProperties path
		{
			get
			{
				return this.pathField;
			}
			set
			{
				this.pathField = value;
			}
		}

		// Token: 0x17000FC5 RID: 4037
		// (get) Token: 0x06002BBF RID: 11199 RVA: 0x000743B1 File Offset: 0x000725B1
		// (set) Token: 0x06002BC0 RID: 11200 RVA: 0x000743B9 File Offset: 0x000725B9
		[XmlElement(Order = 3)]
		public CT_RelativeRect tileRect
		{
			get
			{
				return this.tileRectField;
			}
			set
			{
				this.tileRectField = value;
			}
		}

		// Token: 0x17000FC6 RID: 4038
		// (get) Token: 0x06002BC1 RID: 11201 RVA: 0x000743C2 File Offset: 0x000725C2
		// (set) Token: 0x06002BC2 RID: 11202 RVA: 0x000743CA File Offset: 0x000725CA
		[XmlAttribute]
		public ST_TileFlipMode flip
		{
			get
			{
				return this.flipField;
			}
			set
			{
				this.flipField = value;
			}
		}

		// Token: 0x17000FC7 RID: 4039
		// (get) Token: 0x06002BC3 RID: 11203 RVA: 0x000743D3 File Offset: 0x000725D3
		// (set) Token: 0x06002BC4 RID: 11204 RVA: 0x000743DB File Offset: 0x000725DB
		[XmlIgnore]
		public bool flipSpecified
		{
			get
			{
				return this.flipFieldSpecified;
			}
			set
			{
				this.flipFieldSpecified = value;
			}
		}

		// Token: 0x17000FC8 RID: 4040
		// (get) Token: 0x06002BC5 RID: 11205 RVA: 0x000743E4 File Offset: 0x000725E4
		// (set) Token: 0x06002BC6 RID: 11206 RVA: 0x000743EC File Offset: 0x000725EC
		[XmlAttribute]
		public bool rotWithShape
		{
			get
			{
				return this.rotWithShapeField;
			}
			set
			{
				this.rotWithShapeField = value;
			}
		}

		// Token: 0x17000FC9 RID: 4041
		// (get) Token: 0x06002BC7 RID: 11207 RVA: 0x000743F5 File Offset: 0x000725F5
		// (set) Token: 0x06002BC8 RID: 11208 RVA: 0x000743FD File Offset: 0x000725FD
		[XmlIgnore]
		public bool rotWithShapeSpecified
		{
			get
			{
				return this.rotWithShapeFieldSpecified;
			}
			set
			{
				this.rotWithShapeFieldSpecified = value;
			}
		}

		// Token: 0x04001BE5 RID: 7141
		private CT_GradientStopList gsLstField;

		// Token: 0x04001BE6 RID: 7142
		private CT_LinearShadeProperties linField;

		// Token: 0x04001BE7 RID: 7143
		private CT_PathShadeProperties pathField;

		// Token: 0x04001BE8 RID: 7144
		private CT_RelativeRect tileRectField;

		// Token: 0x04001BE9 RID: 7145
		private ST_TileFlipMode flipField;

		// Token: 0x04001BEA RID: 7146
		private bool flipFieldSpecified;

		// Token: 0x04001BEB RID: 7147
		private bool rotWithShapeField;

		// Token: 0x04001BEC RID: 7148
		private bool rotWithShapeFieldSpecified;
	}
}
