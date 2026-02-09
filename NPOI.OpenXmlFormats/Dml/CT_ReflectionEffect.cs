using System;
using System.ComponentModel;
using System.IO;
using System.Xml;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Dml
{
	// Token: 0x0200043F RID: 1087
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main", IsNullable = true)]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main")]
	[Serializable]
	public class CT_ReflectionEffect
	{
		// Token: 0x06002B01 RID: 11009 RVA: 0x000728A0 File Offset: 0x00070AA0
		public static CT_ReflectionEffect Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_ReflectionEffect ct_ReflectionEffect = new CT_ReflectionEffect();
			ct_ReflectionEffect.blurRad = XmlHelper.ReadLong(node.Attributes["blurRad"]);
			ct_ReflectionEffect.stA = XmlHelper.ReadInt(node.Attributes["stA"]);
			ct_ReflectionEffect.stPos = XmlHelper.ReadInt(node.Attributes["stPos"]);
			ct_ReflectionEffect.endA = XmlHelper.ReadInt(node.Attributes["endA"]);
			ct_ReflectionEffect.endPos = XmlHelper.ReadInt(node.Attributes["endPos"]);
			ct_ReflectionEffect.dist = XmlHelper.ReadLong(node.Attributes["dist"]);
			ct_ReflectionEffect.dir = XmlHelper.ReadInt(node.Attributes["dir"]);
			ct_ReflectionEffect.fadeDir = XmlHelper.ReadInt(node.Attributes["fadeDir"]);
			ct_ReflectionEffect.sx = XmlHelper.ReadInt(node.Attributes["sx"]);
			ct_ReflectionEffect.sy = XmlHelper.ReadInt(node.Attributes["sy"]);
			ct_ReflectionEffect.kx = XmlHelper.ReadInt(node.Attributes["kx"]);
			ct_ReflectionEffect.ky = XmlHelper.ReadInt(node.Attributes["ky"]);
			if (node.Attributes["algn"] != null)
			{
				ct_ReflectionEffect.algn = (ST_RectAlignment)Enum.Parse(typeof(ST_RectAlignment), node.Attributes["algn"].Value);
			}
			ct_ReflectionEffect.rotWithShape = XmlHelper.ReadBool(node.Attributes["rotWithShape"]);
			return ct_ReflectionEffect;
		}

		// Token: 0x06002B02 RID: 11010 RVA: 0x00072A5C File Offset: 0x00070C5C
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<a:{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "blurRad", (double)this.blurRad);
			XmlHelper.WriteAttribute(sw, "stA", this.stA);
			XmlHelper.WriteAttribute(sw, "stPos", this.stPos);
			XmlHelper.WriteAttribute(sw, "endA", this.endA);
			XmlHelper.WriteAttribute(sw, "endPos", this.endPos);
			XmlHelper.WriteAttribute(sw, "dist", (double)this.dist);
			XmlHelper.WriteAttribute(sw, "dir", this.dir);
			XmlHelper.WriteAttribute(sw, "fadeDir", this.fadeDir);
			XmlHelper.WriteAttribute(sw, "sx", this.sx);
			XmlHelper.WriteAttribute(sw, "sy", this.sy);
			XmlHelper.WriteAttribute(sw, "kx", this.kx);
			XmlHelper.WriteAttribute(sw, "ky", this.ky);
			XmlHelper.WriteAttribute(sw, "algn", this.algn.ToString());
			XmlHelper.WriteAttribute(sw, "rotWithShape", this.rotWithShape);
			sw.Write(">");
			sw.Write(string.Format("</a:{0}>", nodeName));
		}

		// Token: 0x06002B03 RID: 11011 RVA: 0x00072B90 File Offset: 0x00070D90
		public CT_ReflectionEffect()
		{
			this.blurRadField = 0L;
			this.stAField = 100000;
			this.stPosField = 0;
			this.endAField = 0;
			this.endPosField = 100000;
			this.distField = 0L;
			this.dirField = 0;
			this.fadeDirField = 5400000;
			this.sxField = 100000;
			this.syField = 100000;
			this.kxField = 0;
			this.kyField = 0;
			this.algnField = ST_RectAlignment.b;
			this.rotWithShapeField = true;
		}

		// Token: 0x17000F7A RID: 3962
		// (get) Token: 0x06002B04 RID: 11012 RVA: 0x00072C1B File Offset: 0x00070E1B
		// (set) Token: 0x06002B05 RID: 11013 RVA: 0x00072C23 File Offset: 0x00070E23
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

		// Token: 0x17000F7B RID: 3963
		// (get) Token: 0x06002B06 RID: 11014 RVA: 0x00072C2C File Offset: 0x00070E2C
		// (set) Token: 0x06002B07 RID: 11015 RVA: 0x00072C34 File Offset: 0x00070E34
		[XmlAttribute]
		[DefaultValue(100000)]
		public int stA
		{
			get
			{
				return this.stAField;
			}
			set
			{
				this.stAField = value;
			}
		}

		// Token: 0x17000F7C RID: 3964
		// (get) Token: 0x06002B08 RID: 11016 RVA: 0x00072C3D File Offset: 0x00070E3D
		// (set) Token: 0x06002B09 RID: 11017 RVA: 0x00072C45 File Offset: 0x00070E45
		[DefaultValue(0)]
		[XmlAttribute]
		public int stPos
		{
			get
			{
				return this.stPosField;
			}
			set
			{
				this.stPosField = value;
			}
		}

		// Token: 0x17000F7D RID: 3965
		// (get) Token: 0x06002B0A RID: 11018 RVA: 0x00072C4E File Offset: 0x00070E4E
		// (set) Token: 0x06002B0B RID: 11019 RVA: 0x00072C56 File Offset: 0x00070E56
		[XmlAttribute]
		[DefaultValue(0)]
		public int endA
		{
			get
			{
				return this.endAField;
			}
			set
			{
				this.endAField = value;
			}
		}

		// Token: 0x17000F7E RID: 3966
		// (get) Token: 0x06002B0C RID: 11020 RVA: 0x00072C5F File Offset: 0x00070E5F
		// (set) Token: 0x06002B0D RID: 11021 RVA: 0x00072C67 File Offset: 0x00070E67
		[DefaultValue(100000)]
		[XmlAttribute]
		public int endPos
		{
			get
			{
				return this.endPosField;
			}
			set
			{
				this.endPosField = value;
			}
		}

		// Token: 0x17000F7F RID: 3967
		// (get) Token: 0x06002B0E RID: 11022 RVA: 0x00072C70 File Offset: 0x00070E70
		// (set) Token: 0x06002B0F RID: 11023 RVA: 0x00072C78 File Offset: 0x00070E78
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

		// Token: 0x17000F80 RID: 3968
		// (get) Token: 0x06002B10 RID: 11024 RVA: 0x00072C81 File Offset: 0x00070E81
		// (set) Token: 0x06002B11 RID: 11025 RVA: 0x00072C89 File Offset: 0x00070E89
		[XmlAttribute]
		[DefaultValue(0)]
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

		// Token: 0x17000F81 RID: 3969
		// (get) Token: 0x06002B12 RID: 11026 RVA: 0x00072C92 File Offset: 0x00070E92
		// (set) Token: 0x06002B13 RID: 11027 RVA: 0x00072C9A File Offset: 0x00070E9A
		[DefaultValue(5400000)]
		[XmlAttribute]
		public int fadeDir
		{
			get
			{
				return this.fadeDirField;
			}
			set
			{
				this.fadeDirField = value;
			}
		}

		// Token: 0x17000F82 RID: 3970
		// (get) Token: 0x06002B14 RID: 11028 RVA: 0x00072CA3 File Offset: 0x00070EA3
		// (set) Token: 0x06002B15 RID: 11029 RVA: 0x00072CAB File Offset: 0x00070EAB
		[XmlAttribute]
		[DefaultValue(100000)]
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

		// Token: 0x17000F83 RID: 3971
		// (get) Token: 0x06002B16 RID: 11030 RVA: 0x00072CB4 File Offset: 0x00070EB4
		// (set) Token: 0x06002B17 RID: 11031 RVA: 0x00072CBC File Offset: 0x00070EBC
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

		// Token: 0x17000F84 RID: 3972
		// (get) Token: 0x06002B18 RID: 11032 RVA: 0x00072CC5 File Offset: 0x00070EC5
		// (set) Token: 0x06002B19 RID: 11033 RVA: 0x00072CCD File Offset: 0x00070ECD
		[XmlAttribute]
		[DefaultValue(0)]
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

		// Token: 0x17000F85 RID: 3973
		// (get) Token: 0x06002B1A RID: 11034 RVA: 0x00072CD6 File Offset: 0x00070ED6
		// (set) Token: 0x06002B1B RID: 11035 RVA: 0x00072CDE File Offset: 0x00070EDE
		[DefaultValue(0)]
		[XmlAttribute]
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

		// Token: 0x17000F86 RID: 3974
		// (get) Token: 0x06002B1C RID: 11036 RVA: 0x00072CE7 File Offset: 0x00070EE7
		// (set) Token: 0x06002B1D RID: 11037 RVA: 0x00072CEF File Offset: 0x00070EEF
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

		// Token: 0x17000F87 RID: 3975
		// (get) Token: 0x06002B1E RID: 11038 RVA: 0x00072CF8 File Offset: 0x00070EF8
		// (set) Token: 0x06002B1F RID: 11039 RVA: 0x00072D00 File Offset: 0x00070F00
		[DefaultValue(true)]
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

		// Token: 0x04001B88 RID: 7048
		private long blurRadField;

		// Token: 0x04001B89 RID: 7049
		private int stAField;

		// Token: 0x04001B8A RID: 7050
		private int stPosField;

		// Token: 0x04001B8B RID: 7051
		private int endAField;

		// Token: 0x04001B8C RID: 7052
		private int endPosField;

		// Token: 0x04001B8D RID: 7053
		private long distField;

		// Token: 0x04001B8E RID: 7054
		private int dirField;

		// Token: 0x04001B8F RID: 7055
		private int fadeDirField;

		// Token: 0x04001B90 RID: 7056
		private int sxField;

		// Token: 0x04001B91 RID: 7057
		private int syField;

		// Token: 0x04001B92 RID: 7058
		private int kxField;

		// Token: 0x04001B93 RID: 7059
		private int kyField;

		// Token: 0x04001B94 RID: 7060
		private ST_RectAlignment algnField;

		// Token: 0x04001B95 RID: 7061
		private bool rotWithShapeField;
	}
}
