using System;
using System.ComponentModel;
using System.IO;
using System.Xml;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Spreadsheet
{
	// Token: 0x02000298 RID: 664
	[XmlType(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main")]
	[Serializable]
	public class CT_WebPublishing
	{
		// Token: 0x06001E41 RID: 7745 RVA: 0x00048144 File Offset: 0x00046344
		public static CT_WebPublishing Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_WebPublishing ct_WebPublishing = new CT_WebPublishing();
			ct_WebPublishing.css = XmlHelper.ReadBool(node.Attributes["css"]);
			ct_WebPublishing.thicket = XmlHelper.ReadBool(node.Attributes["thicket"]);
			ct_WebPublishing.longFileNames = XmlHelper.ReadBool(node.Attributes["longFileNames"]);
			ct_WebPublishing.vml = XmlHelper.ReadBool(node.Attributes["vml"]);
			ct_WebPublishing.allowPng = XmlHelper.ReadBool(node.Attributes["allowPng"]);
			if (node.Attributes["targetScreenSize"] != null)
			{
				ct_WebPublishing.targetScreenSize = (ST_TargetScreenSize)Enum.Parse(typeof(ST_TargetScreenSize), node.Attributes["targetScreenSize"].Value);
			}
			ct_WebPublishing.dpi = XmlHelper.ReadUInt(node.Attributes["dpi"]);
			ct_WebPublishing.codePage = XmlHelper.ReadUInt(node.Attributes["codePage"]);
			return ct_WebPublishing;
		}

		// Token: 0x06001E42 RID: 7746 RVA: 0x0004825C File Offset: 0x0004645C
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "css", this.css);
			XmlHelper.WriteAttribute(sw, "thicket", this.thicket);
			XmlHelper.WriteAttribute(sw, "longFileNames", this.longFileNames);
			XmlHelper.WriteAttribute(sw, "vml", this.vml);
			XmlHelper.WriteAttribute(sw, "allowPng", this.allowPng);
			XmlHelper.WriteAttribute(sw, "targetScreenSize", this.targetScreenSize.ToString());
			XmlHelper.WriteAttribute(sw, "dpi", this.dpi);
			XmlHelper.WriteAttribute(sw, "codePage", this.codePage);
			sw.Write(">");
			sw.Write(string.Format("</{0}>", nodeName));
		}

		// Token: 0x06001E43 RID: 7747 RVA: 0x00048328 File Offset: 0x00046528
		public CT_WebPublishing()
		{
			this.cssField = true;
			this.thicketField = true;
			this.longFileNamesField = true;
			this.vmlField = false;
			this.allowPngField = false;
			this.targetScreenSizeField = ST_TargetScreenSize.Item800x600;
			this.dpiField = 96U;
		}

		// Token: 0x17000B32 RID: 2866
		// (get) Token: 0x06001E44 RID: 7748 RVA: 0x00048362 File Offset: 0x00046562
		// (set) Token: 0x06001E45 RID: 7749 RVA: 0x0004836A File Offset: 0x0004656A
		[DefaultValue(true)]
		public bool css
		{
			get
			{
				return this.cssField;
			}
			set
			{
				this.cssField = value;
			}
		}

		// Token: 0x17000B33 RID: 2867
		// (get) Token: 0x06001E46 RID: 7750 RVA: 0x00048373 File Offset: 0x00046573
		// (set) Token: 0x06001E47 RID: 7751 RVA: 0x0004837B File Offset: 0x0004657B
		[DefaultValue(true)]
		public bool thicket
		{
			get
			{
				return this.thicketField;
			}
			set
			{
				this.thicketField = value;
			}
		}

		// Token: 0x17000B34 RID: 2868
		// (get) Token: 0x06001E48 RID: 7752 RVA: 0x00048384 File Offset: 0x00046584
		// (set) Token: 0x06001E49 RID: 7753 RVA: 0x0004838C File Offset: 0x0004658C
		[DefaultValue(true)]
		public bool longFileNames
		{
			get
			{
				return this.longFileNamesField;
			}
			set
			{
				this.longFileNamesField = value;
			}
		}

		// Token: 0x17000B35 RID: 2869
		// (get) Token: 0x06001E4A RID: 7754 RVA: 0x00048395 File Offset: 0x00046595
		// (set) Token: 0x06001E4B RID: 7755 RVA: 0x0004839D File Offset: 0x0004659D
		[DefaultValue(false)]
		public bool vml
		{
			get
			{
				return this.vmlField;
			}
			set
			{
				this.vmlField = value;
			}
		}

		// Token: 0x17000B36 RID: 2870
		// (get) Token: 0x06001E4C RID: 7756 RVA: 0x000483A6 File Offset: 0x000465A6
		// (set) Token: 0x06001E4D RID: 7757 RVA: 0x000483AE File Offset: 0x000465AE
		[DefaultValue(false)]
		public bool allowPng
		{
			get
			{
				return this.allowPngField;
			}
			set
			{
				this.allowPngField = value;
			}
		}

		// Token: 0x17000B37 RID: 2871
		// (get) Token: 0x06001E4E RID: 7758 RVA: 0x000483B7 File Offset: 0x000465B7
		// (set) Token: 0x06001E4F RID: 7759 RVA: 0x000483BF File Offset: 0x000465BF
		[DefaultValue(ST_TargetScreenSize.Item800x600)]
		public ST_TargetScreenSize targetScreenSize
		{
			get
			{
				return this.targetScreenSizeField;
			}
			set
			{
				this.targetScreenSizeField = value;
			}
		}

		// Token: 0x17000B38 RID: 2872
		// (get) Token: 0x06001E50 RID: 7760 RVA: 0x000483C8 File Offset: 0x000465C8
		// (set) Token: 0x06001E51 RID: 7761 RVA: 0x000483D0 File Offset: 0x000465D0
		[DefaultValue(typeof(uint), "96")]
		public uint dpi
		{
			get
			{
				return this.dpiField;
			}
			set
			{
				this.dpiField = value;
			}
		}

		// Token: 0x17000B39 RID: 2873
		// (get) Token: 0x06001E52 RID: 7762 RVA: 0x000483D9 File Offset: 0x000465D9
		// (set) Token: 0x06001E53 RID: 7763 RVA: 0x000483E1 File Offset: 0x000465E1
		public uint codePage
		{
			get
			{
				return this.codePageField;
			}
			set
			{
				this.codePageField = value;
			}
		}

		// Token: 0x17000B3A RID: 2874
		// (get) Token: 0x06001E54 RID: 7764 RVA: 0x000483EA File Offset: 0x000465EA
		// (set) Token: 0x06001E55 RID: 7765 RVA: 0x000483F2 File Offset: 0x000465F2
		[XmlIgnore]
		public bool codePageSpecified
		{
			get
			{
				return this.codePageFieldSpecified;
			}
			set
			{
				this.codePageFieldSpecified = value;
			}
		}

		// Token: 0x04000F73 RID: 3955
		private bool cssField;

		// Token: 0x04000F74 RID: 3956
		private bool thicketField;

		// Token: 0x04000F75 RID: 3957
		private bool longFileNamesField;

		// Token: 0x04000F76 RID: 3958
		private bool vmlField;

		// Token: 0x04000F77 RID: 3959
		private bool allowPngField;

		// Token: 0x04000F78 RID: 3960
		private ST_TargetScreenSize targetScreenSizeField;

		// Token: 0x04000F79 RID: 3961
		private uint dpiField;

		// Token: 0x04000F7A RID: 3962
		private uint codePageField;

		// Token: 0x04000F7B RID: 3963
		private bool codePageFieldSpecified;
	}
}
