using System;
using System.ComponentModel;
using System.IO;
using System.Xml;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Spreadsheet
{
	// Token: 0x0200059B RID: 1435
	[XmlType(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main")]
	[Serializable]
	public class CT_CalcPr
	{
		// Token: 0x06003887 RID: 14471 RVA: 0x00088E58 File Offset: 0x00087058
		public static CT_CalcPr Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_CalcPr ct_CalcPr = new CT_CalcPr();
			ct_CalcPr.calcId = XmlHelper.ReadUInt(node.Attributes["calcId"]);
			if (node.Attributes["calcMode"] != null)
			{
				ct_CalcPr.calcMode = (ST_CalcMode)Enum.Parse(typeof(ST_CalcMode), node.Attributes["calcMode"].Value);
			}
			ct_CalcPr.fullCalcOnLoad = XmlHelper.ReadBool(node.Attributes["fullCalcOnLoad"]);
			if (node.Attributes["refMode"] != null)
			{
				ct_CalcPr.refMode = (ST_RefMode)Enum.Parse(typeof(ST_RefMode), node.Attributes["refMode"].Value);
			}
			ct_CalcPr.iterate = XmlHelper.ReadBool(node.Attributes["iterate"]);
			ct_CalcPr.iterateCount = XmlHelper.ReadUInt(node.Attributes["iterateCount"]);
			ct_CalcPr.iterateDelta = XmlHelper.ReadDouble(node.Attributes["iterateDelta"]);
			ct_CalcPr.fullPrecision = XmlHelper.ReadBool(node.Attributes["fullPrecision"]);
			ct_CalcPr.calcCompleted = XmlHelper.ReadBool(node.Attributes["calcCompleted"]);
			ct_CalcPr.calcOnSave = XmlHelper.ReadBool(node.Attributes["calcOnSave"]);
			ct_CalcPr.concurrentCalc = XmlHelper.ReadBool(node.Attributes["concurrentCalc"]);
			ct_CalcPr.concurrentManualCount = XmlHelper.ReadUInt(node.Attributes["concurrentManualCount"]);
			ct_CalcPr.forceFullCalc = XmlHelper.ReadBool(node.Attributes["forceFullCalc"]);
			return ct_CalcPr;
		}

		// Token: 0x06003888 RID: 14472 RVA: 0x0008901C File Offset: 0x0008721C
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "calcId", this.calcId);
			if (this.calcMode == ST_CalcMode.auto)
			{
				XmlHelper.WriteAttribute(sw, "calcMode", this.calcMode.ToString());
			}
			XmlHelper.WriteAttribute(sw, "fullCalcOnLoad", this.fullCalcOnLoad);
			XmlHelper.WriteAttribute(sw, "refMode", this.refMode.ToString());
			XmlHelper.WriteAttribute(sw, "iterate", this.iterate);
			XmlHelper.WriteAttribute(sw, "iterateCount", this.iterateCount);
			XmlHelper.WriteAttribute(sw, "iterateDelta", this.iterateDelta);
			XmlHelper.WriteAttribute(sw, "fullPrecision", this.fullPrecision);
			XmlHelper.WriteAttribute(sw, "calcCompleted", this.calcCompleted);
			XmlHelper.WriteAttribute(sw, "calcOnSave", this.calcOnSave);
			XmlHelper.WriteAttribute(sw, "concurrentCalc", this.concurrentCalc);
			XmlHelper.WriteAttribute(sw, "concurrentManualCount", this.concurrentManualCount);
			XmlHelper.WriteAttribute(sw, "forceFullCalc", this.forceFullCalc);
			sw.Write("/>");
		}

		// Token: 0x06003889 RID: 14473 RVA: 0x00089140 File Offset: 0x00087340
		public CT_CalcPr()
		{
			this.calcModeField = ST_CalcMode.auto;
			this.fullCalcOnLoadField = false;
			this.refModeField = ST_RefMode.A1;
			this.iterateField = false;
			this.iterateCountField = 100U;
			this.iterateDeltaField = 0.001;
			this.fullPrecisionField = true;
			this.calcCompletedField = true;
			this.calcOnSaveField = true;
			this.concurrentCalcField = true;
		}

		// Token: 0x170014EA RID: 5354
		// (get) Token: 0x0600388A RID: 14474 RVA: 0x000891A2 File Offset: 0x000873A2
		// (set) Token: 0x0600388B RID: 14475 RVA: 0x000891AA File Offset: 0x000873AA
		[XmlAttribute]
		public uint calcId
		{
			get
			{
				return this.calcIdField;
			}
			set
			{
				this.calcIdField = value;
			}
		}

		// Token: 0x170014EB RID: 5355
		// (get) Token: 0x0600388C RID: 14476 RVA: 0x000891B3 File Offset: 0x000873B3
		// (set) Token: 0x0600388D RID: 14477 RVA: 0x000891BB File Offset: 0x000873BB
		[XmlIgnore]
		public bool calcIdSpecified
		{
			get
			{
				return this.calcIdFieldSpecified;
			}
			set
			{
				this.calcIdFieldSpecified = value;
			}
		}

		// Token: 0x170014EC RID: 5356
		// (get) Token: 0x0600388E RID: 14478 RVA: 0x000891C4 File Offset: 0x000873C4
		// (set) Token: 0x0600388F RID: 14479 RVA: 0x000891CC File Offset: 0x000873CC
		[DefaultValue(ST_CalcMode.auto)]
		[XmlAttribute]
		public ST_CalcMode calcMode
		{
			get
			{
				return this.calcModeField;
			}
			set
			{
				this.calcModeField = value;
			}
		}

		// Token: 0x170014ED RID: 5357
		// (get) Token: 0x06003890 RID: 14480 RVA: 0x000891D5 File Offset: 0x000873D5
		// (set) Token: 0x06003891 RID: 14481 RVA: 0x000891DD File Offset: 0x000873DD
		[DefaultValue(false)]
		[XmlAttribute]
		public bool fullCalcOnLoad
		{
			get
			{
				return this.fullCalcOnLoadField;
			}
			set
			{
				this.fullCalcOnLoadField = value;
			}
		}

		// Token: 0x170014EE RID: 5358
		// (get) Token: 0x06003892 RID: 14482 RVA: 0x000891E6 File Offset: 0x000873E6
		// (set) Token: 0x06003893 RID: 14483 RVA: 0x000891EE File Offset: 0x000873EE
		[DefaultValue(ST_RefMode.A1)]
		[XmlAttribute]
		public ST_RefMode refMode
		{
			get
			{
				return this.refModeField;
			}
			set
			{
				this.refModeField = value;
			}
		}

		// Token: 0x170014EF RID: 5359
		// (get) Token: 0x06003894 RID: 14484 RVA: 0x000891F7 File Offset: 0x000873F7
		// (set) Token: 0x06003895 RID: 14485 RVA: 0x000891FF File Offset: 0x000873FF
		[XmlAttribute]
		[DefaultValue(false)]
		public bool iterate
		{
			get
			{
				return this.iterateField;
			}
			set
			{
				this.iterateField = value;
			}
		}

		// Token: 0x170014F0 RID: 5360
		// (get) Token: 0x06003896 RID: 14486 RVA: 0x00089208 File Offset: 0x00087408
		// (set) Token: 0x06003897 RID: 14487 RVA: 0x00089210 File Offset: 0x00087410
		[DefaultValue(typeof(uint), "100")]
		[XmlAttribute]
		public uint iterateCount
		{
			get
			{
				return this.iterateCountField;
			}
			set
			{
				this.iterateCountField = value;
			}
		}

		// Token: 0x170014F1 RID: 5361
		// (get) Token: 0x06003898 RID: 14488 RVA: 0x00089219 File Offset: 0x00087419
		// (set) Token: 0x06003899 RID: 14489 RVA: 0x00089221 File Offset: 0x00087421
		[XmlAttribute]
		[DefaultValue(0.001)]
		public double iterateDelta
		{
			get
			{
				return this.iterateDeltaField;
			}
			set
			{
				this.iterateDeltaField = value;
			}
		}

		// Token: 0x170014F2 RID: 5362
		// (get) Token: 0x0600389A RID: 14490 RVA: 0x0008922A File Offset: 0x0008742A
		// (set) Token: 0x0600389B RID: 14491 RVA: 0x00089232 File Offset: 0x00087432
		[XmlAttribute]
		[DefaultValue(true)]
		public bool fullPrecision
		{
			get
			{
				return this.fullPrecisionField;
			}
			set
			{
				this.fullPrecisionField = value;
			}
		}

		// Token: 0x170014F3 RID: 5363
		// (get) Token: 0x0600389C RID: 14492 RVA: 0x0008923B File Offset: 0x0008743B
		// (set) Token: 0x0600389D RID: 14493 RVA: 0x00089243 File Offset: 0x00087443
		[DefaultValue(true)]
		[XmlAttribute]
		public bool calcCompleted
		{
			get
			{
				return this.calcCompletedField;
			}
			set
			{
				this.calcCompletedField = value;
			}
		}

		// Token: 0x170014F4 RID: 5364
		// (get) Token: 0x0600389E RID: 14494 RVA: 0x0008924C File Offset: 0x0008744C
		// (set) Token: 0x0600389F RID: 14495 RVA: 0x00089254 File Offset: 0x00087454
		[XmlAttribute]
		[DefaultValue(true)]
		public bool calcOnSave
		{
			get
			{
				return this.calcOnSaveField;
			}
			set
			{
				this.calcOnSaveField = value;
			}
		}

		// Token: 0x170014F5 RID: 5365
		// (get) Token: 0x060038A0 RID: 14496 RVA: 0x0008925D File Offset: 0x0008745D
		// (set) Token: 0x060038A1 RID: 14497 RVA: 0x00089265 File Offset: 0x00087465
		[XmlAttribute]
		[DefaultValue(true)]
		public bool concurrentCalc
		{
			get
			{
				return this.concurrentCalcField;
			}
			set
			{
				this.concurrentCalcField = value;
			}
		}

		// Token: 0x170014F6 RID: 5366
		// (get) Token: 0x060038A2 RID: 14498 RVA: 0x0008926E File Offset: 0x0008746E
		// (set) Token: 0x060038A3 RID: 14499 RVA: 0x00089276 File Offset: 0x00087476
		[XmlAttribute]
		public uint concurrentManualCount
		{
			get
			{
				return this.concurrentManualCountField;
			}
			set
			{
				this.concurrentManualCountField = value;
			}
		}

		// Token: 0x170014F7 RID: 5367
		// (get) Token: 0x060038A4 RID: 14500 RVA: 0x0008927F File Offset: 0x0008747F
		// (set) Token: 0x060038A5 RID: 14501 RVA: 0x00089287 File Offset: 0x00087487
		[XmlIgnore]
		public bool concurrentManualCountSpecified
		{
			get
			{
				return this.concurrentManualCountFieldSpecified;
			}
			set
			{
				this.concurrentManualCountFieldSpecified = value;
			}
		}

		// Token: 0x170014F8 RID: 5368
		// (get) Token: 0x060038A6 RID: 14502 RVA: 0x00089290 File Offset: 0x00087490
		// (set) Token: 0x060038A7 RID: 14503 RVA: 0x00089298 File Offset: 0x00087498
		[XmlAttribute]
		public bool forceFullCalc
		{
			get
			{
				return this.forceFullCalcField;
			}
			set
			{
				this.forceFullCalcField = value;
			}
		}

		// Token: 0x170014F9 RID: 5369
		// (get) Token: 0x060038A8 RID: 14504 RVA: 0x000892A1 File Offset: 0x000874A1
		// (set) Token: 0x060038A9 RID: 14505 RVA: 0x000892A9 File Offset: 0x000874A9
		[XmlIgnore]
		public bool forceFullCalcSpecified
		{
			get
			{
				return this.forceFullCalcFieldSpecified;
			}
			set
			{
				this.forceFullCalcFieldSpecified = value;
			}
		}

		// Token: 0x040023A6 RID: 9126
		private uint calcIdField;

		// Token: 0x040023A7 RID: 9127
		private bool calcIdFieldSpecified;

		// Token: 0x040023A8 RID: 9128
		private ST_CalcMode calcModeField;

		// Token: 0x040023A9 RID: 9129
		private bool fullCalcOnLoadField;

		// Token: 0x040023AA RID: 9130
		private ST_RefMode refModeField;

		// Token: 0x040023AB RID: 9131
		private bool iterateField;

		// Token: 0x040023AC RID: 9132
		private uint iterateCountField;

		// Token: 0x040023AD RID: 9133
		private double iterateDeltaField;

		// Token: 0x040023AE RID: 9134
		private bool fullPrecisionField;

		// Token: 0x040023AF RID: 9135
		private bool calcCompletedField;

		// Token: 0x040023B0 RID: 9136
		private bool calcOnSaveField;

		// Token: 0x040023B1 RID: 9137
		private bool concurrentCalcField;

		// Token: 0x040023B2 RID: 9138
		private uint concurrentManualCountField;

		// Token: 0x040023B3 RID: 9139
		private bool concurrentManualCountFieldSpecified;

		// Token: 0x040023B4 RID: 9140
		private bool forceFullCalcField;

		// Token: 0x040023B5 RID: 9141
		private bool forceFullCalcFieldSpecified;
	}
}
