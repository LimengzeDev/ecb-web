using System;
using System.ComponentModel;
using System.IO;
using System.Xml;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Dml
{
	// Token: 0x0200017C RID: 380
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main", IsNullable = true)]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main")]
	[Serializable]
	public class CT_Camera
	{
		// Token: 0x06000EA7 RID: 3751 RVA: 0x00020788 File Offset: 0x0001E988
		public static CT_Camera Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_Camera ct_Camera = new CT_Camera();
			if (node.Attributes["prst"] != null)
			{
				ct_Camera.prst = (ST_PresetCameraType)Enum.Parse(typeof(ST_PresetCameraType), node.Attributes["prst"].Value);
			}
			ct_Camera.fov = XmlHelper.ReadInt(node.Attributes["fov"]);
			ct_Camera.zoom = XmlHelper.ReadInt(node.Attributes["zoom"]);
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "rot")
				{
					ct_Camera.rot = CT_SphereCoords.Parse(xmlNode, namespaceManager);
				}
			}
			return ct_Camera;
		}

		// Token: 0x06000EA8 RID: 3752 RVA: 0x0002087C File Offset: 0x0001EA7C
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<a:{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "prst", this.prst.ToString());
			XmlHelper.WriteAttribute(sw, "fov", this.fov);
			XmlHelper.WriteAttribute(sw, "zoom", this.zoom);
			sw.Write(">");
			if (this.rot != null)
			{
				this.rot.Write(sw, "rot");
			}
			sw.Write(string.Format("</a:{0}>", nodeName));
		}

		// Token: 0x06000EA9 RID: 3753 RVA: 0x0002090C File Offset: 0x0001EB0C
		public CT_Camera()
		{
			this.rotField = new CT_SphereCoords();
			this.zoomField = 100000;
		}

		// Token: 0x1700058D RID: 1421
		// (get) Token: 0x06000EAA RID: 3754 RVA: 0x0002092A File Offset: 0x0001EB2A
		// (set) Token: 0x06000EAB RID: 3755 RVA: 0x00020932 File Offset: 0x0001EB32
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

		// Token: 0x1700058E RID: 1422
		// (get) Token: 0x06000EAC RID: 3756 RVA: 0x0002093B File Offset: 0x0001EB3B
		// (set) Token: 0x06000EAD RID: 3757 RVA: 0x00020943 File Offset: 0x0001EB43
		[XmlAttribute]
		public ST_PresetCameraType prst
		{
			get
			{
				return this.prstField;
			}
			set
			{
				this.prstField = value;
			}
		}

		// Token: 0x1700058F RID: 1423
		// (get) Token: 0x06000EAE RID: 3758 RVA: 0x0002094C File Offset: 0x0001EB4C
		// (set) Token: 0x06000EAF RID: 3759 RVA: 0x00020954 File Offset: 0x0001EB54
		[XmlAttribute]
		public int fov
		{
			get
			{
				return this.fovField;
			}
			set
			{
				this.fovField = value;
			}
		}

		// Token: 0x17000590 RID: 1424
		// (get) Token: 0x06000EB0 RID: 3760 RVA: 0x0002095D File Offset: 0x0001EB5D
		// (set) Token: 0x06000EB1 RID: 3761 RVA: 0x00020965 File Offset: 0x0001EB65
		[XmlIgnore]
		public bool fovSpecified
		{
			get
			{
				return this.fovFieldSpecified;
			}
			set
			{
				this.fovFieldSpecified = value;
			}
		}

		// Token: 0x17000591 RID: 1425
		// (get) Token: 0x06000EB2 RID: 3762 RVA: 0x0002096E File Offset: 0x0001EB6E
		// (set) Token: 0x06000EB3 RID: 3763 RVA: 0x00020976 File Offset: 0x0001EB76
		[DefaultValue(100000)]
		[XmlAttribute]
		public int zoom
		{
			get
			{
				return this.zoomField;
			}
			set
			{
				this.zoomField = value;
			}
		}

		// Token: 0x040007E1 RID: 2017
		private CT_SphereCoords rotField;

		// Token: 0x040007E2 RID: 2018
		private ST_PresetCameraType prstField;

		// Token: 0x040007E3 RID: 2019
		private int fovField;

		// Token: 0x040007E4 RID: 2020
		private bool fovFieldSpecified;

		// Token: 0x040007E5 RID: 2021
		private int zoomField;
	}
}
