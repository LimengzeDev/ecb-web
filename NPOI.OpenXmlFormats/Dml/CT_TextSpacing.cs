using System;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Xml;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Dml
{
	// Token: 0x0200013B RID: 315
	[DebuggerStepThrough]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main", IsNullable = true)]
	[DesignerCategory("code")]
	[Serializable]
	public class CT_TextSpacing
	{
		// Token: 0x06000C05 RID: 3077 RVA: 0x0001AAA8 File Offset: 0x00018CA8
		public static CT_TextSpacing Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_TextSpacing ct_TextSpacing = new CT_TextSpacing();
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "spcPct")
				{
					ct_TextSpacing.spcPct = CT_TextSpacingPercent.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "spcPts")
				{
					ct_TextSpacing.spcPts = CT_TextSpacingPoint.Parse(xmlNode, namespaceManager);
				}
			}
			return ct_TextSpacing;
		}

		// Token: 0x06000C06 RID: 3078 RVA: 0x0001AB48 File Offset: 0x00018D48
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<a:{0}>", nodeName));
			if (this.spcPct != null)
			{
				this.spcPct.Write(sw, "spcPct");
			}
			if (this.spcPts != null)
			{
				this.spcPts.Write(sw, "spcPts");
			}
			sw.Write(string.Format("</a:{0}>", nodeName));
		}

		// Token: 0x1700049D RID: 1181
		// (get) Token: 0x06000C07 RID: 3079 RVA: 0x0001ABA9 File Offset: 0x00018DA9
		// (set) Token: 0x06000C08 RID: 3080 RVA: 0x0001ABB1 File Offset: 0x00018DB1
		public CT_TextSpacingPercent spcPct
		{
			get
			{
				return this.spcPctField;
			}
			set
			{
				this.spcPctField = value;
			}
		}

		// Token: 0x1700049E RID: 1182
		// (get) Token: 0x06000C09 RID: 3081 RVA: 0x0001ABBA File Offset: 0x00018DBA
		// (set) Token: 0x06000C0A RID: 3082 RVA: 0x0001ABC2 File Offset: 0x00018DC2
		public CT_TextSpacingPoint spcPts
		{
			get
			{
				return this.spcPtsField;
			}
			set
			{
				this.spcPtsField = value;
			}
		}

		// Token: 0x06000C0B RID: 3083 RVA: 0x0001ABCB File Offset: 0x00018DCB
		public CT_TextSpacingPercent AddNewSpcPct()
		{
			this.spcPctField = new CT_TextSpacingPercent();
			return this.spcPctField;
		}

		// Token: 0x06000C0C RID: 3084 RVA: 0x0001ABDE File Offset: 0x00018DDE
		public CT_TextSpacingPoint AddNewSpcPts()
		{
			this.spcPtsField = new CT_TextSpacingPoint();
			return this.spcPtsField;
		}

		// Token: 0x06000C0D RID: 3085 RVA: 0x0001ABF1 File Offset: 0x00018DF1
		public bool IsSetSpcPct()
		{
			return this.spcPctField != null;
		}

		// Token: 0x06000C0E RID: 3086 RVA: 0x0001ABFF File Offset: 0x00018DFF
		public bool IsSetSpcPts()
		{
			return this.spcPtsField != null;
		}

		// Token: 0x04000620 RID: 1568
		private CT_TextSpacingPercent spcPctField;

		// Token: 0x04000621 RID: 1569
		private CT_TextSpacingPoint spcPtsField;
	}
}
