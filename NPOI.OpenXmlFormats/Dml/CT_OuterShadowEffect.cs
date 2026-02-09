using System;
using System.ComponentModel;
using System.IO;
using System.Xml;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Dml
{
	// Token: 0x02000442 RID: 1090
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main", IsNullable = true)]
	[Serializable]
	public class CT_OuterShadowEffect
	{
		// Token: 0x06002B35 RID: 11061 RVA: 0x00073064 File Offset: 0x00071264
		public static CT_OuterShadowEffect Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_OuterShadowEffect ct_OuterShadowEffect = new CT_OuterShadowEffect();
			ct_OuterShadowEffect.blurRad = XmlHelper.ReadLong(node.Attributes["blurRad"]);
			ct_OuterShadowEffect.dist = XmlHelper.ReadLong(node.Attributes["dist"]);
			ct_OuterShadowEffect.dir = XmlHelper.ReadInt(node.Attributes["dir"]);
			ct_OuterShadowEffect.sx = XmlHelper.ReadInt(node.Attributes["sx"]);
			ct_OuterShadowEffect.sy = XmlHelper.ReadInt(node.Attributes["sy"]);
			ct_OuterShadowEffect.kx = XmlHelper.ReadInt(node.Attributes["kx"]);
			ct_OuterShadowEffect.ky = XmlHelper.ReadInt(node.Attributes["ky"]);
			if (node.Attributes["algn"] != null)
			{
				ct_OuterShadowEffect.algn = (ST_RectAlignment)Enum.Parse(typeof(ST_RectAlignment), node.Attributes["algn"].Value);
			}
			ct_OuterShadowEffect.rotWithShape = XmlHelper.ReadBool(node.Attributes["rotWithShape"]);
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "scrgbClr")
				{
					ct_OuterShadowEffect.scrgbClr = CT_ScRgbColor.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "srgbClr")
				{
					ct_OuterShadowEffect.srgbClr = CT_SRgbColor.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "hslClr")
				{
					ct_OuterShadowEffect.hslClr = CT_HslColor.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "sysClr")
				{
					ct_OuterShadowEffect.sysClr = CT_SystemColor.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "schemeClr")
				{
					ct_OuterShadowEffect.schemeClr = CT_SchemeColor.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "prstClr")
				{
					ct_OuterShadowEffect.prstClr = CT_PresetColor.Parse(xmlNode, namespaceManager);
				}
			}
			return ct_OuterShadowEffect;
		}

		// Token: 0x06002B36 RID: 11062 RVA: 0x000732AC File Offset: 0x000714AC
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<a:{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "blurRad", (double)this.blurRad);
			XmlHelper.WriteAttribute(sw, "dist", (double)this.dist);
			XmlHelper.WriteAttribute(sw, "dir", this.dir);
			XmlHelper.WriteAttribute(sw, "sx", this.sx);
			XmlHelper.WriteAttribute(sw, "sy", this.sy);
			XmlHelper.WriteAttribute(sw, "kx", this.kx);
			XmlHelper.WriteAttribute(sw, "ky", this.ky);
			XmlHelper.WriteAttribute(sw, "algn", this.algn.ToString());
			XmlHelper.WriteAttribute(sw, "rotWithShape", this.rotWithShape);
			sw.Write(">");
			if (this.scrgbClr != null)
			{
				this.scrgbClr.Write(sw, "scrgbClr");
			}
			if (this.srgbClr != null)
			{
				this.srgbClr.Write(sw, "srgbClr");
			}
			if (this.hslClr != null)
			{
				this.hslClr.Write(sw, "hslClr");
			}
			if (this.sysClr != null)
			{
				this.sysClr.Write(sw, "sysClr");
			}
			if (this.schemeClr != null)
			{
				this.schemeClr.Write(sw, "schemeClr");
			}
			if (this.prstClr != null)
			{
				this.prstClr.Write(sw, "prstClr");
			}
			sw.Write(string.Format("</a:{0}>", nodeName));
		}

		// Token: 0x17000F91 RID: 3985
		// (get) Token: 0x06002B38 RID: 11064 RVA: 0x00073429 File Offset: 0x00071629
		// (set) Token: 0x06002B39 RID: 11065 RVA: 0x00073431 File Offset: 0x00071631
		[XmlElement(Order = 0)]
		public CT_ScRgbColor scrgbClr
		{
			get
			{
				return this.scrgbClrField;
			}
			set
			{
				this.scrgbClrField = value;
			}
		}

		// Token: 0x17000F92 RID: 3986
		// (get) Token: 0x06002B3A RID: 11066 RVA: 0x0007343A File Offset: 0x0007163A
		// (set) Token: 0x06002B3B RID: 11067 RVA: 0x00073442 File Offset: 0x00071642
		[XmlElement(Order = 1)]
		public CT_SRgbColor srgbClr
		{
			get
			{
				return this.srgbClrField;
			}
			set
			{
				this.srgbClrField = value;
			}
		}

		// Token: 0x17000F93 RID: 3987
		// (get) Token: 0x06002B3C RID: 11068 RVA: 0x0007344B File Offset: 0x0007164B
		// (set) Token: 0x06002B3D RID: 11069 RVA: 0x00073453 File Offset: 0x00071653
		[XmlElement(Order = 2)]
		public CT_HslColor hslClr
		{
			get
			{
				return this.hslClrField;
			}
			set
			{
				this.hslClrField = value;
			}
		}

		// Token: 0x17000F94 RID: 3988
		// (get) Token: 0x06002B3E RID: 11070 RVA: 0x0007345C File Offset: 0x0007165C
		// (set) Token: 0x06002B3F RID: 11071 RVA: 0x00073464 File Offset: 0x00071664
		[XmlElement(Order = 3)]
		public CT_SystemColor sysClr
		{
			get
			{
				return this.sysClrField;
			}
			set
			{
				this.sysClrField = value;
			}
		}

		// Token: 0x17000F95 RID: 3989
		// (get) Token: 0x06002B40 RID: 11072 RVA: 0x0007346D File Offset: 0x0007166D
		// (set) Token: 0x06002B41 RID: 11073 RVA: 0x00073475 File Offset: 0x00071675
		[XmlElement(Order = 4)]
		public CT_SchemeColor schemeClr
		{
			get
			{
				return this.schemeClrField;
			}
			set
			{
				this.schemeClrField = value;
			}
		}

		// Token: 0x17000F96 RID: 3990
		// (get) Token: 0x06002B42 RID: 11074 RVA: 0x0007347E File Offset: 0x0007167E
		// (set) Token: 0x06002B43 RID: 11075 RVA: 0x00073486 File Offset: 0x00071686
		[XmlElement(Order = 5)]
		public CT_PresetColor prstClr
		{
			get
			{
				return this.prstClrField;
			}
			set
			{
				this.prstClrField = value;
			}
		}

		// Token: 0x17000F97 RID: 3991
		// (get) Token: 0x06002B44 RID: 11076 RVA: 0x0007348F File Offset: 0x0007168F
		// (set) Token: 0x06002B45 RID: 11077 RVA: 0x00073497 File Offset: 0x00071697
		[XmlAttribute]
		[DefaultValue(typeof(long), "0")]
		public long blurRad
		{
			get
			{
				return this.blurRadField;
			}
			set
			{
				this.blurRadField = value;
			}
		}

		// Token: 0x17000F98 RID: 3992
		// (get) Token: 0x06002B46 RID: 11078 RVA: 0x000734A0 File Offset: 0x000716A0
		// (set) Token: 0x06002B47 RID: 11079 RVA: 0x000734A8 File Offset: 0x000716A8
		[DefaultValue(typeof(long), "0")]
		[XmlAttribute]
		public long dist
		{
			get
			{
				return this.distField;
			}
			set
			{
				this.distField = value;
			}
		}

		// Token: 0x17000F99 RID: 3993
		// (get) Token: 0x06002B48 RID: 11080 RVA: 0x000734B1 File Offset: 0x000716B1
		// (set) Token: 0x06002B49 RID: 11081 RVA: 0x000734B9 File Offset: 0x000716B9
		[DefaultValue(0)]
		[XmlAttribute]
		public int dir
		{
			get
			{
				return this.dirField;
			}
			set
			{
				this.dirField = value;
			}
		}

		// Token: 0x17000F9A RID: 3994
		// (get) Token: 0x06002B4A RID: 11082 RVA: 0x000734C2 File Offset: 0x000716C2
		// (set) Token: 0x06002B4B RID: 11083 RVA: 0x000734CA File Offset: 0x000716CA
		[DefaultValue(100000)]
		[XmlAttribute]
		public int sx
		{
			get
			{
				return this.sxField;
			}
			set
			{
				this.sxField = value;
			}
		}

		// Token: 0x17000F9B RID: 3995
		// (get) Token: 0x06002B4C RID: 11084 RVA: 0x000734D3 File Offset: 0x000716D3
		// (set) Token: 0x06002B4D RID: 11085 RVA: 0x000734DB File Offset: 0x000716DB
		[DefaultValue(100000)]
		[XmlAttribute]
		public int sy
		{
			get
			{
				return this.syField;
			}
			set
			{
				this.syField = value;
			}
		}

		// Token: 0x17000F9C RID: 3996
		// (get) Token: 0x06002B4E RID: 11086 RVA: 0x000734E4 File Offset: 0x000716E4
		// (set) Token: 0x06002B4F RID: 11087 RVA: 0x000734EC File Offset: 0x000716EC
		[DefaultValue(0)]
		[XmlAttribute]
		public int kx
		{
			get
			{
				return this.kxField;
			}
			set
			{
				this.kxField = value;
			}
		}

		// Token: 0x17000F9D RID: 3997
		// (get) Token: 0x06002B50 RID: 11088 RVA: 0x000734F5 File Offset: 0x000716F5
		// (set) Token: 0x06002B51 RID: 11089 RVA: 0x000734FD File Offset: 0x000716FD
		[XmlAttribute]
		[DefaultValue(0)]
		public int ky
		{
			get
			{
				return this.kyField;
			}
			set
			{
				this.kyField = value;
			}
		}

		// Token: 0x17000F9E RID: 3998
		// (get) Token: 0x06002B52 RID: 11090 RVA: 0x00073506 File Offset: 0x00071706
		// (set) Token: 0x06002B53 RID: 11091 RVA: 0x0007350E File Offset: 0x0007170E
		[DefaultValue(ST_RectAlignment.b)]
		[XmlAttribute]
		public ST_RectAlignment algn
		{
			get
			{
				return this.algnField;
			}
			set
			{
				this.algnField = value;
			}
		}

		// Token: 0x17000F9F RID: 3999
		// (get) Token: 0x06002B54 RID: 11092 RVA: 0x00073517 File Offset: 0x00071717
		// (set) Token: 0x06002B55 RID: 11093 RVA: 0x0007351F File Offset: 0x0007171F
		[XmlAttribute]
		[DefaultValue(true)]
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

		// Token: 0x04001BB4 RID: 7092
		private CT_ScRgbColor scrgbClrField;

		// Token: 0x04001BB5 RID: 7093
		private CT_SRgbColor srgbClrField;

		// Token: 0x04001BB6 RID: 7094
		private CT_HslColor hslClrField;

		// Token: 0x04001BB7 RID: 7095
		private CT_SystemColor sysClrField;

		// Token: 0x04001BB8 RID: 7096
		private CT_SchemeColor schemeClrField;

		// Token: 0x04001BB9 RID: 7097
		private CT_PresetColor prstClrField;

		// Token: 0x04001BBA RID: 7098
		private long blurRadField;

		// Token: 0x04001BBB RID: 7099
		private long distField;

		// Token: 0x04001BBC RID: 7100
		private int dirField;

		// Token: 0x04001BBD RID: 7101
		private int sxField;

		// Token: 0x04001BBE RID: 7102
		private int syField;

		// Token: 0x04001BBF RID: 7103
		private int kxField;

		// Token: 0x04001BC0 RID: 7104
		private int kyField;

		// Token: 0x04001BC1 RID: 7105
		private ST_RectAlignment algnField;

		// Token: 0x04001BC2 RID: 7106
		private bool rotWithShapeField;
	}
}
