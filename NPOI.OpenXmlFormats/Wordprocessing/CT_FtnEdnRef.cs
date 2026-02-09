using System;
using System.IO;
using System.Xml;
using System.Xml.Schema;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Wordprocessing
{
	// Token: 0x02000386 RID: 902
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main", IsNullable = true)]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main")]
	[Serializable]
	public class CT_FtnEdnRef
	{
		// Token: 0x17000D20 RID: 3360
		// (get) Token: 0x06002443 RID: 9283 RVA: 0x0005FFDD File Offset: 0x0005E1DD
		// (set) Token: 0x06002444 RID: 9284 RVA: 0x0005FFE5 File Offset: 0x0005E1E5
		public XmlNode DomNode { get; set; }

		// Token: 0x06002445 RID: 9285 RVA: 0x0005FFF0 File Offset: 0x0005E1F0
		public static CT_FtnEdnRef Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_FtnEdnRef ct_FtnEdnRef = new CT_FtnEdnRef();
			if (node.Attributes["w:customMarkFollows"] != null)
			{
				ct_FtnEdnRef.customMarkFollows = (ST_OnOff)Enum.Parse(typeof(ST_OnOff), node.Attributes["w:customMarkFollows"].Value);
			}
			ct_FtnEdnRef.id = XmlHelper.ReadString(node.Attributes["w:id"]);
			ct_FtnEdnRef.DomNode = node;
			return ct_FtnEdnRef;
		}

		// Token: 0x06002446 RID: 9286 RVA: 0x0006006C File Offset: 0x0005E26C
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<w:{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "w:customMarkFollows", this.customMarkFollows.ToString());
			XmlHelper.WriteAttribute(sw, "w:id", this.id);
			sw.Write(">");
			sw.Write(string.Format("</w:{0}>", nodeName));
		}

		// Token: 0x17000D21 RID: 3361
		// (get) Token: 0x06002447 RID: 9287 RVA: 0x000600D2 File Offset: 0x0005E2D2
		// (set) Token: 0x06002448 RID: 9288 RVA: 0x000600DA File Offset: 0x0005E2DA
		[XmlAttribute(Form = XmlSchemaForm.Qualified)]
		public ST_OnOff customMarkFollows
		{
			get
			{
				return this.customMarkFollowsField;
			}
			set
			{
				this.customMarkFollowsField = value;
			}
		}

		// Token: 0x17000D22 RID: 3362
		// (get) Token: 0x06002449 RID: 9289 RVA: 0x000600E3 File Offset: 0x0005E2E3
		// (set) Token: 0x0600244A RID: 9290 RVA: 0x000600EB File Offset: 0x0005E2EB
		[XmlIgnore]
		public bool customMarkFollowsSpecified
		{
			get
			{
				return this.customMarkFollowsFieldSpecified;
			}
			set
			{
				this.customMarkFollowsFieldSpecified = value;
			}
		}

		// Token: 0x17000D23 RID: 3363
		// (get) Token: 0x0600244B RID: 9291 RVA: 0x000600F4 File Offset: 0x0005E2F4
		// (set) Token: 0x0600244C RID: 9292 RVA: 0x000600FC File Offset: 0x0005E2FC
		[XmlAttribute(Form = XmlSchemaForm.Qualified, Namespace = "http://schemas.openxmlformats.org/officeDocument/2006/relationships")]
		public string id
		{
			get
			{
				return this.idField;
			}
			set
			{
				this.idField = value;
			}
		}

		// Token: 0x0400151E RID: 5406
		private ST_OnOff customMarkFollowsField;

		// Token: 0x0400151F RID: 5407
		private bool customMarkFollowsFieldSpecified;

		// Token: 0x04001520 RID: 5408
		private string idField;
	}
}
