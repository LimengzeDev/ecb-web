using System;
using System.Collections.Generic;
using System.IO;
using System.Xml;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Wordprocessing
{
	// Token: 0x020003A1 RID: 929
	[XmlType(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main")]
	[XmlRoot("styles", Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main", IsNullable = false)]
	[Serializable]
	public class CT_Styles
	{
		// Token: 0x060024FC RID: 9468 RVA: 0x0006428C File Offset: 0x0006248C
		public static CT_Styles Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_Styles ct_Styles = new CT_Styles();
			ct_Styles.style = new List<CT_Style>();
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "docDefaults")
				{
					ct_Styles.docDefaults = CT_DocDefaults.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "latentStyles")
				{
					ct_Styles.latentStyles = CT_LatentStyles.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "style")
				{
					ct_Styles.style.Add(CT_Style.Parse(xmlNode, namespaceManager));
				}
			}
			return ct_Styles;
		}

		// Token: 0x060024FD RID: 9469 RVA: 0x0006435C File Offset: 0x0006255C
		internal void Write(StreamWriter sw)
		{
			sw.Write("<?xml version=\"1.0\" encoding=\"UTF-8\" standalone=\"yes\"?>");
			sw.Write("<w:styles xmlns:r=\"http://schemas.openxmlformats.org/officeDocument/2006/relationships\" xmlns:w=\"http://schemas.openxmlformats.org/wordprocessingml/2006/main\">");
			if (this.docDefaults != null)
			{
				this.docDefaults.Write(sw, "docDefaults");
			}
			if (this.latentStyles != null)
			{
				this.latentStyles.Write(sw, "latentStyles");
			}
			if (this.style != null)
			{
				foreach (CT_Style ct_Style in this.style)
				{
					ct_Style.Write(sw, "style");
				}
			}
			sw.Write("</w:styles>");
		}

		// Token: 0x17000D4E RID: 3406
		// (get) Token: 0x060024FE RID: 9470 RVA: 0x00064410 File Offset: 0x00062610
		// (set) Token: 0x060024FF RID: 9471 RVA: 0x00064418 File Offset: 0x00062618
		[XmlElement(Order = 0)]
		public CT_DocDefaults docDefaults
		{
			get
			{
				return this.docDefaultsField;
			}
			set
			{
				this.docDefaultsField = value;
			}
		}

		// Token: 0x17000D4F RID: 3407
		// (get) Token: 0x06002500 RID: 9472 RVA: 0x00064421 File Offset: 0x00062621
		// (set) Token: 0x06002501 RID: 9473 RVA: 0x00064429 File Offset: 0x00062629
		[XmlElement(Order = 1)]
		public CT_LatentStyles latentStyles
		{
			get
			{
				return this.latentStylesField;
			}
			set
			{
				this.latentStylesField = value;
			}
		}

		// Token: 0x17000D50 RID: 3408
		// (get) Token: 0x06002502 RID: 9474 RVA: 0x00064432 File Offset: 0x00062632
		// (set) Token: 0x06002503 RID: 9475 RVA: 0x0006443A File Offset: 0x0006263A
		[XmlElement("style", Order = 2)]
		public List<CT_Style> style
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

		// Token: 0x06002504 RID: 9476 RVA: 0x00064443 File Offset: 0x00062643
		public IList<CT_Style> GetStyleList()
		{
			if (this.styleField == null)
			{
				this.styleField = new List<CT_Style>();
			}
			return this.style;
		}

		// Token: 0x06002505 RID: 9477 RVA: 0x00064460 File Offset: 0x00062660
		public CT_Style AddNewStyle()
		{
			CT_Style ct_Style = new CT_Style();
			if (this.styleField == null)
			{
				this.styleField = new List<CT_Style>();
			}
			this.styleField.Add(ct_Style);
			return ct_Style;
		}

		// Token: 0x06002506 RID: 9478 RVA: 0x00064494 File Offset: 0x00062694
		public void SetStyleArray(int pos, CT_Style cT_Style)
		{
			lock (this)
			{
				this.styleField[pos] = cT_Style;
			}
		}

		// Token: 0x06002507 RID: 9479 RVA: 0x000644D8 File Offset: 0x000626D8
		public bool IsSetDocDefaults()
		{
			return this.docDefaultsField != null;
		}

		// Token: 0x06002508 RID: 9480 RVA: 0x000644E6 File Offset: 0x000626E6
		public CT_DocDefaults AddNewDocDefaults()
		{
			this.docDefaultsField = new CT_DocDefaults();
			return this.docDefaultsField;
		}

		// Token: 0x0400160B RID: 5643
		private CT_DocDefaults docDefaultsField;

		// Token: 0x0400160C RID: 5644
		private CT_LatentStyles latentStylesField;

		// Token: 0x0400160D RID: 5645
		private List<CT_Style> styleField;
	}
}
