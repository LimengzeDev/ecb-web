using System;
using System.Collections;
using System.Xml;

namespace System.Security.Cryptography.Xml
{
	// Token: 0x0200002F RID: 47
	internal class NamespaceFrame
	{
		// Token: 0x06000130 RID: 304 RVA: 0x00006267 File Offset: 0x00004467
		internal NamespaceFrame()
		{
		}

		// Token: 0x06000131 RID: 305 RVA: 0x00006285 File Offset: 0x00004485
		internal void AddRendered(XmlAttribute attr)
		{
			this.m_rendered.Add(Utils.GetNamespacePrefix(attr), attr);
		}

		// Token: 0x06000132 RID: 306 RVA: 0x00006299 File Offset: 0x00004499
		internal XmlAttribute GetRendered(string nsPrefix)
		{
			return (XmlAttribute)this.m_rendered[nsPrefix];
		}

		// Token: 0x06000133 RID: 307 RVA: 0x000062AC File Offset: 0x000044AC
		internal void AddUnrendered(XmlAttribute attr)
		{
			this.m_unrendered.Add(Utils.GetNamespacePrefix(attr), attr);
		}

		// Token: 0x06000134 RID: 308 RVA: 0x000062C0 File Offset: 0x000044C0
		internal XmlAttribute GetUnrendered(string nsPrefix)
		{
			return (XmlAttribute)this.m_unrendered[nsPrefix];
		}

		// Token: 0x06000135 RID: 309 RVA: 0x000062D3 File Offset: 0x000044D3
		internal Hashtable GetUnrendered()
		{
			return this.m_unrendered;
		}

		// Token: 0x040003A0 RID: 928
		private Hashtable m_rendered = new Hashtable();

		// Token: 0x040003A1 RID: 929
		private Hashtable m_unrendered = new Hashtable();
	}
}
