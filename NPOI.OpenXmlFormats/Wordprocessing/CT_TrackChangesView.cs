using System;
using System.IO;
using System.Xml;
using System.Xml.Schema;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Wordprocessing
{
	// Token: 0x0200063D RID: 1597
	[XmlType(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main", IsNullable = true)]
	[Serializable]
	public class CT_TrackChangesView
	{
		// Token: 0x060042CF RID: 17103 RVA: 0x0009F53C File Offset: 0x0009D73C
		public static CT_TrackChangesView Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_TrackChangesView ct_TrackChangesView = new CT_TrackChangesView();
			if (node.Attributes["w:markup"] != null)
			{
				ct_TrackChangesView.markup = (ST_OnOff)Enum.Parse(typeof(ST_OnOff), node.Attributes["w:markup"].Value);
			}
			if (node.Attributes["w:comments"] != null)
			{
				ct_TrackChangesView.comments = (ST_OnOff)Enum.Parse(typeof(ST_OnOff), node.Attributes["w:comments"].Value);
			}
			if (node.Attributes["w:insDel"] != null)
			{
				ct_TrackChangesView.insDel = (ST_OnOff)Enum.Parse(typeof(ST_OnOff), node.Attributes["w:insDel"].Value);
			}
			if (node.Attributes["w:formatting"] != null)
			{
				ct_TrackChangesView.formatting = (ST_OnOff)Enum.Parse(typeof(ST_OnOff), node.Attributes["w:formatting"].Value);
			}
			if (node.Attributes["w:inkAnnotations"] != null)
			{
				ct_TrackChangesView.inkAnnotations = (ST_OnOff)Enum.Parse(typeof(ST_OnOff), node.Attributes["w:inkAnnotations"].Value);
			}
			return ct_TrackChangesView;
		}

		// Token: 0x060042D0 RID: 17104 RVA: 0x0009F69C File Offset: 0x0009D89C
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<w:{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "w:markup", this.markup.ToString());
			XmlHelper.WriteAttribute(sw, "w:comments", this.comments.ToString());
			XmlHelper.WriteAttribute(sw, "w:insDel", this.insDel.ToString());
			XmlHelper.WriteAttribute(sw, "w:formatting", this.formatting.ToString());
			XmlHelper.WriteAttribute(sw, "w:inkAnnotations", this.inkAnnotations.ToString());
			sw.Write(">");
			sw.Write(string.Format("</w:{0}>", nodeName));
		}

		// Token: 0x17001961 RID: 6497
		// (get) Token: 0x060042D1 RID: 17105 RVA: 0x0009F75D File Offset: 0x0009D95D
		// (set) Token: 0x060042D2 RID: 17106 RVA: 0x0009F765 File Offset: 0x0009D965
		[XmlAttribute(Form = XmlSchemaForm.Qualified)]
		public ST_OnOff markup
		{
			get
			{
				return this.markupField;
			}
			set
			{
				this.markupField = value;
			}
		}

		// Token: 0x17001962 RID: 6498
		// (get) Token: 0x060042D3 RID: 17107 RVA: 0x0009F76E File Offset: 0x0009D96E
		// (set) Token: 0x060042D4 RID: 17108 RVA: 0x0009F776 File Offset: 0x0009D976
		[XmlIgnore]
		public bool markupSpecified
		{
			get
			{
				return this.markupFieldSpecified;
			}
			set
			{
				this.markupFieldSpecified = value;
			}
		}

		// Token: 0x17001963 RID: 6499
		// (get) Token: 0x060042D5 RID: 17109 RVA: 0x0009F77F File Offset: 0x0009D97F
		// (set) Token: 0x060042D6 RID: 17110 RVA: 0x0009F787 File Offset: 0x0009D987
		[XmlAttribute(Form = XmlSchemaForm.Qualified)]
		public ST_OnOff comments
		{
			get
			{
				return this.commentsField;
			}
			set
			{
				this.commentsField = value;
			}
		}

		// Token: 0x17001964 RID: 6500
		// (get) Token: 0x060042D7 RID: 17111 RVA: 0x0009F790 File Offset: 0x0009D990
		// (set) Token: 0x060042D8 RID: 17112 RVA: 0x0009F798 File Offset: 0x0009D998
		[XmlIgnore]
		public bool commentsSpecified
		{
			get
			{
				return this.commentsFieldSpecified;
			}
			set
			{
				this.commentsFieldSpecified = value;
			}
		}

		// Token: 0x17001965 RID: 6501
		// (get) Token: 0x060042D9 RID: 17113 RVA: 0x0009F7A1 File Offset: 0x0009D9A1
		// (set) Token: 0x060042DA RID: 17114 RVA: 0x0009F7A9 File Offset: 0x0009D9A9
		[XmlAttribute(Form = XmlSchemaForm.Qualified)]
		public ST_OnOff insDel
		{
			get
			{
				return this.insDelField;
			}
			set
			{
				this.insDelField = value;
			}
		}

		// Token: 0x17001966 RID: 6502
		// (get) Token: 0x060042DB RID: 17115 RVA: 0x0009F7B2 File Offset: 0x0009D9B2
		// (set) Token: 0x060042DC RID: 17116 RVA: 0x0009F7BA File Offset: 0x0009D9BA
		[XmlIgnore]
		public bool insDelSpecified
		{
			get
			{
				return this.insDelFieldSpecified;
			}
			set
			{
				this.insDelFieldSpecified = value;
			}
		}

		// Token: 0x17001967 RID: 6503
		// (get) Token: 0x060042DD RID: 17117 RVA: 0x0009F7C3 File Offset: 0x0009D9C3
		// (set) Token: 0x060042DE RID: 17118 RVA: 0x0009F7CB File Offset: 0x0009D9CB
		[XmlAttribute(Form = XmlSchemaForm.Qualified)]
		public ST_OnOff formatting
		{
			get
			{
				return this.formattingField;
			}
			set
			{
				this.formattingField = value;
			}
		}

		// Token: 0x17001968 RID: 6504
		// (get) Token: 0x060042DF RID: 17119 RVA: 0x0009F7D4 File Offset: 0x0009D9D4
		// (set) Token: 0x060042E0 RID: 17120 RVA: 0x0009F7DC File Offset: 0x0009D9DC
		[XmlIgnore]
		public bool formattingSpecified
		{
			get
			{
				return this.formattingFieldSpecified;
			}
			set
			{
				this.formattingFieldSpecified = value;
			}
		}

		// Token: 0x17001969 RID: 6505
		// (get) Token: 0x060042E1 RID: 17121 RVA: 0x0009F7E5 File Offset: 0x0009D9E5
		// (set) Token: 0x060042E2 RID: 17122 RVA: 0x0009F7ED File Offset: 0x0009D9ED
		[XmlAttribute(Form = XmlSchemaForm.Qualified)]
		public ST_OnOff inkAnnotations
		{
			get
			{
				return this.inkAnnotationsField;
			}
			set
			{
				this.inkAnnotationsField = value;
			}
		}

		// Token: 0x1700196A RID: 6506
		// (get) Token: 0x060042E3 RID: 17123 RVA: 0x0009F7F6 File Offset: 0x0009D9F6
		// (set) Token: 0x060042E4 RID: 17124 RVA: 0x0009F7FE File Offset: 0x0009D9FE
		[XmlIgnore]
		public bool inkAnnotationsSpecified
		{
			get
			{
				return this.inkAnnotationsFieldSpecified;
			}
			set
			{
				this.inkAnnotationsFieldSpecified = value;
			}
		}

		// Token: 0x04002A66 RID: 10854
		private ST_OnOff markupField;

		// Token: 0x04002A67 RID: 10855
		private bool markupFieldSpecified;

		// Token: 0x04002A68 RID: 10856
		private ST_OnOff commentsField;

		// Token: 0x04002A69 RID: 10857
		private bool commentsFieldSpecified;

		// Token: 0x04002A6A RID: 10858
		private ST_OnOff insDelField;

		// Token: 0x04002A6B RID: 10859
		private bool insDelFieldSpecified;

		// Token: 0x04002A6C RID: 10860
		private ST_OnOff formattingField;

		// Token: 0x04002A6D RID: 10861
		private bool formattingFieldSpecified;

		// Token: 0x04002A6E RID: 10862
		private ST_OnOff inkAnnotationsField;

		// Token: 0x04002A6F RID: 10863
		private bool inkAnnotationsFieldSpecified;
	}
}
