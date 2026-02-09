using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Spreadsheet
{
	// Token: 0x02000536 RID: 1334
	[DebuggerStepThrough]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main", IsNullable = true)]
	[DesignerCategory("code")]
	[Serializable]
	public class CT_Metadata
	{
		// Token: 0x0600350D RID: 13581 RVA: 0x00085194 File Offset: 0x00083394
		public CT_Metadata()
		{
			this.extLstField = new CT_ExtensionList();
			this.valueMetadataField = new CT_MetadataBlocks();
			this.cellMetadataField = new CT_MetadataBlocks();
			this.futureMetadataField = new List<CT_FutureMetadata>();
			this.mdxMetadataField = new CT_MdxMetadata();
			this.metadataStringsField = new CT_MetadataStrings();
			this.metadataTypesField = new CT_MetadataTypes();
		}

		// Token: 0x1700137A RID: 4986
		// (get) Token: 0x0600350E RID: 13582 RVA: 0x000851F4 File Offset: 0x000833F4
		// (set) Token: 0x0600350F RID: 13583 RVA: 0x000851FC File Offset: 0x000833FC
		public CT_MetadataTypes metadataTypes
		{
			get
			{
				return this.metadataTypesField;
			}
			set
			{
				this.metadataTypesField = value;
			}
		}

		// Token: 0x1700137B RID: 4987
		// (get) Token: 0x06003510 RID: 13584 RVA: 0x00085205 File Offset: 0x00083405
		// (set) Token: 0x06003511 RID: 13585 RVA: 0x0008520D File Offset: 0x0008340D
		public CT_MetadataStrings metadataStrings
		{
			get
			{
				return this.metadataStringsField;
			}
			set
			{
				this.metadataStringsField = value;
			}
		}

		// Token: 0x1700137C RID: 4988
		// (get) Token: 0x06003512 RID: 13586 RVA: 0x00085216 File Offset: 0x00083416
		// (set) Token: 0x06003513 RID: 13587 RVA: 0x0008521E File Offset: 0x0008341E
		public CT_MdxMetadata mdxMetadata
		{
			get
			{
				return this.mdxMetadataField;
			}
			set
			{
				this.mdxMetadataField = value;
			}
		}

		// Token: 0x1700137D RID: 4989
		// (get) Token: 0x06003514 RID: 13588 RVA: 0x00085227 File Offset: 0x00083427
		// (set) Token: 0x06003515 RID: 13589 RVA: 0x0008522F File Offset: 0x0008342F
		public List<CT_FutureMetadata> futureMetadata
		{
			get
			{
				return this.futureMetadataField;
			}
			set
			{
				this.futureMetadataField = value;
			}
		}

		// Token: 0x1700137E RID: 4990
		// (get) Token: 0x06003516 RID: 13590 RVA: 0x00085238 File Offset: 0x00083438
		// (set) Token: 0x06003517 RID: 13591 RVA: 0x00085240 File Offset: 0x00083440
		public CT_MetadataBlocks cellMetadata
		{
			get
			{
				return this.cellMetadataField;
			}
			set
			{
				this.cellMetadataField = value;
			}
		}

		// Token: 0x1700137F RID: 4991
		// (get) Token: 0x06003518 RID: 13592 RVA: 0x00085249 File Offset: 0x00083449
		// (set) Token: 0x06003519 RID: 13593 RVA: 0x00085251 File Offset: 0x00083451
		public CT_MetadataBlocks valueMetadata
		{
			get
			{
				return this.valueMetadataField;
			}
			set
			{
				this.valueMetadataField = value;
			}
		}

		// Token: 0x17001380 RID: 4992
		// (get) Token: 0x0600351A RID: 13594 RVA: 0x0008525A File Offset: 0x0008345A
		// (set) Token: 0x0600351B RID: 13595 RVA: 0x00085262 File Offset: 0x00083462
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

		// Token: 0x040021A1 RID: 8609
		private CT_MetadataTypes metadataTypesField;

		// Token: 0x040021A2 RID: 8610
		private CT_MetadataStrings metadataStringsField;

		// Token: 0x040021A3 RID: 8611
		private CT_MdxMetadata mdxMetadataField;

		// Token: 0x040021A4 RID: 8612
		private List<CT_FutureMetadata> futureMetadataField;

		// Token: 0x040021A5 RID: 8613
		private CT_MetadataBlocks cellMetadataField;

		// Token: 0x040021A6 RID: 8614
		private CT_MetadataBlocks valueMetadataField;

		// Token: 0x040021A7 RID: 8615
		private CT_ExtensionList extLstField;
	}
}
