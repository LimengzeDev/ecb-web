using System;
using System.Collections;

namespace System.Xml.Serialization
{
	// Token: 0x02000186 RID: 390
	[__DynamicallyInvokable]
	public class XmlAnyElementAttributes : CollectionBase
	{
		// Token: 0x1700058C RID: 1420
		[__DynamicallyInvokable]
		public XmlAnyElementAttribute this[int index]
		{
			[__DynamicallyInvokable]
			get
			{
				return (XmlAnyElementAttribute)base.List[index];
			}
			[__DynamicallyInvokable]
			set
			{
				base.List[index] = value;
			}
		}

		// Token: 0x060019AE RID: 6574 RVA: 0x0007362A File Offset: 0x0007182A
		[__DynamicallyInvokable]
		public int Add(XmlAnyElementAttribute attribute)
		{
			return base.List.Add(attribute);
		}

		// Token: 0x060019AF RID: 6575 RVA: 0x00073638 File Offset: 0x00071838
		[__DynamicallyInvokable]
		public void Insert(int index, XmlAnyElementAttribute attribute)
		{
			base.List.Insert(index, attribute);
		}

		// Token: 0x060019B0 RID: 6576 RVA: 0x00073647 File Offset: 0x00071847
		[__DynamicallyInvokable]
		public int IndexOf(XmlAnyElementAttribute attribute)
		{
			return base.List.IndexOf(attribute);
		}

		// Token: 0x060019B1 RID: 6577 RVA: 0x00073655 File Offset: 0x00071855
		[__DynamicallyInvokable]
		public bool Contains(XmlAnyElementAttribute attribute)
		{
			return base.List.Contains(attribute);
		}

		// Token: 0x060019B2 RID: 6578 RVA: 0x00073663 File Offset: 0x00071863
		[__DynamicallyInvokable]
		public void Remove(XmlAnyElementAttribute attribute)
		{
			base.List.Remove(attribute);
		}

		// Token: 0x060019B3 RID: 6579 RVA: 0x00073671 File Offset: 0x00071871
		[__DynamicallyInvokable]
		public void CopyTo(XmlAnyElementAttribute[] array, int index)
		{
			base.List.CopyTo(array, index);
		}

		// Token: 0x060019B4 RID: 6580 RVA: 0x00073680 File Offset: 0x00071880
		[__DynamicallyInvokable]
		public XmlAnyElementAttributes()
		{
		}
	}
}
