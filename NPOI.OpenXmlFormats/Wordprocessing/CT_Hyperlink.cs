using System;
using System.ComponentModel;
using System.Xml.Schema;
using System.Xml.Serialization;
using NPOI.OpenXmlFormats.Dml;

namespace NPOI.OpenXmlFormats.Wordprocessing
{
	// Token: 0x02000369 RID: 873
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main")]
	[Serializable]
	public class CT_Hyperlink
	{
		// Token: 0x0600236A RID: 9066 RVA: 0x0005ACF0 File Offset: 0x00058EF0
		public CT_Hyperlink()
		{
			this.invalidUrlField = "";
			this.actionField = "";
			this.tgtFrameField = "";
			this.tooltipField = "";
			this.historyField = true;
			this.highlightClickField = false;
			this.endSndField = false;
		}

		// Token: 0x17000CE7 RID: 3303
		// (get) Token: 0x0600236B RID: 9067 RVA: 0x0005AD44 File Offset: 0x00058F44
		// (set) Token: 0x0600236C RID: 9068 RVA: 0x0005AD4C File Offset: 0x00058F4C
		[XmlElement(Order = 0)]
		public CT_EmbeddedWAVAudioFile snd
		{
			get
			{
				return this.sndField;
			}
			set
			{
				this.sndField = value;
			}
		}

		// Token: 0x17000CE8 RID: 3304
		// (get) Token: 0x0600236D RID: 9069 RVA: 0x0005AD55 File Offset: 0x00058F55
		// (set) Token: 0x0600236E RID: 9070 RVA: 0x0005AD5D File Offset: 0x00058F5D
		[XmlElement(Order = 1)]
		public CT_OfficeArtExtensionList extLst
		{
			get
			{
				return this.extLstField;
			}
			set
			{
				this.extLstField = value;
			}
		}

		// Token: 0x17000CE9 RID: 3305
		// (get) Token: 0x0600236F RID: 9071 RVA: 0x0005AD66 File Offset: 0x00058F66
		// (set) Token: 0x06002370 RID: 9072 RVA: 0x0005AD6E File Offset: 0x00058F6E
		[XmlAttribute(Form = XmlSchemaForm.Qualified, Namespace = "http://schemas.openxmlformats.org/officeDocument/2006/relationships")]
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

		// Token: 0x17000CEA RID: 3306
		// (get) Token: 0x06002371 RID: 9073 RVA: 0x0005AD77 File Offset: 0x00058F77
		// (set) Token: 0x06002372 RID: 9074 RVA: 0x0005AD7F File Offset: 0x00058F7F
		[DefaultValue("")]
		[XmlAttribute]
		public string invalidUrl
		{
			get
			{
				return this.invalidUrlField;
			}
			set
			{
				this.invalidUrlField = value;
			}
		}

		// Token: 0x17000CEB RID: 3307
		// (get) Token: 0x06002373 RID: 9075 RVA: 0x0005AD88 File Offset: 0x00058F88
		// (set) Token: 0x06002374 RID: 9076 RVA: 0x0005AD90 File Offset: 0x00058F90
		[DefaultValue("")]
		[XmlAttribute]
		public string action
		{
			get
			{
				return this.actionField;
			}
			set
			{
				this.actionField = value;
			}
		}

		// Token: 0x17000CEC RID: 3308
		// (get) Token: 0x06002375 RID: 9077 RVA: 0x0005AD99 File Offset: 0x00058F99
		// (set) Token: 0x06002376 RID: 9078 RVA: 0x0005ADA1 File Offset: 0x00058FA1
		[XmlAttribute]
		[DefaultValue("")]
		public string tgtFrame
		{
			get
			{
				return this.tgtFrameField;
			}
			set
			{
				this.tgtFrameField = value;
			}
		}

		// Token: 0x17000CED RID: 3309
		// (get) Token: 0x06002377 RID: 9079 RVA: 0x0005ADAA File Offset: 0x00058FAA
		// (set) Token: 0x06002378 RID: 9080 RVA: 0x0005ADB2 File Offset: 0x00058FB2
		[XmlAttribute]
		[DefaultValue("")]
		public string tooltip
		{
			get
			{
				return this.tooltipField;
			}
			set
			{
				this.tooltipField = value;
			}
		}

		// Token: 0x17000CEE RID: 3310
		// (get) Token: 0x06002379 RID: 9081 RVA: 0x0005ADBB File Offset: 0x00058FBB
		// (set) Token: 0x0600237A RID: 9082 RVA: 0x0005ADC3 File Offset: 0x00058FC3
		[DefaultValue(true)]
		[XmlAttribute]
		public bool history
		{
			get
			{
				return this.historyField;
			}
			set
			{
				this.historyField = value;
			}
		}

		// Token: 0x17000CEF RID: 3311
		// (get) Token: 0x0600237B RID: 9083 RVA: 0x0005ADCC File Offset: 0x00058FCC
		// (set) Token: 0x0600237C RID: 9084 RVA: 0x0005ADD4 File Offset: 0x00058FD4
		[XmlAttribute]
		[DefaultValue(false)]
		public bool highlightClick
		{
			get
			{
				return this.highlightClickField;
			}
			set
			{
				this.highlightClickField = value;
			}
		}

		// Token: 0x17000CF0 RID: 3312
		// (get) Token: 0x0600237D RID: 9085 RVA: 0x0005ADDD File Offset: 0x00058FDD
		// (set) Token: 0x0600237E RID: 9086 RVA: 0x0005ADE5 File Offset: 0x00058FE5
		[XmlAttribute]
		[DefaultValue(false)]
		public bool endSnd
		{
			get
			{
				return this.endSndField;
			}
			set
			{
				this.endSndField = value;
			}
		}

		// Token: 0x04001454 RID: 5204
		private CT_EmbeddedWAVAudioFile sndField;

		// Token: 0x04001455 RID: 5205
		private CT_OfficeArtExtensionList extLstField;

		// Token: 0x04001456 RID: 5206
		private string idField;

		// Token: 0x04001457 RID: 5207
		private string invalidUrlField;

		// Token: 0x04001458 RID: 5208
		private string actionField;

		// Token: 0x04001459 RID: 5209
		private string tgtFrameField;

		// Token: 0x0400145A RID: 5210
		private string tooltipField;

		// Token: 0x0400145B RID: 5211
		private bool historyField;

		// Token: 0x0400145C RID: 5212
		private bool highlightClickField;

		// Token: 0x0400145D RID: 5213
		private bool endSndField;
	}
}
