using System;
using System.Collections;

namespace System.Xml.Serialization
{
	// Token: 0x02000189 RID: 393
	[__DynamicallyInvokable]
	public class XmlArrayItemAttributes : CollectionBase
	{
		// Token: 0x1700059A RID: 1434
		[__DynamicallyInvokable]
		public XmlArrayItemAttribute this[int index]
		{
			[__DynamicallyInvokable]
			get
			{
				return (XmlArrayItemAttribute)base.List[index];
			}
			[__DynamicallyInvokable]
			set
			{
				base.List[index] = value;
			}
		}

		// Token: 0x060019D6 RID: 6614 RVA: 0x00073829 File Offset: 0x00071A29
		[__DynamicallyInvokable]
		public int Add(XmlArrayItemAttribute attribute)
		{
			return base.List.Add(attribute);
		}

		// Token: 0x060019D7 RID: 6615 RVA: 0x00073837 File Offset: 0x00071A37
		[__DynamicallyInvokable]
		public void Insert(int index, XmlArrayItemAttribute attribute)
		{
			base.List.Insert(index, attribute);
		}

		// Token: 0x060019D8 RID: 6616 RVA: 0x00073846 File Offset: 0x00071A46
		[__DynamicallyInvokable]
		public int IndexOf(XmlArrayItemAttribute attribute)
		{
			return base.List.IndexOf(attribute);
		}

		// Token: 0x060019D9 RID: 6617 RVA: 0x00073854 File Offset: 0x00071A54
		[__DynamicallyInvokable]
		public bool Contains(XmlArrayItemAttribute attribute)
		{
			return base.List.Contains(attribute);
		}

		// Token: 0x060019DA RID: 6618 RVA: 0x00073862 File Offset: 0x00071A62
		[__DynamicallyInvokable]
		public void Remove(XmlArrayItemAttribute attribute)
		{
			base.List.Remove(attribute);
		}

		// Token: 0x060019DB RID: 6619 RVA: 0x00073870 File Offset: 0x00071A70
		[__DynamicallyInvokable]
		public void CopyTo(XmlArrayItemAttribute[] array, int index)
		{
			base.List.CopyTo(array, index);
		}

		// Token: 0x060019DC RID: 6620 RVA: 0x0007387F File Offset: 0x00071A7F
		[__DynamicallyInvokable]
		public XmlArrayItemAttributes()
		{
		}
	}
}
