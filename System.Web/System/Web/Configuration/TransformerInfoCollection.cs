using System;
using System.Collections;
using System.Configuration;
using System.Web.UI.WebControls.WebParts;

namespace System.Web.Configuration
{
	// Token: 0x02000763 RID: 1891
	[ConfigurationCollection(typeof(TransformerInfo))]
	public sealed class TransformerInfoCollection : ConfigurationElementCollection
	{
		// Token: 0x17001AB3 RID: 6835
		// (get) Token: 0x06005B31 RID: 23345 RVA: 0x0013C815 File Offset: 0x0013AA15
		protected override ConfigurationPropertyCollection Properties
		{
			get
			{
				return TransformerInfoCollection._properties;
			}
		}

		// Token: 0x17001AB4 RID: 6836
		public TransformerInfo this[int index]
		{
			get
			{
				return (TransformerInfo)base.BaseGet(index);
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

		// Token: 0x06005B34 RID: 23348 RVA: 0x00117BE4 File Offset: 0x00115DE4
		public void Add(TransformerInfo transformerInfo)
		{
			this.BaseAdd(transformerInfo);
		}

		// Token: 0x06005B35 RID: 23349 RVA: 0x00117C13 File Offset: 0x00115E13
		public void Clear()
		{
			base.BaseClear();
		}

		// Token: 0x06005B36 RID: 23350 RVA: 0x0013C82A File Offset: 0x0013AA2A
		protected override ConfigurationElement CreateNewElement()
		{
			return new TransformerInfo();
		}

		// Token: 0x06005B37 RID: 23351 RVA: 0x00117BED File Offset: 0x00115DED
		public void Remove(string s)
		{
			base.BaseRemove(s);
		}

		// Token: 0x06005B38 RID: 23352 RVA: 0x00117BF6 File Offset: 0x00115DF6
		public void RemoveAt(int index)
		{
			base.BaseRemoveAt(index);
		}

		// Token: 0x06005B39 RID: 23353 RVA: 0x0013C831 File Offset: 0x0013AA31
		protected override object GetElementKey(ConfigurationElement element)
		{
			return ((TransformerInfo)element).Name;
		}

		// Token: 0x06005B3A RID: 23354 RVA: 0x0013C840 File Offset: 0x0013AA40
		internal Hashtable GetTransformerEntries()
		{
			if (this._transformerEntries == null)
			{
				lock (this)
				{
					if (this._transformerEntries == null)
					{
						this._transformerEntries = new Hashtable(StringComparer.OrdinalIgnoreCase);
						foreach (object obj in this)
						{
							TransformerInfo transformerInfo = (TransformerInfo)obj;
							Type type = ConfigUtil.GetType(transformerInfo.Type, "type", transformerInfo);
							if (!type.IsSubclassOf(typeof(WebPartTransformer)))
							{
								throw new ConfigurationErrorsException(SR.GetString("Type_doesnt_inherit_from_type", new object[]
								{
									transformerInfo.Type,
									typeof(WebPartTransformer).FullName
								}), transformerInfo.ElementInformation.Properties["type"].Source, transformerInfo.ElementInformation.Properties["type"].LineNumber);
							}
							Type consumerType;
							Type providerType;
							try
							{
								consumerType = WebPartTransformerAttribute.GetConsumerType(type);
								providerType = WebPartTransformerAttribute.GetProviderType(type);
							}
							catch (Exception ex)
							{
								throw new ConfigurationErrorsException(SR.GetString("Transformer_attribute_error", new object[]
								{
									ex.Message
								}), ex, transformerInfo.ElementInformation.Properties["type"].Source, transformerInfo.ElementInformation.Properties["type"].LineNumber);
							}
							if (this._transformerEntries.Count != 0)
							{
								foreach (object obj2 in this._transformerEntries)
								{
									DictionaryEntry dictionaryEntry = (DictionaryEntry)obj2;
									Type transformerType = (Type)dictionaryEntry.Value;
									Type consumerType2 = WebPartTransformerAttribute.GetConsumerType(transformerType);
									Type providerType2 = WebPartTransformerAttribute.GetProviderType(transformerType);
									if (consumerType == consumerType2 && providerType == providerType2)
									{
										throw new ConfigurationErrorsException(SR.GetString("Transformer_types_already_added", new object[]
										{
											(string)dictionaryEntry.Key,
											transformerInfo.Name
										}), transformerInfo.ElementInformation.Properties["type"].Source, transformerInfo.ElementInformation.Properties["type"].LineNumber);
									}
								}
							}
							this._transformerEntries[transformerInfo.Name] = type;
						}
					}
				}
			}
			return this._transformerEntries;
		}

		// Token: 0x04003025 RID: 12325
		private static ConfigurationPropertyCollection _properties = new ConfigurationPropertyCollection();

		// Token: 0x04003026 RID: 12326
		private Hashtable _transformerEntries;
	}
}
