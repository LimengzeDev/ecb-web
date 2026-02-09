using System;
using System.ComponentModel;
using System.IO;
using System.Xml;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Spreadsheet
{
	// Token: 0x02000278 RID: 632
	[XmlType(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main")]
	[Serializable]
	public class CT_Col
	{
		// Token: 0x17000A56 RID: 2646
		// (get) Token: 0x06001B9C RID: 7068 RVA: 0x0004233B File Offset: 0x0004053B
		// (set) Token: 0x06001B9D RID: 7069 RVA: 0x00042343 File Offset: 0x00040543
		[XmlAttribute]
		public uint min
		{
			get
			{
				return this.minField;
			}
			set
			{
				this.minField = value;
			}
		}

		// Token: 0x17000A57 RID: 2647
		// (get) Token: 0x06001B9E RID: 7070 RVA: 0x0004234C File Offset: 0x0004054C
		// (set) Token: 0x06001B9F RID: 7071 RVA: 0x00042354 File Offset: 0x00040554
		[XmlAttribute]
		public uint max
		{
			get
			{
				return this.maxField;
			}
			set
			{
				this.maxField = value;
			}
		}

		// Token: 0x17000A58 RID: 2648
		// (get) Token: 0x06001BA0 RID: 7072 RVA: 0x0004235D File Offset: 0x0004055D
		// (set) Token: 0x06001BA1 RID: 7073 RVA: 0x00042365 File Offset: 0x00040565
		[XmlAttribute]
		public double width
		{
			get
			{
				return this.widthField;
			}
			set
			{
				this.widthField = value;
				this.widthSpecified = true;
			}
		}

		// Token: 0x17000A59 RID: 2649
		// (get) Token: 0x06001BA2 RID: 7074 RVA: 0x00042375 File Offset: 0x00040575
		// (set) Token: 0x06001BA3 RID: 7075 RVA: 0x0004237D File Offset: 0x0004057D
		[XmlIgnore]
		public bool widthSpecified
		{
			get
			{
				return this.widthSpecifiedField;
			}
			set
			{
				this.widthSpecifiedField = value;
			}
		}

		// Token: 0x06001BA4 RID: 7076 RVA: 0x00042386 File Offset: 0x00040586
		public bool IsSetBestFit()
		{
			return this.bestFitField;
		}

		// Token: 0x06001BA5 RID: 7077 RVA: 0x0004238E File Offset: 0x0004058E
		public bool IsSetCustomWidth()
		{
			return this.customWidthField;
		}

		// Token: 0x06001BA6 RID: 7078 RVA: 0x00042396 File Offset: 0x00040596
		public bool IsSetHidden()
		{
			return this.hiddenField;
		}

		// Token: 0x06001BA7 RID: 7079 RVA: 0x0004239E File Offset: 0x0004059E
		public bool IsSetStyle()
		{
			return this.styleField != null;
		}

		// Token: 0x06001BA8 RID: 7080 RVA: 0x000423AB File Offset: 0x000405AB
		public bool IsSetWidth()
		{
			return this.widthField > 0.0;
		}

		// Token: 0x06001BA9 RID: 7081 RVA: 0x000423BE File Offset: 0x000405BE
		public bool IsSetCollapsed()
		{
			return this.collapsedSpecifiedField;
		}

		// Token: 0x06001BAA RID: 7082 RVA: 0x000423C6 File Offset: 0x000405C6
		public bool IsSetPhonetic()
		{
			return this.phoneticField;
		}

		// Token: 0x06001BAB RID: 7083 RVA: 0x000423CE File Offset: 0x000405CE
		public bool IsSetOutlineLevel()
		{
			return this.outlineLevelField != 0;
		}

		// Token: 0x06001BAC RID: 7084 RVA: 0x000423DC File Offset: 0x000405DC
		public void UnsetHidden()
		{
			this.hiddenField = false;
		}

		// Token: 0x06001BAD RID: 7085 RVA: 0x000423E5 File Offset: 0x000405E5
		public void UnsetCollapsed()
		{
			this.collapsedField = true;
			this.collapsedSpecified = false;
		}

		// Token: 0x17000A5A RID: 2650
		// (get) Token: 0x06001BAE RID: 7086 RVA: 0x000423F5 File Offset: 0x000405F5
		// (set) Token: 0x06001BAF RID: 7087 RVA: 0x000423FD File Offset: 0x000405FD
		[XmlAttribute]
		public uint? style
		{
			get
			{
				return this.styleField;
			}
			set
			{
				this.styleField = value;
			}
		}

		// Token: 0x17000A5B RID: 2651
		// (get) Token: 0x06001BB0 RID: 7088 RVA: 0x00042406 File Offset: 0x00040606
		// (set) Token: 0x06001BB1 RID: 7089 RVA: 0x0004240E File Offset: 0x0004060E
		[DefaultValue(false)]
		[XmlAttribute]
		public bool hidden
		{
			get
			{
				return this.hiddenField;
			}
			set
			{
				this.hiddenField = value;
			}
		}

		// Token: 0x17000A5C RID: 2652
		// (get) Token: 0x06001BB2 RID: 7090 RVA: 0x00042417 File Offset: 0x00040617
		// (set) Token: 0x06001BB3 RID: 7091 RVA: 0x0004241F File Offset: 0x0004061F
		[XmlAttribute]
		[DefaultValue(false)]
		public bool bestFit
		{
			get
			{
				return this.bestFitField;
			}
			set
			{
				this.bestFitField = value;
			}
		}

		// Token: 0x17000A5D RID: 2653
		// (get) Token: 0x06001BB4 RID: 7092 RVA: 0x00042428 File Offset: 0x00040628
		// (set) Token: 0x06001BB5 RID: 7093 RVA: 0x00042430 File Offset: 0x00040630
		[DefaultValue(false)]
		[XmlAttribute]
		public bool customWidth
		{
			get
			{
				return this.customWidthField;
			}
			set
			{
				this.customWidthField = value;
			}
		}

		// Token: 0x17000A5E RID: 2654
		// (get) Token: 0x06001BB6 RID: 7094 RVA: 0x00042439 File Offset: 0x00040639
		// (set) Token: 0x06001BB7 RID: 7095 RVA: 0x00042441 File Offset: 0x00040641
		[DefaultValue(false)]
		[XmlAttribute]
		public bool phonetic
		{
			get
			{
				return this.phoneticField;
			}
			set
			{
				this.phoneticField = value;
			}
		}

		// Token: 0x17000A5F RID: 2655
		// (get) Token: 0x06001BB8 RID: 7096 RVA: 0x0004244A File Offset: 0x0004064A
		// (set) Token: 0x06001BB9 RID: 7097 RVA: 0x00042452 File Offset: 0x00040652
		[XmlAttribute]
		[DefaultValue(typeof(byte), "0")]
		public byte outlineLevel
		{
			get
			{
				return this.outlineLevelField;
			}
			set
			{
				this.outlineLevelField = value;
			}
		}

		// Token: 0x17000A60 RID: 2656
		// (get) Token: 0x06001BBA RID: 7098 RVA: 0x0004245B File Offset: 0x0004065B
		// (set) Token: 0x06001BBB RID: 7099 RVA: 0x00042463 File Offset: 0x00040663
		[DefaultValue(true)]
		[XmlAttribute]
		public bool collapsed
		{
			get
			{
				return this.collapsedField;
			}
			set
			{
				this.collapsedField = value;
				this.collapsedSpecifiedField = true;
			}
		}

		// Token: 0x17000A61 RID: 2657
		// (get) Token: 0x06001BBC RID: 7100 RVA: 0x00042473 File Offset: 0x00040673
		// (set) Token: 0x06001BBD RID: 7101 RVA: 0x0004247B File Offset: 0x0004067B
		[XmlIgnore]
		public bool collapsedSpecified
		{
			get
			{
				return this.collapsedSpecifiedField;
			}
			set
			{
				this.collapsedSpecifiedField = value;
			}
		}

		// Token: 0x06001BBF RID: 7103 RVA: 0x0004249C File Offset: 0x0004069C
		public static CT_Col Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_Col ct_Col = new CT_Col();
			ct_Col.min = XmlHelper.ReadUInt(node.Attributes["min"]);
			ct_Col.max = XmlHelper.ReadUInt(node.Attributes["max"]);
			ct_Col.width = XmlHelper.ReadDouble(node.Attributes["width"]);
			if (node.Attributes["style"] != null)
			{
				ct_Col.style = new uint?(XmlHelper.ReadUInt(node.Attributes["style"]));
			}
			else
			{
				ct_Col.style = null;
			}
			ct_Col.hidden = XmlHelper.ReadBool(node.Attributes["hidden"]);
			ct_Col.bestFit = XmlHelper.ReadBool(node.Attributes["bestFit"]);
			ct_Col.outlineLevel = XmlHelper.ReadByte(node.Attributes["outlineLevel"]);
			ct_Col.customWidth = XmlHelper.ReadBool(node.Attributes["customWidth"]);
			ct_Col.phonetic = XmlHelper.ReadBool(node.Attributes["phonetic"]);
			ct_Col.collapsed = XmlHelper.ReadBool(node.Attributes["collapsed"]);
			return ct_Col;
		}

		// Token: 0x06001BC0 RID: 7104 RVA: 0x000425EC File Offset: 0x000407EC
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "min", this.min);
			XmlHelper.WriteAttribute(sw, "max", this.max);
			XmlHelper.WriteAttribute(sw, "width", this.width);
			if (this.style != null)
			{
				XmlHelper.WriteAttribute(sw, "style", this.style.Value, true);
			}
			XmlHelper.WriteAttribute(sw, "hidden", this.hidden, false);
			XmlHelper.WriteAttribute(sw, "bestFit", this.bestFit, false);
			XmlHelper.WriteAttribute(sw, "customWidth", this.customWidth, false);
			XmlHelper.WriteAttribute(sw, "phonetic", this.phonetic, false);
			XmlHelper.WriteAttribute(sw, "outlineLevel", (int)this.outlineLevel);
			XmlHelper.WriteAttribute(sw, "collapsed", this.collapsed, false);
			sw.Write("/>");
		}

		// Token: 0x06001BC1 RID: 7105 RVA: 0x000426E0 File Offset: 0x000408E0
		public CT_Col Copy()
		{
			return new CT_Col
			{
				bestFitField = this.bestFitField,
				collapsedField = this.collapsedField,
				collapsedSpecifiedField = this.collapsedSpecifiedField,
				customWidthField = this.customWidthField,
				hiddenField = this.hiddenField,
				maxField = this.maxField,
				minField = this.minField,
				outlineLevelField = this.outlineLevelField,
				phoneticField = this.phoneticField,
				styleField = this.styleField,
				widthField = this.widthField,
				widthSpecifiedField = this.widthSpecifiedField
			};
		}

		// Token: 0x06001BC2 RID: 7106 RVA: 0x00042784 File Offset: 0x00040984
		public override bool Equals(object obj)
		{
			if (obj == null)
			{
				return false;
			}
			if (!(obj is CT_Col))
			{
				return false;
			}
			CT_Col ct_Col = obj as CT_Col;
			return ct_Col.min == this.min && ct_Col.max == this.max;
		}

		// Token: 0x06001BC3 RID: 7107 RVA: 0x000427C5 File Offset: 0x000409C5
		public override int GetHashCode()
		{
			return this.ToString().GetHashCode();
		}

		// Token: 0x06001BC4 RID: 7108 RVA: 0x000427D2 File Offset: 0x000409D2
		public override string ToString()
		{
			return string.Format("min:{0}, max:{1}, width:{2}", this.min, this.max, this.width);
		}

		// Token: 0x04000E75 RID: 3701
		private uint minField;

		// Token: 0x04000E76 RID: 3702
		private uint maxField;

		// Token: 0x04000E77 RID: 3703
		private double widthField;

		// Token: 0x04000E78 RID: 3704
		private bool widthSpecifiedField;

		// Token: 0x04000E79 RID: 3705
		private uint? styleField;

		// Token: 0x04000E7A RID: 3706
		private bool hiddenField;

		// Token: 0x04000E7B RID: 3707
		private bool bestFitField;

		// Token: 0x04000E7C RID: 3708
		private bool customWidthField;

		// Token: 0x04000E7D RID: 3709
		private bool phoneticField;

		// Token: 0x04000E7E RID: 3710
		private byte outlineLevelField;

		// Token: 0x04000E7F RID: 3711
		private bool collapsedField = true;

		// Token: 0x04000E80 RID: 3712
		private bool collapsedSpecifiedField = true;
	}
}
