using System;
using System.ComponentModel;
using System.IO;
using System.Xml;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Dml.Chart
{
	// Token: 0x020000CB RID: 203
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/chart", IsNullable = true)]
	[DesignerCategory("code")]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/chart")]
	[Serializable]
	public class CT_PictureOptions
	{
		// Token: 0x060007B0 RID: 1968 RVA: 0x00011F3C File Offset: 0x0001013C
		public static CT_PictureOptions Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_PictureOptions ct_PictureOptions = new CT_PictureOptions();
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "applyToFront")
				{
					ct_PictureOptions.applyToFront = CT_Boolean.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "applyToSides")
				{
					ct_PictureOptions.applyToSides = CT_Boolean.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "applyToEnd")
				{
					ct_PictureOptions.applyToEnd = CT_Boolean.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "pictureFormat")
				{
					ct_PictureOptions.pictureFormat = CT_PictureFormat.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "pictureStackUnit")
				{
					ct_PictureOptions.pictureStackUnit = CT_PictureStackUnit.Parse(xmlNode, namespaceManager);
				}
			}
			return ct_PictureOptions;
		}

		// Token: 0x060007B1 RID: 1969 RVA: 0x00012048 File Offset: 0x00010248
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<c:{0}", nodeName));
			sw.Write(">");
			if (this.applyToFront != null)
			{
				this.applyToFront.Write(sw, "applyToFront");
			}
			if (this.applyToSides != null)
			{
				this.applyToSides.Write(sw, "applyToSides");
			}
			if (this.applyToEnd != null)
			{
				this.applyToEnd.Write(sw, "applyToEnd");
			}
			if (this.pictureFormat != null)
			{
				this.pictureFormat.Write(sw, "pictureFormat");
			}
			if (this.pictureStackUnit != null)
			{
				this.pictureStackUnit.Write(sw, "pictureStackUnit");
			}
			sw.Write(string.Format("</c:{0}>", nodeName));
		}

		// Token: 0x17000304 RID: 772
		// (get) Token: 0x060007B2 RID: 1970 RVA: 0x000120FF File Offset: 0x000102FF
		// (set) Token: 0x060007B3 RID: 1971 RVA: 0x00012107 File Offset: 0x00010307
		[XmlElement(Order = 0)]
		public CT_Boolean applyToFront
		{
			get
			{
				return this.applyToFrontField;
			}
			set
			{
				this.applyToFrontField = value;
			}
		}

		// Token: 0x17000305 RID: 773
		// (get) Token: 0x060007B4 RID: 1972 RVA: 0x00012110 File Offset: 0x00010310
		// (set) Token: 0x060007B5 RID: 1973 RVA: 0x00012118 File Offset: 0x00010318
		[XmlElement(Order = 1)]
		public CT_Boolean applyToSides
		{
			get
			{
				return this.applyToSidesField;
			}
			set
			{
				this.applyToSidesField = value;
			}
		}

		// Token: 0x17000306 RID: 774
		// (get) Token: 0x060007B6 RID: 1974 RVA: 0x00012121 File Offset: 0x00010321
		// (set) Token: 0x060007B7 RID: 1975 RVA: 0x00012129 File Offset: 0x00010329
		[XmlElement(Order = 2)]
		public CT_Boolean applyToEnd
		{
			get
			{
				return this.applyToEndField;
			}
			set
			{
				this.applyToEndField = value;
			}
		}

		// Token: 0x17000307 RID: 775
		// (get) Token: 0x060007B8 RID: 1976 RVA: 0x00012132 File Offset: 0x00010332
		// (set) Token: 0x060007B9 RID: 1977 RVA: 0x0001213A File Offset: 0x0001033A
		[XmlElement(Order = 3)]
		public CT_PictureFormat pictureFormat
		{
			get
			{
				return this.pictureFormatField;
			}
			set
			{
				this.pictureFormatField = value;
			}
		}

		// Token: 0x17000308 RID: 776
		// (get) Token: 0x060007BA RID: 1978 RVA: 0x00012143 File Offset: 0x00010343
		// (set) Token: 0x060007BB RID: 1979 RVA: 0x0001214B File Offset: 0x0001034B
		[XmlElement(Order = 4)]
		public CT_PictureStackUnit pictureStackUnit
		{
			get
			{
				return this.pictureStackUnitField;
			}
			set
			{
				this.pictureStackUnitField = value;
			}
		}

		// Token: 0x04000449 RID: 1097
		private CT_Boolean applyToFrontField;

		// Token: 0x0400044A RID: 1098
		private CT_Boolean applyToSidesField;

		// Token: 0x0400044B RID: 1099
		private CT_Boolean applyToEndField;

		// Token: 0x0400044C RID: 1100
		private CT_PictureFormat pictureFormatField;

		// Token: 0x0400044D RID: 1101
		private CT_PictureStackUnit pictureStackUnitField;
	}
}
