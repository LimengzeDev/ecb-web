using System;
using System.IO;
using System.Xml;
using System.Xml.Schema;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Wordprocessing
{
	// Token: 0x02000623 RID: 1571
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main", IsNullable = true)]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main")]
	[Serializable]
	public class CT_WriteProtection
	{
		// Token: 0x0600421D RID: 16925 RVA: 0x0009DADC File Offset: 0x0009BCDC
		public static CT_WriteProtection Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_WriteProtection ct_WriteProtection = new CT_WriteProtection();
			if (node.Attributes["w:recommended"] != null)
			{
				ct_WriteProtection.recommended = (ST_OnOff)Enum.Parse(typeof(ST_OnOff), node.Attributes["w:recommended"].Value);
			}
			if (node.Attributes["w:cryptProviderType"] != null)
			{
				ct_WriteProtection.cryptProviderType = (ST_CryptProv)Enum.Parse(typeof(ST_CryptProv), node.Attributes["w:cryptProviderType"].Value);
			}
			if (node.Attributes["w:cryptAlgorithmClass"] != null)
			{
				ct_WriteProtection.cryptAlgorithmClass = (ST_AlgClass)Enum.Parse(typeof(ST_AlgClass), node.Attributes["w:cryptAlgorithmClass"].Value);
			}
			if (node.Attributes["w:cryptAlgorithmType"] != null)
			{
				ct_WriteProtection.cryptAlgorithmType = (ST_AlgType)Enum.Parse(typeof(ST_AlgType), node.Attributes["w:cryptAlgorithmType"].Value);
			}
			ct_WriteProtection.cryptAlgorithmSid = XmlHelper.ReadString(node.Attributes["w:cryptAlgorithmSid"]);
			ct_WriteProtection.cryptSpinCount = XmlHelper.ReadString(node.Attributes["w:cryptSpinCount"]);
			ct_WriteProtection.cryptProvider = XmlHelper.ReadString(node.Attributes["w:cryptProvider"]);
			ct_WriteProtection.algIdExt = XmlHelper.ReadBytes(node.Attributes["w:algIdExt"]);
			ct_WriteProtection.algIdExtSource = XmlHelper.ReadString(node.Attributes["w:algIdExtSource"]);
			ct_WriteProtection.cryptProviderTypeExt = XmlHelper.ReadBytes(node.Attributes["w:cryptProviderTypeExt"]);
			ct_WriteProtection.cryptProviderTypeExtSource = XmlHelper.ReadString(node.Attributes["w:cryptProviderTypeExtSource"]);
			ct_WriteProtection.hash = XmlHelper.ReadBytes(node.Attributes["w:hash"]);
			ct_WriteProtection.salt = XmlHelper.ReadBytes(node.Attributes["w:salt"]);
			return ct_WriteProtection;
		}

		// Token: 0x0600421E RID: 16926 RVA: 0x0009DCEC File Offset: 0x0009BEEC
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<w:{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "w:recommended", this.recommended.ToString());
			XmlHelper.WriteAttribute(sw, "w:cryptProviderType", this.cryptProviderType.ToString());
			XmlHelper.WriteAttribute(sw, "w:cryptAlgorithmClass", this.cryptAlgorithmClass.ToString());
			XmlHelper.WriteAttribute(sw, "w:cryptAlgorithmType", this.cryptAlgorithmType.ToString());
			XmlHelper.WriteAttribute(sw, "w:cryptAlgorithmSid", this.cryptAlgorithmSid);
			XmlHelper.WriteAttribute(sw, "w:cryptSpinCount", this.cryptSpinCount);
			XmlHelper.WriteAttribute(sw, "w:cryptProvider", this.cryptProvider);
			XmlHelper.WriteAttribute(sw, "w:algIdExt", this.algIdExt);
			XmlHelper.WriteAttribute(sw, "w:algIdExtSource", this.algIdExtSource);
			XmlHelper.WriteAttribute(sw, "w:cryptProviderTypeExt", this.cryptProviderTypeExt);
			XmlHelper.WriteAttribute(sw, "w:cryptProviderTypeExtSource", this.cryptProviderTypeExtSource);
			XmlHelper.WriteAttribute(sw, "w:hash", this.hash);
			XmlHelper.WriteAttribute(sw, "w:salt", this.salt);
			sw.Write(">");
			sw.Write(string.Format("</w:{0}>", nodeName));
		}

		// Token: 0x1700191D RID: 6429
		// (get) Token: 0x0600421F RID: 16927 RVA: 0x0009DE2B File Offset: 0x0009C02B
		// (set) Token: 0x06004220 RID: 16928 RVA: 0x0009DE33 File Offset: 0x0009C033
		[XmlAttribute(Form = XmlSchemaForm.Qualified)]
		public ST_OnOff recommended
		{
			get
			{
				return this.recommendedField;
			}
			set
			{
				this.recommendedField = value;
			}
		}

		// Token: 0x1700191E RID: 6430
		// (get) Token: 0x06004221 RID: 16929 RVA: 0x0009DE3C File Offset: 0x0009C03C
		// (set) Token: 0x06004222 RID: 16930 RVA: 0x0009DE44 File Offset: 0x0009C044
		[XmlIgnore]
		public bool recommendedSpecified
		{
			get
			{
				return this.recommendedFieldSpecified;
			}
			set
			{
				this.recommendedFieldSpecified = value;
			}
		}

		// Token: 0x1700191F RID: 6431
		// (get) Token: 0x06004223 RID: 16931 RVA: 0x0009DE4D File Offset: 0x0009C04D
		// (set) Token: 0x06004224 RID: 16932 RVA: 0x0009DE55 File Offset: 0x0009C055
		[XmlAttribute(Form = XmlSchemaForm.Qualified)]
		public ST_CryptProv cryptProviderType
		{
			get
			{
				return this.cryptProviderTypeField;
			}
			set
			{
				this.cryptProviderTypeField = value;
			}
		}

		// Token: 0x17001920 RID: 6432
		// (get) Token: 0x06004225 RID: 16933 RVA: 0x0009DE5E File Offset: 0x0009C05E
		// (set) Token: 0x06004226 RID: 16934 RVA: 0x0009DE66 File Offset: 0x0009C066
		[XmlIgnore]
		public bool cryptProviderTypeSpecified
		{
			get
			{
				return this.cryptProviderTypeFieldSpecified;
			}
			set
			{
				this.cryptProviderTypeFieldSpecified = value;
			}
		}

		// Token: 0x17001921 RID: 6433
		// (get) Token: 0x06004227 RID: 16935 RVA: 0x0009DE6F File Offset: 0x0009C06F
		// (set) Token: 0x06004228 RID: 16936 RVA: 0x0009DE77 File Offset: 0x0009C077
		[XmlAttribute(Form = XmlSchemaForm.Qualified)]
		public ST_AlgClass cryptAlgorithmClass
		{
			get
			{
				return this.cryptAlgorithmClassField;
			}
			set
			{
				this.cryptAlgorithmClassField = value;
			}
		}

		// Token: 0x17001922 RID: 6434
		// (get) Token: 0x06004229 RID: 16937 RVA: 0x0009DE80 File Offset: 0x0009C080
		// (set) Token: 0x0600422A RID: 16938 RVA: 0x0009DE88 File Offset: 0x0009C088
		[XmlIgnore]
		public bool cryptAlgorithmClassSpecified
		{
			get
			{
				return this.cryptAlgorithmClassFieldSpecified;
			}
			set
			{
				this.cryptAlgorithmClassFieldSpecified = value;
			}
		}

		// Token: 0x17001923 RID: 6435
		// (get) Token: 0x0600422B RID: 16939 RVA: 0x0009DE91 File Offset: 0x0009C091
		// (set) Token: 0x0600422C RID: 16940 RVA: 0x0009DE99 File Offset: 0x0009C099
		[XmlAttribute(Form = XmlSchemaForm.Qualified)]
		public ST_AlgType cryptAlgorithmType
		{
			get
			{
				return this.cryptAlgorithmTypeField;
			}
			set
			{
				this.cryptAlgorithmTypeField = value;
			}
		}

		// Token: 0x17001924 RID: 6436
		// (get) Token: 0x0600422D RID: 16941 RVA: 0x0009DEA2 File Offset: 0x0009C0A2
		// (set) Token: 0x0600422E RID: 16942 RVA: 0x0009DEAA File Offset: 0x0009C0AA
		[XmlIgnore]
		public bool cryptAlgorithmTypeSpecified
		{
			get
			{
				return this.cryptAlgorithmTypeFieldSpecified;
			}
			set
			{
				this.cryptAlgorithmTypeFieldSpecified = value;
			}
		}

		// Token: 0x17001925 RID: 6437
		// (get) Token: 0x0600422F RID: 16943 RVA: 0x0009DEB3 File Offset: 0x0009C0B3
		// (set) Token: 0x06004230 RID: 16944 RVA: 0x0009DEBB File Offset: 0x0009C0BB
		[XmlAttribute(Form = XmlSchemaForm.Qualified, DataType = "integer")]
		public string cryptAlgorithmSid
		{
			get
			{
				return this.cryptAlgorithmSidField;
			}
			set
			{
				this.cryptAlgorithmSidField = value;
			}
		}

		// Token: 0x17001926 RID: 6438
		// (get) Token: 0x06004231 RID: 16945 RVA: 0x0009DEC4 File Offset: 0x0009C0C4
		// (set) Token: 0x06004232 RID: 16946 RVA: 0x0009DECC File Offset: 0x0009C0CC
		[XmlAttribute(Form = XmlSchemaForm.Qualified, DataType = "integer")]
		public string cryptSpinCount
		{
			get
			{
				return this.cryptSpinCountField;
			}
			set
			{
				this.cryptSpinCountField = value;
			}
		}

		// Token: 0x17001927 RID: 6439
		// (get) Token: 0x06004233 RID: 16947 RVA: 0x0009DED5 File Offset: 0x0009C0D5
		// (set) Token: 0x06004234 RID: 16948 RVA: 0x0009DEDD File Offset: 0x0009C0DD
		[XmlAttribute(Form = XmlSchemaForm.Qualified)]
		public string cryptProvider
		{
			get
			{
				return this.cryptProviderField;
			}
			set
			{
				this.cryptProviderField = value;
			}
		}

		// Token: 0x17001928 RID: 6440
		// (get) Token: 0x06004235 RID: 16949 RVA: 0x0009DEE6 File Offset: 0x0009C0E6
		// (set) Token: 0x06004236 RID: 16950 RVA: 0x0009DEEE File Offset: 0x0009C0EE
		[XmlAttribute(Form = XmlSchemaForm.Qualified, DataType = "hexBinary")]
		public byte[] algIdExt
		{
			get
			{
				return this.algIdExtField;
			}
			set
			{
				this.algIdExtField = value;
			}
		}

		// Token: 0x17001929 RID: 6441
		// (get) Token: 0x06004237 RID: 16951 RVA: 0x0009DEF7 File Offset: 0x0009C0F7
		// (set) Token: 0x06004238 RID: 16952 RVA: 0x0009DEFF File Offset: 0x0009C0FF
		[XmlAttribute(Form = XmlSchemaForm.Qualified)]
		public string algIdExtSource
		{
			get
			{
				return this.algIdExtSourceField;
			}
			set
			{
				this.algIdExtSourceField = value;
			}
		}

		// Token: 0x1700192A RID: 6442
		// (get) Token: 0x06004239 RID: 16953 RVA: 0x0009DF08 File Offset: 0x0009C108
		// (set) Token: 0x0600423A RID: 16954 RVA: 0x0009DF10 File Offset: 0x0009C110
		[XmlAttribute(Form = XmlSchemaForm.Qualified, DataType = "hexBinary")]
		public byte[] cryptProviderTypeExt
		{
			get
			{
				return this.cryptProviderTypeExtField;
			}
			set
			{
				this.cryptProviderTypeExtField = value;
			}
		}

		// Token: 0x1700192B RID: 6443
		// (get) Token: 0x0600423B RID: 16955 RVA: 0x0009DF19 File Offset: 0x0009C119
		// (set) Token: 0x0600423C RID: 16956 RVA: 0x0009DF21 File Offset: 0x0009C121
		[XmlAttribute(Form = XmlSchemaForm.Qualified)]
		public string cryptProviderTypeExtSource
		{
			get
			{
				return this.cryptProviderTypeExtSourceField;
			}
			set
			{
				this.cryptProviderTypeExtSourceField = value;
			}
		}

		// Token: 0x1700192C RID: 6444
		// (get) Token: 0x0600423D RID: 16957 RVA: 0x0009DF2A File Offset: 0x0009C12A
		// (set) Token: 0x0600423E RID: 16958 RVA: 0x0009DF32 File Offset: 0x0009C132
		[XmlAttribute(Form = XmlSchemaForm.Qualified, DataType = "base64Binary")]
		public byte[] hash
		{
			get
			{
				return this.hashField;
			}
			set
			{
				this.hashField = value;
			}
		}

		// Token: 0x1700192D RID: 6445
		// (get) Token: 0x0600423F RID: 16959 RVA: 0x0009DF3B File Offset: 0x0009C13B
		// (set) Token: 0x06004240 RID: 16960 RVA: 0x0009DF43 File Offset: 0x0009C143
		[XmlAttribute(Form = XmlSchemaForm.Qualified, DataType = "base64Binary")]
		public byte[] salt
		{
			get
			{
				return this.saltField;
			}
			set
			{
				this.saltField = value;
			}
		}

		// Token: 0x040029E8 RID: 10728
		private ST_OnOff recommendedField;

		// Token: 0x040029E9 RID: 10729
		private bool recommendedFieldSpecified;

		// Token: 0x040029EA RID: 10730
		private ST_CryptProv cryptProviderTypeField;

		// Token: 0x040029EB RID: 10731
		private bool cryptProviderTypeFieldSpecified;

		// Token: 0x040029EC RID: 10732
		private ST_AlgClass cryptAlgorithmClassField;

		// Token: 0x040029ED RID: 10733
		private bool cryptAlgorithmClassFieldSpecified;

		// Token: 0x040029EE RID: 10734
		private ST_AlgType cryptAlgorithmTypeField;

		// Token: 0x040029EF RID: 10735
		private bool cryptAlgorithmTypeFieldSpecified;

		// Token: 0x040029F0 RID: 10736
		private string cryptAlgorithmSidField;

		// Token: 0x040029F1 RID: 10737
		private string cryptSpinCountField;

		// Token: 0x040029F2 RID: 10738
		private string cryptProviderField;

		// Token: 0x040029F3 RID: 10739
		private byte[] algIdExtField;

		// Token: 0x040029F4 RID: 10740
		private string algIdExtSourceField;

		// Token: 0x040029F5 RID: 10741
		private byte[] cryptProviderTypeExtField;

		// Token: 0x040029F6 RID: 10742
		private string cryptProviderTypeExtSourceField;

		// Token: 0x040029F7 RID: 10743
		private byte[] hashField;

		// Token: 0x040029F8 RID: 10744
		private byte[] saltField;
	}
}
