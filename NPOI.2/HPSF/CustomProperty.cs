using System;

namespace NPOI.HPSF
{
	// Token: 0x0200004F RID: 79
	public class CustomProperty : MutableProperty
	{
		// Token: 0x06000273 RID: 627 RVA: 0x000072D5 File Offset: 0x000054D5
		public CustomProperty()
		{
			this.name = null;
		}

		// Token: 0x06000274 RID: 628 RVA: 0x000072E4 File Offset: 0x000054E4
		public CustomProperty(Property property) : this(property, "")
		{
		}

		// Token: 0x06000275 RID: 629 RVA: 0x000072F2 File Offset: 0x000054F2
		public CustomProperty(Property property, string name) : base(property)
		{
			this.name = name;
		}

		// Token: 0x170000DB RID: 219
		// (get) Token: 0x06000276 RID: 630 RVA: 0x00007302 File Offset: 0x00005502
		// (set) Token: 0x06000277 RID: 631 RVA: 0x0000730A File Offset: 0x0000550A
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

		// Token: 0x06000278 RID: 632 RVA: 0x00007314 File Offset: 0x00005514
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

		// Token: 0x06000279 RID: 633 RVA: 0x0000737C File Offset: 0x0000557C
		public override int GetHashCode()
		{
			return (int)this.ID;
		}

		// Token: 0x0400012E RID: 302
		private string name;
	}
}
