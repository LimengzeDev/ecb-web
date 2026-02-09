using System;
using System.Collections;
using System.Configuration;
using System.Web.UI;

namespace System.Web.Configuration
{
	// Token: 0x0200071A RID: 1818
	[ConfigurationCollection(typeof(NamespaceInfo))]
	public sealed class NamespaceCollection : ConfigurationElementCollection
	{
		// Token: 0x06005790 RID: 22416 RVA: 0x00132D2E File Offset: 0x00130F2E
		static NamespaceCollection()
		{
			NamespaceCollection._properties = new ConfigurationPropertyCollection();
			NamespaceCollection._properties.Add(NamespaceCollection._propAutoImportVBNamespace);
		}

		// Token: 0x1700193D RID: 6461
		// (get) Token: 0x06005791 RID: 22417 RVA: 0x00132D69 File Offset: 0x00130F69
		protected override ConfigurationPropertyCollection Properties
		{
			get
			{
				return NamespaceCollection._properties;
			}
		}

		// Token: 0x1700193E RID: 6462
		// (get) Token: 0x06005792 RID: 22418 RVA: 0x00132D70 File Offset: 0x00130F70
		// (set) Token: 0x06005793 RID: 22419 RVA: 0x00132D82 File Offset: 0x00130F82
		[ConfigurationProperty("autoImportVBNamespace", DefaultValue = true)]
		public bool AutoImportVBNamespace
		{
			get
			{
				return (bool)base[NamespaceCollection._propAutoImportVBNamespace];
			}
			set
			{
				base[NamespaceCollection._propAutoImportVBNamespace] = value;
			}
		}

		// Token: 0x1700193F RID: 6463
		public NamespaceInfo this[int index]
		{
			get
			{
				return (NamespaceInfo)base.BaseGet(index);
			}
			set
			{
				if (base.BaseGet(index) != null)
				{
					base.BaseRemoveAt(index);
				}
				this.BaseAdd(index, value);
				this._namespaceEntries = null;
			}
		}

		// Token: 0x06005796 RID: 22422 RVA: 0x00132DC4 File Offset: 0x00130FC4
		public void Add(NamespaceInfo namespaceInformation)
		{
			this.BaseAdd(namespaceInformation);
			this._namespaceEntries = null;
		}

		// Token: 0x06005797 RID: 22423 RVA: 0x00132DD4 File Offset: 0x00130FD4
		public void Remove(string s)
		{
			base.BaseRemove(s);
			this._namespaceEntries = null;
		}

		// Token: 0x06005798 RID: 22424 RVA: 0x00132DE4 File Offset: 0x00130FE4
		public void RemoveAt(int index)
		{
			base.BaseRemoveAt(index);
			this._namespaceEntries = null;
		}

		// Token: 0x06005799 RID: 22425 RVA: 0x00132DF4 File Offset: 0x00130FF4
		protected override ConfigurationElement CreateNewElement()
		{
			return new NamespaceInfo();
		}

		// Token: 0x0600579A RID: 22426 RVA: 0x00132DFB File Offset: 0x00130FFB
		protected override object GetElementKey(ConfigurationElement element)
		{
			return ((NamespaceInfo)element).Namespace;
		}

		// Token: 0x0600579B RID: 22427 RVA: 0x00132E08 File Offset: 0x00131008
		public void Clear()
		{
			base.BaseClear();
			this._namespaceEntries = null;
		}

		// Token: 0x17001940 RID: 6464
		// (get) Token: 0x0600579C RID: 22428 RVA: 0x00132E18 File Offset: 0x00131018
		internal Hashtable NamespaceEntries
		{
			get
			{
				if (this._namespaceEntries == null)
				{
					lock (this)
					{
						if (this._namespaceEntries == null)
						{
							this._namespaceEntries = new Hashtable(StringComparer.OrdinalIgnoreCase);
							foreach (object obj in this)
							{
								NamespaceInfo namespaceInfo = (NamespaceInfo)obj;
								NamespaceEntry namespaceEntry = new NamespaceEntry();
								namespaceEntry.Namespace = namespaceInfo.Namespace;
								namespaceEntry.Line = namespaceInfo.ElementInformation.Properties["namespace"].LineNumber;
								namespaceEntry.VirtualPath = namespaceInfo.ElementInformation.Properties["namespace"].Source;
								if (namespaceEntry.Line == 0)
								{
									namespaceEntry.Line = 1;
								}
								this._namespaceEntries[namespaceInfo.Namespace] = namespaceEntry;
							}
						}
					}
				}
				return this._namespaceEntries;
			}
		}

		// Token: 0x04002E8F RID: 11919
		private static ConfigurationPropertyCollection _properties;

		// Token: 0x04002E90 RID: 11920
		private static readonly ConfigurationProperty _propAutoImportVBNamespace = new ConfigurationProperty("autoImportVBNamespace", typeof(bool), true, ConfigurationPropertyOptions.None);

		// Token: 0x04002E91 RID: 11921
		private Hashtable _namespaceEntries;
	}
}
