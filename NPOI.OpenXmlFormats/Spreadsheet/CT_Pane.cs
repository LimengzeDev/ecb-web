using System;
using System.ComponentModel;
using System.IO;
using System.Xml;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Spreadsheet
{
	// Token: 0x020004E0 RID: 1248
	[XmlType(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main")]
	[Serializable]
	public class CT_Pane
	{
		// Token: 0x060030D1 RID: 12497 RVA: 0x0007B366 File Offset: 0x00079566
		public CT_Pane()
		{
			this.xSplitField = 0.0;
			this.ySplitField = 0.0;
			this.activePaneField = ST_Pane.topLeft;
			this.stateField = ST_PaneState.split;
		}

		// Token: 0x060030D2 RID: 12498 RVA: 0x0007B39C File Offset: 0x0007959C
		public static CT_Pane Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_Pane ct_Pane = new CT_Pane();
			ct_Pane.xSplit = XmlHelper.ReadDouble(node.Attributes["xSplit"]);
			ct_Pane.ySplit = XmlHelper.ReadDouble(node.Attributes["ySplit"]);
			ct_Pane.topLeftCell = XmlHelper.ReadString(node.Attributes["topLeftCell"]);
			if (node.Attributes["activePane"] != null)
			{
				ct_Pane.activePane = (ST_Pane)Enum.Parse(typeof(ST_Pane), node.Attributes["activePane"].Value);
			}
			if (node.Attributes["state"] != null)
			{
				ct_Pane.state = (ST_PaneState)Enum.Parse(typeof(ST_PaneState), node.Attributes["state"].Value);
			}
			return ct_Pane;
		}

		// Token: 0x060030D3 RID: 12499 RVA: 0x0007B488 File Offset: 0x00079688
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "xSplit", this.xSplit);
			XmlHelper.WriteAttribute(sw, "ySplit", this.ySplit);
			XmlHelper.WriteAttribute(sw, "topLeftCell", this.topLeftCell);
			XmlHelper.WriteAttribute(sw, "activePane", this.activePane.ToString());
			XmlHelper.WriteAttribute(sw, "state", this.state.ToString());
			sw.Write("/>");
		}

		// Token: 0x060030D4 RID: 12500 RVA: 0x0007B51A File Offset: 0x0007971A
		public bool IsSetTopLeftCell()
		{
			return this.topLeftCellField != null;
		}

		// Token: 0x060030D5 RID: 12501 RVA: 0x0007B528 File Offset: 0x00079728
		public void UnsetTopLeftCell()
		{
			this.topLeftCellField = null;
		}

		// Token: 0x060030D6 RID: 12502 RVA: 0x0007B531 File Offset: 0x00079731
		public void UnsetYSplit()
		{
			this.ySplitField = 0.0;
		}

		// Token: 0x060030D7 RID: 12503 RVA: 0x0007B542 File Offset: 0x00079742
		public void UnsetXSplit()
		{
			this.xSplitField = 0.0;
		}

		// Token: 0x060030D8 RID: 12504 RVA: 0x0007B553 File Offset: 0x00079753
		public bool IsSetXSplit()
		{
			return this.xSplitField != 0.0;
		}

		// Token: 0x060030D9 RID: 12505 RVA: 0x0007B569 File Offset: 0x00079769
		public bool IsSetYSplit()
		{
			return this.ySplitField != 0.0;
		}

		// Token: 0x170011C9 RID: 4553
		// (get) Token: 0x060030DA RID: 12506 RVA: 0x0007B57F File Offset: 0x0007977F
		// (set) Token: 0x060030DB RID: 12507 RVA: 0x0007B587 File Offset: 0x00079787
		[XmlAttribute]
		[DefaultValue(0.0)]
		public double xSplit
		{
			get
			{
				return this.xSplitField;
			}
			set
			{
				this.xSplitField = value;
			}
		}

		// Token: 0x170011CA RID: 4554
		// (get) Token: 0x060030DC RID: 12508 RVA: 0x0007B590 File Offset: 0x00079790
		// (set) Token: 0x060030DD RID: 12509 RVA: 0x0007B598 File Offset: 0x00079798
		[XmlAttribute]
		[DefaultValue(0.0)]
		public double ySplit
		{
			get
			{
				return this.ySplitField;
			}
			set
			{
				this.ySplitField = value;
			}
		}

		// Token: 0x170011CB RID: 4555
		// (get) Token: 0x060030DE RID: 12510 RVA: 0x0007B5A1 File Offset: 0x000797A1
		// (set) Token: 0x060030DF RID: 12511 RVA: 0x0007B5A9 File Offset: 0x000797A9
		[XmlAttribute]
		public string topLeftCell
		{
			get
			{
				return this.topLeftCellField;
			}
			set
			{
				this.topLeftCellField = value;
			}
		}

		// Token: 0x170011CC RID: 4556
		// (get) Token: 0x060030E0 RID: 12512 RVA: 0x0007B5B2 File Offset: 0x000797B2
		// (set) Token: 0x060030E1 RID: 12513 RVA: 0x0007B5BA File Offset: 0x000797BA
		[DefaultValue(ST_Pane.topLeft)]
		[XmlAttribute]
		public ST_Pane activePane
		{
			get
			{
				return this.activePaneField;
			}
			set
			{
				this.activePaneField = value;
			}
		}

		// Token: 0x170011CD RID: 4557
		// (get) Token: 0x060030E2 RID: 12514 RVA: 0x0007B5C3 File Offset: 0x000797C3
		// (set) Token: 0x060030E3 RID: 12515 RVA: 0x0007B5CB File Offset: 0x000797CB
		[DefaultValue(ST_PaneState.split)]
		[XmlAttribute]
		public ST_PaneState state
		{
			get
			{
				return this.stateField;
			}
			set
			{
				this.stateField = value;
			}
		}

		// Token: 0x04001F63 RID: 8035
		private double xSplitField;

		// Token: 0x04001F64 RID: 8036
		private double ySplitField;

		// Token: 0x04001F65 RID: 8037
		private string topLeftCellField;

		// Token: 0x04001F66 RID: 8038
		private ST_Pane activePaneField;

		// Token: 0x04001F67 RID: 8039
		private ST_PaneState stateField;
	}
}
