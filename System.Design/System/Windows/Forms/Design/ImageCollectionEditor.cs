using System;
using System.Collections;
using System.ComponentModel;
using System.ComponentModel.Design;
using System.Design;
using System.Drawing.Design;

namespace System.Windows.Forms.Design
{
	// Token: 0x020002F1 RID: 753
	internal class ImageCollectionEditor : CollectionEditor
	{
		// Token: 0x06001E13 RID: 7699 RVA: 0x00023ACB File Offset: 0x00021CCB
		public ImageCollectionEditor(Type type) : base(type)
		{
		}

		// Token: 0x06001E14 RID: 7700 RVA: 0x000B66F0 File Offset: 0x000B48F0
		protected override string GetDisplayText(object value)
		{
			if (value == null)
			{
				return string.Empty;
			}
			PropertyDescriptor propertyDescriptor = TypeDescriptor.GetProperties(value)["Name"];
			string text;
			if (propertyDescriptor != null)
			{
				text = (string)propertyDescriptor.GetValue(value);
				if (text != null && text.Length > 0)
				{
					return text;
				}
			}
			if (value is ImageListImage)
			{
				value = ((ImageListImage)value).Image;
			}
			text = TypeDescriptor.GetConverter(value).ConvertToString(value);
			if (text == null || text.Length == 0)
			{
				text = value.GetType().Name;
			}
			return text;
		}

		// Token: 0x06001E15 RID: 7701 RVA: 0x000B6770 File Offset: 0x000B4970
		protected override object CreateInstance(Type type)
		{
			UITypeEditor uitypeEditor = (UITypeEditor)TypeDescriptor.GetEditor(typeof(ImageListImage), typeof(UITypeEditor));
			return uitypeEditor.EditValue(base.Context, null);
		}

		// Token: 0x06001E16 RID: 7702 RVA: 0x000B67AC File Offset: 0x000B49AC
		protected override CollectionEditor.CollectionForm CreateCollectionForm()
		{
			CollectionEditor.CollectionForm collectionForm = base.CreateCollectionForm();
			collectionForm.Text = SR.GetString("ImageCollectionEditorFormText");
			return collectionForm;
		}

		// Token: 0x06001E17 RID: 7703 RVA: 0x000B67D4 File Offset: 0x000B49D4
		protected override IList GetObjectsFromInstance(object instance)
		{
			ArrayList arrayList = instance as ArrayList;
			if (arrayList != null)
			{
				return arrayList;
			}
			return null;
		}
	}
}
