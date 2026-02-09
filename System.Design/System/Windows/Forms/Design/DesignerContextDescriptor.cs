using System;
using System.ComponentModel;
using System.ComponentModel.Design;
using System.Design;
using System.Drawing;
using System.Drawing.Design;
using System.Runtime.InteropServices;

namespace System.Windows.Forms.Design
{
	// Token: 0x020002D4 RID: 724
	internal class DesignerContextDescriptor : IWindowsFormsEditorService, ITypeDescriptorContext, IServiceProvider
	{
		// Token: 0x06001CC0 RID: 7360 RVA: 0x000AD8E0 File Offset: 0x000ABAE0
		public DesignerContextDescriptor(Component component, PropertyDescriptor imageProperty, IDesignerHost host)
		{
			this._component = component;
			this._propertyDescriptor = imageProperty;
			this._host = host;
		}

		// Token: 0x06001CC1 RID: 7361 RVA: 0x000AD900 File Offset: 0x000ABB00
		public Image OpenImageCollection()
		{
			object value = this._propertyDescriptor.GetValue(this._component);
			if (this._propertyDescriptor != null)
			{
				Image image = null;
				UITypeEditor uitypeEditor = this._propertyDescriptor.GetEditor(typeof(UITypeEditor)) as UITypeEditor;
				if (uitypeEditor != null)
				{
					image = (Image)uitypeEditor.EditValue(this, this, value);
				}
				if (image != null)
				{
					return image;
				}
			}
			return (Image)value;
		}

		// Token: 0x17000629 RID: 1577
		// (get) Token: 0x06001CC2 RID: 7362 RVA: 0x00003598 File Offset: 0x00001798
		IContainer ITypeDescriptorContext.Container
		{
			get
			{
				return null;
			}
		}

		// Token: 0x1700062A RID: 1578
		// (get) Token: 0x06001CC3 RID: 7363 RVA: 0x000AD961 File Offset: 0x000ABB61
		object ITypeDescriptorContext.Instance
		{
			get
			{
				return this._component;
			}
		}

		// Token: 0x1700062B RID: 1579
		// (get) Token: 0x06001CC4 RID: 7364 RVA: 0x000AD969 File Offset: 0x000ABB69
		PropertyDescriptor ITypeDescriptorContext.PropertyDescriptor
		{
			get
			{
				return this._propertyDescriptor;
			}
		}

		// Token: 0x06001CC5 RID: 7365 RVA: 0x00003937 File Offset: 0x00001B37
		void ITypeDescriptorContext.OnComponentChanged()
		{
		}

		// Token: 0x06001CC6 RID: 7366 RVA: 0x00004443 File Offset: 0x00002643
		bool ITypeDescriptorContext.OnComponentChanging()
		{
			return false;
		}

		// Token: 0x06001CC7 RID: 7367 RVA: 0x000AD971 File Offset: 0x000ABB71
		object IServiceProvider.GetService(Type serviceType)
		{
			if (serviceType == typeof(IWindowsFormsEditorService))
			{
				return this;
			}
			return this._host.GetService(serviceType);
		}

		// Token: 0x06001CC8 RID: 7368 RVA: 0x00003937 File Offset: 0x00001B37
		void IWindowsFormsEditorService.CloseDropDown()
		{
		}

		// Token: 0x06001CC9 RID: 7369 RVA: 0x00003937 File Offset: 0x00001B37
		void IWindowsFormsEditorService.DropDownControl(Control control)
		{
		}

		// Token: 0x06001CCA RID: 7370 RVA: 0x000AD994 File Offset: 0x000ABB94
		DialogResult IWindowsFormsEditorService.ShowDialog(Form dialog)
		{
			IntPtr focus = UnsafeNativeMethods.GetFocus();
			IUIService iuiservice = (IUIService)((IServiceProvider)this).GetService(typeof(IUIService));
			DialogResult result;
			if (iuiservice != null)
			{
				result = iuiservice.ShowDialog(dialog);
			}
			else
			{
				result = dialog.ShowDialog(this._component as IWin32Window);
			}
			if (focus != IntPtr.Zero)
			{
				UnsafeNativeMethods.SetFocus(new HandleRef(null, focus));
			}
			return result;
		}

		// Token: 0x0400170F RID: 5903
		private Component _component;

		// Token: 0x04001710 RID: 5904
		private PropertyDescriptor _propertyDescriptor;

		// Token: 0x04001711 RID: 5905
		private IDesignerHost _host;
	}
}
