using System;
using System.IO;
using System.Xml;
using System.Xml.Serialization;
using NPOI.OpenXmlFormats.Dml;
using NPOI.OpenXmlFormats.Dml.Picture;

namespace NPOI.OpenXmlFormats.Wordprocessing
{
	// Token: 0x02000388 RID: 904
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main", IsNullable = true)]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main")]
	[Serializable]
	public class CT_Picture : CT_PictureBase
	{
		// Token: 0x17000D26 RID: 3366
		// (get) Token: 0x06002455 RID: 9301 RVA: 0x00060204 File Offset: 0x0005E404
		// (set) Token: 0x06002456 RID: 9302 RVA: 0x0006020C File Offset: 0x0005E40C
		[XmlElement(Order = 0)]
		public CT_Rel movie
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

		// Token: 0x17000D27 RID: 3367
		// (get) Token: 0x06002457 RID: 9303 RVA: 0x00060215 File Offset: 0x0005E415
		// (set) Token: 0x06002458 RID: 9304 RVA: 0x0006021D File Offset: 0x0005E41D
		[XmlElement(Order = 1)]
		public CT_Control control
		{
			get
			{
				return this.controlField;
			}
			set
			{
				this.controlField = value;
			}
		}

		// Token: 0x06002459 RID: 9305 RVA: 0x00060226 File Offset: 0x0005E426
		public CT_PictureNonVisual AddNewNvPicPr()
		{
			throw new NotImplementedException();
		}

		// Token: 0x0600245A RID: 9306 RVA: 0x0006022D File Offset: 0x0005E42D
		public CT_BlipFillProperties AddNewBlipFill()
		{
			throw new NotImplementedException();
		}

		// Token: 0x0600245B RID: 9307 RVA: 0x00060234 File Offset: 0x0005E434
		public CT_ShapeProperties AddNewSpPr()
		{
			throw new NotImplementedException();
		}

		// Token: 0x0600245C RID: 9308 RVA: 0x0006023C File Offset: 0x0005E43C
		public static CT_Picture Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_Picture ct_Picture = new CT_Picture();
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "movie")
				{
					ct_Picture.movie = CT_Rel.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "control")
				{
					ct_Picture.control = CT_Control.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.Prefix == "o")
				{
					ct_Picture.ItemsElementName.Add(ItemsChoiceType9.office);
					ct_Picture.Items.Add(xmlNode);
				}
				else if (xmlNode.Prefix == "v")
				{
					ct_Picture.ItemsElementName.Add(ItemsChoiceType9.vml);
					ct_Picture.Items.Add(xmlNode);
				}
			}
			return ct_Picture;
		}

		// Token: 0x0600245D RID: 9309 RVA: 0x00060338 File Offset: 0x0005E538
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<w:{0}", nodeName));
			sw.Write(">");
			if (this.movie != null)
			{
				this.movie.Write(sw, "movie");
			}
			if (this.control != null)
			{
				this.control.Write(sw, "control");
			}
			foreach (XmlNode xmlNode in base.Items)
			{
				sw.Write(xmlNode.OuterXml);
			}
			sw.Write(string.Format("</w:{0}>", nodeName));
		}

		// Token: 0x04001524 RID: 5412
		private CT_Rel movieField;

		// Token: 0x04001525 RID: 5413
		private CT_Control controlField;
	}
}
