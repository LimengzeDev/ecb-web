using System;
using System.IO;
using System.Xml;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Dml.Spreadsheet
{
	// Token: 0x02000420 RID: 1056
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/spreadsheetDrawing", IsNullable = true)]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/spreadsheetDrawing")]
	[Serializable]
	public class CT_BlipFillProperties
	{
		// Token: 0x0600294C RID: 10572 RVA: 0x0006F0E2 File Offset: 0x0006D2E2
		public CT_Blip AddNewBlip()
		{
			this.blipField = new CT_Blip();
			return this.blipField;
		}

		// Token: 0x0600294D RID: 10573 RVA: 0x0006F0F5 File Offset: 0x0006D2F5
		public CT_StretchInfoProperties AddNewStretch()
		{
			this.stretchField = new CT_StretchInfoProperties();
			return this.stretchField;
		}

		// Token: 0x0600294E RID: 10574 RVA: 0x0006F108 File Offset: 0x0006D308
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

		// Token: 0x0600294F RID: 10575 RVA: 0x0006F224 File Offset: 0x0006D424
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<xdr:{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "dpi", this.dpi);
			if (this.rotWithShape)
			{
				XmlHelper.WriteAttribute(sw, "rotWithShape", this.rotWithShape);
			}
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
			sw.Write(string.Format("</xdr:{0}>", nodeName));
		}

		// Token: 0x17000EDF RID: 3807
		// (get) Token: 0x06002950 RID: 10576 RVA: 0x0006F2EC File Offset: 0x0006D4EC
		// (set) Token: 0x06002951 RID: 10577 RVA: 0x0006F2F4 File Offset: 0x0006D4F4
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

		// Token: 0x17000EE0 RID: 3808
		// (get) Token: 0x06002952 RID: 10578 RVA: 0x0006F2FD File Offset: 0x0006D4FD
		// (set) Token: 0x06002953 RID: 10579 RVA: 0x0006F305 File Offset: 0x0006D505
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

		// Token: 0x17000EE1 RID: 3809
		// (get) Token: 0x06002954 RID: 10580 RVA: 0x0006F30E File Offset: 0x0006D50E
		// (set) Token: 0x06002955 RID: 10581 RVA: 0x0006F316 File Offset: 0x0006D516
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

		// Token: 0x17000EE2 RID: 3810
		// (get) Token: 0x06002956 RID: 10582 RVA: 0x0006F31F File Offset: 0x0006D51F
		// (set) Token: 0x06002957 RID: 10583 RVA: 0x0006F327 File Offset: 0x0006D527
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

		// Token: 0x17000EE3 RID: 3811
		// (get) Token: 0x06002958 RID: 10584 RVA: 0x0006F330 File Offset: 0x0006D530
		// (set) Token: 0x06002959 RID: 10585 RVA: 0x0006F338 File Offset: 0x0006D538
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

		// Token: 0x17000EE4 RID: 3812
		// (get) Token: 0x0600295A RID: 10586 RVA: 0x0006F341 File Offset: 0x0006D541
		// (set) Token: 0x0600295B RID: 10587 RVA: 0x0006F349 File Offset: 0x0006D549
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

		// Token: 0x17000EE5 RID: 3813
		// (get) Token: 0x0600295C RID: 10588 RVA: 0x0006F352 File Offset: 0x0006D552
		// (set) Token: 0x0600295D RID: 10589 RVA: 0x0006F35A File Offset: 0x0006D55A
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

		// Token: 0x17000EE6 RID: 3814
		// (get) Token: 0x0600295E RID: 10590 RVA: 0x0006F363 File Offset: 0x0006D563
		// (set) Token: 0x0600295F RID: 10591 RVA: 0x0006F36B File Offset: 0x0006D56B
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

		// Token: 0x06002960 RID: 10592 RVA: 0x0006F374 File Offset: 0x0006D574
		public bool IsSetBlip()
		{
			return this.blipField != null;
		}

		// Token: 0x04001AD7 RID: 6871
		private CT_Blip blipField;

		// Token: 0x04001AD8 RID: 6872
		private CT_RelativeRect srcRectField;

		// Token: 0x04001AD9 RID: 6873
		private CT_TileInfoProperties tileField;

		// Token: 0x04001ADA RID: 6874
		private CT_StretchInfoProperties stretchField;

		// Token: 0x04001ADB RID: 6875
		private uint dpiField;

		// Token: 0x04001ADC RID: 6876
		private bool dpiFieldSpecified;

		// Token: 0x04001ADD RID: 6877
		private bool rotWithShapeField;

		// Token: 0x04001ADE RID: 6878
		private bool rotWithShapeFieldSpecified;
	}
}
