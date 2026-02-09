using System;
using System.Configuration;
using System.Globalization;

namespace System.Web.Configuration
{
	// Token: 0x020006CC RID: 1740
	[ConfigurationCollection(typeof(CustomError), AddItemName = "error", CollectionType = ConfigurationElementCollectionType.BasicMap)]
	public sealed class CustomErrorCollection : ConfigurationElementCollection
	{
		// Token: 0x170017E8 RID: 6120
		// (get) Token: 0x060053E8 RID: 21480 RVA: 0x00126924 File Offset: 0x00124B24
		protected override ConfigurationPropertyCollection Properties
		{
			get
			{
				return CustomErrorCollection._properties;
			}
		}

		// Token: 0x170017E9 RID: 6121
		// (get) Token: 0x060053E9 RID: 21481 RVA: 0x0012692C File Offset: 0x00124B2C
		public string[] AllKeys
		{
			get
			{
				object[] array = base.BaseGetAllKeys();
				string[] array2 = new string[array.Length];
				for (int i = 0; i < array.Length; i++)
				{
					array2[i] = ((int)array[i]).ToString(CultureInfo.InvariantCulture);
				}
				return array2;
			}
		}

		// Token: 0x170017EA RID: 6122
		public CustomError this[string statusCode]
		{
			get
			{
				return (CustomError)base.BaseGet(int.Parse(statusCode, CultureInfo.InvariantCulture));
			}
		}

		// Token: 0x170017EB RID: 6123
		public CustomError this[int index]
		{
			get
			{
				return (CustomError)base.BaseGet(index);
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

		// Token: 0x060053ED RID: 21485 RVA: 0x0012699B File Offset: 0x00124B9B
		protected override ConfigurationElement CreateNewElement()
		{
			return new CustomError();
		}

		// Token: 0x060053EE RID: 21486 RVA: 0x001269A2 File Offset: 0x00124BA2
		protected override object GetElementKey(ConfigurationElement element)
		{
			return ((CustomError)element).StatusCode;
		}

		// Token: 0x170017EC RID: 6124
		// (get) Token: 0x060053EF RID: 21487 RVA: 0x001269B4 File Offset: 0x00124BB4
		protected override string ElementName
		{
			get
			{
				return "error";
			}
		}

		// Token: 0x170017ED RID: 6125
		// (get) Token: 0x060053F0 RID: 21488 RVA: 0x0000782E File Offset: 0x00005A2E
		public override ConfigurationElementCollectionType CollectionType
		{
			get
			{
				return ConfigurationElementCollectionType.BasicMap;
			}
		}

		// Token: 0x060053F1 RID: 21489 RVA: 0x00117BE4 File Offset: 0x00115DE4
		public void Add(CustomError customError)
		{
			this.BaseAdd(customError);
		}

		// Token: 0x060053F2 RID: 21490 RVA: 0x00117C13 File Offset: 0x00115E13
		public void Clear()
		{
			base.BaseClear();
		}

		// Token: 0x060053F3 RID: 21491 RVA: 0x0012698D File Offset: 0x00124B8D
		public CustomError Get(int index)
		{
			return (CustomError)base.BaseGet(index);
		}

		// Token: 0x060053F4 RID: 21492 RVA: 0x00126970 File Offset: 0x00124B70
		public CustomError Get(string statusCode)
		{
			return (CustomError)base.BaseGet(int.Parse(statusCode, CultureInfo.InvariantCulture));
		}

		// Token: 0x060053F5 RID: 21493 RVA: 0x001269BC File Offset: 0x00124BBC
		public string GetKey(int index)
		{
			return ((int)base.BaseGetKey(index)).ToString(CultureInfo.InvariantCulture);
		}

		// Token: 0x060053F6 RID: 21494 RVA: 0x001269E2 File Offset: 0x00124BE2
		public void Remove(string statusCode)
		{
			base.BaseRemove(int.Parse(statusCode, CultureInfo.InvariantCulture));
		}

		// Token: 0x060053F7 RID: 21495 RVA: 0x00117BF6 File Offset: 0x00115DF6
		public void RemoveAt(int index)
		{
			base.BaseRemoveAt(index);
		}

		// Token: 0x060053F8 RID: 21496 RVA: 0x001269FA File Offset: 0x00124BFA
		public void Set(CustomError customError)
		{
			base.BaseAdd(customError, false);
		}

		// Token: 0x04002C21 RID: 11297
		private static ConfigurationPropertyCollection _properties = new ConfigurationPropertyCollection();
	}
}
