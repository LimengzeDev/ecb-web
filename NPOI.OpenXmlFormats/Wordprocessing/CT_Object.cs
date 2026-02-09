using System;
using System.IO;
using System.Xml;
using System.Xml.Schema;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Wordprocessing
{
	// Token: 0x0200038A RID: 906
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main", IsNullable = true)]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main")]
	[Serializable]
	public class CT_Object : CT_PictureBase
	{
		// Token: 0x17000D2D RID: 3373
		// (get) Token: 0x0600246C RID: 9324 RVA: 0x00060588 File Offset: 0x0005E788
		// (set) Token: 0x0600246D RID: 9325 RVA: 0x00060590 File Offset: 0x0005E790
		[XmlElement(Order = 0)]
		public CT_Control control
		{
			get
			{
				return this.controlField;
			}
			set
			{
				this.controlField = value;
			}
		}

		// Token: 0x17000D2E RID: 3374
		// (get) Token: 0x0600246E RID: 9326 RVA: 0x00060599 File Offset: 0x0005E799
		// (set) Token: 0x0600246F RID: 9327 RVA: 0x000605A1 File Offset: 0x0005E7A1
		[XmlAttribute(Form = XmlSchemaForm.Qualified)]
		public ulong dxaOrig
		{
			get
			{
				return this.dxaOrigField;
			}
			set
			{
				this.dxaOrigField = value;
			}
		}

		// Token: 0x17000D2F RID: 3375
		// (get) Token: 0x06002470 RID: 9328 RVA: 0x000605AA File Offset: 0x0005E7AA
		// (set) Token: 0x06002471 RID: 9329 RVA: 0x000605B2 File Offset: 0x0005E7B2
		[XmlIgnore]
		public bool dxaOrigSpecified
		{
			get
			{
				return this.dxaOrigFieldSpecified;
			}
			set
			{
				this.dxaOrigFieldSpecified = value;
			}
		}

		// Token: 0x17000D30 RID: 3376
		// (get) Token: 0x06002472 RID: 9330 RVA: 0x000605BB File Offset: 0x0005E7BB
		// (set) Token: 0x06002473 RID: 9331 RVA: 0x000605C3 File Offset: 0x0005E7C3
		[XmlAttribute(Form = XmlSchemaForm.Qualified)]
		public ulong dyaOrig
		{
			get
			{
				return this.dyaOrigField;
			}
			set
			{
				this.dyaOrigField = value;
			}
		}

		// Token: 0x17000D31 RID: 3377
		// (get) Token: 0x06002474 RID: 9332 RVA: 0x000605CC File Offset: 0x0005E7CC
		// (set) Token: 0x06002475 RID: 9333 RVA: 0x000605D4 File Offset: 0x0005E7D4
		[XmlIgnore]
		public bool dyaOrigSpecified
		{
			get
			{
				return this.dyaOrigFieldSpecified;
			}
			set
			{
				this.dyaOrigFieldSpecified = value;
			}
		}

		// Token: 0x06002476 RID: 9334 RVA: 0x000605E0 File Offset: 0x0005E7E0
		public static CT_Object Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_Object ct_Object = new CT_Object();
			ct_Object.dxaOrig = XmlHelper.ReadULong(node.Attributes["w:dxaOrig"]);
			ct_Object.dyaOrig = XmlHelper.ReadULong(node.Attributes["w:dyaOrig"]);
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "control")
				{
					ct_Object.control = CT_Control.Parse(xmlNode, namespaceManager);
				}
			}
			return ct_Object;
		}

		// Token: 0x06002477 RID: 9335 RVA: 0x00060694 File Offset: 0x0005E894
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<w:{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "w:dxaOrig", this.dxaOrig);
			XmlHelper.WriteAttribute(sw, "w:dyaOrig", this.dyaOrig);
			sw.Write(">");
			if (this.control != null)
			{
				this.control.Write(sw, "control");
			}
			sw.Write(string.Format("</w:{0}>", nodeName));
		}

		// Token: 0x0400152B RID: 5419
		private CT_Control controlField;

		// Token: 0x0400152C RID: 5420
		private ulong dxaOrigField;

		// Token: 0x0400152D RID: 5421
		private bool dxaOrigFieldSpecified;

		// Token: 0x0400152E RID: 5422
		private ulong dyaOrigField;

		// Token: 0x0400152F RID: 5423
		private bool dyaOrigFieldSpecified;
	}
}
