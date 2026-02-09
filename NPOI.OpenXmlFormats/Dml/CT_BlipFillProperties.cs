using System;
using System.IO;
using System.Xml;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Dml
{
	// Token: 0x02000451 RID: 1105
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main", IsNullable = true)]
	[Serializable]
	public class CT_BlipFillProperties
	{
		// Token: 0x06002BEE RID: 11246 RVA: 0x00074915 File Offset: 0x00072B15
		public CT_Blip AddNewBlip()
		{
			this.blipField = new CT_Blip();
			return this.blipField;
		}

		// Token: 0x06002BEF RID: 11247 RVA: 0x00074928 File Offset: 0x00072B28
		public CT_StretchInfoProperties AddNewStretch()
		{
			this.stretchField = new CT_StretchInfoProperties();
			return this.stretchField;
		}

		// Token: 0x06002BF0 RID: 11248 RVA: 0x0007493C File Offset: 0x00072B3C
		public static CT_BlipFillProperties Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_BlipFillProperties ct_BlipFillProperties = new CT_BlipFillProperties();
			ct_BlipFillProperties.dpi = XmlHelper.ReadUInt(node.Attributes["dpi"]);
			ct_BlipFillProperties.rotWithShape = XmlHelper.ReadBool(node.Attributes["rotWithShape"]);
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "blip")
				{
					ct_BlipFillProperties.blip = CT_Blip.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "srcRect")
				{
					ct_BlipFillProperties.srcRect = CT_RelativeRect.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "tile")
				{
					ct_BlipFillProperties.tile = CT_TileInfoProperties.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "stretch")
				{
					ct_BlipFillProperties.stretch = CT_StretchInfoProperties.Parse(xmlNode, namespaceManager);
				}
			}
			return ct_BlipFillProperties;
		}

		// Token: 0x06002BF1 RID: 11249 RVA: 0x00074A58 File Offset: 0x00072C58
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "dpi", this.dpi);
			XmlHelper.WriteAttribute(sw, "rotWithShape", this.rotWithShape);
			sw.Write(">");
			if (this.blip != null)
			{
				this.blip.Write(sw, "blip");
			}
			if (this.srcRect != null)
			{
				this.srcRect.Write(sw, "srcRect");
			}
			if (this.tile != null)
			{
				this.tile.Write(sw, "tile");
			}
			if (this.stretch != null)
			{
				this.stretch.Write(sw, "stretch");
			}
			sw.Write(string.Format("</{0}>", nodeName));
		}

		// Token: 0x17000FD8 RID: 4056
		// (get) Token: 0x06002BF2 RID: 11250 RVA: 0x00074B18 File Offset: 0x00072D18
		// (set) Token: 0x06002BF3 RID: 11251 RVA: 0x00074B20 File Offset: 0x00072D20
		[XmlElement(Order = 0)]
		public CT_Blip blip
		{
			get
			{
				return this.blipField;
			}
			set
			{
				this.blipField = value;
			}
		}

		// Token: 0x17000FD9 RID: 4057
		// (get) Token: 0x06002BF4 RID: 11252 RVA: 0x00074B29 File Offset: 0x00072D29
		// (set) Token: 0x06002BF5 RID: 11253 RVA: 0x00074B31 File Offset: 0x00072D31
		[XmlElement(Order = 1)]
		public CT_RelativeRect srcRect
		{
			get
			{
				return this.srcRectField;
			}
			set
			{
				this.srcRectField = value;
			}
		}

		// Token: 0x17000FDA RID: 4058
		// (get) Token: 0x06002BF6 RID: 11254 RVA: 0x00074B3A File Offset: 0x00072D3A
		// (set) Token: 0x06002BF7 RID: 11255 RVA: 0x00074B42 File Offset: 0x00072D42
		[XmlElement(Order = 2)]
		public CT_TileInfoProperties tile
		{
			get
			{
				return this.tileField;
			}
			set
			{
				this.tileField = value;
			}
		}

		// Token: 0x17000FDB RID: 4059
		// (get) Token: 0x06002BF8 RID: 11256 RVA: 0x00074B4B File Offset: 0x00072D4B
		// (set) Token: 0x06002BF9 RID: 11257 RVA: 0x00074B53 File Offset: 0x00072D53
		[XmlElement(Order = 3)]
		public CT_StretchInfoProperties stretch
		{
			get
			{
				return this.stretchField;
			}
			set
			{
				this.stretchField = value;
			}
		}

		// Token: 0x17000FDC RID: 4060
		// (get) Token: 0x06002BFA RID: 11258 RVA: 0x00074B5C File Offset: 0x00072D5C
		// (set) Token: 0x06002BFB RID: 11259 RVA: 0x00074B64 File Offset: 0x00072D64
		[XmlAttribute]
		public uint dpi
		{
			get
			{
				return this.dpiField;
			}
			set
			{
				this.dpiField = value;
			}
		}

		// Token: 0x17000FDD RID: 4061
		// (get) Token: 0x06002BFC RID: 11260 RVA: 0x00074B6D File Offset: 0x00072D6D
		// (set) Token: 0x06002BFD RID: 11261 RVA: 0x00074B75 File Offset: 0x00072D75
		[XmlIgnore]
		public bool dpiSpecified
		{
			get
			{
				return this.dpiFieldSpecified;
			}
			set
			{
				this.dpiFieldSpecified = value;
			}
		}

		// Token: 0x17000FDE RID: 4062
		// (get) Token: 0x06002BFE RID: 11262 RVA: 0x00074B7E File Offset: 0x00072D7E
		// (set) Token: 0x06002BFF RID: 11263 RVA: 0x00074B86 File Offset: 0x00072D86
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

		// Token: 0x17000FDF RID: 4063
		// (get) Token: 0x06002C00 RID: 11264 RVA: 0x00074B8F File Offset: 0x00072D8F
		// (set) Token: 0x06002C01 RID: 11265 RVA: 0x00074B97 File Offset: 0x00072D97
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

		// Token: 0x06002C02 RID: 11266 RVA: 0x00074BA0 File Offset: 0x00072DA0
		public bool IsSetBlip()
		{
			return this.blipField != null;
		}

		// Token: 0x04001C04 RID: 7172
		private CT_Blip blipField;

		// Token: 0x04001C05 RID: 7173
		private CT_RelativeRect srcRectField;

		// Token: 0x04001C06 RID: 7174
		private CT_TileInfoProperties tileField;

		// Token: 0x04001C07 RID: 7175
		private CT_StretchInfoProperties stretchField;

		// Token: 0x04001C08 RID: 7176
		private uint dpiField;

		// Token: 0x04001C09 RID: 7177
		private bool dpiFieldSpecified;

		// Token: 0x04001C0A RID: 7178
		private bool rotWithShapeField;

		// Token: 0x04001C0B RID: 7179
		private bool rotWithShapeFieldSpecified;
	}
}
