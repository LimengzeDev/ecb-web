using System;
using System.ComponentModel.Design;

namespace Microsoft.Web.UI.WebControls.Design
{
	// Token: 0x02000044 RID: 68
	public class CssCollectionEditor : CollectionEditor
	{
		// Token: 0x06000405 RID: 1029 RVA: 0x00013A94 File Offset: 0x00012A94
		public CssCollectionEditor(Type type) : base(type)
		{
		}

		// Token: 0x06000406 RID: 1030 RVA: 0x00013AA8 File Offset: 0x00012AA8
		protected override Type[] CreateNewItemTypes()
		{
			return new Type[]
			{
				typeof(CssAttribute)
			};
		}

		// Token: 0x06000407 RID: 1031 RVA: 0x00013ACC File Offset: 0x00012ACC
		protected override Type CreateCollectionItemType()
		{
			return typeof(CssAttribute);
		}

		// Token: 0x06000408 RID: 1032 RVA: 0x00013AE4 File Offset: 0x00012AE4
		protected override object[] GetItems(object editValue)
		{
			if (editValue is CssCollection)
			{
				CssCollection cssCollection = (CssCollection)editValue;
				object[] array = new object[checked((uint)cssCollection.Keys.Count)];
				for (int i = 0; i < cssCollection.Keys.Count; i++)
				{
					string name = cssCollection.Keys[i];
					array[i] = new CssAttribute(name, cssCollection[name]);
				}
				return array;
			}
			return new object[0];
		}

		// Token: 0x06000409 RID: 1033 RVA: 0x00013B50 File Offset: 0x00012B50
		protected override object SetItems(object editValue, object[] value)
		{
			if (editValue is CssCollection)
			{
				CssCollection cssCollection = (CssCollection)editValue;
				cssCollection.Clear();
				foreach (CssAttribute cssAttribute in value)
				{
					if (cssAttribute.Attribute != string.Empty && cssAttribute.Value != string.Empty)
					{
						cssCollection.Add(cssAttribute.Attribute, cssAttribute.Value);
					}
				}
			}
			return editValue;
		}
	}
}
