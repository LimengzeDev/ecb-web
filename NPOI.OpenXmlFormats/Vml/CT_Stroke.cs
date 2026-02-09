using System;
using System.ComponentModel;
using System.IO;
using System.Xml;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;
using NPOI.OpenXmlFormats.Util;

namespace NPOI.OpenXmlFormats.Vml
{
	// Token: 0x020005B2 RID: 1458
	[XmlType(Namespace = "urn:schemas-microsoft-com:vml")]
	[XmlRoot(Namespace = "urn:schemas-microsoft-com:vml", IsNullable = true)]
	[DesignerCategory("code")]
	[Serializable]
	public class CT_Stroke
	{
		// Token: 0x06003A28 RID: 14888 RVA: 0x0008C1CC File Offset: 0x0008A3CC
		public static CT_Stroke Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_Stroke ct_Stroke = new CT_Stroke();
			ct_Stroke.id = NPOI.OpenXml4Net.Util.XmlHelper.ReadString(node.Attributes["id"]);
			if (node.Attributes["on"] != null)
			{
				ct_Stroke.on = NPOI.OpenXmlFormats.Util.XmlHelper.ReadTrueFalse2(node.Attributes["on"]);
			}
			ct_Stroke.weight = NPOI.OpenXml4Net.Util.XmlHelper.ReadString(node.Attributes["weight"]);
			ct_Stroke.color = NPOI.OpenXml4Net.Util.XmlHelper.ReadString(node.Attributes["color"]);
			ct_Stroke.opacity = NPOI.OpenXml4Net.Util.XmlHelper.ReadString(node.Attributes["opacity"]);
			if (node.Attributes["linestyle"] != null)
			{
				ct_Stroke.linestyle = (ST_StrokeLineStyle)Enum.Parse(typeof(ST_StrokeLineStyle), node.Attributes["linestyle"].Value);
				ct_Stroke.linestyleFieldSpecified = true;
			}
			else
			{
				ct_Stroke.linestyleFieldSpecified = false;
			}
			if (node.Attributes["miterlimit"] != null)
			{
				ct_Stroke.miterlimit = NPOI.OpenXml4Net.Util.XmlHelper.ReadDecimal(node.Attributes["miterlimit"]);
				ct_Stroke.miterlimitFieldSpecified = true;
			}
			else
			{
				ct_Stroke.miterlimitFieldSpecified = false;
			}
			if (node.Attributes["joinstyle"] != null)
			{
				ct_Stroke.joinstyleFieldSpecified = true;
				ct_Stroke.joinstyle = (ST_StrokeJoinStyle)Enum.Parse(typeof(ST_StrokeJoinStyle), node.Attributes["joinstyle"].Value);
			}
			else
			{
				ct_Stroke.joinstyleFieldSpecified = false;
			}
			if (node.Attributes["endcap"] != null)
			{
				ct_Stroke.endcap = (ST_StrokeEndCap)Enum.Parse(typeof(ST_StrokeEndCap), node.Attributes["endcap"].Value);
				ct_Stroke.endcapFieldSpecified = true;
			}
			else
			{
				ct_Stroke.endcapFieldSpecified = false;
			}
			ct_Stroke.dashstyle = NPOI.OpenXml4Net.Util.XmlHelper.ReadString(node.Attributes["dashstyle"]);
			if (node.Attributes["filltype"] != null)
			{
				ct_Stroke.filltype = (ST_FillType)Enum.Parse(typeof(ST_FillType), node.Attributes["filltype"].Value);
				ct_Stroke.filltypeFieldSpecified = true;
			}
			else
			{
				ct_Stroke.filltypeFieldSpecified = false;
			}
			ct_Stroke.src = NPOI.OpenXml4Net.Util.XmlHelper.ReadString(node.Attributes["src"]);
			if (node.Attributes["imageaspect"] != null)
			{
				ct_Stroke.imageaspect = (ST_ImageAspect)Enum.Parse(typeof(ST_ImageAspect), node.Attributes["imageaspect"].Value);
				ct_Stroke.imageaspectFieldSpecified = true;
			}
			else
			{
				ct_Stroke.imageaspectFieldSpecified = false;
			}
			ct_Stroke.imagesize = NPOI.OpenXml4Net.Util.XmlHelper.ReadString(node.Attributes["imagesize"]);
			if (node.Attributes["imagealignshape"] != null)
			{
				ct_Stroke.imagealignshape = NPOI.OpenXmlFormats.Util.XmlHelper.ReadTrueFalse2(node.Attributes["imagealignshape"]);
				ct_Stroke.imagealignshapeSpecified = true;
			}
			else
			{
				ct_Stroke.imagealignshapeSpecified = false;
			}
			ct_Stroke.color2 = NPOI.OpenXml4Net.Util.XmlHelper.ReadString(node.Attributes["color2"]);
			if (node.Attributes["startarrow"] != null)
			{
				ct_Stroke.startarrow = (ST_StrokeArrowType)Enum.Parse(typeof(ST_StrokeArrowType), node.Attributes["startarrow"].Value);
				ct_Stroke.startarrowFieldSpecified = true;
			}
			else
			{
				ct_Stroke.startarrowFieldSpecified = false;
			}
			if (node.Attributes["startarrowwidth"] != null)
			{
				ct_Stroke.startarrowwidth = (ST_StrokeArrowWidth)Enum.Parse(typeof(ST_StrokeArrowWidth), node.Attributes["startarrowwidth"].Value);
				ct_Stroke.startarrowwidthFieldSpecified = true;
			}
			else
			{
				ct_Stroke.startarrowwidthFieldSpecified = false;
			}
			if (node.Attributes["startarrowlength"] != null)
			{
				ct_Stroke.startarrowlength = (ST_StrokeArrowLength)Enum.Parse(typeof(ST_StrokeArrowLength), node.Attributes["startarrowlength"].Value);
				ct_Stroke.startarrowlengthFieldSpecified = true;
			}
			else
			{
				ct_Stroke.startarrowlengthFieldSpecified = false;
			}
			if (node.Attributes["endarrow"] != null)
			{
				ct_Stroke.endarrow = (ST_StrokeArrowType)Enum.Parse(typeof(ST_StrokeArrowType), node.Attributes["endarrow"].Value);
				ct_Stroke.endarrowFieldSpecified = true;
			}
			else
			{
				ct_Stroke.endarrowFieldSpecified = false;
			}
			if (node.Attributes["endarrowwidth"] != null)
			{
				ct_Stroke.endarrowwidth = (ST_StrokeArrowWidth)Enum.Parse(typeof(ST_StrokeArrowWidth), node.Attributes["endarrowwidth"].Value);
				ct_Stroke.endarrowwidthFieldSpecified = true;
			}
			else
			{
				ct_Stroke.endarrowwidthFieldSpecified = false;
			}
			if (node.Attributes["endarrowlength"] != null)
			{
				ct_Stroke.endarrowlength = (ST_StrokeArrowLength)Enum.Parse(typeof(ST_StrokeArrowLength), node.Attributes["endarrowlength"].Value);
				ct_Stroke.endarrowlengthFieldSpecified = true;
			}
			else
			{
				ct_Stroke.endarrowlengthFieldSpecified = false;
			}
			if (node.Attributes["insetpen"] != null)
			{
				ct_Stroke.insetpen = NPOI.OpenXmlFormats.Util.XmlHelper.ReadTrueFalse2(node.Attributes["insetpen"]);
			}
			return ct_Stroke;
		}

		// Token: 0x06003A29 RID: 14889 RVA: 0x0008C70C File Offset: 0x0008A90C
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<v:{0}", nodeName));
			NPOI.OpenXml4Net.Util.XmlHelper.WriteAttribute(sw, "id", this.id);
			NPOI.OpenXmlFormats.Util.XmlHelper.WriteAttribute(sw, "on", this.on);
			NPOI.OpenXml4Net.Util.XmlHelper.WriteAttribute(sw, "weight", this.weight);
			NPOI.OpenXml4Net.Util.XmlHelper.WriteAttribute(sw, "color", this.color);
			NPOI.OpenXml4Net.Util.XmlHelper.WriteAttribute(sw, "opacity", this.opacity);
			if (this.linestyleFieldSpecified)
			{
				NPOI.OpenXml4Net.Util.XmlHelper.WriteAttribute(sw, "linestyle", this.linestyle.ToString());
			}
			if (this.miterlimitFieldSpecified)
			{
				NPOI.OpenXml4Net.Util.XmlHelper.WriteAttribute(sw, "miterlimit", (double)((float)this.miterlimit));
			}
			if (this.joinstyleFieldSpecified)
			{
				NPOI.OpenXml4Net.Util.XmlHelper.WriteAttribute(sw, "joinstyle", this.joinstyle.ToString());
			}
			if (this.endcapFieldSpecified)
			{
				NPOI.OpenXml4Net.Util.XmlHelper.WriteAttribute(sw, "endcap", this.endcap.ToString());
			}
			NPOI.OpenXml4Net.Util.XmlHelper.WriteAttribute(sw, "dashstyle", this.dashstyle);
			if (this.filltypeFieldSpecified)
			{
				NPOI.OpenXml4Net.Util.XmlHelper.WriteAttribute(sw, "filltype", this.filltype.ToString());
			}
			NPOI.OpenXml4Net.Util.XmlHelper.WriteAttribute(sw, "src", this.src);
			if (this.imageaspectFieldSpecified)
			{
				NPOI.OpenXml4Net.Util.XmlHelper.WriteAttribute(sw, "imageaspect", this.imageaspect.ToString());
			}
			NPOI.OpenXml4Net.Util.XmlHelper.WriteAttribute(sw, "imagesize", this.imagesize);
			if (this.imagealignshapeFieldSpecified)
			{
				NPOI.OpenXmlFormats.Util.XmlHelper.WriteAttribute(sw, "imagealignshape", this.imagealignshape);
			}
			NPOI.OpenXml4Net.Util.XmlHelper.WriteAttribute(sw, "color2", this.color2);
			if (this.startarrowSpecified)
			{
				NPOI.OpenXml4Net.Util.XmlHelper.WriteAttribute(sw, "startarrow", this.startarrow.ToString());
			}
			if (this.startarrowwidthFieldSpecified)
			{
				NPOI.OpenXml4Net.Util.XmlHelper.WriteAttribute(sw, "startarrowwidth", this.startarrowwidth.ToString());
			}
			if (this.startarrowlengthFieldSpecified)
			{
				NPOI.OpenXml4Net.Util.XmlHelper.WriteAttribute(sw, "startarrowlength", this.startarrowlength.ToString());
			}
			if (this.endarrowFieldSpecified)
			{
				NPOI.OpenXml4Net.Util.XmlHelper.WriteAttribute(sw, "endarrow", this.endarrow.ToString());
			}
			if (this.endarrowwidthFieldSpecified)
			{
				NPOI.OpenXml4Net.Util.XmlHelper.WriteAttribute(sw, "endarrowwidth", this.endarrowwidth.ToString());
			}
			if (this.endarrowlengthFieldSpecified)
			{
				NPOI.OpenXml4Net.Util.XmlHelper.WriteAttribute(sw, "endarrowlength", this.endarrowlength.ToString());
			}
			NPOI.OpenXmlFormats.Util.XmlHelper.WriteAttribute(sw, "insetpen", this.insetpen);
			sw.Write("/>");
		}

		// Token: 0x170015A0 RID: 5536
		// (get) Token: 0x06003A2A RID: 14890 RVA: 0x0008C999 File Offset: 0x0008AB99
		// (set) Token: 0x06003A2B RID: 14891 RVA: 0x0008C9A1 File Offset: 0x0008ABA1
		[XmlAttribute]
		public string id
		{
			get
			{
				return this.idField;
			}
			set
			{
				this.idField = value;
			}
		}

		// Token: 0x170015A1 RID: 5537
		// (get) Token: 0x06003A2C RID: 14892 RVA: 0x0008C9AA File Offset: 0x0008ABAA
		// (set) Token: 0x06003A2D RID: 14893 RVA: 0x0008C9B2 File Offset: 0x0008ABB2
		[XmlAttribute]
		public ST_TrueFalse on
		{
			get
			{
				return this.onField;
			}
			set
			{
				this.onField = value;
			}
		}

		// Token: 0x170015A2 RID: 5538
		// (get) Token: 0x06003A2E RID: 14894 RVA: 0x0008C9BB File Offset: 0x0008ABBB
		// (set) Token: 0x06003A2F RID: 14895 RVA: 0x0008C9C3 File Offset: 0x0008ABC3
		[XmlIgnore]
		public bool onSpecified
		{
			get
			{
				return this.onFieldSpecified;
			}
			set
			{
				this.onFieldSpecified = value;
			}
		}

		// Token: 0x170015A3 RID: 5539
		// (get) Token: 0x06003A30 RID: 14896 RVA: 0x0008C9CC File Offset: 0x0008ABCC
		// (set) Token: 0x06003A31 RID: 14897 RVA: 0x0008C9D4 File Offset: 0x0008ABD4
		[XmlAttribute]
		public string weight
		{
			get
			{
				return this.weightField;
			}
			set
			{
				this.weightField = value;
			}
		}

		// Token: 0x170015A4 RID: 5540
		// (get) Token: 0x06003A32 RID: 14898 RVA: 0x0008C9DD File Offset: 0x0008ABDD
		// (set) Token: 0x06003A33 RID: 14899 RVA: 0x0008C9E5 File Offset: 0x0008ABE5
		[XmlAttribute]
		public string color
		{
			get
			{
				return this.colorField;
			}
			set
			{
				this.colorField = value;
			}
		}

		// Token: 0x170015A5 RID: 5541
		// (get) Token: 0x06003A34 RID: 14900 RVA: 0x0008C9EE File Offset: 0x0008ABEE
		// (set) Token: 0x06003A35 RID: 14901 RVA: 0x0008C9F6 File Offset: 0x0008ABF6
		[XmlAttribute]
		public string opacity
		{
			get
			{
				return this.opacityField;
			}
			set
			{
				this.opacityField = value;
			}
		}

		// Token: 0x170015A6 RID: 5542
		// (get) Token: 0x06003A36 RID: 14902 RVA: 0x0008C9FF File Offset: 0x0008ABFF
		// (set) Token: 0x06003A37 RID: 14903 RVA: 0x0008CA07 File Offset: 0x0008AC07
		[XmlAttribute]
		public ST_StrokeLineStyle linestyle
		{
			get
			{
				return this.linestyleField;
			}
			set
			{
				this.linestyleField = value;
				this.linestyleFieldSpecified = true;
			}
		}

		// Token: 0x170015A7 RID: 5543
		// (get) Token: 0x06003A38 RID: 14904 RVA: 0x0008CA17 File Offset: 0x0008AC17
		// (set) Token: 0x06003A39 RID: 14905 RVA: 0x0008CA1F File Offset: 0x0008AC1F
		[XmlIgnore]
		public bool linestyleSpecified
		{
			get
			{
				return this.linestyleFieldSpecified;
			}
			set
			{
				this.linestyleFieldSpecified = value;
			}
		}

		// Token: 0x170015A8 RID: 5544
		// (get) Token: 0x06003A3A RID: 14906 RVA: 0x0008CA28 File Offset: 0x0008AC28
		// (set) Token: 0x06003A3B RID: 14907 RVA: 0x0008CA30 File Offset: 0x0008AC30
		[XmlAttribute]
		public decimal miterlimit
		{
			get
			{
				return this.miterlimitField;
			}
			set
			{
				this.miterlimitField = value;
				this.miterlimitFieldSpecified = true;
			}
		}

		// Token: 0x170015A9 RID: 5545
		// (get) Token: 0x06003A3C RID: 14908 RVA: 0x0008CA40 File Offset: 0x0008AC40
		// (set) Token: 0x06003A3D RID: 14909 RVA: 0x0008CA48 File Offset: 0x0008AC48
		[XmlIgnore]
		public bool miterlimitSpecified
		{
			get
			{
				return this.miterlimitFieldSpecified;
			}
			set
			{
				this.miterlimitFieldSpecified = value;
			}
		}

		// Token: 0x170015AA RID: 5546
		// (get) Token: 0x06003A3E RID: 14910 RVA: 0x0008CA51 File Offset: 0x0008AC51
		// (set) Token: 0x06003A3F RID: 14911 RVA: 0x0008CA59 File Offset: 0x0008AC59
		[XmlAttribute]
		public ST_StrokeJoinStyle joinstyle
		{
			get
			{
				return this.joinstyleField;
			}
			set
			{
				this.joinstyleField = value;
				this.joinstyleFieldSpecified = true;
			}
		}

		// Token: 0x170015AB RID: 5547
		// (get) Token: 0x06003A40 RID: 14912 RVA: 0x0008CA69 File Offset: 0x0008AC69
		// (set) Token: 0x06003A41 RID: 14913 RVA: 0x0008CA71 File Offset: 0x0008AC71
		[XmlIgnore]
		public bool joinstyleSpecified
		{
			get
			{
				return this.joinstyleFieldSpecified;
			}
			set
			{
				this.joinstyleFieldSpecified = value;
			}
		}

		// Token: 0x170015AC RID: 5548
		// (get) Token: 0x06003A42 RID: 14914 RVA: 0x0008CA7A File Offset: 0x0008AC7A
		// (set) Token: 0x06003A43 RID: 14915 RVA: 0x0008CA82 File Offset: 0x0008AC82
		[XmlAttribute]
		public ST_StrokeEndCap endcap
		{
			get
			{
				return this.endcapField;
			}
			set
			{
				this.endcapField = value;
				this.endcapFieldSpecified = true;
			}
		}

		// Token: 0x170015AD RID: 5549
		// (get) Token: 0x06003A44 RID: 14916 RVA: 0x0008CA92 File Offset: 0x0008AC92
		// (set) Token: 0x06003A45 RID: 14917 RVA: 0x0008CA9A File Offset: 0x0008AC9A
		[XmlIgnore]
		public bool endcapSpecified
		{
			get
			{
				return this.endcapFieldSpecified;
			}
			set
			{
				this.endcapFieldSpecified = value;
			}
		}

		// Token: 0x170015AE RID: 5550
		// (get) Token: 0x06003A46 RID: 14918 RVA: 0x0008CAA3 File Offset: 0x0008ACA3
		// (set) Token: 0x06003A47 RID: 14919 RVA: 0x0008CAAB File Offset: 0x0008ACAB
		[XmlAttribute]
		public string dashstyle
		{
			get
			{
				return this.dashstyleField;
			}
			set
			{
				this.dashstyleField = value;
			}
		}

		// Token: 0x170015AF RID: 5551
		// (get) Token: 0x06003A48 RID: 14920 RVA: 0x0008CAB4 File Offset: 0x0008ACB4
		// (set) Token: 0x06003A49 RID: 14921 RVA: 0x0008CABC File Offset: 0x0008ACBC
		[XmlAttribute]
		public ST_FillType filltype
		{
			get
			{
				return this.filltypeField;
			}
			set
			{
				this.filltypeField = value;
				this.filltypeFieldSpecified = true;
			}
		}

		// Token: 0x170015B0 RID: 5552
		// (get) Token: 0x06003A4A RID: 14922 RVA: 0x0008CACC File Offset: 0x0008ACCC
		// (set) Token: 0x06003A4B RID: 14923 RVA: 0x0008CAD4 File Offset: 0x0008ACD4
		[XmlIgnore]
		public bool filltypeSpecified
		{
			get
			{
				return this.filltypeFieldSpecified;
			}
			set
			{
				this.filltypeFieldSpecified = value;
			}
		}

		// Token: 0x170015B1 RID: 5553
		// (get) Token: 0x06003A4C RID: 14924 RVA: 0x0008CADD File Offset: 0x0008ACDD
		// (set) Token: 0x06003A4D RID: 14925 RVA: 0x0008CAE5 File Offset: 0x0008ACE5
		[XmlAttribute]
		public string src
		{
			get
			{
				return this.srcField;
			}
			set
			{
				this.srcField = value;
			}
		}

		// Token: 0x170015B2 RID: 5554
		// (get) Token: 0x06003A4E RID: 14926 RVA: 0x0008CAEE File Offset: 0x0008ACEE
		// (set) Token: 0x06003A4F RID: 14927 RVA: 0x0008CAF6 File Offset: 0x0008ACF6
		[XmlAttribute]
		public ST_ImageAspect imageaspect
		{
			get
			{
				return this.imageaspectField;
			}
			set
			{
				this.imageaspectField = value;
				this.imageaspectFieldSpecified = true;
			}
		}

		// Token: 0x170015B3 RID: 5555
		// (get) Token: 0x06003A50 RID: 14928 RVA: 0x0008CB06 File Offset: 0x0008AD06
		// (set) Token: 0x06003A51 RID: 14929 RVA: 0x0008CB0E File Offset: 0x0008AD0E
		[XmlIgnore]
		public bool imageaspectSpecified
		{
			get
			{
				return this.imageaspectFieldSpecified;
			}
			set
			{
				this.imageaspectFieldSpecified = value;
			}
		}

		// Token: 0x170015B4 RID: 5556
		// (get) Token: 0x06003A52 RID: 14930 RVA: 0x0008CB17 File Offset: 0x0008AD17
		// (set) Token: 0x06003A53 RID: 14931 RVA: 0x0008CB1F File Offset: 0x0008AD1F
		[XmlAttribute]
		public string imagesize
		{
			get
			{
				return this.imagesizeField;
			}
			set
			{
				this.imagesizeField = value;
			}
		}

		// Token: 0x170015B5 RID: 5557
		// (get) Token: 0x06003A54 RID: 14932 RVA: 0x0008CB28 File Offset: 0x0008AD28
		// (set) Token: 0x06003A55 RID: 14933 RVA: 0x0008CB30 File Offset: 0x0008AD30
		[XmlAttribute]
		public ST_TrueFalse imagealignshape
		{
			get
			{
				return this.imagealignshapeField;
			}
			set
			{
				this.imagealignshapeField = value;
				this.imagealignshapeFieldSpecified = true;
			}
		}

		// Token: 0x170015B6 RID: 5558
		// (get) Token: 0x06003A56 RID: 14934 RVA: 0x0008CB40 File Offset: 0x0008AD40
		// (set) Token: 0x06003A57 RID: 14935 RVA: 0x0008CB48 File Offset: 0x0008AD48
		[XmlIgnore]
		public bool imagealignshapeSpecified
		{
			get
			{
				return this.imagealignshapeFieldSpecified;
			}
			set
			{
				this.imagealignshapeFieldSpecified = value;
			}
		}

		// Token: 0x170015B7 RID: 5559
		// (get) Token: 0x06003A58 RID: 14936 RVA: 0x0008CB51 File Offset: 0x0008AD51
		// (set) Token: 0x06003A59 RID: 14937 RVA: 0x0008CB59 File Offset: 0x0008AD59
		[XmlAttribute]
		public string color2
		{
			get
			{
				return this.color2Field;
			}
			set
			{
				this.color2Field = value;
			}
		}

		// Token: 0x170015B8 RID: 5560
		// (get) Token: 0x06003A5A RID: 14938 RVA: 0x0008CB62 File Offset: 0x0008AD62
		// (set) Token: 0x06003A5B RID: 14939 RVA: 0x0008CB6A File Offset: 0x0008AD6A
		[XmlAttribute]
		public ST_StrokeArrowType startarrow
		{
			get
			{
				return this.startarrowField;
			}
			set
			{
				this.startarrowField = value;
				this.startarrowFieldSpecified = true;
			}
		}

		// Token: 0x170015B9 RID: 5561
		// (get) Token: 0x06003A5C RID: 14940 RVA: 0x0008CB7A File Offset: 0x0008AD7A
		// (set) Token: 0x06003A5D RID: 14941 RVA: 0x0008CB82 File Offset: 0x0008AD82
		[XmlIgnore]
		public bool startarrowSpecified
		{
			get
			{
				return this.startarrowFieldSpecified;
			}
			set
			{
				this.startarrowFieldSpecified = value;
			}
		}

		// Token: 0x170015BA RID: 5562
		// (get) Token: 0x06003A5E RID: 14942 RVA: 0x0008CB8B File Offset: 0x0008AD8B
		// (set) Token: 0x06003A5F RID: 14943 RVA: 0x0008CB93 File Offset: 0x0008AD93
		[XmlAttribute]
		public ST_StrokeArrowWidth startarrowwidth
		{
			get
			{
				return this.startarrowwidthField;
			}
			set
			{
				this.startarrowwidthField = value;
				this.startarrowwidthFieldSpecified = true;
			}
		}

		// Token: 0x170015BB RID: 5563
		// (get) Token: 0x06003A60 RID: 14944 RVA: 0x0008CBA3 File Offset: 0x0008ADA3
		// (set) Token: 0x06003A61 RID: 14945 RVA: 0x0008CBAB File Offset: 0x0008ADAB
		[XmlIgnore]
		public bool startarrowwidthSpecified
		{
			get
			{
				return this.startarrowwidthFieldSpecified;
			}
			set
			{
				this.startarrowwidthFieldSpecified = value;
			}
		}

		// Token: 0x170015BC RID: 5564
		// (get) Token: 0x06003A62 RID: 14946 RVA: 0x0008CBB4 File Offset: 0x0008ADB4
		// (set) Token: 0x06003A63 RID: 14947 RVA: 0x0008CBBC File Offset: 0x0008ADBC
		[XmlAttribute]
		public ST_StrokeArrowLength startarrowlength
		{
			get
			{
				return this.startarrowlengthField;
			}
			set
			{
				this.startarrowlengthField = value;
				this.startarrowlengthFieldSpecified = true;
			}
		}

		// Token: 0x170015BD RID: 5565
		// (get) Token: 0x06003A64 RID: 14948 RVA: 0x0008CBCC File Offset: 0x0008ADCC
		// (set) Token: 0x06003A65 RID: 14949 RVA: 0x0008CBD4 File Offset: 0x0008ADD4
		[XmlIgnore]
		public bool startarrowlengthSpecified
		{
			get
			{
				return this.startarrowlengthFieldSpecified;
			}
			set
			{
				this.startarrowlengthFieldSpecified = value;
			}
		}

		// Token: 0x170015BE RID: 5566
		// (get) Token: 0x06003A66 RID: 14950 RVA: 0x0008CBDD File Offset: 0x0008ADDD
		// (set) Token: 0x06003A67 RID: 14951 RVA: 0x0008CBE5 File Offset: 0x0008ADE5
		[XmlAttribute]
		public ST_StrokeArrowType endarrow
		{
			get
			{
				return this.endarrowField;
			}
			set
			{
				this.endarrowField = value;
				this.endarrowFieldSpecified = true;
			}
		}

		// Token: 0x170015BF RID: 5567
		// (get) Token: 0x06003A68 RID: 14952 RVA: 0x0008CBF5 File Offset: 0x0008ADF5
		// (set) Token: 0x06003A69 RID: 14953 RVA: 0x0008CBFD File Offset: 0x0008ADFD
		[XmlIgnore]
		public bool endarrowSpecified
		{
			get
			{
				return this.endarrowFieldSpecified;
			}
			set
			{
				this.endarrowFieldSpecified = value;
			}
		}

		// Token: 0x170015C0 RID: 5568
		// (get) Token: 0x06003A6A RID: 14954 RVA: 0x0008CC06 File Offset: 0x0008AE06
		// (set) Token: 0x06003A6B RID: 14955 RVA: 0x0008CC0E File Offset: 0x0008AE0E
		[XmlAttribute]
		public ST_StrokeArrowWidth endarrowwidth
		{
			get
			{
				return this.endarrowwidthField;
			}
			set
			{
				this.endarrowwidthField = value;
				this.endarrowwidthFieldSpecified = true;
			}
		}

		// Token: 0x170015C1 RID: 5569
		// (get) Token: 0x06003A6C RID: 14956 RVA: 0x0008CC1E File Offset: 0x0008AE1E
		// (set) Token: 0x06003A6D RID: 14957 RVA: 0x0008CC26 File Offset: 0x0008AE26
		[XmlIgnore]
		public bool endarrowwidthSpecified
		{
			get
			{
				return this.endarrowwidthFieldSpecified;
			}
			set
			{
				this.endarrowwidthFieldSpecified = value;
			}
		}

		// Token: 0x170015C2 RID: 5570
		// (get) Token: 0x06003A6E RID: 14958 RVA: 0x0008CC2F File Offset: 0x0008AE2F
		// (set) Token: 0x06003A6F RID: 14959 RVA: 0x0008CC37 File Offset: 0x0008AE37
		[XmlAttribute]
		public ST_StrokeArrowLength endarrowlength
		{
			get
			{
				return this.endarrowlengthField;
			}
			set
			{
				this.endarrowlengthField = value;
				this.endarrowlengthFieldSpecified = true;
			}
		}

		// Token: 0x170015C3 RID: 5571
		// (get) Token: 0x06003A70 RID: 14960 RVA: 0x0008CC47 File Offset: 0x0008AE47
		// (set) Token: 0x06003A71 RID: 14961 RVA: 0x0008CC4F File Offset: 0x0008AE4F
		[XmlIgnore]
		public bool endarrowlengthSpecified
		{
			get
			{
				return this.endarrowlengthFieldSpecified;
			}
			set
			{
				this.endarrowlengthFieldSpecified = value;
			}
		}

		// Token: 0x170015C4 RID: 5572
		// (get) Token: 0x06003A72 RID: 14962 RVA: 0x0008CC58 File Offset: 0x0008AE58
		// (set) Token: 0x06003A73 RID: 14963 RVA: 0x0008CC60 File Offset: 0x0008AE60
		[XmlAttribute]
		public ST_TrueFalse insetpen
		{
			get
			{
				return this.insetpenField;
			}
			set
			{
				this.insetpenField = value;
				this.insetpenFieldSpecified = true;
			}
		}

		// Token: 0x170015C5 RID: 5573
		// (get) Token: 0x06003A74 RID: 14964 RVA: 0x0008CC70 File Offset: 0x0008AE70
		// (set) Token: 0x06003A75 RID: 14965 RVA: 0x0008CC78 File Offset: 0x0008AE78
		[XmlIgnore]
		public bool insetpenSpecified
		{
			get
			{
				return this.insetpenFieldSpecified;
			}
			set
			{
				this.insetpenFieldSpecified = value;
			}
		}

		// Token: 0x0400247F RID: 9343
		private string idField;

		// Token: 0x04002480 RID: 9344
		private ST_TrueFalse onField;

		// Token: 0x04002481 RID: 9345
		private bool onFieldSpecified;

		// Token: 0x04002482 RID: 9346
		private string weightField;

		// Token: 0x04002483 RID: 9347
		private string colorField;

		// Token: 0x04002484 RID: 9348
		private string opacityField;

		// Token: 0x04002485 RID: 9349
		private ST_StrokeLineStyle linestyleField;

		// Token: 0x04002486 RID: 9350
		private bool linestyleFieldSpecified;

		// Token: 0x04002487 RID: 9351
		private decimal miterlimitField;

		// Token: 0x04002488 RID: 9352
		private bool miterlimitFieldSpecified;

		// Token: 0x04002489 RID: 9353
		private ST_StrokeJoinStyle joinstyleField;

		// Token: 0x0400248A RID: 9354
		private bool joinstyleFieldSpecified;

		// Token: 0x0400248B RID: 9355
		private ST_StrokeEndCap endcapField;

		// Token: 0x0400248C RID: 9356
		private bool endcapFieldSpecified;

		// Token: 0x0400248D RID: 9357
		private string dashstyleField;

		// Token: 0x0400248E RID: 9358
		private ST_FillType filltypeField;

		// Token: 0x0400248F RID: 9359
		private bool filltypeFieldSpecified;

		// Token: 0x04002490 RID: 9360
		private string srcField;

		// Token: 0x04002491 RID: 9361
		private ST_ImageAspect imageaspectField;

		// Token: 0x04002492 RID: 9362
		private bool imageaspectFieldSpecified;

		// Token: 0x04002493 RID: 9363
		private string imagesizeField;

		// Token: 0x04002494 RID: 9364
		private ST_TrueFalse imagealignshapeField;

		// Token: 0x04002495 RID: 9365
		private bool imagealignshapeFieldSpecified;

		// Token: 0x04002496 RID: 9366
		private string color2Field;

		// Token: 0x04002497 RID: 9367
		private ST_StrokeArrowType startarrowField;

		// Token: 0x04002498 RID: 9368
		private bool startarrowFieldSpecified;

		// Token: 0x04002499 RID: 9369
		private ST_StrokeArrowWidth startarrowwidthField;

		// Token: 0x0400249A RID: 9370
		private bool startarrowwidthFieldSpecified;

		// Token: 0x0400249B RID: 9371
		private ST_StrokeArrowLength startarrowlengthField;

		// Token: 0x0400249C RID: 9372
		private bool startarrowlengthFieldSpecified;

		// Token: 0x0400249D RID: 9373
		private ST_StrokeArrowType endarrowField;

		// Token: 0x0400249E RID: 9374
		private bool endarrowFieldSpecified;

		// Token: 0x0400249F RID: 9375
		private ST_StrokeArrowWidth endarrowwidthField;

		// Token: 0x040024A0 RID: 9376
		private bool endarrowwidthFieldSpecified;

		// Token: 0x040024A1 RID: 9377
		private ST_StrokeArrowLength endarrowlengthField;

		// Token: 0x040024A2 RID: 9378
		private bool endarrowlengthFieldSpecified;

		// Token: 0x040024A3 RID: 9379
		private ST_TrueFalse insetpenField;

		// Token: 0x040024A4 RID: 9380
		private bool insetpenFieldSpecified;
	}
}
