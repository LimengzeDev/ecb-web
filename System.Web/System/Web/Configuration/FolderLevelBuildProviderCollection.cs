using System;
using System.Collections.Generic;
using System.Configuration;
using System.Web.Compilation;

namespace System.Web.Configuration
{
	// Token: 0x020006DB RID: 1755
	[ConfigurationCollection(typeof(FolderLevelBuildProvider))]
	public sealed class FolderLevelBuildProviderCollection : ConfigurationElementCollection
	{
		// Token: 0x06005477 RID: 21623 RVA: 0x00123EA5 File Offset: 0x001220A5
		public FolderLevelBuildProviderCollection() : base(StringComparer.OrdinalIgnoreCase)
		{
		}

		// Token: 0x1700180E RID: 6158
		// (get) Token: 0x06005478 RID: 21624 RVA: 0x00127C58 File Offset: 0x00125E58
		protected override ConfigurationPropertyCollection Properties
		{
			get
			{
				return FolderLevelBuildProviderCollection._properties;
			}
		}

		// Token: 0x1700180F RID: 6159
		public BuildProvider this[string name]
		{
			get
			{
				return (BuildProvider)base.BaseGet(name);
			}
		}

		// Token: 0x17001810 RID: 6160
		public FolderLevelBuildProvider this[int index]
		{
			get
			{
				return (FolderLevelBuildProvider)base.BaseGet(index);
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

		// Token: 0x0600547C RID: 21628 RVA: 0x00117BE4 File Offset: 0x00115DE4
		public void Add(FolderLevelBuildProvider buildProvider)
		{
			this.BaseAdd(buildProvider);
		}

		// Token: 0x0600547D RID: 21629 RVA: 0x00117BED File Offset: 0x00115DED
		public void Remove(string name)
		{
			base.BaseRemove(name);
		}

		// Token: 0x0600547E RID: 21630 RVA: 0x00117BF6 File Offset: 0x00115DF6
		public void RemoveAt(int index)
		{
			base.BaseRemoveAt(index);
		}

		// Token: 0x0600547F RID: 21631 RVA: 0x00117C13 File Offset: 0x00115E13
		public void Clear()
		{
			base.BaseClear();
		}

		// Token: 0x06005480 RID: 21632 RVA: 0x00127C6D File Offset: 0x00125E6D
		protected override ConfigurationElement CreateNewElement()
		{
			return new FolderLevelBuildProvider();
		}

		// Token: 0x06005481 RID: 21633 RVA: 0x00127C74 File Offset: 0x00125E74
		protected override object GetElementKey(ConfigurationElement element)
		{
			return ((FolderLevelBuildProvider)element).Name;
		}

		// Token: 0x06005482 RID: 21634 RVA: 0x00127C84 File Offset: 0x00125E84
		private void AddMapping(FolderLevelBuildProviderAppliesTo appliesTo, Type buildProviderType)
		{
			if (this._buildProviderMappings == null)
			{
				this._buildProviderMappings = new Dictionary<FolderLevelBuildProviderAppliesTo, List<Type>>();
			}
			if (this._buildProviderTypes == null)
			{
				this._buildProviderTypes = new HashSet<Type>();
			}
			List<Type> list = null;
			if (!this._buildProviderMappings.TryGetValue(appliesTo, out list))
			{
				list = new List<Type>();
				this._buildProviderMappings.Add(appliesTo, list);
			}
			list.Add(buildProviderType);
			this._buildProviderTypes.Add(buildProviderType);
		}

		// Token: 0x06005483 RID: 21635 RVA: 0x00127CF0 File Offset: 0x00125EF0
		internal List<Type> GetBuildProviderTypes(FolderLevelBuildProviderAppliesTo appliesTo)
		{
			this.EnsureFolderLevelBuildProvidersInitialized();
			List<Type> list = new List<Type>();
			if (this._buildProviderMappings != null)
			{
				foreach (KeyValuePair<FolderLevelBuildProviderAppliesTo, List<Type>> keyValuePair in this._buildProviderMappings)
				{
					if ((keyValuePair.Key & appliesTo) != FolderLevelBuildProviderAppliesTo.None)
					{
						list.AddRange(keyValuePair.Value);
					}
				}
			}
			return list;
		}

		// Token: 0x06005484 RID: 21636 RVA: 0x00127D6C File Offset: 0x00125F6C
		internal bool IsFolderLevelBuildProvider(Type t)
		{
			this.EnsureFolderLevelBuildProvidersInitialized();
			return this._buildProviderTypes != null && this._buildProviderTypes.Contains(t);
		}

		// Token: 0x06005485 RID: 21637 RVA: 0x00127D8C File Offset: 0x00125F8C
		private void EnsureFolderLevelBuildProvidersInitialized()
		{
			if (!this._folderLevelBuildProviderTypesSet)
			{
				lock (this)
				{
					if (!this._folderLevelBuildProviderTypesSet)
					{
						foreach (object obj in this)
						{
							FolderLevelBuildProvider folderLevelBuildProvider = (FolderLevelBuildProvider)obj;
							this.AddMapping(folderLevelBuildProvider.AppliesToInternal, folderLevelBuildProvider.TypeInternal);
						}
						this._folderLevelBuildProviderTypesSet = true;
					}
				}
			}
		}

		// Token: 0x04002C52 RID: 11346
		private static ConfigurationPropertyCollection _properties = new ConfigurationPropertyCollection();

		// Token: 0x04002C53 RID: 11347
		private Dictionary<FolderLevelBuildProviderAppliesTo, List<Type>> _buildProviderMappings;

		// Token: 0x04002C54 RID: 11348
		private HashSet<Type> _buildProviderTypes;

		// Token: 0x04002C55 RID: 11349
		private bool _folderLevelBuildProviderTypesSet;
	}
}
