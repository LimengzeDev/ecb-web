using System;
using System.Xml;
using System.Xml.Linq;

namespace Newtonsoft.Json.Converters
{
	// Token: 0x02000060 RID: 96
	internal class XDeclarationWrapper : XObjectWrapper, IXmlDeclaration, IXmlNode
	{
		// Token: 0x170000BF RID: 191
		// (get) Token: 0x060003B2 RID: 946 RVA: 0x0000D30C File Offset: 0x0000B50C
		// (set) Token: 0x060003B3 RID: 947 RVA: 0x0000D314 File Offset: 0x0000B514
		internal XDeclaration Declaration { get; private set; }

		// Token: 0x060003B4 RID: 948 RVA: 0x0000D31D File Offset: 0x0000B51D
		public XDeclarationWrapper(XDeclaration declaration) : base(null)
		{
			this.Declaration = declaration;
		}

		// Token: 0x170000C0 RID: 192
		// (get) Token: 0x060003B5 RID: 949 RVA: 0x0000D32D File Offset: 0x0000B52D
		public override XmlNodeType NodeType
		{
			get
			{
				return XmlNodeType.XmlDeclaration;
			}
		}

		// Token: 0x170000C1 RID: 193
		// (get) Token: 0x060003B6 RID: 950 RVA: 0x0000D331 File Offset: 0x0000B531
		public string Version
		{
			get
			{
				return this.Declaration.Version;
			}
		}

		// Token: 0x170000C2 RID: 194
		// (get) Token: 0x060003B7 RID: 951 RVA: 0x0000D33E File Offset: 0x0000B53E
		// (set) Token: 0x060003B8 RID: 952 RVA: 0x0000D34B File Offset: 0x0000B54B
		public string Encoding
		{
			get
			{
				return this.Declaration.Encoding;
			}
			set
			{
				this.Declaration.Encoding = value;
			}
		}

		// Token: 0x170000C3 RID: 195
		// (get) Token: 0x060003B9 RID: 953 RVA: 0x0000D359 File Offset: 0x0000B559
		// (set) Token: 0x060003BA RID: 954 RVA: 0x0000D366 File Offset: 0x0000B566
		public string Standalone
		{
			get
			{
				return this.Declaration.Standalone;
			}
			set
			{
				this.Declaration.Standalone = value;
			}
		}
	}
}
