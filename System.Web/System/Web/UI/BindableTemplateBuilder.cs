using System;
using System.Collections;
using System.Collections.Specialized;
using System.ComponentModel.Design;
using System.Web.Util;

namespace System.Web.UI
{
	// Token: 0x0200024A RID: 586
	public sealed class BindableTemplateBuilder : TemplateBuilder, IBindableTemplate, ITemplate
	{
		// Token: 0x06001B0D RID: 6925 RVA: 0x00054E9C File Offset: 0x0005309C
		private IOrderedDictionary ExtractTemplateValuesMethod(Control container)
		{
			OrderedDictionary orderedDictionary = new OrderedDictionary();
			if (this != null)
			{
				this.ExtractTemplateValuesRecursive(this.SubBuilders, orderedDictionary, container);
			}
			return orderedDictionary;
		}

		// Token: 0x06001B0E RID: 6926 RVA: 0x00054EC4 File Offset: 0x000530C4
		private void ExtractTemplateValuesRecursive(ArrayList subBuilders, OrderedDictionary table, Control container)
		{
			foreach (object obj in subBuilders)
			{
				ControlBuilder controlBuilder = obj as ControlBuilder;
				if (controlBuilder != null)
				{
					ICollection collection;
					if (!controlBuilder.HasFilteredBoundEntries)
					{
						collection = controlBuilder.BoundPropertyEntries;
					}
					else
					{
						ServiceContainer serviceContainer = new ServiceContainer();
						serviceContainer.AddService(typeof(IFilterResolutionService), controlBuilder.TemplateControl);
						try
						{
							controlBuilder.SetServiceProvider(serviceContainer);
							collection = controlBuilder.GetFilteredPropertyEntrySet(controlBuilder.BoundPropertyEntries);
						}
						finally
						{
							controlBuilder.SetServiceProvider(null);
						}
					}
					string strA = null;
					Control control = null;
					foreach (object obj2 in collection)
					{
						BoundPropertyEntry boundPropertyEntry = (BoundPropertyEntry)obj2;
						if (boundPropertyEntry.TwoWayBound)
						{
							bool flag = string.Compare(strA, boundPropertyEntry.ControlID, StringComparison.Ordinal) != 0;
							strA = boundPropertyEntry.ControlID;
							if (flag)
							{
								control = container.FindControl(boundPropertyEntry.ControlID);
								if (control == null || !boundPropertyEntry.ControlType.IsInstanceOfType(control))
								{
									continue;
								}
							}
							string propName;
							object target = PropertyMapper.LocatePropertyObject(control, boundPropertyEntry.Name, out propName, base.InDesigner);
							table[boundPropertyEntry.FieldName] = FastPropertyAccessor.GetProperty(target, propName, base.InDesigner);
						}
					}
					this.ExtractTemplateValuesRecursive(controlBuilder.SubBuilders, table, container);
				}
			}
		}

		// Token: 0x06001B0F RID: 6927 RVA: 0x00055088 File Offset: 0x00053288
		public IOrderedDictionary ExtractValues(Control container)
		{
			if (this._extractTemplateValuesMethod != null && !base.InDesigner)
			{
				return this._extractTemplateValuesMethod(container);
			}
			return new OrderedDictionary();
		}

		// Token: 0x06001B10 RID: 6928 RVA: 0x000550AC File Offset: 0x000532AC
		public override void OnAppendToParentBuilder(ControlBuilder parentBuilder)
		{
			base.OnAppendToParentBuilder(parentBuilder);
			if (base.HasTwoWayBoundProperties)
			{
				this._extractTemplateValuesMethod = new ExtractTemplateValuesMethod(this.ExtractTemplateValuesMethod);
			}
		}

		// Token: 0x0400187C RID: 6268
		private ExtractTemplateValuesMethod _extractTemplateValuesMethod;
	}
}
