using System;
using System.Collections;

namespace System.Xml
{
	// Token: 0x02000109 RID: 265
	internal class XmlElementListEnumerator : IEnumerator
	{
		// Token: 0x060012C2 RID: 4802 RVA: 0x0004E3B2 File Offset: 0x0004C5B2
		public XmlElementListEnumerator(XmlElementList list)
		{
			this.list = list;
			this.curElem = null;
			this.changeCount = list.ChangeCount;
		}

		// Token: 0x060012C3 RID: 4803 RVA: 0x0004E3D4 File Offset: 0x0004C5D4
		public bool MoveNext()
		{
			if (this.list.ChangeCount != this.changeCount)
			{
				throw new InvalidOperationException(Res.GetString("Xdom_Enum_ElementList"));
			}
			this.curElem = this.list.GetNextNode(this.curElem);
			return this.curElem != null;
		}

		// Token: 0x060012C4 RID: 4804 RVA: 0x0004E424 File Offset: 0x0004C624
		public void Reset()
		{
			this.curElem = null;
			this.changeCount = this.list.ChangeCount;
		}

		// Token: 0x170003BF RID: 959
		// (get) Token: 0x060012C5 RID: 4805 RVA: 0x0004E43E File Offset: 0x0004C63E
		public object Current
		{
			get
			{
				return this.curElem;
			}
		}

		// Token: 0x04000535 RID: 1333
		private XmlElementList list;

		// Token: 0x04000536 RID: 1334
		private XmlNode curElem;

		// Token: 0x04000537 RID: 1335
		private int changeCount;
	}
}
