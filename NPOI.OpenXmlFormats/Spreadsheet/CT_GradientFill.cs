using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Xml;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Spreadsheet
{
	// Token: 0x020004AA RID: 1194
	[XmlType(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main")]
	[Serializable]
	public class CT_GradientFill
	{
		// Token: 0x06002E89 RID: 11913 RVA: 0x00078164 File Offset: 0x00076364
		public static CT_GradientFill Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_GradientFill ct_GradientFill = new CT_GradientFill();
			if (node.Attributes["type"] != null)
			{
				ct_GradientFill.type = (ST_GradientType)Enum.Parse(typeof(ST_GradientType), node.Attributes["type"].Value);
			}
			ct_GradientFill.degree = XmlHelper.ReadDouble(node.Attributes["degree"]);
			ct_GradientFill.left = XmlHelper.ReadDouble(node.Attributes["left"]);
			ct_GradientFill.right = XmlHelper.ReadDouble(node.Attributes["right"]);
			ct_GradientFill.top = XmlHelper.ReadDouble(node.Attributes["top"]);
			ct_GradientFill.bottom = XmlHelper.ReadDouble(node.Attributes["bottom"]);
			ct_GradientFill.stop = new List<CT_GradientStop>();
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "stop")
				{
					ct_GradientFill.stop.Add(CT_GradientStop.Parse(xmlNode, namespaceManager));
				}
			}
			return ct_GradientFill;
		}

		// Token: 0x06002E8A RID: 11914 RVA: 0x000782BC File Offset: 0x000764BC
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "type", this.type.ToString());
			XmlHelper.WriteAttribute(sw, "degree", this.degree);
			XmlHelper.WriteAttribute(sw, "left", this.left);
			XmlHelper.WriteAttribute(sw, "right", this.right);
			XmlHelper.WriteAttribute(sw, "top", this.top);
			XmlHelper.WriteAttribute(sw, "bottom", this.bottom);
			sw.Write(">");
			if (this.stop != null)
			{
				foreach (CT_GradientStop ct_GradientStop in this.stop)
				{
					ct_GradientStop.Write(sw, "stop");
				}
			}
			sw.Write(string.Format("</{0}>", nodeName));
		}

		// Token: 0x170010DC RID: 4316
		// (get) Token: 0x06002E8B RID: 11915 RVA: 0x000783BC File Offset: 0x000765BC
		// (set) Token: 0x06002E8C RID: 11916 RVA: 0x000783C4 File Offset: 0x000765C4
		[XmlElement]
		public List<CT_GradientStop> stop
		{
			get
			{
				return this.stopField;
			}
			set
			{
				this.stopField = value;
			}
		}

		// Token: 0x170010DD RID: 4317
		// (get) Token: 0x06002E8D RID: 11917 RVA: 0x000783CD File Offset: 0x000765CD
		// (set) Token: 0x06002E8E RID: 11918 RVA: 0x000783DF File Offset: 0x000765DF
		[XmlAttribute]
		[DefaultValue(ST_GradientType.linear)]
		public ST_GradientType type
		{
			get
			{
				if (this.typeField != ST_GradientType.NONE)
				{
					return this.typeField;
				}
				return ST_GradientType.linear;
			}
			set
			{
				this.typeField = value;
			}
		}

		// Token: 0x170010DE RID: 4318
		// (get) Token: 0x06002E8F RID: 11919 RVA: 0x000783E8 File Offset: 0x000765E8
		// (set) Token: 0x06002E90 RID: 11920 RVA: 0x000783F0 File Offset: 0x000765F0
		[DefaultValue(0.0)]
		[XmlAttribute]
		public double degree
		{
			get
			{
				return this.degreeField;
			}
			set
			{
				this.degreeField = value;
			}
		}

		// Token: 0x170010DF RID: 4319
		// (get) Token: 0x06002E91 RID: 11921 RVA: 0x000783F9 File Offset: 0x000765F9
		// (set) Token: 0x06002E92 RID: 11922 RVA: 0x00078401 File Offset: 0x00076601
		[XmlAttribute]
		[DefaultValue(0.0)]
		public double left
		{
			get
			{
				return this.leftField;
			}
			set
			{
				this.leftField = value;
			}
		}

		// Token: 0x170010E0 RID: 4320
		// (get) Token: 0x06002E93 RID: 11923 RVA: 0x0007840A File Offset: 0x0007660A
		// (set) Token: 0x06002E94 RID: 11924 RVA: 0x00078412 File Offset: 0x00076612
		[DefaultValue(0.0)]
		[XmlAttribute]
		public double right
		{
			get
			{
				return this.rightField;
			}
			set
			{
				this.rightField = value;
			}
		}

		// Token: 0x170010E1 RID: 4321
		// (get) Token: 0x06002E95 RID: 11925 RVA: 0x0007841B File Offset: 0x0007661B
		// (set) Token: 0x06002E96 RID: 11926 RVA: 0x00078423 File Offset: 0x00076623
		[DefaultValue(0.0)]
		[XmlAttribute]
		public double top
		{
			get
			{
				return this.topField;
			}
			set
			{
				this.topField = value;
			}
		}

		// Token: 0x170010E2 RID: 4322
		// (get) Token: 0x06002E97 RID: 11927 RVA: 0x0007842C File Offset: 0x0007662C
		// (set) Token: 0x06002E98 RID: 11928 RVA: 0x00078434 File Offset: 0x00076634
		[DefaultValue(0.0)]
		[XmlAttribute]
		public double bottom
		{
			get
			{
				return this.bottomField;
			}
			set
			{
				this.bottomField = value;
			}
		}

		// Token: 0x04001E16 RID: 7702
		private List<CT_GradientStop> stopField;

		// Token: 0x04001E17 RID: 7703
		private ST_GradientType typeField = ST_GradientType.linear;

		// Token: 0x04001E18 RID: 7704
		private double degreeField;

		// Token: 0x04001E19 RID: 7705
		private double leftField;

		// Token: 0x04001E1A RID: 7706
		private double rightField;

		// Token: 0x04001E1B RID: 7707
		private double topField;

		// Token: 0x04001E1C RID: 7708
		private double bottomField;
	}
}
