using System;
using System.IO;
using System.Xml;
using System.Xml.Schema;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Wordprocessing
{
	// Token: 0x020002EE RID: 750
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main", IsNullable = true)]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main")]
	[Serializable]
	public class CT_FldChar
	{
		// Token: 0x17000BCA RID: 3018
		// (get) Token: 0x0600202D RID: 8237 RVA: 0x000503B4 File Offset: 0x0004E5B4
		// (set) Token: 0x0600202E RID: 8238 RVA: 0x000503BC File Offset: 0x0004E5BC
		public CT_FFData ffData
		{
			get
			{
				return this.ffDataField;
			}
			set
			{
				this.ffDataField = value;
			}
		}

		// Token: 0x17000BCB RID: 3019
		// (get) Token: 0x0600202F RID: 8239 RVA: 0x000503C5 File Offset: 0x0004E5C5
		// (set) Token: 0x06002030 RID: 8240 RVA: 0x000503CD File Offset: 0x0004E5CD
		public CT_Text fldData
		{
			get
			{
				return this.fldDataField;
			}
			set
			{
				this.fldDataField = value;
			}
		}

		// Token: 0x17000BCC RID: 3020
		// (get) Token: 0x06002031 RID: 8241 RVA: 0x000503D6 File Offset: 0x0004E5D6
		// (set) Token: 0x06002032 RID: 8242 RVA: 0x000503DE File Offset: 0x0004E5DE
		public CT_TrackChangeNumbering numberingChange
		{
			get
			{
				return this.numberingChangeField;
			}
			set
			{
				this.numberingChangeField = value;
			}
		}

		// Token: 0x17000BCD RID: 3021
		// (get) Token: 0x06002033 RID: 8243 RVA: 0x000503E7 File Offset: 0x0004E5E7
		// (set) Token: 0x06002034 RID: 8244 RVA: 0x000503EF File Offset: 0x0004E5EF
		[XmlElement("ffData", typeof(CT_FFData), Order = 0)]
		[XmlElement("fldData", typeof(CT_Text), Order = 0)]
		[XmlElement("numberingChange", typeof(CT_TrackChangeNumbering), Order = 0)]
		public object Item
		{
			get
			{
				return this.itemField;
			}
			set
			{
				this.itemField = value;
			}
		}

		// Token: 0x06002035 RID: 8245 RVA: 0x000503F8 File Offset: 0x0004E5F8
		public static CT_FldChar Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_FldChar ct_FldChar = new CT_FldChar();
			if (node.Attributes["w:fldCharType"] != null)
			{
				ct_FldChar.fldCharType = (ST_FldCharType)Enum.Parse(typeof(ST_FldCharType), node.Attributes["w:fldCharType"].Value);
			}
			if (node.Attributes["w:fldLock"] != null)
			{
				ct_FldChar.fldLock = (ST_OnOff)Enum.Parse(typeof(ST_OnOff), node.Attributes["w:fldLock"].Value);
			}
			if (node.Attributes["w:dirty"] != null)
			{
				ct_FldChar.dirty = (ST_OnOff)Enum.Parse(typeof(ST_OnOff), node.Attributes["w:dirty"].Value);
			}
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "ffData")
				{
					ct_FldChar.ffDataField = CT_FFData.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "fldData")
				{
					ct_FldChar.fldDataField = CT_Text.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "numberingChange")
				{
					ct_FldChar.numberingChangeField = CT_TrackChangeNumbering.Parse(xmlNode, namespaceManager);
				}
			}
			return ct_FldChar;
		}

		// Token: 0x06002036 RID: 8246 RVA: 0x0005057C File Offset: 0x0004E77C
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<w:{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "w:fldCharType", this.fldCharType.ToString());
			XmlHelper.WriteAttribute(sw, "w:fldLock", this.fldLock.ToString());
			XmlHelper.WriteAttribute(sw, "w:dirty", this.dirty.ToString());
			sw.Write(">");
			if (this.ffDataField != null)
			{
				this.ffDataField.Write(sw, "ffData");
			}
			if (this.fldDataField != null)
			{
				this.fldDataField.Write(sw, "fldData");
			}
			if (this.numberingChangeField != null)
			{
				this.numberingChangeField.Write(sw, "numberingChange");
			}
			sw.Write(string.Format("</w:{0}>", nodeName));
		}

		// Token: 0x17000BCE RID: 3022
		// (get) Token: 0x06002037 RID: 8247 RVA: 0x00050652 File Offset: 0x0004E852
		// (set) Token: 0x06002038 RID: 8248 RVA: 0x0005065A File Offset: 0x0004E85A
		[XmlAttribute(Form = XmlSchemaForm.Qualified)]
		public ST_FldCharType fldCharType
		{
			get
			{
				return this.fldCharTypeField;
			}
			set
			{
				this.fldCharTypeField = value;
			}
		}

		// Token: 0x17000BCF RID: 3023
		// (get) Token: 0x06002039 RID: 8249 RVA: 0x00050663 File Offset: 0x0004E863
		// (set) Token: 0x0600203A RID: 8250 RVA: 0x0005066B File Offset: 0x0004E86B
		[XmlAttribute(Form = XmlSchemaForm.Qualified)]
		public ST_OnOff fldLock
		{
			get
			{
				return this.fldLockField;
			}
			set
			{
				this.fldLockField = value;
			}
		}

		// Token: 0x17000BD0 RID: 3024
		// (get) Token: 0x0600203B RID: 8251 RVA: 0x00050674 File Offset: 0x0004E874
		// (set) Token: 0x0600203C RID: 8252 RVA: 0x0005067C File Offset: 0x0004E87C
		[XmlIgnore]
		public bool fldLockSpecified
		{
			get
			{
				return this.fldLockFieldSpecified;
			}
			set
			{
				this.fldLockFieldSpecified = value;
			}
		}

		// Token: 0x17000BD1 RID: 3025
		// (get) Token: 0x0600203D RID: 8253 RVA: 0x00050685 File Offset: 0x0004E885
		// (set) Token: 0x0600203E RID: 8254 RVA: 0x0005068D File Offset: 0x0004E88D
		[XmlAttribute(Form = XmlSchemaForm.Qualified)]
		public ST_OnOff dirty
		{
			get
			{
				return this.dirtyField;
			}
			set
			{
				this.dirtyField = value;
			}
		}

		// Token: 0x17000BD2 RID: 3026
		// (get) Token: 0x0600203F RID: 8255 RVA: 0x00050696 File Offset: 0x0004E896
		// (set) Token: 0x06002040 RID: 8256 RVA: 0x0005069E File Offset: 0x0004E89E
		[XmlIgnore]
		public bool dirtySpecified
		{
			get
			{
				return this.dirtyFieldSpecified;
			}
			set
			{
				this.dirtyFieldSpecified = value;
			}
		}

		// Token: 0x04001181 RID: 4481
		private object itemField;

		// Token: 0x04001182 RID: 4482
		private ST_FldCharType fldCharTypeField;

		// Token: 0x04001183 RID: 4483
		private ST_OnOff fldLockField;

		// Token: 0x04001184 RID: 4484
		private bool fldLockFieldSpecified;

		// Token: 0x04001185 RID: 4485
		private ST_OnOff dirtyField;

		// Token: 0x04001186 RID: 4486
		private bool dirtyFieldSpecified;

		// Token: 0x04001187 RID: 4487
		private CT_FFData ffDataField;

		// Token: 0x04001188 RID: 4488
		private CT_Text fldDataField;

		// Token: 0x04001189 RID: 4489
		private CT_TrackChangeNumbering numberingChangeField;
	}
}
