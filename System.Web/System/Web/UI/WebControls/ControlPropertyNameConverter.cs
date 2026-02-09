using System;
using System.Collections;
using System.ComponentModel;
using System.ComponentModel.Design;

namespace System.Web.UI.WebControls
{
	// Token: 0x0200036D RID: 877
	public class ControlPropertyNameConverter : StringConverter
	{
		// Token: 0x06002870 RID: 10352 RVA: 0x00082B5C File Offset: 0x00080D5C
		private string[] GetPropertyNames(Control control)
		{
			ArrayList arrayList = new ArrayList();
			PropertyDescriptorCollection properties = TypeDescriptor.GetProperties(control.GetType());
			foreach (object obj in properties)
			{
				PropertyDescriptor propertyDescriptor = (PropertyDescriptor)obj;
				arrayList.Add(propertyDescriptor.Name);
			}
			arrayList.Sort(Comparer.Default);
			return (string[])arrayList.ToArray(typeof(string));
		}

		// Token: 0x06002871 RID: 10353 RVA: 0x00082BEC File Offset: 0x00080DEC
		public override TypeConverter.StandardValuesCollection GetStandardValues(ITypeDescriptorContext context)
		{
			if (context == null)
			{
				return null;
			}
			ControlParameter controlParameter = (ControlParameter)context.Instance;
			string controlID = controlParameter.ControlID;
			if (string.IsNullOrEmpty(controlID))
			{
				return null;
			}
			IDesignerHost designerHost = (IDesignerHost)context.GetService(typeof(IDesignerHost));
			if (designerHost == null)
			{
				return null;
			}
			ComponentCollection components = designerHost.Container.Components;
			Control control = components[controlID] as Control;
			if (control == null)
			{
				return null;
			}
			string[] propertyNames = this.GetPropertyNames(control);
			return new TypeConverter.StandardValuesCollection(propertyNames);
		}

		// Token: 0x06002872 RID: 10354 RVA: 0x0000782E File Offset: 0x00005A2E
		public override bool GetStandardValuesExclusive(ITypeDescriptorContext context)
		{
			return false;
		}

		// Token: 0x06002873 RID: 10355 RVA: 0x00082B4E File Offset: 0x00080D4E
		public override bool GetStandardValuesSupported(ITypeDescriptorContext context)
		{
			return context != null;
		}
	}
}
