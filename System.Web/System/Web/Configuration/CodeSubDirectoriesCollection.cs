using System;
using System.Configuration;

namespace System.Web.Configuration
{
	// Token: 0x020006C0 RID: 1728
	[ConfigurationCollection(typeof(CodeSubDirectory), CollectionType = ConfigurationElementCollectionType.BasicMap)]
	public sealed class CodeSubDirectoriesCollection : ConfigurationElementCollection
	{
		// Token: 0x06005354 RID: 21332 RVA: 0x00123EA5 File Offset: 0x001220A5
		public CodeSubDirectoriesCollection() : base(StringComparer.OrdinalIgnoreCase)
		{
		}

		// Token: 0x170017B3 RID: 6067
		// (get) Token: 0x06005355 RID: 21333 RVA: 0x00124B5C File Offset: 0x00122D5C
		protected override ConfigurationPropertyCollection Properties
		{
			get
			{
				return CodeSubDirectoriesCollection._properties;
			}
		}

		// Token: 0x170017B4 RID: 6068
		public CodeSubDirectory this[int index]
		{
			get
			{
				return (CodeSubDirectory)base.BaseGet(index);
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

		// Token: 0x06005358 RID: 21336 RVA: 0x00117BE4 File Offset: 0x00115DE4
		public void Add(CodeSubDirectory codeSubDirectory)
		{
			this.BaseAdd(codeSubDirectory);
		}

		// Token: 0x06005359 RID: 21337 RVA: 0x00117C13 File Offset: 0x00115E13
		public void Clear()
		{
			base.BaseClear();
		}

		// Token: 0x0600535A RID: 21338 RVA: 0x00117BED File Offset: 0x00115DED
		public void Remove(string directoryName)
		{
			base.BaseRemove(directoryName);
		}

		// Token: 0x0600535B RID: 21339 RVA: 0x00117BF6 File Offset: 0x00115DF6
		public void RemoveAt(int index)
		{
			base.BaseRemoveAt(index);
		}

		// Token: 0x170017B5 RID: 6069
		// (get) Token: 0x0600535C RID: 21340 RVA: 0x0000782E File Offset: 0x00005A2E
		public override ConfigurationElementCollectionType CollectionType
		{
			get
			{
				return ConfigurationElementCollectionType.BasicMap;
			}
		}

		// Token: 0x0600535D RID: 21341 RVA: 0x00124B71 File Offset: 0x00122D71
		protected override ConfigurationElement CreateNewElement()
		{
			return new CodeSubDirectory();
		}

		// Token: 0x170017B6 RID: 6070
		// (get) Token: 0x0600535E RID: 21342 RVA: 0x00124B78 File Offset: 0x00122D78
		protected override string ElementName
		{
			get
			{
				return "add";
			}
		}

		// Token: 0x0600535F RID: 21343 RVA: 0x00124B7F File Offset: 0x00122D7F
		protected override object GetElementKey(ConfigurationElement element)
		{
			return ((CodeSubDirectory)element).DirectoryName;
		}

		// Token: 0x06005360 RID: 21344 RVA: 0x00124B8C File Offset: 0x00122D8C
		internal void EnsureRuntimeValidation()
		{
			if (this._didRuntimeValidation)
			{
				return;
			}
			foreach (object obj in this)
			{
				CodeSubDirectory codeSubDirectory = (CodeSubDirectory)obj;
				codeSubDirectory.DoRuntimeValidation();
			}
			this._didRuntimeValidation = true;
		}

		// Token: 0x04002BDE RID: 11230
		private static ConfigurationPropertyCollection _properties = new ConfigurationPropertyCollection();

		// Token: 0x04002BDF RID: 11231
		private bool _didRuntimeValidation;
	}
}
