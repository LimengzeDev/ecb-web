using System;
using System.Collections.Generic;
using System.IO;
using System.Xml;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Wordprocessing
{
	// Token: 0x02000649 RID: 1609
	[XmlType(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main", IsNullable = true)]
	[Serializable]
	public class CT_Captions
	{
		// Token: 0x060043ED RID: 17389 RVA: 0x000A1D4C File Offset: 0x0009FF4C
		public static CT_Captions Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_Captions ct_Captions = new CT_Captions();
			ct_Captions.caption = new List<CT_Caption>();
			ct_Captions.autoCaptions = new List<CT_AutoCaption>();
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "caption")
				{
					ct_Captions.caption.Add(CT_Caption.Parse(xmlNode, namespaceManager));
				}
				else if (xmlNode.LocalName == "autoCaptions")
				{
					ct_Captions.autoCaptions.Add(CT_AutoCaption.Parse(xmlNode, namespaceManager));
				}
			}
			return ct_Captions;
		}

		// Token: 0x060043EE RID: 17390 RVA: 0x000A1E0C File Offset: 0x000A000C
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<w:{0}", nodeName));
			sw.Write(">");
			if (this.caption != null)
			{
				foreach (CT_Caption ct_Caption in this.caption)
				{
					ct_Caption.Write(sw, "caption");
				}
			}
			if (this.autoCaptions != null)
			{
				foreach (CT_AutoCaption ct_AutoCaption in this.autoCaptions)
				{
					ct_AutoCaption.Write(sw, "autoCaptions");
				}
			}
			sw.Write(string.Format("</w:{0}>", nodeName));
		}

		// Token: 0x170019E2 RID: 6626
		// (get) Token: 0x060043EF RID: 17391 RVA: 0x000A1EE8 File Offset: 0x000A00E8
		// (set) Token: 0x060043F0 RID: 17392 RVA: 0x000A1EF0 File Offset: 0x000A00F0
		[XmlElement("caption", Order = 0)]
		public List<CT_Caption> caption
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

		// Token: 0x170019E3 RID: 6627
		// (get) Token: 0x060043F1 RID: 17393 RVA: 0x000A1EF9 File Offset: 0x000A00F9
		// (set) Token: 0x060043F2 RID: 17394 RVA: 0x000A1F01 File Offset: 0x000A0101
		[XmlArray(Order = 1)]
		[XmlArrayItem("autoCaption", IsNullable = false)]
		public List<CT_AutoCaption> autoCaptions
		{
			get
			{
				return this.autoCaptionsField;
			}
			set
			{
				this.autoCaptionsField = value;
			}
		}

		// Token: 0x04002AFE RID: 11006
		private List<CT_Caption> captionField;

		// Token: 0x04002AFF RID: 11007
		private List<CT_AutoCaption> autoCaptionsField;
	}
}
