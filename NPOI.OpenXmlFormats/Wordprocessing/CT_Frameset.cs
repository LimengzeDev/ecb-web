using System;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Wordprocessing
{
	// Token: 0x020002F8 RID: 760
	[XmlType(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main", IsNullable = true)]
	[Serializable]
	public class CT_Frameset
	{
		// Token: 0x06002082 RID: 8322 RVA: 0x000516BF File Offset: 0x0004F8BF
		public CT_Frameset()
		{
			this.itemsField = new object[0];
			this.frameLayoutField = new CT_FrameLayout();
			this.framesetSplitbarField = new CT_FramesetSplitbar();
			this.szField = new CT_String();
		}

		// Token: 0x17000BE5 RID: 3045
		// (get) Token: 0x06002083 RID: 8323 RVA: 0x000516F4 File Offset: 0x0004F8F4
		// (set) Token: 0x06002084 RID: 8324 RVA: 0x000516FC File Offset: 0x0004F8FC
		[XmlElement(Order = 0)]
		public CT_String sz
		{
			get
			{
				return this.szField;
			}
			set
			{
				this.szField = value;
			}
		}

		// Token: 0x17000BE6 RID: 3046
		// (get) Token: 0x06002085 RID: 8325 RVA: 0x00051705 File Offset: 0x0004F905
		// (set) Token: 0x06002086 RID: 8326 RVA: 0x0005170D File Offset: 0x0004F90D
		[XmlElement(Order = 1)]
		public CT_FramesetSplitbar framesetSplitbar
		{
			get
			{
				return this.framesetSplitbarField;
			}
			set
			{
				this.framesetSplitbarField = value;
			}
		}

		// Token: 0x17000BE7 RID: 3047
		// (get) Token: 0x06002087 RID: 8327 RVA: 0x00051716 File Offset: 0x0004F916
		// (set) Token: 0x06002088 RID: 8328 RVA: 0x0005171E File Offset: 0x0004F91E
		[XmlElement(Order = 2)]
		public CT_FrameLayout frameLayout
		{
			get
			{
				return this.frameLayoutField;
			}
			set
			{
				this.frameLayoutField = value;
			}
		}

		// Token: 0x17000BE8 RID: 3048
		// (get) Token: 0x06002089 RID: 8329 RVA: 0x00051727 File Offset: 0x0004F927
		// (set) Token: 0x0600208A RID: 8330 RVA: 0x0005172F File Offset: 0x0004F92F
		[XmlElement("frame", typeof(CT_Frame), Order = 3)]
		[XmlElement("frameset", typeof(CT_Frameset), Order = 3)]
		public object[] Items
		{
			get
			{
				return this.itemsField;
			}
			set
			{
				this.itemsField = value;
			}
		}

		// Token: 0x040011AE RID: 4526
		private CT_String szField;

		// Token: 0x040011AF RID: 4527
		private CT_FramesetSplitbar framesetSplitbarField;

		// Token: 0x040011B0 RID: 4528
		private CT_FrameLayout frameLayoutField;

		// Token: 0x040011B1 RID: 4529
		private object[] itemsField;
	}
}
