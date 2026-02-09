using System;
using System.IO;
using System.Xml;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Spreadsheet
{
	// Token: 0x02000211 RID: 529
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main", IsNullable = true)]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main")]
	public class CT_PCDKPI
	{
		// Token: 0x060014C2 RID: 5314 RVA: 0x00031888 File Offset: 0x0002FA88
		public static CT_PCDKPI Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			return new CT_PCDKPI
			{
				uniqueName = XmlHelper.ReadString(node.Attributes["uniqueName"]),
				caption = XmlHelper.ReadString(node.Attributes["caption"]),
				displayFolder = XmlHelper.ReadString(node.Attributes["displayFolder"]),
				measureGroup = XmlHelper.ReadString(node.Attributes["measureGroup"]),
				parent = XmlHelper.ReadString(node.Attributes["parent"]),
				value = XmlHelper.ReadString(node.Attributes["value"]),
				goal = XmlHelper.ReadString(node.Attributes["goal"]),
				status = XmlHelper.ReadString(node.Attributes["status"]),
				trend = XmlHelper.ReadString(node.Attributes["trend"]),
				weight = XmlHelper.ReadString(node.Attributes["weight"]),
				time = XmlHelper.ReadString(node.Attributes["time"])
			};
		}

		// Token: 0x060014C3 RID: 5315 RVA: 0x000319CC File Offset: 0x0002FBCC
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "uniqueName", this.uniqueName);
			XmlHelper.WriteAttribute(sw, "caption", this.caption);
			XmlHelper.WriteAttribute(sw, "displayFolder", this.displayFolder);
			XmlHelper.WriteAttribute(sw, "measureGroup", this.measureGroup);
			XmlHelper.WriteAttribute(sw, "parent", this.parent);
			XmlHelper.WriteAttribute(sw, "value", this.value);
			XmlHelper.WriteAttribute(sw, "goal", this.goal);
			XmlHelper.WriteAttribute(sw, "status", this.status);
			XmlHelper.WriteAttribute(sw, "trend", this.trend);
			XmlHelper.WriteAttribute(sw, "weight", this.weight);
			XmlHelper.WriteAttribute(sw, "time", this.time);
			sw.Write(">");
			sw.Write(string.Format("</{0}>", nodeName));
		}

		// Token: 0x170007DA RID: 2010
		// (get) Token: 0x060014C4 RID: 5316 RVA: 0x00031AC1 File Offset: 0x0002FCC1
		// (set) Token: 0x060014C5 RID: 5317 RVA: 0x00031AC9 File Offset: 0x0002FCC9
		[XmlAttribute]
		public string uniqueName
		{
			get
			{
				return this.uniqueNameField;
			}
			set
			{
				this.uniqueNameField = value;
			}
		}

		// Token: 0x170007DB RID: 2011
		// (get) Token: 0x060014C6 RID: 5318 RVA: 0x00031AD2 File Offset: 0x0002FCD2
		// (set) Token: 0x060014C7 RID: 5319 RVA: 0x00031ADA File Offset: 0x0002FCDA
		[XmlAttribute]
		public string caption
		{
			get
			{
				return this.captionField;
			}
			set
			{
				this.captionField = value;
			}
		}

		// Token: 0x170007DC RID: 2012
		// (get) Token: 0x060014C8 RID: 5320 RVA: 0x00031AE3 File Offset: 0x0002FCE3
		// (set) Token: 0x060014C9 RID: 5321 RVA: 0x00031AEB File Offset: 0x0002FCEB
		[XmlAttribute]
		public string displayFolder
		{
			get
			{
				return this.displayFolderField;
			}
			set
			{
				this.displayFolderField = value;
			}
		}

		// Token: 0x170007DD RID: 2013
		// (get) Token: 0x060014CA RID: 5322 RVA: 0x00031AF4 File Offset: 0x0002FCF4
		// (set) Token: 0x060014CB RID: 5323 RVA: 0x00031AFC File Offset: 0x0002FCFC
		[XmlAttribute]
		public string measureGroup
		{
			get
			{
				return this.measureGroupField;
			}
			set
			{
				this.measureGroupField = value;
			}
		}

		// Token: 0x170007DE RID: 2014
		// (get) Token: 0x060014CC RID: 5324 RVA: 0x00031B05 File Offset: 0x0002FD05
		// (set) Token: 0x060014CD RID: 5325 RVA: 0x00031B0D File Offset: 0x0002FD0D
		[XmlAttribute]
		public string parent
		{
			get
			{
				return this.parentField;
			}
			set
			{
				this.parentField = value;
			}
		}

		// Token: 0x170007DF RID: 2015
		// (get) Token: 0x060014CE RID: 5326 RVA: 0x00031B16 File Offset: 0x0002FD16
		// (set) Token: 0x060014CF RID: 5327 RVA: 0x00031B1E File Offset: 0x0002FD1E
		[XmlAttribute]
		public string value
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

		// Token: 0x170007E0 RID: 2016
		// (get) Token: 0x060014D0 RID: 5328 RVA: 0x00031B27 File Offset: 0x0002FD27
		// (set) Token: 0x060014D1 RID: 5329 RVA: 0x00031B2F File Offset: 0x0002FD2F
		[XmlAttribute]
		public string goal
		{
			get
			{
				return this.goalField;
			}
			set
			{
				this.goalField = value;
			}
		}

		// Token: 0x170007E1 RID: 2017
		// (get) Token: 0x060014D2 RID: 5330 RVA: 0x00031B38 File Offset: 0x0002FD38
		// (set) Token: 0x060014D3 RID: 5331 RVA: 0x00031B40 File Offset: 0x0002FD40
		[XmlAttribute]
		public string status
		{
			get
			{
				return this.statusField;
			}
			set
			{
				this.statusField = value;
			}
		}

		// Token: 0x170007E2 RID: 2018
		// (get) Token: 0x060014D4 RID: 5332 RVA: 0x00031B49 File Offset: 0x0002FD49
		// (set) Token: 0x060014D5 RID: 5333 RVA: 0x00031B51 File Offset: 0x0002FD51
		[XmlAttribute]
		public string trend
		{
			get
			{
				return this.trendField;
			}
			set
			{
				this.trendField = value;
			}
		}

		// Token: 0x170007E3 RID: 2019
		// (get) Token: 0x060014D6 RID: 5334 RVA: 0x00031B5A File Offset: 0x0002FD5A
		// (set) Token: 0x060014D7 RID: 5335 RVA: 0x00031B62 File Offset: 0x0002FD62
		[XmlAttribute]
		public string weight
		{
			get
			{
				return this.weightField;
			}
			set
			{
				this.weightField = value;
			}
		}

		// Token: 0x170007E4 RID: 2020
		// (get) Token: 0x060014D8 RID: 5336 RVA: 0x00031B6B File Offset: 0x0002FD6B
		// (set) Token: 0x060014D9 RID: 5337 RVA: 0x00031B73 File Offset: 0x0002FD73
		[XmlAttribute]
		public string time
		{
			get
			{
				return this.timeField;
			}
			set
			{
				this.timeField = value;
			}
		}

		// Token: 0x04000B57 RID: 2903
		private string uniqueNameField;

		// Token: 0x04000B58 RID: 2904
		private string captionField;

		// Token: 0x04000B59 RID: 2905
		private string displayFolderField;

		// Token: 0x04000B5A RID: 2906
		private string measureGroupField;

		// Token: 0x04000B5B RID: 2907
		private string parentField;

		// Token: 0x04000B5C RID: 2908
		private string valueField;

		// Token: 0x04000B5D RID: 2909
		private string goalField;

		// Token: 0x04000B5E RID: 2910
		private string statusField;

		// Token: 0x04000B5F RID: 2911
		private string trendField;

		// Token: 0x04000B60 RID: 2912
		private string weightField;

		// Token: 0x04000B61 RID: 2913
		private string timeField;
	}
}
