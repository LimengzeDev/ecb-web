using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Xml.Serialization;
using NPOI.OpenXmlFormats.Vml.Presentation;
using NPOI.OpenXmlFormats.Vml.Spreadsheet;
using NPOI.OpenXmlFormats.Vml.Wordprocessing;

namespace NPOI.OpenXmlFormats.Vml
{
	// Token: 0x020005C4 RID: 1476
	[XmlType(Namespace = "urn:schemas-microsoft-com:vml")]
	[XmlRoot(Namespace = "urn:schemas-microsoft-com:vml", IsNullable = true)]
	[DesignerCategory("code")]
	[Serializable]
	public class CT_PolyLine
	{
		// Token: 0x17001654 RID: 5716
		// (get) Token: 0x06003BB2 RID: 15282 RVA: 0x0008E940 File Offset: 0x0008CB40
		// (set) Token: 0x06003BB3 RID: 15283 RVA: 0x0008E94D File Offset: 0x0008CB4D
		[XmlElement("formulas", typeof(CT_Formulas))]
		[XmlElement("textbox", typeof(CT_Textbox))]
		[XmlChoiceIdentifier("ItemsElementName")]
		[XmlElement("wrap", typeof(CT_Wrap), Namespace = "urn:schemas-microsoft-com:office:word")]
		[XmlElement("path", typeof(CT_Path))]
		[XmlElement("stroke", typeof(CT_Stroke))]
		[XmlElement("textpath", typeof(CT_TextPath))]
		[XmlElement("fill", typeof(CT_Fill))]
		[XmlElement("handles", typeof(CT_Handles))]
		[XmlElement("textdata", typeof(CT_Rel), Namespace = "urn:schemas-microsoft-com:office:powerpoint")]
		[XmlElement("bordertop", typeof(CT_Border), Namespace = "urn:schemas-microsoft-com:office:word")]
		[XmlElement("imagedata", typeof(CT_ImageData))]
		[XmlElement("shadow", typeof(CT_Shadow))]
		[XmlElement("ClientData", typeof(CT_ClientData), Namespace = "urn:schemas-microsoft-com:office:excel")]
		[XmlElement("anchorlock", typeof(CT_AnchorLock), Namespace = "urn:schemas-microsoft-com:office:word")]
		[XmlElement("borderbottom", typeof(CT_Border), Namespace = "urn:schemas-microsoft-com:office:word")]
		[XmlElement("borderleft", typeof(CT_Border), Namespace = "urn:schemas-microsoft-com:office:word")]
		[XmlElement("borderright", typeof(CT_Border), Namespace = "urn:schemas-microsoft-com:office:word")]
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

		// Token: 0x17001655 RID: 5717
		// (get) Token: 0x06003BB4 RID: 15284 RVA: 0x0008E96A File Offset: 0x0008CB6A
		// (set) Token: 0x06003BB5 RID: 15285 RVA: 0x0008E977 File Offset: 0x0008CB77
		[XmlElement("ItemsElementName")]
		[XmlIgnore]
		public ItemsChoiceType3[] ItemsElementName
		{
			get
			{
				return this.itemsElementNameField.ToArray();
			}
			set
			{
				if (value == null)
				{
					this.itemsElementNameField = new List<ItemsChoiceType3>();
					return;
				}
				this.itemsElementNameField = new List<ItemsChoiceType3>(value);
			}
		}

		// Token: 0x17001656 RID: 5718
		// (get) Token: 0x06003BB6 RID: 15286 RVA: 0x0008E994 File Offset: 0x0008CB94
		// (set) Token: 0x06003BB7 RID: 15287 RVA: 0x0008E99C File Offset: 0x0008CB9C
		[XmlAttribute]
		public string points
		{
			get
			{
				return this.pointsField;
			}
			set
			{
				this.pointsField = value;
			}
		}

		// Token: 0x04002575 RID: 9589
		private List<object> itemsField = new List<object>();

		// Token: 0x04002576 RID: 9590
		private List<ItemsChoiceType3> itemsElementNameField = new List<ItemsChoiceType3>();

		// Token: 0x04002577 RID: 9591
		private string pointsField;
	}
}
