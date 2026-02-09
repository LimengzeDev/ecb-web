using System;
using System.Configuration;
using System.Web.Util;

namespace System.Web.Configuration
{
	// Token: 0x020006C4 RID: 1732
	[ConfigurationCollection(typeof(Compiler), AddItemName = "compiler", CollectionType = ConfigurationElementCollectionType.BasicMap)]
	public sealed class CompilerCollection : ConfigurationElementCollection
	{
		// Token: 0x170017DE RID: 6110
		// (get) Token: 0x060053B7 RID: 21431 RVA: 0x0012637C File Offset: 0x0012457C
		protected override ConfigurationPropertyCollection Properties
		{
			get
			{
				return CompilerCollection._properties;
			}
		}

		// Token: 0x060053B8 RID: 21432 RVA: 0x00123EA5 File Offset: 0x001220A5
		public CompilerCollection() : base(StringComparer.OrdinalIgnoreCase)
		{
		}

		// Token: 0x170017DF RID: 6111
		// (get) Token: 0x060053B9 RID: 21433 RVA: 0x001248C1 File Offset: 0x00122AC1
		public string[] AllKeys
		{
			get
			{
				return StringUtil.ObjectArrayToStringArray(base.BaseGetAllKeys());
			}
		}

		// Token: 0x170017E0 RID: 6112
		public Compiler this[string language]
		{
			get
			{
				return (Compiler)base.BaseGet(language);
			}
		}

		// Token: 0x170017E1 RID: 6113
		public Compiler this[int index]
		{
			get
			{
				return (Compiler)base.BaseGet(index);
			}
		}

		// Token: 0x060053BC RID: 21436 RVA: 0x0012639F File Offset: 0x0012459F
		protected override ConfigurationElement CreateNewElement()
		{
			return new Compiler();
		}

		// Token: 0x060053BD RID: 21437 RVA: 0x001263A6 File Offset: 0x001245A6
		protected override object GetElementKey(ConfigurationElement element)
		{
			return ((Compiler)element).Language;
		}

		// Token: 0x170017E2 RID: 6114
		// (get) Token: 0x060053BE RID: 21438 RVA: 0x001263B3 File Offset: 0x001245B3
		protected override string ElementName
		{
			get
			{
				return "compiler";
			}
		}

		// Token: 0x170017E3 RID: 6115
		// (get) Token: 0x060053BF RID: 21439 RVA: 0x0000782E File Offset: 0x00005A2E
		public override ConfigurationElementCollectionType CollectionType
		{
			get
			{
				return ConfigurationElementCollectionType.BasicMap;
			}
		}

		// Token: 0x060053C0 RID: 21440 RVA: 0x00126391 File Offset: 0x00124591
		public Compiler Get(int index)
		{
			return (Compiler)base.BaseGet(index);
		}

		// Token: 0x060053C1 RID: 21441 RVA: 0x00126383 File Offset: 0x00124583
		public Compiler Get(string language)
		{
			return (Compiler)base.BaseGet(language);
		}

		// Token: 0x060053C2 RID: 21442 RVA: 0x001248CE File Offset: 0x00122ACE
		public string GetKey(int index)
		{
			return (string)base.BaseGetKey(index);
		}

		// Token: 0x04002C11 RID: 11281
		private static ConfigurationPropertyCollection _properties = new ConfigurationPropertyCollection();
	}
}
