using System;
using System.ComponentModel;
using System.IO;
using System.Xml;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Spreadsheet
{
	// Token: 0x02000290 RID: 656
	[XmlType(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main")]
	[Serializable]
	public class CT_DefinedName
	{
		// Token: 0x06001DEE RID: 7662 RVA: 0x0004750C File Offset: 0x0004570C
		public static CT_DefinedName Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			return new CT_DefinedName
			{
				name = XmlHelper.ReadString(node.Attributes["name"]),
				comment = XmlHelper.ReadString(node.Attributes["comment"]),
				customMenu = XmlHelper.ReadString(node.Attributes["customMenu"]),
				description = XmlHelper.ReadString(node.Attributes["description"]),
				help = XmlHelper.ReadString(node.Attributes["help"]),
				statusBar = XmlHelper.ReadString(node.Attributes["statusBar"]),
				localSheetId = XmlHelper.ReadUInt(node.Attributes["localSheetId"]),
				localSheetIdFieldSpecified = (node.Attributes["localSheetId"] != null),
				hidden = XmlHelper.ReadBool(node.Attributes["hidden"]),
				function = XmlHelper.ReadBool(node.Attributes["function"]),
				vbProcedure = XmlHelper.ReadBool(node.Attributes["vbProcedure"]),
				xlm = XmlHelper.ReadBool(node.Attributes["xlm"]),
				functionGroupId = XmlHelper.ReadUInt(node.Attributes["functionGroupId"]),
				shortcutKey = XmlHelper.ReadString(node.Attributes["shortcutKey"]),
				publishToServer = XmlHelper.ReadBool(node.Attributes["publishToServer"]),
				workbookParameter = XmlHelper.ReadBool(node.Attributes["workbookParameter"]),
				Value = node.InnerText
			};
		}

		// Token: 0x06001DEF RID: 7663 RVA: 0x000476E4 File Offset: 0x000458E4
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "name", this.name);
			XmlHelper.WriteAttribute(sw, "comment", this.comment);
			XmlHelper.WriteAttribute(sw, "customMenu", this.customMenu);
			XmlHelper.WriteAttribute(sw, "description", this.description);
			XmlHelper.WriteAttribute(sw, "help", this.help);
			XmlHelper.WriteAttribute(sw, "statusBar", this.statusBar);
			if (this.localSheetIdFieldSpecified)
			{
				XmlHelper.WriteAttribute(sw, "localSheetId", this.localSheetId, true);
			}
			if (this.hidden)
			{
				XmlHelper.WriteAttribute(sw, "hidden", this.hidden);
			}
			if (this.function)
			{
				XmlHelper.WriteAttribute(sw, "function", this.function);
			}
			if (this.vbProcedure)
			{
				XmlHelper.WriteAttribute(sw, "vbProcedure", this.vbProcedure);
			}
			if (this.xlm)
			{
				XmlHelper.WriteAttribute(sw, "xlm", this.xlm);
			}
			XmlHelper.WriteAttribute(sw, "functionGroupId", this.functionGroupId);
			XmlHelper.WriteAttribute(sw, "shortcutKey", this.shortcutKey);
			if (this.publishToServerField)
			{
				XmlHelper.WriteAttribute(sw, "publishToServer", this.publishToServer);
			}
			if (this.workbookParameterField)
			{
				XmlHelper.WriteAttribute(sw, "workbookParameter", this.workbookParameter);
			}
			sw.Write(">");
			sw.Write(string.Format("<![CDATA[{0}]]>", this.Value));
			sw.Write(string.Format("</{0}>", nodeName));
		}

		// Token: 0x06001DF0 RID: 7664 RVA: 0x0004786E File Offset: 0x00045A6E
		public CT_DefinedName()
		{
			this.hiddenField = false;
			this.functionField = false;
			this.vbProcedureField = false;
			this.xlmField = false;
			this.publishToServerField = false;
			this.workbookParameterField = false;
		}

		// Token: 0x17000B16 RID: 2838
		// (get) Token: 0x06001DF1 RID: 7665 RVA: 0x000478A0 File Offset: 0x00045AA0
		// (set) Token: 0x06001DF2 RID: 7666 RVA: 0x000478A8 File Offset: 0x00045AA8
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

		// Token: 0x17000B17 RID: 2839
		// (get) Token: 0x06001DF3 RID: 7667 RVA: 0x000478B1 File Offset: 0x00045AB1
		// (set) Token: 0x06001DF4 RID: 7668 RVA: 0x000478B9 File Offset: 0x00045AB9
		[XmlAttribute]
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

		// Token: 0x17000B18 RID: 2840
		// (get) Token: 0x06001DF5 RID: 7669 RVA: 0x000478C2 File Offset: 0x00045AC2
		// (set) Token: 0x06001DF6 RID: 7670 RVA: 0x000478CA File Offset: 0x00045ACA
		[XmlAttribute]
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

		// Token: 0x17000B19 RID: 2841
		// (get) Token: 0x06001DF7 RID: 7671 RVA: 0x000478D3 File Offset: 0x00045AD3
		// (set) Token: 0x06001DF8 RID: 7672 RVA: 0x000478DB File Offset: 0x00045ADB
		[XmlAttribute]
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

		// Token: 0x17000B1A RID: 2842
		// (get) Token: 0x06001DF9 RID: 7673 RVA: 0x000478E4 File Offset: 0x00045AE4
		// (set) Token: 0x06001DFA RID: 7674 RVA: 0x000478EC File Offset: 0x00045AEC
		[XmlAttribute]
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

		// Token: 0x17000B1B RID: 2843
		// (get) Token: 0x06001DFB RID: 7675 RVA: 0x000478F5 File Offset: 0x00045AF5
		// (set) Token: 0x06001DFC RID: 7676 RVA: 0x000478FD File Offset: 0x00045AFD
		[XmlAttribute]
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

		// Token: 0x06001DFD RID: 7677 RVA: 0x00047906 File Offset: 0x00045B06
		public bool IsSetLocalSheetId()
		{
			return this.localSheetIdFieldSpecified;
		}

		// Token: 0x06001DFE RID: 7678 RVA: 0x0004790E File Offset: 0x00045B0E
		public void UnsetLocalSheetId()
		{
			this.localSheetIdFieldSpecified = false;
		}

		// Token: 0x17000B1C RID: 2844
		// (get) Token: 0x06001DFF RID: 7679 RVA: 0x00047917 File Offset: 0x00045B17
		// (set) Token: 0x06001E00 RID: 7680 RVA: 0x0004791F File Offset: 0x00045B1F
		[XmlAttribute]
		public uint localSheetId
		{
			get
			{
				return this.localSheetIdField;
			}
			set
			{
				this.localSheetIdField = value;
				this.localSheetIdFieldSpecified = true;
			}
		}

		// Token: 0x17000B1D RID: 2845
		// (get) Token: 0x06001E01 RID: 7681 RVA: 0x0004792F File Offset: 0x00045B2F
		// (set) Token: 0x06001E02 RID: 7682 RVA: 0x00047937 File Offset: 0x00045B37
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

		// Token: 0x17000B1E RID: 2846
		// (get) Token: 0x06001E03 RID: 7683 RVA: 0x00047940 File Offset: 0x00045B40
		// (set) Token: 0x06001E04 RID: 7684 RVA: 0x00047948 File Offset: 0x00045B48
		[DefaultValue(false)]
		[XmlAttribute]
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

		// Token: 0x17000B1F RID: 2847
		// (get) Token: 0x06001E05 RID: 7685 RVA: 0x00047951 File Offset: 0x00045B51
		// (set) Token: 0x06001E06 RID: 7686 RVA: 0x00047959 File Offset: 0x00045B59
		[XmlAttribute]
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

		// Token: 0x17000B20 RID: 2848
		// (get) Token: 0x06001E07 RID: 7687 RVA: 0x00047962 File Offset: 0x00045B62
		// (set) Token: 0x06001E08 RID: 7688 RVA: 0x0004796A File Offset: 0x00045B6A
		[DefaultValue(false)]
		[XmlAttribute]
		public bool vbProcedure
		{
			get
			{
				return this.vbProcedureField;
			}
			set
			{
				this.vbProcedureField = value;
			}
		}

		// Token: 0x17000B21 RID: 2849
		// (get) Token: 0x06001E09 RID: 7689 RVA: 0x00047973 File Offset: 0x00045B73
		// (set) Token: 0x06001E0A RID: 7690 RVA: 0x0004797B File Offset: 0x00045B7B
		[DefaultValue(false)]
		[XmlAttribute]
		public bool xlm
		{
			get
			{
				return this.xlmField;
			}
			set
			{
				this.xlmField = value;
			}
		}

		// Token: 0x17000B22 RID: 2850
		// (get) Token: 0x06001E0B RID: 7691 RVA: 0x00047984 File Offset: 0x00045B84
		// (set) Token: 0x06001E0C RID: 7692 RVA: 0x0004798C File Offset: 0x00045B8C
		[XmlAttribute]
		public uint functionGroupId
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

		// Token: 0x17000B23 RID: 2851
		// (get) Token: 0x06001E0D RID: 7693 RVA: 0x00047995 File Offset: 0x00045B95
		// (set) Token: 0x06001E0E RID: 7694 RVA: 0x0004799D File Offset: 0x00045B9D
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

		// Token: 0x17000B24 RID: 2852
		// (get) Token: 0x06001E0F RID: 7695 RVA: 0x000479A6 File Offset: 0x00045BA6
		// (set) Token: 0x06001E10 RID: 7696 RVA: 0x000479AE File Offset: 0x00045BAE
		[XmlAttribute]
		public string shortcutKey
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

		// Token: 0x17000B25 RID: 2853
		// (get) Token: 0x06001E11 RID: 7697 RVA: 0x000479B7 File Offset: 0x00045BB7
		// (set) Token: 0x06001E12 RID: 7698 RVA: 0x000479BF File Offset: 0x00045BBF
		[DefaultValue(false)]
		[XmlAttribute]
		public bool publishToServer
		{
			get
			{
				return this.publishToServerField;
			}
			set
			{
				this.publishToServerField = value;
			}
		}

		// Token: 0x17000B26 RID: 2854
		// (get) Token: 0x06001E13 RID: 7699 RVA: 0x000479C8 File Offset: 0x00045BC8
		// (set) Token: 0x06001E14 RID: 7700 RVA: 0x000479D0 File Offset: 0x00045BD0
		[DefaultValue(false)]
		[XmlAttribute]
		public bool workbookParameter
		{
			get
			{
				return this.workbookParameterField;
			}
			set
			{
				this.workbookParameterField = value;
			}
		}

		// Token: 0x17000B27 RID: 2855
		// (get) Token: 0x06001E15 RID: 7701 RVA: 0x000479D9 File Offset: 0x00045BD9
		// (set) Token: 0x06001E16 RID: 7702 RVA: 0x000479E1 File Offset: 0x00045BE1
		[XmlText]
		public string Value
		{
			get
			{
				return this.valueField;
			}
			set
			{
				this.valueField = value;
			}
		}

		// Token: 0x04000F4B RID: 3915
		private string nameField;

		// Token: 0x04000F4C RID: 3916
		private string commentField;

		// Token: 0x04000F4D RID: 3917
		private string customMenuField;

		// Token: 0x04000F4E RID: 3918
		private string descriptionField;

		// Token: 0x04000F4F RID: 3919
		private string helpField;

		// Token: 0x04000F50 RID: 3920
		private string statusBarField;

		// Token: 0x04000F51 RID: 3921
		private uint localSheetIdField;

		// Token: 0x04000F52 RID: 3922
		private bool localSheetIdFieldSpecified;

		// Token: 0x04000F53 RID: 3923
		private bool hiddenField;

		// Token: 0x04000F54 RID: 3924
		private bool functionField;

		// Token: 0x04000F55 RID: 3925
		private bool vbProcedureField;

		// Token: 0x04000F56 RID: 3926
		private bool xlmField;

		// Token: 0x04000F57 RID: 3927
		private uint functionGroupIdField;

		// Token: 0x04000F58 RID: 3928
		private bool functionGroupIdFieldSpecified;

		// Token: 0x04000F59 RID: 3929
		private string shortcutKeyField;

		// Token: 0x04000F5A RID: 3930
		private bool publishToServerField;

		// Token: 0x04000F5B RID: 3931
		private bool workbookParameterField;

		// Token: 0x04000F5C RID: 3932
		private string valueField;
	}
}
