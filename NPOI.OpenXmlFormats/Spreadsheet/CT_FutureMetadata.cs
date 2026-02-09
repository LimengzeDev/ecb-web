using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Spreadsheet
{
	// Token: 0x0200053C RID: 1340
	public class CT_FutureMetadata
	{
		// Token: 0x06003567 RID: 13671 RVA: 0x000855D7 File Offset: 0x000837D7
		public CT_FutureMetadata()
		{
			this.extLstField = new CT_ExtensionList();
			this.bkField = new List<CT_FutureMetadataBlock>();
			this.countField = 0U;
		}

		// Token: 0x170013A4 RID: 5028
		// (get) Token: 0x06003568 RID: 13672 RVA: 0x000855FC File Offset: 0x000837FC
		// (set) Token: 0x06003569 RID: 13673 RVA: 0x00085604 File Offset: 0x00083804
		[XmlElement("bk")]
		public List<CT_FutureMetadataBlock> bk
		{
			get
			{
				return this.bkField;
			}
			set
			{
				this.bkField = value;
			}
		}

		// Token: 0x170013A5 RID: 5029
		// (get) Token: 0x0600356A RID: 13674 RVA: 0x0008560D File Offset: 0x0008380D
		// (set) Token: 0x0600356B RID: 13675 RVA: 0x00085615 File Offset: 0x00083815
		public CT_ExtensionList extLst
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

		// Token: 0x170013A6 RID: 5030
		// (get) Token: 0x0600356C RID: 13676 RVA: 0x0008561E File Offset: 0x0008381E
		// (set) Token: 0x0600356D RID: 13677 RVA: 0x00085626 File Offset: 0x00083826
		[XmlAttribute]
		public string name
		{
			get
			{
				return this.nameField;
			}
			set
			{
				this.nameField = value;
			}
		}

		// Token: 0x170013A7 RID: 5031
		// (get) Token: 0x0600356E RID: 13678 RVA: 0x0008562F File Offset: 0x0008382F
		// (set) Token: 0x0600356F RID: 13679 RVA: 0x00085637 File Offset: 0x00083837
		[DefaultValue(typeof(uint), "0")]
		[XmlAttribute]
		public uint count
		{
			get
			{
				return this.countField;
			}
			set
			{
				this.countField = value;
			}
		}

		// Token: 0x040021CB RID: 8651
		private List<CT_FutureMetadataBlock> bkField;

		// Token: 0x040021CC RID: 8652
		private CT_ExtensionList extLstField;

		// Token: 0x040021CD RID: 8653
		private string nameField;

		// Token: 0x040021CE RID: 8654
		private uint countField;
	}
}
