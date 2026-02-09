using System;

namespace log4net.Util
{
	// Token: 0x020000E0 RID: 224
	public sealed class ConverterInfo
	{
		// Token: 0x1700015F RID: 351
		// (get) Token: 0x06000696 RID: 1686 RVA: 0x0001A7E8 File Offset: 0x000197E8
		// (set) Token: 0x06000697 RID: 1687 RVA: 0x0001A800 File Offset: 0x00019800
		public string Name
		{
			get
			{
				return this.m_name;
			}
			set
			{
				this.m_name = value;
			}
		}

		// Token: 0x17000160 RID: 352
		// (get) Token: 0x06000698 RID: 1688 RVA: 0x0001A80C File Offset: 0x0001980C
		// (set) Token: 0x06000699 RID: 1689 RVA: 0x0001A824 File Offset: 0x00019824
		public Type Type
		{
			get
			{
				return this.m_type;
			}
			set
			{
				this.m_type = value;
			}
		}

		// Token: 0x0600069A RID: 1690 RVA: 0x0001A82E File Offset: 0x0001982E
		public void AddProperty(PropertyEntry entry)
		{
			this.properties[entry.Key] = entry.Value;
		}

		// Token: 0x17000161 RID: 353
		// (get) Token: 0x0600069B RID: 1691 RVA: 0x0001A84C File Offset: 0x0001984C
		public PropertiesDictionary Properties
		{
			get
			{
				return this.properties;
			}
		}

		// Token: 0x04000292 RID: 658
		private string m_name;

		// Token: 0x04000293 RID: 659
		private Type m_type;

		// Token: 0x04000294 RID: 660
		private readonly PropertiesDictionary properties = new PropertiesDictionary();
	}
}
