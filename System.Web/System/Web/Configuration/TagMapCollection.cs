using System;
using System.Collections;
using System.Configuration;

namespace System.Web.Configuration
{
	// Token: 0x0200075B RID: 1883
	[ConfigurationCollection(typeof(TagMapInfo))]
	public sealed class TagMapCollection : ConfigurationElementCollection
	{
		// Token: 0x17001A96 RID: 6806
		// (get) Token: 0x06005AE1 RID: 23265 RVA: 0x0013BCF2 File Offset: 0x00139EF2
		protected override ConfigurationPropertyCollection Properties
		{
			get
			{
				return TagMapCollection._properties;
			}
		}

		// Token: 0x17001A97 RID: 6807
		public TagMapInfo this[int index]
		{
			get
			{
				return (TagMapInfo)base.BaseGet(index);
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

		// Token: 0x06005AE4 RID: 23268 RVA: 0x00117BE4 File Offset: 0x00115DE4
		public void Add(TagMapInfo tagMapInformation)
		{
			this.BaseAdd(tagMapInformation);
		}

		// Token: 0x06005AE5 RID: 23269 RVA: 0x001248DC File Offset: 0x00122ADC
		public void Remove(TagMapInfo tagMapInformation)
		{
			base.BaseRemove(this.GetElementKey(tagMapInformation));
		}

		// Token: 0x06005AE6 RID: 23270 RVA: 0x00117C13 File Offset: 0x00115E13
		public void Clear()
		{
			base.BaseClear();
		}

		// Token: 0x06005AE7 RID: 23271 RVA: 0x0013BD07 File Offset: 0x00139F07
		protected override ConfigurationElement CreateNewElement()
		{
			return new TagMapInfo();
		}

		// Token: 0x06005AE8 RID: 23272 RVA: 0x0013BD0E File Offset: 0x00139F0E
		protected override object GetElementKey(ConfigurationElement element)
		{
			return ((TagMapInfo)element).TagType;
		}

		// Token: 0x17001A98 RID: 6808
		// (get) Token: 0x06005AE9 RID: 23273 RVA: 0x0013BD1C File Offset: 0x00139F1C
		internal Hashtable TagTypeMappingInternal
		{
			get
			{
				if (this._tagMappings == null)
				{
					lock (this)
					{
						if (this._tagMappings == null)
						{
							Hashtable hashtable = new Hashtable(StringComparer.OrdinalIgnoreCase);
							foreach (object obj in this)
							{
								TagMapInfo tagMapInfo = (TagMapInfo)obj;
								Type type = ConfigUtil.GetType(tagMapInfo.TagType, "tagType", tagMapInfo);
								Type type2 = ConfigUtil.GetType(tagMapInfo.MappedTagType, "mappedTagType", tagMapInfo);
								if (!type.IsAssignableFrom(type2))
								{
									throw new ConfigurationErrorsException(SR.GetString("Mapped_type_must_inherit", new object[]
									{
										tagMapInfo.MappedTagType,
										tagMapInfo.TagType
									}), tagMapInfo.ElementInformation.Properties["mappedTagType"].Source, tagMapInfo.ElementInformation.Properties["mappedTagType"].LineNumber);
								}
								hashtable[type] = type2;
							}
							this._tagMappings = hashtable;
						}
					}
				}
				return this._tagMappings;
			}
		}

		// Token: 0x04003007 RID: 12295
		private static ConfigurationPropertyCollection _properties = new ConfigurationPropertyCollection();

		// Token: 0x04003008 RID: 12296
		private Hashtable _tagMappings;
	}
}
