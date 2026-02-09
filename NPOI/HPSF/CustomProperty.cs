using System;

namespace NPOI.HPSF
{
	// Token: 0x02000142 RID: 322
	public class CustomProperty : MutableProperty
	{
		// Token: 0x060008F6 RID: 2294 RVA: 0x00024A8D File Offset: 0x00022C8D
		public CustomProperty()
		{
			this.name = null;
		}

		// Token: 0x060008F7 RID: 2295 RVA: 0x00024A9C File Offset: 0x00022C9C
		public CustomProperty(Property property) : this(property, "")
		{
		}

		// Token: 0x060008F8 RID: 2296 RVA: 0x00024AAA File Offset: 0x00022CAA
		public CustomProperty(Property property, string name) : base(property)
		{
			this.name = name;
		}

		// Token: 0x1700029F RID: 671
		// (get) Token: 0x060008F9 RID: 2297 RVA: 0x00024ABA File Offset: 0x00022CBA
		// (set) Token: 0x060008FA RID: 2298 RVA: 0x00024AC2 File Offset: 0x00022CC2
		public string Name
		{
			get
			{
				return this.name;
			}
			set
			{
				this.name = value;
			}
		}

		// Token: 0x060008FB RID: 2299 RVA: 0x00024ACC File Offset: 0x00022CCC
		public bool EqualsContents(object o)
		{
			CustomProperty customProperty = (CustomProperty)o;
			string text = customProperty.Name;
			string text2 = this.Name;
			bool flag;
			if (text == null)
			{
				flag = (text2 == null);
			}
			else
			{
				flag = text.Equals(text2);
			}
			return flag && customProperty.ID == this.ID && customProperty.Type == this.Type && customProperty.Value.Equals(this.Value);
		}

		// Token: 0x060008FC RID: 2300 RVA: 0x00024B34 File Offset: 0x00022D34
		public override int GetHashCode()
		{
			return (int)this.ID;
		}

		// Token: 0x040006E1 RID: 1761
		private string name;
	}
}
