using System;
using System.Collections;
using System.Globalization;
using System.Resources;

namespace System.Web.Compilation
{
	// Token: 0x02000844 RID: 2116
	internal class DefaultImplicitResourceProvider : IImplicitResourceProvider
	{
		// Token: 0x060064A5 RID: 25765 RVA: 0x00160716 File Offset: 0x0015E916
		internal DefaultImplicitResourceProvider(IResourceProvider resourceProvider)
		{
			this._resourceProvider = resourceProvider;
		}

		// Token: 0x060064A6 RID: 25766 RVA: 0x00160728 File Offset: 0x0015E928
		public virtual object GetObject(ImplicitResourceKey entry, CultureInfo culture)
		{
			string resourceKey = DefaultImplicitResourceProvider.ConstructFullKey(entry);
			return this._resourceProvider.GetObject(resourceKey, culture);
		}

		// Token: 0x060064A7 RID: 25767 RVA: 0x00160749 File Offset: 0x0015E949
		public virtual ICollection GetImplicitResourceKeys(string keyPrefix)
		{
			this.EnsureGetPageResources();
			if (this._implicitResources == null)
			{
				return null;
			}
			return (ICollection)this._implicitResources[keyPrefix];
		}

		// Token: 0x060064A8 RID: 25768 RVA: 0x0016076C File Offset: 0x0015E96C
		internal void EnsureGetPageResources()
		{
			if (this._attemptedGetPageResources)
			{
				return;
			}
			this._attemptedGetPageResources = true;
			IResourceReader resourceReader = this._resourceProvider.ResourceReader;
			if (resourceReader == null)
			{
				return;
			}
			this._implicitResources = new Hashtable(StringComparer.OrdinalIgnoreCase);
			foreach (object obj in resourceReader)
			{
				ImplicitResourceKey implicitResourceKey = DefaultImplicitResourceProvider.ParseFullKey((string)((DictionaryEntry)obj).Key);
				if (implicitResourceKey != null)
				{
					ArrayList arrayList = (ArrayList)this._implicitResources[implicitResourceKey.KeyPrefix];
					if (arrayList == null)
					{
						arrayList = new ArrayList();
						this._implicitResources[implicitResourceKey.KeyPrefix] = arrayList;
					}
					arrayList.Add(implicitResourceKey);
				}
			}
		}

		// Token: 0x060064A9 RID: 25769 RVA: 0x00160840 File Offset: 0x0015EA40
		private static ImplicitResourceKey ParseFullKey(string key)
		{
			string filter = string.Empty;
			if (key.IndexOf(':') > 0)
			{
				string[] array = key.Split(new char[]
				{
					':'
				});
				if (array.Length > 2)
				{
					return null;
				}
				filter = array[0];
				key = array[1];
			}
			int num = key.IndexOf('.');
			if (num <= 0)
			{
				return null;
			}
			string keyPrefix = key.Substring(0, num);
			string property = key.Substring(num + 1);
			return new ImplicitResourceKey
			{
				Filter = filter,
				KeyPrefix = keyPrefix,
				Property = property
			};
		}

		// Token: 0x060064AA RID: 25770 RVA: 0x001608C8 File Offset: 0x0015EAC8
		private static string ConstructFullKey(ImplicitResourceKey entry)
		{
			string text = entry.KeyPrefix + "." + entry.Property;
			if (entry.Filter.Length > 0)
			{
				text = entry.Filter + ":" + text;
			}
			return text;
		}

		// Token: 0x040033EE RID: 13294
		private IResourceProvider _resourceProvider;

		// Token: 0x040033EF RID: 13295
		private IDictionary _implicitResources;

		// Token: 0x040033F0 RID: 13296
		private bool _attemptedGetPageResources;
	}
}
