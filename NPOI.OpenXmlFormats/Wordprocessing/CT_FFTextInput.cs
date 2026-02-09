using System;
using System.IO;
using System.Xml;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Wordprocessing
{
	// Token: 0x020002F5 RID: 757
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main", IsNullable = true)]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main")]
	[Serializable]
	public class CT_FFTextInput
	{
		// Token: 0x06002077 RID: 8311 RVA: 0x000514C9 File Offset: 0x0004F6C9
		public CT_FFTextInput()
		{
			this.formatField = new CT_String();
			this.maxLengthField = new CT_DecimalNumber();
			this.defaultField = new CT_String();
			this.typeField = new CT_FFTextType();
		}

		// Token: 0x17000BE1 RID: 3041
		// (get) Token: 0x06002078 RID: 8312 RVA: 0x000514FD File Offset: 0x0004F6FD
		// (set) Token: 0x06002079 RID: 8313 RVA: 0x00051505 File Offset: 0x0004F705
		[XmlElement(Order = 0)]
		public CT_FFTextType type
		{
			get
			{
				return this.typeField;
			}
			set
			{
				this.typeField = value;
			}
		}

		// Token: 0x17000BE2 RID: 3042
		// (get) Token: 0x0600207A RID: 8314 RVA: 0x0005150E File Offset: 0x0004F70E
		// (set) Token: 0x0600207B RID: 8315 RVA: 0x00051516 File Offset: 0x0004F716
		[XmlElement(Order = 1)]
		public CT_String @default
		{
			get
			{
				return this.defaultField;
			}
			set
			{
				this.defaultField = value;
			}
		}

		// Token: 0x17000BE3 RID: 3043
		// (get) Token: 0x0600207C RID: 8316 RVA: 0x0005151F File Offset: 0x0004F71F
		// (set) Token: 0x0600207D RID: 8317 RVA: 0x00051527 File Offset: 0x0004F727
		[XmlElement(Order = 2)]
		public CT_DecimalNumber maxLength
		{
			get
			{
				return this.maxLengthField;
			}
			set
			{
				this.maxLengthField = value;
			}
		}

		// Token: 0x17000BE4 RID: 3044
		// (get) Token: 0x0600207E RID: 8318 RVA: 0x00051530 File Offset: 0x0004F730
		// (set) Token: 0x0600207F RID: 8319 RVA: 0x00051538 File Offset: 0x0004F738
		[XmlElement(Order = 3)]
		public CT_String format
		{
			get
			{
				return this.formatField;
			}
			set
			{
				this.formatField = value;
			}
		}

		// Token: 0x06002080 RID: 8320 RVA: 0x00051544 File Offset: 0x0004F744
		public static CT_FFTextInput Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_FFTextInput ct_FFTextInput = new CT_FFTextInput();
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "type")
				{
					ct_FFTextInput.typeField = CT_FFTextType.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "default")
				{
					ct_FFTextInput.defaultField = CT_String.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "format")
				{
					ct_FFTextInput.formatField = CT_String.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "maxLength")
				{
					ct_FFTextInput.maxLengthField = CT_DecimalNumber.Parse(xmlNode, namespaceManager);
				}
			}
			return ct_FFTextInput;
		}

		// Token: 0x06002081 RID: 8321 RVA: 0x0005162C File Offset: 0x0004F82C
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<w:{0}", nodeName));
			if (this.typeField == null)
			{
				this.typeField.Write(sw, "w:type");
			}
			if (this.defaultField != null)
			{
				this.defaultField.Write(sw, "w:default");
			}
			if (this.formatField != null)
			{
				this.formatField.Write(sw, "w:format");
			}
			if (this.maxLengthField != null)
			{
				this.maxLengthField.Write(sw, "w:maxLength");
			}
			sw.Write(string.Format("</{0}>", nodeName));
		}

		// Token: 0x0400119B RID: 4507
		private CT_FFTextType typeField;

		// Token: 0x0400119C RID: 4508
		private CT_String defaultField;

		// Token: 0x0400119D RID: 4509
		private CT_DecimalNumber maxLengthField;

		// Token: 0x0400119E RID: 4510
		private CT_String formatField;
	}
}
