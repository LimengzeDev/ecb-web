using System;

namespace System.Xml
{
	// Token: 0x0200011B RID: 283
	public class XmlNotation : XmlNode
	{
		// Token: 0x0600140D RID: 5133 RVA: 0x00053DA3 File Offset: 0x00051FA3
		internal XmlNotation(string name, string publicId, string systemId, XmlDocument doc) : base(doc)
		{
			this.name = doc.NameTable.Add(name);
			this.publicId = publicId;
			this.systemId = systemId;
		}

		// Token: 0x17000441 RID: 1089
		// (get) Token: 0x0600140E RID: 5134 RVA: 0x00053DCE File Offset: 0x00051FCE
		public override string Name
		{
			get
			{
				return this.name;
			}
		}

		// Token: 0x17000442 RID: 1090
		// (get) Token: 0x0600140F RID: 5135 RVA: 0x00053DD6 File Offset: 0x00051FD6
		public override string LocalName
		{
			get
			{
				return this.name;
			}
		}

		// Token: 0x17000443 RID: 1091
		// (get) Token: 0x06001410 RID: 5136 RVA: 0x00053DDE File Offset: 0x00051FDE
		public override XmlNodeType NodeType
		{
			get
			{
				return XmlNodeType.Notation;
			}
		}

		// Token: 0x06001411 RID: 5137 RVA: 0x00053DE2 File Offset: 0x00051FE2
		public override XmlNode CloneNode(bool deep)
		{
			throw new InvalidOperationException(Res.GetString("Xdom_Node_Cloning"));
		}

		// Token: 0x17000444 RID: 1092
		// (get) Token: 0x06001412 RID: 5138 RVA: 0x00053DF3 File Offset: 0x00051FF3
		public override bool IsReadOnly
		{
			get
			{
				return true;
			}
		}

		// Token: 0x17000445 RID: 1093
		// (get) Token: 0x06001413 RID: 5139 RVA: 0x00053DF6 File Offset: 0x00051FF6
		public string PublicId
		{
			get
			{
				return this.publicId;
			}
		}

		// Token: 0x17000446 RID: 1094
		// (get) Token: 0x06001414 RID: 5140 RVA: 0x00053DFE File Offset: 0x00051FFE
		public string SystemId
		{
			get
			{
				return this.systemId;
			}
		}

		// Token: 0x17000447 RID: 1095
		// (get) Token: 0x06001415 RID: 5141 RVA: 0x00053E06 File Offset: 0x00052006
		public override string OuterXml
		{
			get
			{
				return string.Empty;
			}
		}

		// Token: 0x17000448 RID: 1096
		// (get) Token: 0x06001416 RID: 5142 RVA: 0x00053E0D File Offset: 0x0005200D
		// (set) Token: 0x06001417 RID: 5143 RVA: 0x00053E14 File Offset: 0x00052014
		public override string InnerXml
		{
			get
			{
				return string.Empty;
			}
			set
			{
				throw new InvalidOperationException(Res.GetString("Xdom_Set_InnerXml"));
			}
		}

		// Token: 0x06001418 RID: 5144 RVA: 0x00053E25 File Offset: 0x00052025
		public override void WriteTo(XmlWriter w)
		{
		}

		// Token: 0x06001419 RID: 5145 RVA: 0x00053E27 File Offset: 0x00052027
		public override void WriteContentTo(XmlWriter w)
		{
		}

		// Token: 0x04000583 RID: 1411
		private string publicId;

		// Token: 0x04000584 RID: 1412
		private string systemId;

		// Token: 0x04000585 RID: 1413
		private string name;
	}
}
