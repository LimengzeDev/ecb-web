using System;
using System.Collections;

namespace System.Xml
{
	// Token: 0x0200010A RID: 266
	internal class XmlEmptyElementListEnumerator : IEnumerator
	{
		// Token: 0x060012C6 RID: 4806 RVA: 0x0004E446 File Offset: 0x0004C646
		public XmlEmptyElementListEnumerator(XmlElementList list)
		{
		}

		// Token: 0x060012C7 RID: 4807 RVA: 0x0004E44E File Offset: 0x0004C64E
		public bool MoveNext()
		{
			return false;
		}

		// Token: 0x060012C8 RID: 4808 RVA: 0x0004E451 File Offset: 0x0004C651
		public void Reset()
		{
		}

		// Token: 0x170003C0 RID: 960
		// (get) Token: 0x060012C9 RID: 4809 RVA: 0x0004E453 File Offset: 0x0004C653
		public object Current
		{
			get
			{
				return null;
			}
		}
	}
}
