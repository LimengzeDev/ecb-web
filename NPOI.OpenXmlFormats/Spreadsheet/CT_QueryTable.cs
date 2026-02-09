using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Spreadsheet
{
	// Token: 0x02000568 RID: 1384
	[DebuggerStepThrough]
	[DesignerCategory("code")]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main", IsNullable = true)]
	[Serializable]
	public class CT_QueryTable
	{
		// Token: 0x060036CF RID: 14031 RVA: 0x00086668 File Offset: 0x00084868
		public CT_QueryTable()
		{
			this.headersField = true;
			this.rowNumbersField = false;
			this.disableRefreshField = false;
			this.backgroundRefreshField = true;
			this.firstBackgroundRefreshField = false;
			this.refreshOnLoadField = false;
			this.growShrinkTypeField = ST_GrowShrinkType.insertDelete;
			this.fillFormulasField = false;
			this.removeDataOnSaveField = false;
			this.disableEditField = false;
			this.preserveFormattingField = true;
			this.adjustColumnWidthField = true;
			this.intermediateField = false;
		}

		// Token: 0x17001446 RID: 5190
		// (get) Token: 0x060036D0 RID: 14032 RVA: 0x000866D6 File Offset: 0x000848D6
		// (set) Token: 0x060036D1 RID: 14033 RVA: 0x000866DE File Offset: 0x000848DE
		public CT_QueryTableRefresh queryTableRefresh
		{
			get
			{
				return this.queryTableRefreshField;
			}
			set
			{
				this.queryTableRefreshField = value;
			}
		}

		// Token: 0x17001447 RID: 5191
		// (get) Token: 0x060036D2 RID: 14034 RVA: 0x000866E7 File Offset: 0x000848E7
		// (set) Token: 0x060036D3 RID: 14035 RVA: 0x000866EF File Offset: 0x000848EF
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

		// Token: 0x17001448 RID: 5192
		// (get) Token: 0x060036D4 RID: 14036 RVA: 0x000866F8 File Offset: 0x000848F8
		// (set) Token: 0x060036D5 RID: 14037 RVA: 0x00086700 File Offset: 0x00084900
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

		// Token: 0x17001449 RID: 5193
		// (get) Token: 0x060036D6 RID: 14038 RVA: 0x00086709 File Offset: 0x00084909
		// (set) Token: 0x060036D7 RID: 14039 RVA: 0x00086711 File Offset: 0x00084911
		[XmlAttribute]
		[DefaultValue(true)]
		public bool headers
		{
			get
			{
				return this.headersField;
			}
			set
			{
				this.headersField = value;
			}
		}

		// Token: 0x1700144A RID: 5194
		// (get) Token: 0x060036D8 RID: 14040 RVA: 0x0008671A File Offset: 0x0008491A
		// (set) Token: 0x060036D9 RID: 14041 RVA: 0x00086722 File Offset: 0x00084922
		[DefaultValue(false)]
		[XmlAttribute]
		public bool rowNumbers
		{
			get
			{
				return this.rowNumbersField;
			}
			set
			{
				this.rowNumbersField = value;
			}
		}

		// Token: 0x1700144B RID: 5195
		// (get) Token: 0x060036DA RID: 14042 RVA: 0x0008672B File Offset: 0x0008492B
		// (set) Token: 0x060036DB RID: 14043 RVA: 0x00086733 File Offset: 0x00084933
		[DefaultValue(false)]
		[XmlAttribute]
		public bool disableRefresh
		{
			get
			{
				return this.disableRefreshField;
			}
			set
			{
				this.disableRefreshField = value;
			}
		}

		// Token: 0x1700144C RID: 5196
		// (get) Token: 0x060036DC RID: 14044 RVA: 0x0008673C File Offset: 0x0008493C
		// (set) Token: 0x060036DD RID: 14045 RVA: 0x00086744 File Offset: 0x00084944
		[XmlAttribute]
		[DefaultValue(true)]
		public bool backgroundRefresh
		{
			get
			{
				return this.backgroundRefreshField;
			}
			set
			{
				this.backgroundRefreshField = value;
			}
		}

		// Token: 0x1700144D RID: 5197
		// (get) Token: 0x060036DE RID: 14046 RVA: 0x0008674D File Offset: 0x0008494D
		// (set) Token: 0x060036DF RID: 14047 RVA: 0x00086755 File Offset: 0x00084955
		[DefaultValue(false)]
		[XmlAttribute]
		public bool firstBackgroundRefresh
		{
			get
			{
				return this.firstBackgroundRefreshField;
			}
			set
			{
				this.firstBackgroundRefreshField = value;
			}
		}

		// Token: 0x1700144E RID: 5198
		// (get) Token: 0x060036E0 RID: 14048 RVA: 0x0008675E File Offset: 0x0008495E
		// (set) Token: 0x060036E1 RID: 14049 RVA: 0x00086766 File Offset: 0x00084966
		[XmlAttribute]
		[DefaultValue(false)]
		public bool refreshOnLoad
		{
			get
			{
				return this.refreshOnLoadField;
			}
			set
			{
				this.refreshOnLoadField = value;
			}
		}

		// Token: 0x1700144F RID: 5199
		// (get) Token: 0x060036E2 RID: 14050 RVA: 0x0008676F File Offset: 0x0008496F
		// (set) Token: 0x060036E3 RID: 14051 RVA: 0x00086777 File Offset: 0x00084977
		[XmlAttribute]
		[DefaultValue(ST_GrowShrinkType.insertDelete)]
		public ST_GrowShrinkType growShrinkType
		{
			get
			{
				return this.growShrinkTypeField;
			}
			set
			{
				this.growShrinkTypeField = value;
			}
		}

		// Token: 0x17001450 RID: 5200
		// (get) Token: 0x060036E4 RID: 14052 RVA: 0x00086780 File Offset: 0x00084980
		// (set) Token: 0x060036E5 RID: 14053 RVA: 0x00086788 File Offset: 0x00084988
		[DefaultValue(false)]
		[XmlAttribute]
		public bool fillFormulas
		{
			get
			{
				return this.fillFormulasField;
			}
			set
			{
				this.fillFormulasField = value;
			}
		}

		// Token: 0x17001451 RID: 5201
		// (get) Token: 0x060036E6 RID: 14054 RVA: 0x00086791 File Offset: 0x00084991
		// (set) Token: 0x060036E7 RID: 14055 RVA: 0x00086799 File Offset: 0x00084999
		[DefaultValue(false)]
		[XmlAttribute]
		public bool removeDataOnSave
		{
			get
			{
				return this.removeDataOnSaveField;
			}
			set
			{
				this.removeDataOnSaveField = value;
			}
		}

		// Token: 0x17001452 RID: 5202
		// (get) Token: 0x060036E8 RID: 14056 RVA: 0x000867A2 File Offset: 0x000849A2
		// (set) Token: 0x060036E9 RID: 14057 RVA: 0x000867AA File Offset: 0x000849AA
		[XmlAttribute]
		[DefaultValue(false)]
		public bool disableEdit
		{
			get
			{
				return this.disableEditField;
			}
			set
			{
				this.disableEditField = value;
			}
		}

		// Token: 0x17001453 RID: 5203
		// (get) Token: 0x060036EA RID: 14058 RVA: 0x000867B3 File Offset: 0x000849B3
		// (set) Token: 0x060036EB RID: 14059 RVA: 0x000867BB File Offset: 0x000849BB
		[XmlAttribute]
		[DefaultValue(true)]
		public bool preserveFormatting
		{
			get
			{
				return this.preserveFormattingField;
			}
			set
			{
				this.preserveFormattingField = value;
			}
		}

		// Token: 0x17001454 RID: 5204
		// (get) Token: 0x060036EC RID: 14060 RVA: 0x000867C4 File Offset: 0x000849C4
		// (set) Token: 0x060036ED RID: 14061 RVA: 0x000867CC File Offset: 0x000849CC
		[XmlAttribute]
		[DefaultValue(true)]
		public bool adjustColumnWidth
		{
			get
			{
				return this.adjustColumnWidthField;
			}
			set
			{
				this.adjustColumnWidthField = value;
			}
		}

		// Token: 0x17001455 RID: 5205
		// (get) Token: 0x060036EE RID: 14062 RVA: 0x000867D5 File Offset: 0x000849D5
		// (set) Token: 0x060036EF RID: 14063 RVA: 0x000867DD File Offset: 0x000849DD
		[DefaultValue(false)]
		[XmlAttribute]
		public bool intermediate
		{
			get
			{
				return this.intermediateField;
			}
			set
			{
				this.intermediateField = value;
			}
		}

		// Token: 0x17001456 RID: 5206
		// (get) Token: 0x060036F0 RID: 14064 RVA: 0x000867E6 File Offset: 0x000849E6
		// (set) Token: 0x060036F1 RID: 14065 RVA: 0x000867EE File Offset: 0x000849EE
		[XmlAttribute]
		public uint connectionId
		{
			get
			{
				return this.connectionIdField;
			}
			set
			{
				this.connectionIdField = value;
			}
		}

		// Token: 0x17001457 RID: 5207
		// (get) Token: 0x060036F2 RID: 14066 RVA: 0x000867F7 File Offset: 0x000849F7
		// (set) Token: 0x060036F3 RID: 14067 RVA: 0x000867FF File Offset: 0x000849FF
		[XmlAttribute]
		public uint autoFormatId
		{
			get
			{
				return this.autoFormatIdField;
			}
			set
			{
				this.autoFormatIdField = value;
			}
		}

		// Token: 0x17001458 RID: 5208
		// (get) Token: 0x060036F4 RID: 14068 RVA: 0x00086808 File Offset: 0x00084A08
		// (set) Token: 0x060036F5 RID: 14069 RVA: 0x00086810 File Offset: 0x00084A10
		[XmlIgnore]
		public bool autoFormatIdSpecified
		{
			get
			{
				return this.autoFormatIdFieldSpecified;
			}
			set
			{
				this.autoFormatIdFieldSpecified = value;
			}
		}

		// Token: 0x17001459 RID: 5209
		// (get) Token: 0x060036F6 RID: 14070 RVA: 0x00086819 File Offset: 0x00084A19
		// (set) Token: 0x060036F7 RID: 14071 RVA: 0x00086821 File Offset: 0x00084A21
		[XmlAttribute]
		public bool applyNumberFormats
		{
			get
			{
				return this.applyNumberFormatsField;
			}
			set
			{
				this.applyNumberFormatsField = value;
			}
		}

		// Token: 0x1700145A RID: 5210
		// (get) Token: 0x060036F8 RID: 14072 RVA: 0x0008682A File Offset: 0x00084A2A
		// (set) Token: 0x060036F9 RID: 14073 RVA: 0x00086832 File Offset: 0x00084A32
		[XmlIgnore]
		public bool applyNumberFormatsSpecified
		{
			get
			{
				return this.applyNumberFormatsFieldSpecified;
			}
			set
			{
				this.applyNumberFormatsFieldSpecified = value;
			}
		}

		// Token: 0x1700145B RID: 5211
		// (get) Token: 0x060036FA RID: 14074 RVA: 0x0008683B File Offset: 0x00084A3B
		// (set) Token: 0x060036FB RID: 14075 RVA: 0x00086843 File Offset: 0x00084A43
		[XmlAttribute]
		public bool applyBorderFormats
		{
			get
			{
				return this.applyBorderFormatsField;
			}
			set
			{
				this.applyBorderFormatsField = value;
			}
		}

		// Token: 0x1700145C RID: 5212
		// (get) Token: 0x060036FC RID: 14076 RVA: 0x0008684C File Offset: 0x00084A4C
		// (set) Token: 0x060036FD RID: 14077 RVA: 0x00086854 File Offset: 0x00084A54
		[XmlIgnore]
		public bool applyBorderFormatsSpecified
		{
			get
			{
				return this.applyBorderFormatsFieldSpecified;
			}
			set
			{
				this.applyBorderFormatsFieldSpecified = value;
			}
		}

		// Token: 0x1700145D RID: 5213
		// (get) Token: 0x060036FE RID: 14078 RVA: 0x0008685D File Offset: 0x00084A5D
		// (set) Token: 0x060036FF RID: 14079 RVA: 0x00086865 File Offset: 0x00084A65
		[XmlAttribute]
		public bool applyFontFormats
		{
			get
			{
				return this.applyFontFormatsField;
			}
			set
			{
				this.applyFontFormatsField = value;
			}
		}

		// Token: 0x1700145E RID: 5214
		// (get) Token: 0x06003700 RID: 14080 RVA: 0x0008686E File Offset: 0x00084A6E
		// (set) Token: 0x06003701 RID: 14081 RVA: 0x00086876 File Offset: 0x00084A76
		[XmlIgnore]
		public bool applyFontFormatsSpecified
		{
			get
			{
				return this.applyFontFormatsFieldSpecified;
			}
			set
			{
				this.applyFontFormatsFieldSpecified = value;
			}
		}

		// Token: 0x1700145F RID: 5215
		// (get) Token: 0x06003702 RID: 14082 RVA: 0x0008687F File Offset: 0x00084A7F
		// (set) Token: 0x06003703 RID: 14083 RVA: 0x00086887 File Offset: 0x00084A87
		[XmlAttribute]
		public bool applyPatternFormats
		{
			get
			{
				return this.applyPatternFormatsField;
			}
			set
			{
				this.applyPatternFormatsField = value;
			}
		}

		// Token: 0x17001460 RID: 5216
		// (get) Token: 0x06003704 RID: 14084 RVA: 0x00086890 File Offset: 0x00084A90
		// (set) Token: 0x06003705 RID: 14085 RVA: 0x00086898 File Offset: 0x00084A98
		[XmlIgnore]
		public bool applyPatternFormatsSpecified
		{
			get
			{
				return this.applyPatternFormatsFieldSpecified;
			}
			set
			{
				this.applyPatternFormatsFieldSpecified = value;
			}
		}

		// Token: 0x17001461 RID: 5217
		// (get) Token: 0x06003706 RID: 14086 RVA: 0x000868A1 File Offset: 0x00084AA1
		// (set) Token: 0x06003707 RID: 14087 RVA: 0x000868A9 File Offset: 0x00084AA9
		[XmlAttribute]
		public bool applyAlignmentFormats
		{
			get
			{
				return this.applyAlignmentFormatsField;
			}
			set
			{
				this.applyAlignmentFormatsField = value;
			}
		}

		// Token: 0x17001462 RID: 5218
		// (get) Token: 0x06003708 RID: 14088 RVA: 0x000868B2 File Offset: 0x00084AB2
		// (set) Token: 0x06003709 RID: 14089 RVA: 0x000868BA File Offset: 0x00084ABA
		[XmlIgnore]
		public bool applyAlignmentFormatsSpecified
		{
			get
			{
				return this.applyAlignmentFormatsFieldSpecified;
			}
			set
			{
				this.applyAlignmentFormatsFieldSpecified = value;
			}
		}

		// Token: 0x17001463 RID: 5219
		// (get) Token: 0x0600370A RID: 14090 RVA: 0x000868C3 File Offset: 0x00084AC3
		// (set) Token: 0x0600370B RID: 14091 RVA: 0x000868CB File Offset: 0x00084ACB
		[XmlAttribute]
		public bool applyWidthHeightFormats
		{
			get
			{
				return this.applyWidthHeightFormatsField;
			}
			set
			{
				this.applyWidthHeightFormatsField = value;
			}
		}

		// Token: 0x17001464 RID: 5220
		// (get) Token: 0x0600370C RID: 14092 RVA: 0x000868D4 File Offset: 0x00084AD4
		// (set) Token: 0x0600370D RID: 14093 RVA: 0x000868DC File Offset: 0x00084ADC
		[XmlIgnore]
		public bool applyWidthHeightFormatsSpecified
		{
			get
			{
				return this.applyWidthHeightFormatsFieldSpecified;
			}
			set
			{
				this.applyWidthHeightFormatsFieldSpecified = value;
			}
		}

		// Token: 0x040022E1 RID: 8929
		private CT_QueryTableRefresh queryTableRefreshField;

		// Token: 0x040022E2 RID: 8930
		private CT_ExtensionList extLstField;

		// Token: 0x040022E3 RID: 8931
		private string nameField;

		// Token: 0x040022E4 RID: 8932
		private bool headersField;

		// Token: 0x040022E5 RID: 8933
		private bool rowNumbersField;

		// Token: 0x040022E6 RID: 8934
		private bool disableRefreshField;

		// Token: 0x040022E7 RID: 8935
		private bool backgroundRefreshField;

		// Token: 0x040022E8 RID: 8936
		private bool firstBackgroundRefreshField;

		// Token: 0x040022E9 RID: 8937
		private bool refreshOnLoadField;

		// Token: 0x040022EA RID: 8938
		private ST_GrowShrinkType growShrinkTypeField;

		// Token: 0x040022EB RID: 8939
		private bool fillFormulasField;

		// Token: 0x040022EC RID: 8940
		private bool removeDataOnSaveField;

		// Token: 0x040022ED RID: 8941
		private bool disableEditField;

		// Token: 0x040022EE RID: 8942
		private bool preserveFormattingField;

		// Token: 0x040022EF RID: 8943
		private bool adjustColumnWidthField;

		// Token: 0x040022F0 RID: 8944
		private bool intermediateField;

		// Token: 0x040022F1 RID: 8945
		private uint connectionIdField;

		// Token: 0x040022F2 RID: 8946
		private uint autoFormatIdField;

		// Token: 0x040022F3 RID: 8947
		private bool autoFormatIdFieldSpecified;

		// Token: 0x040022F4 RID: 8948
		private bool applyNumberFormatsField;

		// Token: 0x040022F5 RID: 8949
		private bool applyNumberFormatsFieldSpecified;

		// Token: 0x040022F6 RID: 8950
		private bool applyBorderFormatsField;

		// Token: 0x040022F7 RID: 8951
		private bool applyBorderFormatsFieldSpecified;

		// Token: 0x040022F8 RID: 8952
		private bool applyFontFormatsField;

		// Token: 0x040022F9 RID: 8953
		private bool applyFontFormatsFieldSpecified;

		// Token: 0x040022FA RID: 8954
		private bool applyPatternFormatsField;

		// Token: 0x040022FB RID: 8955
		private bool applyPatternFormatsFieldSpecified;

		// Token: 0x040022FC RID: 8956
		private bool applyAlignmentFormatsField;

		// Token: 0x040022FD RID: 8957
		private bool applyAlignmentFormatsFieldSpecified;

		// Token: 0x040022FE RID: 8958
		private bool applyWidthHeightFormatsField;

		// Token: 0x040022FF RID: 8959
		private bool applyWidthHeightFormatsFieldSpecified;
	}
}
