using System;
using System.ComponentModel;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Dml
{
	// Token: 0x0200043B RID: 1083
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main", IsNullable = true)]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main")]
	[Serializable]
	public class CT_TransformEffect
	{
		// Token: 0x06002AE5 RID: 10981 RVA: 0x000726EF File Offset: 0x000708EF
		public CT_TransformEffect()
		{
			this.sxField = 100000;
			this.syField = 100000;
			this.kxField = 0;
			this.kyField = 0;
			this.txField = 0L;
			this.tyField = 0L;
		}

		// Token: 0x17000F6F RID: 3951
		// (get) Token: 0x06002AE6 RID: 10982 RVA: 0x0007272B File Offset: 0x0007092B
		// (set) Token: 0x06002AE7 RID: 10983 RVA: 0x00072733 File Offset: 0x00070933
		[XmlAttribute]
		[DefaultValue(100000)]
		public int sx
		{
			get
			{
				return this.sxField;
			}
			set
			{
				this.sxField = value;
			}
		}

		// Token: 0x17000F70 RID: 3952
		// (get) Token: 0x06002AE8 RID: 10984 RVA: 0x0007273C File Offset: 0x0007093C
		// (set) Token: 0x06002AE9 RID: 10985 RVA: 0x00072744 File Offset: 0x00070944
		[XmlAttribute]
		[DefaultValue(100000)]
		public int sy
		{
			get
			{
				return this.syField;
			}
			set
			{
				this.syField = value;
			}
		}

		// Token: 0x17000F71 RID: 3953
		// (get) Token: 0x06002AEA RID: 10986 RVA: 0x0007274D File Offset: 0x0007094D
		// (set) Token: 0x06002AEB RID: 10987 RVA: 0x00072755 File Offset: 0x00070955
		[DefaultValue(0)]
		[XmlAttribute]
		public int kx
		{
			get
			{
				return this.kxField;
			}
			set
			{
				this.kxField = value;
			}
		}

		// Token: 0x17000F72 RID: 3954
		// (get) Token: 0x06002AEC RID: 10988 RVA: 0x0007275E File Offset: 0x0007095E
		// (set) Token: 0x06002AED RID: 10989 RVA: 0x00072766 File Offset: 0x00070966
		[DefaultValue(0)]
		[XmlAttribute]
		public int ky
		{
			get
			{
				return this.kyField;
			}
			set
			{
				this.kyField = value;
			}
		}

		// Token: 0x17000F73 RID: 3955
		// (get) Token: 0x06002AEE RID: 10990 RVA: 0x0007276F File Offset: 0x0007096F
		// (set) Token: 0x06002AEF RID: 10991 RVA: 0x00072777 File Offset: 0x00070977
		[XmlAttribute]
		[DefaultValue(typeof(long), "0")]
		public long tx
		{
			get
			{
				return this.txField;
			}
			set
			{
				this.txField = value;
			}
		}

		// Token: 0x17000F74 RID: 3956
		// (get) Token: 0x06002AF0 RID: 10992 RVA: 0x00072780 File Offset: 0x00070980
		// (set) Token: 0x06002AF1 RID: 10993 RVA: 0x00072788 File Offset: 0x00070988
		[XmlAttribute]
		[DefaultValue(typeof(long), "0")]
		public long ty
		{
			get
			{
				return this.tyField;
			}
			set
			{
				this.tyField = value;
			}
		}

		// Token: 0x04001B7D RID: 7037
		private int sxField;

		// Token: 0x04001B7E RID: 7038
		private int syField;

		// Token: 0x04001B7F RID: 7039
		private int kxField;

		// Token: 0x04001B80 RID: 7040
		private int kyField;

		// Token: 0x04001B81 RID: 7041
		private long txField;

		// Token: 0x04001B82 RID: 7042
		private long tyField;
	}
}
