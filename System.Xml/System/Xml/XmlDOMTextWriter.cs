using System;
using System.IO;
using System.Text;

namespace System.Xml
{
	// Token: 0x02000106 RID: 262
	internal class XmlDOMTextWriter : XmlTextWriter
	{
		// Token: 0x06001274 RID: 4724 RVA: 0x0004D5F8 File Offset: 0x0004B7F8
		public XmlDOMTextWriter(Stream w, Encoding encoding) : base(w, encoding)
		{
		}

		// Token: 0x06001275 RID: 4725 RVA: 0x0004D602 File Offset: 0x0004B802
		public XmlDOMTextWriter(string filename, Encoding encoding) : base(filename, encoding)
		{
		}

		// Token: 0x06001276 RID: 4726 RVA: 0x0004D60C File Offset: 0x0004B80C
		public XmlDOMTextWriter(TextWriter w) : base(w)
		{
		}

		// Token: 0x06001277 RID: 4727 RVA: 0x0004D615 File Offset: 0x0004B815
		public override void WriteStartElement(string prefix, string localName, string ns)
		{
			if (ns.Length == 0 && prefix.Length != 0)
			{
				prefix = "";
			}
			base.WriteStartElement(prefix, localName, ns);
		}

		// Token: 0x06001278 RID: 4728 RVA: 0x0004D637 File Offset: 0x0004B837
		public override void WriteStartAttribute(string prefix, string localName, string ns)
		{
			if (ns.Length == 0 && prefix.Length != 0)
			{
				prefix = "";
			}
			base.WriteStartAttribute(prefix, localName, ns);
		}
	}
}
