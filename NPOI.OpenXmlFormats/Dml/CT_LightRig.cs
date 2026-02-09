using System;
using System.IO;
using System.Xml;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Dml
{
	// Token: 0x02000179 RID: 377
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main", IsNullable = true)]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main")]
	[Serializable]
	public class CT_LightRig
	{
		// Token: 0x06000E9F RID: 3743 RVA: 0x000205CC File Offset: 0x0001E7CC
		public static CT_LightRig Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_LightRig ct_LightRig = new CT_LightRig();
			if (node.Attributes["rig"] != null)
			{
				ct_LightRig.rig = (ST_LightRigType)Enum.Parse(typeof(ST_LightRigType), node.Attributes["rig"].Value);
			}
			if (node.Attributes["dir"] != null)
			{
				ct_LightRig.dir = (ST_LightRigDirection)Enum.Parse(typeof(ST_LightRigDirection), node.Attributes["dir"].Value);
			}
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "rot")
				{
					ct_LightRig.rot = CT_SphereCoords.Parse(xmlNode, namespaceManager);
				}
			}
			return ct_LightRig;
		}

		// Token: 0x06000EA0 RID: 3744 RVA: 0x000206CC File Offset: 0x0001E8CC
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<a:{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "rig", this.rig.ToString());
			XmlHelper.WriteAttribute(sw, "dir", this.dir.ToString());
			sw.Write(">");
			if (this.rot != null)
			{
				this.rot.Write(sw, "rot");
			}
			sw.Write(string.Format("</a:{0}>", nodeName));
		}

		// Token: 0x1700058A RID: 1418
		// (get) Token: 0x06000EA1 RID: 3745 RVA: 0x00020755 File Offset: 0x0001E955
		// (set) Token: 0x06000EA2 RID: 3746 RVA: 0x0002075D File Offset: 0x0001E95D
		[XmlElement(Order = 0)]
		public CT_SphereCoords rot
		{
			get
			{
				return this.rotField;
			}
			set
			{
				this.rotField = value;
			}
		}

		// Token: 0x1700058B RID: 1419
		// (get) Token: 0x06000EA3 RID: 3747 RVA: 0x00020766 File Offset: 0x0001E966
		// (set) Token: 0x06000EA4 RID: 3748 RVA: 0x0002076E File Offset: 0x0001E96E
		[XmlAttribute]
		public ST_LightRigType rig
		{
			get
			{
				return this.rigField;
			}
			set
			{
				this.rigField = value;
			}
		}

		// Token: 0x1700058C RID: 1420
		// (get) Token: 0x06000EA5 RID: 3749 RVA: 0x00020777 File Offset: 0x0001E977
		// (set) Token: 0x06000EA6 RID: 3750 RVA: 0x0002077F File Offset: 0x0001E97F
		[XmlAttribute]
		public ST_LightRigDirection dir
		{
			get
			{
				return this.dirField;
			}
			set
			{
				this.dirField = value;
			}
		}

		// Token: 0x040007B9 RID: 1977
		private CT_SphereCoords rotField;

		// Token: 0x040007BA RID: 1978
		private ST_LightRigType rigField;

		// Token: 0x040007BB RID: 1979
		private ST_LightRigDirection dirField;
	}
}
