using System;
using System.Collections;

namespace System.Xml.Schema
{
	// Token: 0x020002A4 RID: 676
	public class XmlSchemaObjectEnumerator : IEnumerator
	{
		// Token: 0x06002763 RID: 10083 RVA: 0x000CFCE6 File Offset: 0x000CDEE6
		internal XmlSchemaObjectEnumerator(IEnumerator enumerator)
		{
			this.enumerator = enumerator;
		}

		// Token: 0x06002764 RID: 10084 RVA: 0x000CFCF5 File Offset: 0x000CDEF5
		public void Reset()
		{
			this.enumerator.Reset();
		}

		// Token: 0x06002765 RID: 10085 RVA: 0x000CFD02 File Offset: 0x000CDF02
		public bool MoveNext()
		{
			return this.enumerator.MoveNext();
		}

		// Token: 0x17000905 RID: 2309
		// (get) Token: 0x06002766 RID: 10086 RVA: 0x000CFD0F File Offset: 0x000CDF0F
		public XmlSchemaObject Current
		{
			get
			{
				return (XmlSchemaObject)this.enumerator.Current;
			}
		}

		// Token: 0x06002767 RID: 10087 RVA: 0x000CFD21 File Offset: 0x000CDF21
		void IEnumerator.Reset()
		{
			this.enumerator.Reset();
		}

		// Token: 0x06002768 RID: 10088 RVA: 0x000CFD2E File Offset: 0x000CDF2E
		bool IEnumerator.MoveNext()
		{
			return this.enumerator.MoveNext();
		}

		// Token: 0x17000906 RID: 2310
		// (get) Token: 0x06002769 RID: 10089 RVA: 0x000CFD3B File Offset: 0x000CDF3B
		object IEnumerator.Current
		{
			get
			{
				return this.enumerator.Current;
			}
		}

		// Token: 0x04001125 RID: 4389
		private IEnumerator enumerator;
	}
}
