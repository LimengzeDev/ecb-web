using System;
using System.IO;
using System.Xml;
using System.Xml.Schema;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Wordprocessing
{
	// Token: 0x0200062B RID: 1579
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main", IsNullable = true)]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main")]
	[Serializable]
	public class CT_WritingStyle
	{
		// Token: 0x06004250 RID: 16976 RVA: 0x0009E140 File Offset: 0x0009C340
		public static CT_WritingStyle Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_WritingStyle ct_WritingStyle = new CT_WritingStyle();
			ct_WritingStyle.lang = XmlHelper.ReadString(node.Attributes["w:lang"]);
			ct_WritingStyle.vendorID = XmlHelper.ReadString(node.Attributes["w:vendorID"]);
			ct_WritingStyle.dllVersion = XmlHelper.ReadString(node.Attributes["w:dllVersion"]);
			if (node.Attributes["w:nlCheck"] != null)
			{
				ct_WritingStyle.nlCheck = (ST_OnOff)Enum.Parse(typeof(ST_OnOff), node.Attributes["w:nlCheck"].Value);
			}
			if (node.Attributes["w:checkStyle"] != null)
			{
				ct_WritingStyle.checkStyle = (ST_OnOff)Enum.Parse(typeof(ST_OnOff), node.Attributes["w:checkStyle"].Value);
			}
			ct_WritingStyle.appName = XmlHelper.ReadString(node.Attributes["w:appName"]);
			return ct_WritingStyle;
		}

		// Token: 0x06004251 RID: 16977 RVA: 0x0009E248 File Offset: 0x0009C448
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<w:{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "w:lang", this.lang);
			XmlHelper.WriteAttribute(sw, "w:vendorID", this.vendorID);
			XmlHelper.WriteAttribute(sw, "w:dllVersion", this.dllVersion);
			XmlHelper.WriteAttribute(sw, "w:nlCheck", this.nlCheck.ToString());
			XmlHelper.WriteAttribute(sw, "w:checkStyle", this.checkStyle.ToString());
			XmlHelper.WriteAttribute(sw, "w:appName", this.appName);
			sw.Write(">");
			sw.Write(string.Format("</w:{0}>", nodeName));
		}

		// Token: 0x17001932 RID: 6450
		// (get) Token: 0x06004252 RID: 16978 RVA: 0x0009E2FC File Offset: 0x0009C4FC
		// (set) Token: 0x06004253 RID: 16979 RVA: 0x0009E304 File Offset: 0x0009C504
		[XmlAttribute(Form = XmlSchemaForm.Qualified)]
		public string lang
		{
			get
			{
				return this.langField;
			}
			set
			{
				this.langField = value;
			}
		}

		// Token: 0x17001933 RID: 6451
		// (get) Token: 0x06004254 RID: 16980 RVA: 0x0009E30D File Offset: 0x0009C50D
		// (set) Token: 0x06004255 RID: 16981 RVA: 0x0009E315 File Offset: 0x0009C515
		[XmlAttribute(Form = XmlSchemaForm.Qualified, DataType = "integer")]
		public string vendorID
		{
			get
			{
				return this.vendorIDField;
			}
			set
			{
				this.vendorIDField = value;
			}
		}

		// Token: 0x17001934 RID: 6452
		// (get) Token: 0x06004256 RID: 16982 RVA: 0x0009E31E File Offset: 0x0009C51E
		// (set) Token: 0x06004257 RID: 16983 RVA: 0x0009E326 File Offset: 0x0009C526
		[XmlAttribute(Form = XmlSchemaForm.Qualified, DataType = "integer")]
		public string dllVersion
		{
			get
			{
				return this.dllVersionField;
			}
			set
			{
				this.dllVersionField = value;
			}
		}

		// Token: 0x17001935 RID: 6453
		// (get) Token: 0x06004258 RID: 16984 RVA: 0x0009E32F File Offset: 0x0009C52F
		// (set) Token: 0x06004259 RID: 16985 RVA: 0x0009E337 File Offset: 0x0009C537
		[XmlAttribute(Form = XmlSchemaForm.Qualified)]
		public ST_OnOff nlCheck
		{
			get
			{
				return this.nlCheckField;
			}
			set
			{
				this.nlCheckField = value;
			}
		}

		// Token: 0x17001936 RID: 6454
		// (get) Token: 0x0600425A RID: 16986 RVA: 0x0009E340 File Offset: 0x0009C540
		// (set) Token: 0x0600425B RID: 16987 RVA: 0x0009E348 File Offset: 0x0009C548
		[XmlIgnore]
		public bool nlCheckSpecified
		{
			get
			{
				return this.nlCheckFieldSpecified;
			}
			set
			{
				this.nlCheckFieldSpecified = value;
			}
		}

		// Token: 0x17001937 RID: 6455
		// (get) Token: 0x0600425C RID: 16988 RVA: 0x0009E351 File Offset: 0x0009C551
		// (set) Token: 0x0600425D RID: 16989 RVA: 0x0009E359 File Offset: 0x0009C559
		[XmlAttribute(Form = XmlSchemaForm.Qualified)]
		public ST_OnOff checkStyle
		{
			get
			{
				return this.checkStyleField;
			}
			set
			{
				this.checkStyleField = value;
			}
		}

		// Token: 0x17001938 RID: 6456
		// (get) Token: 0x0600425E RID: 16990 RVA: 0x0009E362 File Offset: 0x0009C562
		// (set) Token: 0x0600425F RID: 16991 RVA: 0x0009E36A File Offset: 0x0009C56A
		[XmlAttribute(Form = XmlSchemaForm.Qualified)]
		public string appName
		{
			get
			{
				return this.appNameField;
			}
			set
			{
				this.appNameField = value;
			}
		}

		// Token: 0x04002A10 RID: 10768
		private string langField;

		// Token: 0x04002A11 RID: 10769
		private string vendorIDField;

		// Token: 0x04002A12 RID: 10770
		private string dllVersionField;

		// Token: 0x04002A13 RID: 10771
		private ST_OnOff nlCheckField;

		// Token: 0x04002A14 RID: 10772
		private bool nlCheckFieldSpecified;

		// Token: 0x04002A15 RID: 10773
		private ST_OnOff checkStyleField;

		// Token: 0x04002A16 RID: 10774
		private string appNameField;
	}
}
