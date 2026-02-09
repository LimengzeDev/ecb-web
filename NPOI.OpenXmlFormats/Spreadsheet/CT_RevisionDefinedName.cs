using System;
using System.ComponentModel;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Spreadsheet
{
	// Token: 0x020004CA RID: 1226
	public class CT_RevisionDefinedName
	{
		// Token: 0x06002FA2 RID: 12194 RVA: 0x00079BF8 File Offset: 0x00077DF8
		public CT_RevisionDefinedName()
		{
			this.extLstField = new CT_ExtensionList();
			this.uaField = false;
			this.raField = false;
			this.customViewField = false;
			this.functionField = false;
			this.oldFunctionField = false;
			this.hiddenField = false;
			this.oldHiddenField = false;
		}

		// Token: 0x17001147 RID: 4423
		// (get) Token: 0x06002FA3 RID: 12195 RVA: 0x00079C47 File Offset: 0x00077E47
		// (set) Token: 0x06002FA4 RID: 12196 RVA: 0x00079C4F File Offset: 0x00077E4F
		public string formula
		{
			get
			{
				return this.formulaField;
			}
			set
			{
				this.formulaField = value;
			}
		}

		// Token: 0x17001148 RID: 4424
		// (get) Token: 0x06002FA5 RID: 12197 RVA: 0x00079C58 File Offset: 0x00077E58
		// (set) Token: 0x06002FA6 RID: 12198 RVA: 0x00079C60 File Offset: 0x00077E60
		public string oldFormula
		{
			get
			{
				return this.oldFormulaField;
			}
			set
			{
				this.oldFormulaField = value;
			}
		}

		// Token: 0x17001149 RID: 4425
		// (get) Token: 0x06002FA7 RID: 12199 RVA: 0x00079C69 File Offset: 0x00077E69
		// (set) Token: 0x06002FA8 RID: 12200 RVA: 0x00079C71 File Offset: 0x00077E71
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

		// Token: 0x1700114A RID: 4426
		// (get) Token: 0x06002FA9 RID: 12201 RVA: 0x00079C7A File Offset: 0x00077E7A
		// (set) Token: 0x06002FAA RID: 12202 RVA: 0x00079C82 File Offset: 0x00077E82
		public uint rId
		{
			get
			{
				return this.rIdField;
			}
			set
			{
				this.rIdField = value;
			}
		}

		// Token: 0x1700114B RID: 4427
		// (get) Token: 0x06002FAB RID: 12203 RVA: 0x00079C8B File Offset: 0x00077E8B
		// (set) Token: 0x06002FAC RID: 12204 RVA: 0x00079C93 File Offset: 0x00077E93
		[DefaultValue(false)]
		public bool ua
		{
			get
			{
				return this.uaField;
			}
			set
			{
				this.uaField = value;
			}
		}

		// Token: 0x1700114C RID: 4428
		// (get) Token: 0x06002FAD RID: 12205 RVA: 0x00079C9C File Offset: 0x00077E9C
		// (set) Token: 0x06002FAE RID: 12206 RVA: 0x00079CA4 File Offset: 0x00077EA4
		[DefaultValue(false)]
		public bool ra
		{
			get
			{
				return this.raField;
			}
			set
			{
				this.raField = value;
			}
		}

		// Token: 0x1700114D RID: 4429
		// (get) Token: 0x06002FAF RID: 12207 RVA: 0x00079CAD File Offset: 0x00077EAD
		// (set) Token: 0x06002FB0 RID: 12208 RVA: 0x00079CB5 File Offset: 0x00077EB5
		public uint localSheetId
		{
			get
			{
				return this.localSheetIdField;
			}
			set
			{
				this.localSheetIdField = value;
			}
		}

		// Token: 0x1700114E RID: 4430
		// (get) Token: 0x06002FB1 RID: 12209 RVA: 0x00079CBE File Offset: 0x00077EBE
		// (set) Token: 0x06002FB2 RID: 12210 RVA: 0x00079CC6 File Offset: 0x00077EC6
		[XmlIgnore]
		public bool localSheetIdSpecified
		{
			get
			{
				return this.localSheetIdFieldSpecified;
			}
			set
			{
				this.localSheetIdFieldSpecified = value;
			}
		}

		// Token: 0x1700114F RID: 4431
		// (get) Token: 0x06002FB3 RID: 12211 RVA: 0x00079CCF File Offset: 0x00077ECF
		// (set) Token: 0x06002FB4 RID: 12212 RVA: 0x00079CD7 File Offset: 0x00077ED7
		[DefaultValue(false)]
		public bool customView
		{
			get
			{
				return this.customViewField;
			}
			set
			{
				this.customViewField = value;
			}
		}

		// Token: 0x17001150 RID: 4432
		// (get) Token: 0x06002FB5 RID: 12213 RVA: 0x00079CE0 File Offset: 0x00077EE0
		// (set) Token: 0x06002FB6 RID: 12214 RVA: 0x00079CE8 File Offset: 0x00077EE8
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

		// Token: 0x17001151 RID: 4433
		// (get) Token: 0x06002FB7 RID: 12215 RVA: 0x00079CF1 File Offset: 0x00077EF1
		// (set) Token: 0x06002FB8 RID: 12216 RVA: 0x00079CF9 File Offset: 0x00077EF9
		[DefaultValue(false)]
		public bool function
		{
			get
			{
				return this.functionField;
			}
			set
			{
				this.functionField = value;
			}
		}

		// Token: 0x17001152 RID: 4434
		// (get) Token: 0x06002FB9 RID: 12217 RVA: 0x00079D02 File Offset: 0x00077F02
		// (set) Token: 0x06002FBA RID: 12218 RVA: 0x00079D0A File Offset: 0x00077F0A
		[DefaultValue(false)]
		public bool oldFunction
		{
			get
			{
				return this.oldFunctionField;
			}
			set
			{
				this.oldFunctionField = value;
			}
		}

		// Token: 0x17001153 RID: 4435
		// (get) Token: 0x06002FBB RID: 12219 RVA: 0x00079D13 File Offset: 0x00077F13
		// (set) Token: 0x06002FBC RID: 12220 RVA: 0x00079D1B File Offset: 0x00077F1B
		public byte functionGroupId
		{
			get
			{
				return this.functionGroupIdField;
			}
			set
			{
				this.functionGroupIdField = value;
			}
		}

		// Token: 0x17001154 RID: 4436
		// (get) Token: 0x06002FBD RID: 12221 RVA: 0x00079D24 File Offset: 0x00077F24
		// (set) Token: 0x06002FBE RID: 12222 RVA: 0x00079D2C File Offset: 0x00077F2C
		[XmlIgnore]
		public bool functionGroupIdSpecified
		{
			get
			{
				return this.functionGroupIdFieldSpecified;
			}
			set
			{
				this.functionGroupIdFieldSpecified = value;
			}
		}

		// Token: 0x17001155 RID: 4437
		// (get) Token: 0x06002FBF RID: 12223 RVA: 0x00079D35 File Offset: 0x00077F35
		// (set) Token: 0x06002FC0 RID: 12224 RVA: 0x00079D3D File Offset: 0x00077F3D
		public byte oldFunctionGroupId
		{
			get
			{
				return this.oldFunctionGroupIdField;
			}
			set
			{
				this.oldFunctionGroupIdField = value;
			}
		}

		// Token: 0x17001156 RID: 4438
		// (get) Token: 0x06002FC1 RID: 12225 RVA: 0x00079D46 File Offset: 0x00077F46
		// (set) Token: 0x06002FC2 RID: 12226 RVA: 0x00079D4E File Offset: 0x00077F4E
		[XmlIgnore]
		public bool oldFunctionGroupIdSpecified
		{
			get
			{
				return this.oldFunctionGroupIdFieldSpecified;
			}
			set
			{
				this.oldFunctionGroupIdFieldSpecified = value;
			}
		}

		// Token: 0x17001157 RID: 4439
		// (get) Token: 0x06002FC3 RID: 12227 RVA: 0x00079D57 File Offset: 0x00077F57
		// (set) Token: 0x06002FC4 RID: 12228 RVA: 0x00079D5F File Offset: 0x00077F5F
		public byte shortcutKey
		{
			get
			{
				return this.shortcutKeyField;
			}
			set
			{
				this.shortcutKeyField = value;
			}
		}

		// Token: 0x17001158 RID: 4440
		// (get) Token: 0x06002FC5 RID: 12229 RVA: 0x00079D68 File Offset: 0x00077F68
		// (set) Token: 0x06002FC6 RID: 12230 RVA: 0x00079D70 File Offset: 0x00077F70
		[XmlIgnore]
		public bool shortcutKeySpecified
		{
			get
			{
				return this.shortcutKeyFieldSpecified;
			}
			set
			{
				this.shortcutKeyFieldSpecified = value;
			}
		}

		// Token: 0x17001159 RID: 4441
		// (get) Token: 0x06002FC7 RID: 12231 RVA: 0x00079D79 File Offset: 0x00077F79
		// (set) Token: 0x06002FC8 RID: 12232 RVA: 0x00079D81 File Offset: 0x00077F81
		public byte oldShortcutKey
		{
			get
			{
				return this.oldShortcutKeyField;
			}
			set
			{
				this.oldShortcutKeyField = value;
			}
		}

		// Token: 0x1700115A RID: 4442
		// (get) Token: 0x06002FC9 RID: 12233 RVA: 0x00079D8A File Offset: 0x00077F8A
		// (set) Token: 0x06002FCA RID: 12234 RVA: 0x00079D92 File Offset: 0x00077F92
		[XmlIgnore]
		public bool oldShortcutKeySpecified
		{
			get
			{
				return this.oldShortcutKeyFieldSpecified;
			}
			set
			{
				this.oldShortcutKeyFieldSpecified = value;
			}
		}

		// Token: 0x1700115B RID: 4443
		// (get) Token: 0x06002FCB RID: 12235 RVA: 0x00079D9B File Offset: 0x00077F9B
		// (set) Token: 0x06002FCC RID: 12236 RVA: 0x00079DA3 File Offset: 0x00077FA3
		[DefaultValue(false)]
		public bool hidden
		{
			get
			{
				return this.hiddenField;
			}
			set
			{
				this.hiddenField = value;
			}
		}

		// Token: 0x1700115C RID: 4444
		// (get) Token: 0x06002FCD RID: 12237 RVA: 0x00079DAC File Offset: 0x00077FAC
		// (set) Token: 0x06002FCE RID: 12238 RVA: 0x00079DB4 File Offset: 0x00077FB4
		[DefaultValue(false)]
		public bool oldHidden
		{
			get
			{
				return this.oldHiddenField;
			}
			set
			{
				this.oldHiddenField = value;
			}
		}

		// Token: 0x1700115D RID: 4445
		// (get) Token: 0x06002FCF RID: 12239 RVA: 0x00079DBD File Offset: 0x00077FBD
		// (set) Token: 0x06002FD0 RID: 12240 RVA: 0x00079DC5 File Offset: 0x00077FC5
		public string customMenu
		{
			get
			{
				return this.customMenuField;
			}
			set
			{
				this.customMenuField = value;
			}
		}

		// Token: 0x1700115E RID: 4446
		// (get) Token: 0x06002FD1 RID: 12241 RVA: 0x00079DCE File Offset: 0x00077FCE
		// (set) Token: 0x06002FD2 RID: 12242 RVA: 0x00079DD6 File Offset: 0x00077FD6
		public string oldCustomMenu
		{
			get
			{
				return this.oldCustomMenuField;
			}
			set
			{
				this.oldCustomMenuField = value;
			}
		}

		// Token: 0x1700115F RID: 4447
		// (get) Token: 0x06002FD3 RID: 12243 RVA: 0x00079DDF File Offset: 0x00077FDF
		// (set) Token: 0x06002FD4 RID: 12244 RVA: 0x00079DE7 File Offset: 0x00077FE7
		public string description
		{
			get
			{
				return this.descriptionField;
			}
			set
			{
				this.descriptionField = value;
			}
		}

		// Token: 0x17001160 RID: 4448
		// (get) Token: 0x06002FD5 RID: 12245 RVA: 0x00079DF0 File Offset: 0x00077FF0
		// (set) Token: 0x06002FD6 RID: 12246 RVA: 0x00079DF8 File Offset: 0x00077FF8
		public string oldDescription
		{
			get
			{
				return this.oldDescriptionField;
			}
			set
			{
				this.oldDescriptionField = value;
			}
		}

		// Token: 0x17001161 RID: 4449
		// (get) Token: 0x06002FD7 RID: 12247 RVA: 0x00079E01 File Offset: 0x00078001
		// (set) Token: 0x06002FD8 RID: 12248 RVA: 0x00079E09 File Offset: 0x00078009
		public string help
		{
			get
			{
				return this.helpField;
			}
			set
			{
				this.helpField = value;
			}
		}

		// Token: 0x17001162 RID: 4450
		// (get) Token: 0x06002FD9 RID: 12249 RVA: 0x00079E12 File Offset: 0x00078012
		// (set) Token: 0x06002FDA RID: 12250 RVA: 0x00079E1A File Offset: 0x0007801A
		public string oldHelp
		{
			get
			{
				return this.oldHelpField;
			}
			set
			{
				this.oldHelpField = value;
			}
		}

		// Token: 0x17001163 RID: 4451
		// (get) Token: 0x06002FDB RID: 12251 RVA: 0x00079E23 File Offset: 0x00078023
		// (set) Token: 0x06002FDC RID: 12252 RVA: 0x00079E2B File Offset: 0x0007802B
		public string statusBar
		{
			get
			{
				return this.statusBarField;
			}
			set
			{
				this.statusBarField = value;
			}
		}

		// Token: 0x17001164 RID: 4452
		// (get) Token: 0x06002FDD RID: 12253 RVA: 0x00079E34 File Offset: 0x00078034
		// (set) Token: 0x06002FDE RID: 12254 RVA: 0x00079E3C File Offset: 0x0007803C
		public string oldStatusBar
		{
			get
			{
				return this.oldStatusBarField;
			}
			set
			{
				this.oldStatusBarField = value;
			}
		}

		// Token: 0x17001165 RID: 4453
		// (get) Token: 0x06002FDF RID: 12255 RVA: 0x00079E45 File Offset: 0x00078045
		// (set) Token: 0x06002FE0 RID: 12256 RVA: 0x00079E4D File Offset: 0x0007804D
		public string comment
		{
			get
			{
				return this.commentField;
			}
			set
			{
				this.commentField = value;
			}
		}

		// Token: 0x17001166 RID: 4454
		// (get) Token: 0x06002FE1 RID: 12257 RVA: 0x00079E56 File Offset: 0x00078056
		// (set) Token: 0x06002FE2 RID: 12258 RVA: 0x00079E5E File Offset: 0x0007805E
		public string oldComment
		{
			get
			{
				return this.oldCommentField;
			}
			set
			{
				this.oldCommentField = value;
			}
		}

		// Token: 0x04001ECA RID: 7882
		private string formulaField;

		// Token: 0x04001ECB RID: 7883
		private string oldFormulaField;

		// Token: 0x04001ECC RID: 7884
		private CT_ExtensionList extLstField;

		// Token: 0x04001ECD RID: 7885
		private uint rIdField;

		// Token: 0x04001ECE RID: 7886
		private bool uaField;

		// Token: 0x04001ECF RID: 7887
		private bool raField;

		// Token: 0x04001ED0 RID: 7888
		private uint localSheetIdField;

		// Token: 0x04001ED1 RID: 7889
		private bool localSheetIdFieldSpecified;

		// Token: 0x04001ED2 RID: 7890
		private bool customViewField;

		// Token: 0x04001ED3 RID: 7891
		private string nameField;

		// Token: 0x04001ED4 RID: 7892
		private bool functionField;

		// Token: 0x04001ED5 RID: 7893
		private bool oldFunctionField;

		// Token: 0x04001ED6 RID: 7894
		private byte functionGroupIdField;

		// Token: 0x04001ED7 RID: 7895
		private bool functionGroupIdFieldSpecified;

		// Token: 0x04001ED8 RID: 7896
		private byte oldFunctionGroupIdField;

		// Token: 0x04001ED9 RID: 7897
		private bool oldFunctionGroupIdFieldSpecified;

		// Token: 0x04001EDA RID: 7898
		private byte shortcutKeyField;

		// Token: 0x04001EDB RID: 7899
		private bool shortcutKeyFieldSpecified;

		// Token: 0x04001EDC RID: 7900
		private byte oldShortcutKeyField;

		// Token: 0x04001EDD RID: 7901
		private bool oldShortcutKeyFieldSpecified;

		// Token: 0x04001EDE RID: 7902
		private bool hiddenField;

		// Token: 0x04001EDF RID: 7903
		private bool oldHiddenField;

		// Token: 0x04001EE0 RID: 7904
		private string customMenuField;

		// Token: 0x04001EE1 RID: 7905
		private string oldCustomMenuField;

		// Token: 0x04001EE2 RID: 7906
		private string descriptionField;

		// Token: 0x04001EE3 RID: 7907
		private string oldDescriptionField;

		// Token: 0x04001EE4 RID: 7908
		private string helpField;

		// Token: 0x04001EE5 RID: 7909
		private string oldHelpField;

		// Token: 0x04001EE6 RID: 7910
		private string statusBarField;

		// Token: 0x04001EE7 RID: 7911
		private string oldStatusBarField;

		// Token: 0x04001EE8 RID: 7912
		private string commentField;

		// Token: 0x04001EE9 RID: 7913
		private string oldCommentField;
	}
}
