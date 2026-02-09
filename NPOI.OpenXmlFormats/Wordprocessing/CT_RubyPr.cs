using System;
using System.IO;
using System.Xml;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Wordprocessing
{
	// Token: 0x02000390 RID: 912
	[XmlType(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main", IsNullable = true)]
	[Serializable]
	public class CT_RubyPr
	{
		// Token: 0x060024B4 RID: 9396 RVA: 0x00061B04 File Offset: 0x0005FD04
		public static CT_RubyPr Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_RubyPr ct_RubyPr = new CT_RubyPr();
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "rubyAlign")
				{
					ct_RubyPr.rubyAlign = CT_RubyAlign.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "hps")
				{
					ct_RubyPr.hps = CT_HpsMeasure.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "hpsRaise")
				{
					ct_RubyPr.hpsRaise = CT_HpsMeasure.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "hpsBaseText")
				{
					ct_RubyPr.hpsBaseText = CT_HpsMeasure.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "lid")
				{
					ct_RubyPr.lid = CT_Lang.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "dirty")
				{
					ct_RubyPr.dirty = CT_OnOff.Parse(xmlNode, namespaceManager);
				}
			}
			return ct_RubyPr;
		}

		// Token: 0x060024B5 RID: 9397 RVA: 0x00061C34 File Offset: 0x0005FE34
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<w:{0}", nodeName));
			sw.Write(">");
			if (this.rubyAlign != null)
			{
				this.rubyAlign.Write(sw, "rubyAlign");
			}
			if (this.hps != null)
			{
				this.hps.Write(sw, "hps");
			}
			if (this.hpsRaise != null)
			{
				this.hpsRaise.Write(sw, "hpsRaise");
			}
			if (this.hpsBaseText != null)
			{
				this.hpsBaseText.Write(sw, "hpsBaseText");
			}
			if (this.lid != null)
			{
				this.lid.Write(sw, "lid");
			}
			if (this.dirty != null)
			{
				this.dirty.Write(sw, "dirty");
			}
			sw.Write(string.Format("</w:{0}>", nodeName));
		}

		// Token: 0x17000D3C RID: 3388
		// (get) Token: 0x060024B6 RID: 9398 RVA: 0x00061D04 File Offset: 0x0005FF04
		// (set) Token: 0x060024B7 RID: 9399 RVA: 0x00061D0C File Offset: 0x0005FF0C
		[XmlElement(Order = 0)]
		public CT_RubyAlign rubyAlign
		{
			get
			{
				return this.rubyAlignField;
			}
			set
			{
				this.rubyAlignField = value;
			}
		}

		// Token: 0x17000D3D RID: 3389
		// (get) Token: 0x060024B8 RID: 9400 RVA: 0x00061D15 File Offset: 0x0005FF15
		// (set) Token: 0x060024B9 RID: 9401 RVA: 0x00061D1D File Offset: 0x0005FF1D
		[XmlElement(Order = 1)]
		public CT_HpsMeasure hps
		{
			get
			{
				return this.hpsField;
			}
			set
			{
				this.hpsField = value;
			}
		}

		// Token: 0x17000D3E RID: 3390
		// (get) Token: 0x060024BA RID: 9402 RVA: 0x00061D26 File Offset: 0x0005FF26
		// (set) Token: 0x060024BB RID: 9403 RVA: 0x00061D2E File Offset: 0x0005FF2E
		[XmlElement(Order = 2)]
		public CT_HpsMeasure hpsRaise
		{
			get
			{
				return this.hpsRaiseField;
			}
			set
			{
				this.hpsRaiseField = value;
			}
		}

		// Token: 0x17000D3F RID: 3391
		// (get) Token: 0x060024BC RID: 9404 RVA: 0x00061D37 File Offset: 0x0005FF37
		// (set) Token: 0x060024BD RID: 9405 RVA: 0x00061D3F File Offset: 0x0005FF3F
		[XmlElement(Order = 3)]
		public CT_HpsMeasure hpsBaseText
		{
			get
			{
				return this.hpsBaseTextField;
			}
			set
			{
				this.hpsBaseTextField = value;
			}
		}

		// Token: 0x17000D40 RID: 3392
		// (get) Token: 0x060024BE RID: 9406 RVA: 0x00061D48 File Offset: 0x0005FF48
		// (set) Token: 0x060024BF RID: 9407 RVA: 0x00061D50 File Offset: 0x0005FF50
		[XmlElement(Order = 4)]
		public CT_Lang lid
		{
			get
			{
				return this.lidField;
			}
			set
			{
				this.lidField = value;
			}
		}

		// Token: 0x17000D41 RID: 3393
		// (get) Token: 0x060024C0 RID: 9408 RVA: 0x00061D59 File Offset: 0x0005FF59
		// (set) Token: 0x060024C1 RID: 9409 RVA: 0x00061D61 File Offset: 0x0005FF61
		[XmlElement(Order = 5)]
		public CT_OnOff dirty
		{
			get
			{
				return this.dirtyField;
			}
			set
			{
				this.dirtyField = value;
			}
		}

		// Token: 0x04001562 RID: 5474
		private CT_RubyAlign rubyAlignField;

		// Token: 0x04001563 RID: 5475
		private CT_HpsMeasure hpsField;

		// Token: 0x04001564 RID: 5476
		private CT_HpsMeasure hpsRaiseField;

		// Token: 0x04001565 RID: 5477
		private CT_HpsMeasure hpsBaseTextField;

		// Token: 0x04001566 RID: 5478
		private CT_Lang lidField;

		// Token: 0x04001567 RID: 5479
		private CT_OnOff dirtyField;
	}
}
