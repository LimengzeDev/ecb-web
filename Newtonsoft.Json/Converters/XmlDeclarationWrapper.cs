using System;
using System.Xml;

namespace Newtonsoft.Json.Converters
{
	// Token: 0x0200005E RID: 94
	internal class XmlDeclarationWrapper : XmlNodeWrapper, IXmlDeclaration, IXmlNode
	{
		// Token: 0x060003A1 RID: 929 RVA: 0x0000D271 File Offset: 0x0000B471
		public XmlDeclarationWrapper(XmlDeclaration declaration) : base(declaration)
		{
			this._declaration = declaration;
		}

		// Token: 0x170000B4 RID: 180
		// (get) Token: 0x060003A2 RID: 930 RVA: 0x0000D281 File Offset: 0x0000B481
		public string Version
		{
			get
			{
				return this._declaration.Version;
			}
		}

		// Token: 0x170000B5 RID: 181
		// (get) Token: 0x060003A3 RID: 931 RVA: 0x0000D28E File Offset: 0x0000B48E
		// (set) Token: 0x060003A4 RID: 932 RVA: 0x0000D29B File Offset: 0x0000B49B
		public string Encoding
		{
			get
			{
				return this._declaration.Encoding;
			}
			set
			{
				this._declaration.Encoding = value;
			}
		}

		// Token: 0x170000B6 RID: 182
		// (get) Token: 0x060003A5 RID: 933 RVA: 0x0000D2A9 File Offset: 0x0000B4A9
		// (set) Token: 0x060003A6 RID: 934 RVA: 0x0000D2B6 File Offset: 0x0000B4B6
		public string Standalone
		{
			get
			{
				return this._declaration.Standalone;
			}
			set
			{
				this._declaration.Standalone = value;
			}
		}

		// Token: 0x04000142 RID: 322
		private readonly XmlDeclaration _declaration;
	}
}
