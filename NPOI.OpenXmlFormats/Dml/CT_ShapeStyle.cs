using System;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Xml;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Dml
{
	// Token: 0x0200040E RID: 1038
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main", IsNullable = true)]
	[DebuggerStepThrough]
	[DesignerCategory("code")]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main")]
	[Serializable]
	public class CT_ShapeStyle
	{
		// Token: 0x06002813 RID: 10259 RVA: 0x0006C1D4 File Offset: 0x0006A3D4
		public static CT_ShapeStyle Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_ShapeStyle ct_ShapeStyle = new CT_ShapeStyle();
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "lnRef")
				{
					ct_ShapeStyle.lnRef = CT_StyleMatrixReference.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "fillRef")
				{
					ct_ShapeStyle.fillRef = CT_StyleMatrixReference.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "effectRef")
				{
					ct_ShapeStyle.effectRef = CT_StyleMatrixReference.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "fontRef")
				{
					ct_ShapeStyle.fontRef = CT_FontReference.Parse(xmlNode, namespaceManager);
				}
			}
			return ct_ShapeStyle;
		}

		// Token: 0x06002814 RID: 10260 RVA: 0x0006C2BC File Offset: 0x0006A4BC
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<a:{0}", nodeName));
			sw.Write(">");
			if (this.lnRef != null)
			{
				this.lnRef.Write(sw, "lnRef");
			}
			if (this.fillRef != null)
			{
				this.fillRef.Write(sw, "fillRef");
			}
			if (this.effectRef != null)
			{
				this.effectRef.Write(sw, "effectRef");
			}
			if (this.fontRef != null)
			{
				this.fontRef.Write(sw, "fontRef");
			}
			sw.Write(string.Format("</a:{0}>", nodeName));
		}

		// Token: 0x06002815 RID: 10261 RVA: 0x0006C35A File Offset: 0x0006A55A
		public CT_StyleMatrixReference AddNewFillRef()
		{
			this.fillRefField = new CT_StyleMatrixReference();
			return this.fillRefField;
		}

		// Token: 0x06002816 RID: 10262 RVA: 0x0006C36D File Offset: 0x0006A56D
		public CT_StyleMatrixReference AddNewLnRef()
		{
			this.lnRefField = new CT_StyleMatrixReference();
			return this.lnRefField;
		}

		// Token: 0x06002817 RID: 10263 RVA: 0x0006C380 File Offset: 0x0006A580
		public CT_FontReference AddNewFontRef()
		{
			this.fontRefField = new CT_FontReference();
			return this.fontRefField;
		}

		// Token: 0x06002818 RID: 10264 RVA: 0x0006C393 File Offset: 0x0006A593
		public CT_StyleMatrixReference AddNewEffectRef()
		{
			this.effectRefField = new CT_StyleMatrixReference();
			return this.effectRefField;
		}

		// Token: 0x17000E64 RID: 3684
		// (get) Token: 0x06002819 RID: 10265 RVA: 0x0006C3A6 File Offset: 0x0006A5A6
		// (set) Token: 0x0600281A RID: 10266 RVA: 0x0006C3AE File Offset: 0x0006A5AE
		[XmlElement(Order = 0)]
		public CT_StyleMatrixReference lnRef
		{
			get
			{
				return this.lnRefField;
			}
			set
			{
				this.lnRefField = value;
			}
		}

		// Token: 0x17000E65 RID: 3685
		// (get) Token: 0x0600281B RID: 10267 RVA: 0x0006C3B7 File Offset: 0x0006A5B7
		// (set) Token: 0x0600281C RID: 10268 RVA: 0x0006C3BF File Offset: 0x0006A5BF
		[XmlElement(Order = 1)]
		public CT_StyleMatrixReference fillRef
		{
			get
			{
				return this.fillRefField;
			}
			set
			{
				this.fillRefField = value;
			}
		}

		// Token: 0x17000E66 RID: 3686
		// (get) Token: 0x0600281D RID: 10269 RVA: 0x0006C3C8 File Offset: 0x0006A5C8
		// (set) Token: 0x0600281E RID: 10270 RVA: 0x0006C3D0 File Offset: 0x0006A5D0
		[XmlElement(Order = 2)]
		public CT_StyleMatrixReference effectRef
		{
			get
			{
				return this.effectRefField;
			}
			set
			{
				this.effectRefField = value;
			}
		}

		// Token: 0x17000E67 RID: 3687
		// (get) Token: 0x0600281F RID: 10271 RVA: 0x0006C3D9 File Offset: 0x0006A5D9
		// (set) Token: 0x06002820 RID: 10272 RVA: 0x0006C3E1 File Offset: 0x0006A5E1
		[XmlElement(Order = 3)]
		public CT_FontReference fontRef
		{
			get
			{
				return this.fontRefField;
			}
			set
			{
				this.fontRefField = value;
			}
		}

		// Token: 0x04001A61 RID: 6753
		private CT_StyleMatrixReference lnRefField;

		// Token: 0x04001A62 RID: 6754
		private CT_StyleMatrixReference fillRefField;

		// Token: 0x04001A63 RID: 6755
		private CT_StyleMatrixReference effectRefField;

		// Token: 0x04001A64 RID: 6756
		private CT_FontReference fontRefField;
	}
}
