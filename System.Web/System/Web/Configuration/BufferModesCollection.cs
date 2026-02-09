using System;
using System.Configuration;

namespace System.Web.Configuration
{
	// Token: 0x020006AB RID: 1707
	[ConfigurationCollection(typeof(BufferModeSettings))]
	public sealed class BufferModesCollection : ConfigurationElementCollection
	{
		// Token: 0x17001789 RID: 6025
		// (get) Token: 0x060052CD RID: 21197 RVA: 0x001237F5 File Offset: 0x001219F5
		protected override ConfigurationPropertyCollection Properties
		{
			get
			{
				return BufferModesCollection._properties;
			}
		}

		// Token: 0x060052CE RID: 21198 RVA: 0x00117BE4 File Offset: 0x00115DE4
		public void Add(BufferModeSettings bufferModeSettings)
		{
			this.BaseAdd(bufferModeSettings);
		}

		// Token: 0x060052CF RID: 21199 RVA: 0x00117BED File Offset: 0x00115DED
		public void Remove(string s)
		{
			base.BaseRemove(s);
		}

		// Token: 0x060052D0 RID: 21200 RVA: 0x00117C13 File Offset: 0x00115E13
		public void Clear()
		{
			base.BaseClear();
		}

		// Token: 0x060052D1 RID: 21201 RVA: 0x001237FC File Offset: 0x001219FC
		protected override ConfigurationElement CreateNewElement()
		{
			return new BufferModeSettings();
		}

		// Token: 0x060052D2 RID: 21202 RVA: 0x00123803 File Offset: 0x00121A03
		protected override object GetElementKey(ConfigurationElement element)
		{
			return ((BufferModeSettings)element).Name;
		}

		// Token: 0x1700178A RID: 6026
		public BufferModeSettings this[string key]
		{
			get
			{
				return (BufferModeSettings)base.BaseGet(key);
			}
		}

		// Token: 0x1700178B RID: 6027
		public BufferModeSettings this[int index]
		{
			get
			{
				return (BufferModeSettings)base.BaseGet(index);
			}
			set
			{
				if (base.BaseGet(index) != null)
				{
					base.BaseRemoveAt(index);
				}
				this.BaseAdd(index, value);
			}
		}

		// Token: 0x04002B6B RID: 11115
		private static ConfigurationPropertyCollection _properties = new ConfigurationPropertyCollection();
	}
}
