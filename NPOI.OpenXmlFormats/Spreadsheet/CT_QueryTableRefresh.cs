using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Spreadsheet
{
	// Token: 0x02000569 RID: 1385
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main", IsNullable = true)]
	[DebuggerStepThrough]
	[DesignerCategory("code")]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main")]
	[Serializable]
	public class CT_QueryTableRefresh
	{
		// Token: 0x0600370E RID: 14094 RVA: 0x000868E5 File Offset: 0x00084AE5
		public CT_QueryTableRefresh()
		{
			this.preserveSortFilterLayoutField = true;
			this.fieldIdWrappedField = false;
			this.headersInLastRefreshField = true;
			this.minimumVersionField = 0;
			this.nextIdField = 1U;
			this.unboundColumnsLeftField = 0U;
			this.unboundColumnsRightField = 0U;
		}

		// Token: 0x17001465 RID: 5221
		// (get) Token: 0x0600370F RID: 14095 RVA: 0x0008691E File Offset: 0x00084B1E
		// (set) Token: 0x06003710 RID: 14096 RVA: 0x00086926 File Offset: 0x00084B26
		public CT_QueryTableFields queryTableFields
		{
			get
			{
				return this.queryTableFieldsField;
			}
			set
			{
				this.queryTableFieldsField = value;
			}
		}

		// Token: 0x17001466 RID: 5222
		// (get) Token: 0x06003711 RID: 14097 RVA: 0x0008692F File Offset: 0x00084B2F
		// (set) Token: 0x06003712 RID: 14098 RVA: 0x00086937 File Offset: 0x00084B37
		public CT_QueryTableDeletedFields queryTableDeletedFields
		{
			get
			{
				return this.queryTableDeletedFieldsField;
			}
			set
			{
				this.queryTableDeletedFieldsField = value;
			}
		}

		// Token: 0x17001467 RID: 5223
		// (get) Token: 0x06003713 RID: 14099 RVA: 0x00086940 File Offset: 0x00084B40
		// (set) Token: 0x06003714 RID: 14100 RVA: 0x00086948 File Offset: 0x00084B48
		public CT_SortState sortState
		{
			get
			{
				return this.sortStateField;
			}
			set
			{
				this.sortStateField = value;
			}
		}

		// Token: 0x17001468 RID: 5224
		// (get) Token: 0x06003715 RID: 14101 RVA: 0x00086951 File Offset: 0x00084B51
		// (set) Token: 0x06003716 RID: 14102 RVA: 0x00086959 File Offset: 0x00084B59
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

		// Token: 0x17001469 RID: 5225
		// (get) Token: 0x06003717 RID: 14103 RVA: 0x00086962 File Offset: 0x00084B62
		// (set) Token: 0x06003718 RID: 14104 RVA: 0x0008696A File Offset: 0x00084B6A
		[DefaultValue(true)]
		[XmlAttribute]
		public bool preserveSortFilterLayout
		{
			get
			{
				return this.preserveSortFilterLayoutField;
			}
			set
			{
				this.preserveSortFilterLayoutField = value;
			}
		}

		// Token: 0x1700146A RID: 5226
		// (get) Token: 0x06003719 RID: 14105 RVA: 0x00086973 File Offset: 0x00084B73
		// (set) Token: 0x0600371A RID: 14106 RVA: 0x0008697B File Offset: 0x00084B7B
		[DefaultValue(false)]
		[XmlAttribute]
		public bool fieldIdWrapped
		{
			get
			{
				return this.fieldIdWrappedField;
			}
			set
			{
				this.fieldIdWrappedField = value;
			}
		}

		// Token: 0x1700146B RID: 5227
		// (get) Token: 0x0600371B RID: 14107 RVA: 0x00086984 File Offset: 0x00084B84
		// (set) Token: 0x0600371C RID: 14108 RVA: 0x0008698C File Offset: 0x00084B8C
		[DefaultValue(true)]
		[XmlAttribute]
		public bool headersInLastRefresh
		{
			get
			{
				return this.headersInLastRefreshField;
			}
			set
			{
				this.headersInLastRefreshField = value;
			}
		}

		// Token: 0x1700146C RID: 5228
		// (get) Token: 0x0600371D RID: 14109 RVA: 0x00086995 File Offset: 0x00084B95
		// (set) Token: 0x0600371E RID: 14110 RVA: 0x0008699D File Offset: 0x00084B9D
		[DefaultValue(typeof(byte), "0")]
		[XmlAttribute]
		public byte minimumVersion
		{
			get
			{
				return this.minimumVersionField;
			}
			set
			{
				this.minimumVersionField = value;
			}
		}

		// Token: 0x1700146D RID: 5229
		// (get) Token: 0x0600371F RID: 14111 RVA: 0x000869A6 File Offset: 0x00084BA6
		// (set) Token: 0x06003720 RID: 14112 RVA: 0x000869AE File Offset: 0x00084BAE
		[DefaultValue(typeof(uint), "1")]
		[XmlAttribute]
		public uint nextId
		{
			get
			{
				return this.nextIdField;
			}
			set
			{
				this.nextIdField = value;
			}
		}

		// Token: 0x1700146E RID: 5230
		// (get) Token: 0x06003721 RID: 14113 RVA: 0x000869B7 File Offset: 0x00084BB7
		// (set) Token: 0x06003722 RID: 14114 RVA: 0x000869BF File Offset: 0x00084BBF
		[XmlAttribute]
		[DefaultValue(typeof(uint), "0")]
		public uint unboundColumnsLeft
		{
			get
			{
				return this.unboundColumnsLeftField;
			}
			set
			{
				this.unboundColumnsLeftField = value;
			}
		}

		// Token: 0x1700146F RID: 5231
		// (get) Token: 0x06003723 RID: 14115 RVA: 0x000869C8 File Offset: 0x00084BC8
		// (set) Token: 0x06003724 RID: 14116 RVA: 0x000869D0 File Offset: 0x00084BD0
		[DefaultValue(typeof(uint), "0")]
		[XmlAttribute]
		public uint unboundColumnsRight
		{
			get
			{
				return this.unboundColumnsRightField;
			}
			set
			{
				this.unboundColumnsRightField = value;
			}
		}

		// Token: 0x04002300 RID: 8960
		private CT_QueryTableFields queryTableFieldsField;

		// Token: 0x04002301 RID: 8961
		private CT_QueryTableDeletedFields queryTableDeletedFieldsField;

		// Token: 0x04002302 RID: 8962
		private CT_SortState sortStateField;

		// Token: 0x04002303 RID: 8963
		private CT_ExtensionList extLstField;

		// Token: 0x04002304 RID: 8964
		private bool preserveSortFilterLayoutField;

		// Token: 0x04002305 RID: 8965
		private bool fieldIdWrappedField;

		// Token: 0x04002306 RID: 8966
		private bool headersInLastRefreshField;

		// Token: 0x04002307 RID: 8967
		private byte minimumVersionField;

		// Token: 0x04002308 RID: 8968
		private uint nextIdField;

		// Token: 0x04002309 RID: 8969
		private uint unboundColumnsLeftField;

		// Token: 0x0400230A RID: 8970
		private uint unboundColumnsRightField;
	}
}
