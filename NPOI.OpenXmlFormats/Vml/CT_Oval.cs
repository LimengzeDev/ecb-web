using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Xml.Serialization;
using NPOI.OpenXmlFormats.Vml.Presentation;
using NPOI.OpenXmlFormats.Vml.Spreadsheet;
using NPOI.OpenXmlFormats.Vml.Wordprocessing;

namespace NPOI.OpenXmlFormats.Vml
{
	// Token: 0x020005C2 RID: 1474
	[DesignerCategory("code")]
	[XmlType(Namespace = "urn:schemas-microsoft-com:vml")]
	[XmlRoot(Namespace = "urn:schemas-microsoft-com:vml", IsNullable = true)]
	[Serializable]
	public class CT_Oval
	{
		// Token: 0x17001652 RID: 5714
		// (get) Token: 0x06003BAD RID: 15277 RVA: 0x0008E8CE File Offset: 0x0008CACE
		// (set) Token: 0x06003BAE RID: 15278 RVA: 0x0008E8DB File Offset: 0x0008CADB
		[XmlElement("bordertop", typeof(CT_Border), Namespace = "urn:schemas-microsoft-com:office:word")]
		[XmlElement("wrap", typeof(CT_Wrap), Namespace = "urn:schemas-microsoft-com:office:word")]
		[XmlElement("formulas", typeof(CT_Formulas))]
		[XmlElement("ClientData", typeof(CT_ClientData), Namespace = "urn:schemas-microsoft-com:office:excel")]
		[XmlElement("textdata", typeof(CT_Rel), Namespace = "urn:schemas-microsoft-com:office:powerpoint")]
		[XmlElement("anchorlock", typeof(CT_AnchorLock), Namespace = "urn:schemas-microsoft-com:office:word")]
		[XmlElement("borderbottom", typeof(CT_Border), Namespace = "urn:schemas-microsoft-com:office:word")]
		[XmlElement("borderleft", typeof(CT_Border), Namespace = "urn:schemas-microsoft-com:office:word")]
		[XmlElement("borderright", typeof(CT_Border), Namespace = "urn:schemas-microsoft-com:office:word")]
		[XmlElement("fill", typeof(CT_Fill))]
		[XmlElement("shadow", typeof(CT_Shadow))]
		[XmlElement("handles", typeof(CT_Handles))]
		[XmlElement("imagedata", typeof(CT_ImageData))]
		[XmlElement("path", typeof(CT_Path))]
		[XmlElement("textbox", typeof(CT_Textbox))]
		[XmlElement("stroke", typeof(CT_Stroke))]
		[XmlElement("textpath", typeof(CT_TextPath))]
		[XmlChoiceIdentifier("ItemsElementName")]
		public object[] Items
		{
			get
			{
				return this.itemsField.ToArray();
			}
			set
			{
				if (value == null)
				{
					this.itemsField = new List<object>();
					return;
				}
				this.itemsField = new List<object>(value);
			}
		}

		// Token: 0x17001653 RID: 5715
		// (get) Token: 0x06003BAF RID: 15279 RVA: 0x0008E8F8 File Offset: 0x0008CAF8
		// (set) Token: 0x06003BB0 RID: 15280 RVA: 0x0008E905 File Offset: 0x0008CB05
		[XmlIgnore]
		[XmlElement("ItemsElementName")]
		public ItemsChoiceType2[] ItemsElementName
		{
			get
			{
				return this.itemsElementNameField.ToArray();
			}
			set
			{
				if (value == null)
				{
					this.itemsElementNameField = new List<ItemsChoiceType2>();
					return;
				}
				this.itemsElementNameField = new List<ItemsChoiceType2>(value);
			}
		}

		// Token: 0x04002561 RID: 9569
		private List<object> itemsField = new List<object>();

		// Token: 0x04002562 RID: 9570
		private List<ItemsChoiceType2> itemsElementNameField = new List<ItemsChoiceType2>();
	}
}
