using System;
using System.ComponentModel;
using System.IO;
using System.Xml;
using System.Xml.Schema;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;
using NPOI.OpenXmlFormats.Util;

namespace NPOI.OpenXmlFormats.Vml
{
	// Token: 0x020005AE RID: 1454
	[DesignerCategory("code")]
	[XmlType(Namespace = "urn:schemas-microsoft-com:vml")]
	[XmlRoot(Namespace = "urn:schemas-microsoft-com:vml", IsNullable = true)]
	[Serializable]
	public class CT_ImageData
	{
		// Token: 0x060039A5 RID: 14757 RVA: 0x0008B398 File Offset: 0x00089598
		public static CT_ImageData Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_ImageData ct_ImageData = new CT_ImageData();
			ct_ImageData.id = NPOI.OpenXml4Net.Util.XmlHelper.ReadString(node.Attributes["id"]);
			ct_ImageData.src = NPOI.OpenXml4Net.Util.XmlHelper.ReadString(node.Attributes["src"]);
			ct_ImageData.cropleft = NPOI.OpenXml4Net.Util.XmlHelper.ReadString(node.Attributes["cropleft"]);
			ct_ImageData.croptop = NPOI.OpenXml4Net.Util.XmlHelper.ReadString(node.Attributes["croptop"]);
			ct_ImageData.cropright = NPOI.OpenXml4Net.Util.XmlHelper.ReadString(node.Attributes["cropright"]);
			ct_ImageData.cropbottom = NPOI.OpenXml4Net.Util.XmlHelper.ReadString(node.Attributes["cropbottom"]);
			ct_ImageData.gain = NPOI.OpenXml4Net.Util.XmlHelper.ReadString(node.Attributes["gain"]);
			ct_ImageData.blacklevel = NPOI.OpenXml4Net.Util.XmlHelper.ReadString(node.Attributes["blacklevel"]);
			ct_ImageData.gamma = NPOI.OpenXml4Net.Util.XmlHelper.ReadString(node.Attributes["gamma"]);
			if (node.Attributes["grayscale"] != null)
			{
				ct_ImageData.grayscale = NPOI.OpenXmlFormats.Util.XmlHelper.ReadTrueFalse2(node.Attributes["grayscale"]);
			}
			if (node.Attributes["bilevel"] != null)
			{
				ct_ImageData.bilevel = NPOI.OpenXmlFormats.Util.XmlHelper.ReadTrueFalse2(node.Attributes["bilevel"]);
			}
			ct_ImageData.chromakey = NPOI.OpenXml4Net.Util.XmlHelper.ReadString(node.Attributes["chromakey"]);
			ct_ImageData.embosscolor = NPOI.OpenXml4Net.Util.XmlHelper.ReadString(node.Attributes["embosscolor"]);
			ct_ImageData.recolortarget = NPOI.OpenXml4Net.Util.XmlHelper.ReadString(node.Attributes["recolortarget"]);
			ct_ImageData.pict = NPOI.OpenXml4Net.Util.XmlHelper.ReadString(node.Attributes["pict"]);
			ct_ImageData.href = NPOI.OpenXml4Net.Util.XmlHelper.ReadString(node.Attributes["r:href"]);
			ct_ImageData.relid = NPOI.OpenXml4Net.Util.XmlHelper.ReadString(node.Attributes["o:relid"]);
			ct_ImageData.title = NPOI.OpenXml4Net.Util.XmlHelper.ReadString(node.Attributes["o:title"]);
			ct_ImageData.movie = NPOI.OpenXml4Net.Util.XmlHelper.ReadString(node.Attributes["o:movie"]);
			ct_ImageData.oleid = NPOI.OpenXml4Net.Util.XmlHelper.ReadString(node.Attributes["o:oleid"]);
			return ct_ImageData;
		}

		// Token: 0x060039A6 RID: 14758 RVA: 0x0008B5F4 File Offset: 0x000897F4
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<v:{0}", nodeName));
			NPOI.OpenXml4Net.Util.XmlHelper.WriteAttribute(sw, "id", this.id);
			NPOI.OpenXml4Net.Util.XmlHelper.WriteAttribute(sw, "src", this.src);
			NPOI.OpenXml4Net.Util.XmlHelper.WriteAttribute(sw, "cropleft", this.cropleft);
			NPOI.OpenXml4Net.Util.XmlHelper.WriteAttribute(sw, "croptop", this.croptop);
			NPOI.OpenXml4Net.Util.XmlHelper.WriteAttribute(sw, "cropright", this.cropright);
			NPOI.OpenXml4Net.Util.XmlHelper.WriteAttribute(sw, "cropbottom", this.cropbottom);
			NPOI.OpenXml4Net.Util.XmlHelper.WriteAttribute(sw, "gain", this.gain);
			NPOI.OpenXml4Net.Util.XmlHelper.WriteAttribute(sw, "blacklevel", this.blacklevel);
			NPOI.OpenXml4Net.Util.XmlHelper.WriteAttribute(sw, "gamma", this.gamma);
			NPOI.OpenXmlFormats.Util.XmlHelper.WriteAttribute(sw, "grayscale", this.grayscale);
			NPOI.OpenXmlFormats.Util.XmlHelper.WriteAttribute(sw, "bilevel", this.bilevel);
			NPOI.OpenXml4Net.Util.XmlHelper.WriteAttribute(sw, "chromakey", this.chromakey);
			NPOI.OpenXml4Net.Util.XmlHelper.WriteAttribute(sw, "embosscolor", this.embosscolor);
			NPOI.OpenXml4Net.Util.XmlHelper.WriteAttribute(sw, "recolortarget", this.recolortarget);
			NPOI.OpenXml4Net.Util.XmlHelper.WriteAttribute(sw, "pict", this.pict);
			NPOI.OpenXml4Net.Util.XmlHelper.WriteAttribute(sw, "r:href", this.href);
			NPOI.OpenXml4Net.Util.XmlHelper.WriteAttribute(sw, "o:relid", this.relid);
			NPOI.OpenXml4Net.Util.XmlHelper.WriteAttribute(sw, "o:title", this.title);
			NPOI.OpenXml4Net.Util.XmlHelper.WriteAttribute(sw, "o:movie", this.movie);
			NPOI.OpenXml4Net.Util.XmlHelper.WriteAttribute(sw, "o:oleid", this.oleid);
			sw.Write("/>");
		}

		// Token: 0x17001563 RID: 5475
		// (get) Token: 0x060039A7 RID: 14759 RVA: 0x0008B771 File Offset: 0x00089971
		// (set) Token: 0x060039A8 RID: 14760 RVA: 0x0008B779 File Offset: 0x00089979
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

		// Token: 0x17001564 RID: 5476
		// (get) Token: 0x060039A9 RID: 14761 RVA: 0x0008B782 File Offset: 0x00089982
		// (set) Token: 0x060039AA RID: 14762 RVA: 0x0008B78A File Offset: 0x0008998A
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

		// Token: 0x17001565 RID: 5477
		// (get) Token: 0x060039AB RID: 14763 RVA: 0x0008B793 File Offset: 0x00089993
		// (set) Token: 0x060039AC RID: 14764 RVA: 0x0008B79B File Offset: 0x0008999B
		[XmlAttribute]
		public string cropleft
		{
			get
			{
				return this.cropleftField;
			}
			set
			{
				this.cropleftField = value;
			}
		}

		// Token: 0x17001566 RID: 5478
		// (get) Token: 0x060039AD RID: 14765 RVA: 0x0008B7A4 File Offset: 0x000899A4
		// (set) Token: 0x060039AE RID: 14766 RVA: 0x0008B7AC File Offset: 0x000899AC
		[XmlAttribute]
		public string croptop
		{
			get
			{
				return this.croptopField;
			}
			set
			{
				this.croptopField = value;
			}
		}

		// Token: 0x17001567 RID: 5479
		// (get) Token: 0x060039AF RID: 14767 RVA: 0x0008B7B5 File Offset: 0x000899B5
		// (set) Token: 0x060039B0 RID: 14768 RVA: 0x0008B7BD File Offset: 0x000899BD
		[XmlAttribute]
		public string cropright
		{
			get
			{
				return this.croprightField;
			}
			set
			{
				this.croprightField = value;
			}
		}

		// Token: 0x17001568 RID: 5480
		// (get) Token: 0x060039B1 RID: 14769 RVA: 0x0008B7C6 File Offset: 0x000899C6
		// (set) Token: 0x060039B2 RID: 14770 RVA: 0x0008B7CE File Offset: 0x000899CE
		[XmlAttribute]
		public string cropbottom
		{
			get
			{
				return this.cropbottomField;
			}
			set
			{
				this.cropbottomField = value;
			}
		}

		// Token: 0x17001569 RID: 5481
		// (get) Token: 0x060039B3 RID: 14771 RVA: 0x0008B7D7 File Offset: 0x000899D7
		// (set) Token: 0x060039B4 RID: 14772 RVA: 0x0008B7DF File Offset: 0x000899DF
		[XmlAttribute]
		public string gain
		{
			get
			{
				return this.gainField;
			}
			set
			{
				this.gainField = value;
			}
		}

		// Token: 0x1700156A RID: 5482
		// (get) Token: 0x060039B5 RID: 14773 RVA: 0x0008B7E8 File Offset: 0x000899E8
		// (set) Token: 0x060039B6 RID: 14774 RVA: 0x0008B7F0 File Offset: 0x000899F0
		[XmlAttribute]
		public string blacklevel
		{
			get
			{
				return this.blacklevelField;
			}
			set
			{
				this.blacklevelField = value;
			}
		}

		// Token: 0x1700156B RID: 5483
		// (get) Token: 0x060039B7 RID: 14775 RVA: 0x0008B7F9 File Offset: 0x000899F9
		// (set) Token: 0x060039B8 RID: 14776 RVA: 0x0008B801 File Offset: 0x00089A01
		[XmlAttribute]
		public string gamma
		{
			get
			{
				return this.gammaField;
			}
			set
			{
				this.gammaField = value;
			}
		}

		// Token: 0x1700156C RID: 5484
		// (get) Token: 0x060039B9 RID: 14777 RVA: 0x0008B80A File Offset: 0x00089A0A
		// (set) Token: 0x060039BA RID: 14778 RVA: 0x0008B812 File Offset: 0x00089A12
		[XmlAttribute]
		public ST_TrueFalse grayscale
		{
			get
			{
				return this.grayscaleField;
			}
			set
			{
				this.grayscaleField = value;
			}
		}

		// Token: 0x1700156D RID: 5485
		// (get) Token: 0x060039BB RID: 14779 RVA: 0x0008B81B File Offset: 0x00089A1B
		// (set) Token: 0x060039BC RID: 14780 RVA: 0x0008B823 File Offset: 0x00089A23
		[XmlIgnore]
		public bool grayscaleSpecified
		{
			get
			{
				return this.grayscaleFieldSpecified;
			}
			set
			{
				this.grayscaleFieldSpecified = value;
			}
		}

		// Token: 0x1700156E RID: 5486
		// (get) Token: 0x060039BD RID: 14781 RVA: 0x0008B82C File Offset: 0x00089A2C
		// (set) Token: 0x060039BE RID: 14782 RVA: 0x0008B834 File Offset: 0x00089A34
		[XmlAttribute]
		public ST_TrueFalse bilevel
		{
			get
			{
				return this.bilevelField;
			}
			set
			{
				this.bilevelField = value;
			}
		}

		// Token: 0x1700156F RID: 5487
		// (get) Token: 0x060039BF RID: 14783 RVA: 0x0008B83D File Offset: 0x00089A3D
		// (set) Token: 0x060039C0 RID: 14784 RVA: 0x0008B845 File Offset: 0x00089A45
		[XmlIgnore]
		public bool bilevelSpecified
		{
			get
			{
				return this.bilevelFieldSpecified;
			}
			set
			{
				this.bilevelFieldSpecified = value;
			}
		}

		// Token: 0x17001570 RID: 5488
		// (get) Token: 0x060039C1 RID: 14785 RVA: 0x0008B84E File Offset: 0x00089A4E
		// (set) Token: 0x060039C2 RID: 14786 RVA: 0x0008B856 File Offset: 0x00089A56
		[XmlAttribute]
		public string chromakey
		{
			get
			{
				return this.chromakeyField;
			}
			set
			{
				this.chromakeyField = value;
			}
		}

		// Token: 0x17001571 RID: 5489
		// (get) Token: 0x060039C3 RID: 14787 RVA: 0x0008B85F File Offset: 0x00089A5F
		// (set) Token: 0x060039C4 RID: 14788 RVA: 0x0008B867 File Offset: 0x00089A67
		[XmlAttribute]
		public string embosscolor
		{
			get
			{
				return this.embosscolorField;
			}
			set
			{
				this.embosscolorField = value;
			}
		}

		// Token: 0x17001572 RID: 5490
		// (get) Token: 0x060039C5 RID: 14789 RVA: 0x0008B870 File Offset: 0x00089A70
		// (set) Token: 0x060039C6 RID: 14790 RVA: 0x0008B878 File Offset: 0x00089A78
		[XmlAttribute]
		public string recolortarget
		{
			get
			{
				return this.recolortargetField;
			}
			set
			{
				this.recolortargetField = value;
			}
		}

		// Token: 0x17001573 RID: 5491
		// (get) Token: 0x060039C7 RID: 14791 RVA: 0x0008B881 File Offset: 0x00089A81
		// (set) Token: 0x060039C8 RID: 14792 RVA: 0x0008B889 File Offset: 0x00089A89
		[XmlAttribute]
		public string pict
		{
			get
			{
				return this.pictField;
			}
			set
			{
				this.pictField = value;
			}
		}

		// Token: 0x17001574 RID: 5492
		// (get) Token: 0x060039C9 RID: 14793 RVA: 0x0008B892 File Offset: 0x00089A92
		// (set) Token: 0x060039CA RID: 14794 RVA: 0x0008B89A File Offset: 0x00089A9A
		[XmlAttribute(Form = XmlSchemaForm.Qualified, Namespace = "http://schemas.openxmlformats.org/officeDocument/2006/relationships")]
		public string href
		{
			get
			{
				return this.hrefField;
			}
			set
			{
				this.hrefField = value;
			}
		}

		// Token: 0x17001575 RID: 5493
		// (get) Token: 0x060039CB RID: 14795 RVA: 0x0008B8A3 File Offset: 0x00089AA3
		// (set) Token: 0x060039CC RID: 14796 RVA: 0x0008B8AB File Offset: 0x00089AAB
		[XmlAttribute(Namespace = "urn:schemas-microsoft-com:office:office")]
		public string relid
		{
			get
			{
				return this.relidField;
			}
			set
			{
				this.relidField = value;
			}
		}

		// Token: 0x17001576 RID: 5494
		// (get) Token: 0x060039CD RID: 14797 RVA: 0x0008B8B4 File Offset: 0x00089AB4
		// (set) Token: 0x060039CE RID: 14798 RVA: 0x0008B8BC File Offset: 0x00089ABC
		[XmlAttribute(Namespace = "urn:schemas-microsoft-com:office:office")]
		public string title
		{
			get
			{
				return this.titleField;
			}
			set
			{
				this.titleField = value;
			}
		}

		// Token: 0x17001577 RID: 5495
		// (get) Token: 0x060039CF RID: 14799 RVA: 0x0008B8C5 File Offset: 0x00089AC5
		// (set) Token: 0x060039D0 RID: 14800 RVA: 0x0008B8CD File Offset: 0x00089ACD
		[XmlAttribute(Namespace = "urn:schemas-microsoft-com:office:office")]
		public string movie
		{
			get
			{
				return this.movieField;
			}
			set
			{
				this.movieField = value;
			}
		}

		// Token: 0x17001578 RID: 5496
		// (get) Token: 0x060039D1 RID: 14801 RVA: 0x0008B8D6 File Offset: 0x00089AD6
		// (set) Token: 0x060039D2 RID: 14802 RVA: 0x0008B8DE File Offset: 0x00089ADE
		[XmlAttribute(Namespace = "urn:schemas-microsoft-com:office:office")]
		public string oleid
		{
			get
			{
				return this.oleidField;
			}
			set
			{
				this.oleidField = value;
			}
		}

		// Token: 0x0400243D RID: 9277
		private string relidField;

		// Token: 0x0400243E RID: 9278
		private string titleField;

		// Token: 0x0400243F RID: 9279
		private string oleidField;

		// Token: 0x04002440 RID: 9280
		private string movieField;

		// Token: 0x04002441 RID: 9281
		private string idField;

		// Token: 0x04002442 RID: 9282
		private string srcField;

		// Token: 0x04002443 RID: 9283
		private string cropleftField;

		// Token: 0x04002444 RID: 9284
		private string croptopField;

		// Token: 0x04002445 RID: 9285
		private string croprightField;

		// Token: 0x04002446 RID: 9286
		private string cropbottomField;

		// Token: 0x04002447 RID: 9287
		private string gainField;

		// Token: 0x04002448 RID: 9288
		private string blacklevelField;

		// Token: 0x04002449 RID: 9289
		private string gammaField;

		// Token: 0x0400244A RID: 9290
		private ST_TrueFalse grayscaleField;

		// Token: 0x0400244B RID: 9291
		private bool grayscaleFieldSpecified;

		// Token: 0x0400244C RID: 9292
		private ST_TrueFalse bilevelField;

		// Token: 0x0400244D RID: 9293
		private bool bilevelFieldSpecified;

		// Token: 0x0400244E RID: 9294
		private string chromakeyField;

		// Token: 0x0400244F RID: 9295
		private string embosscolorField;

		// Token: 0x04002450 RID: 9296
		private string recolortargetField;

		// Token: 0x04002451 RID: 9297
		private string pictField;

		// Token: 0x04002452 RID: 9298
		private string hrefField;
	}
}
