using System;
using System.ComponentModel;
using System.ComponentModel.Design;
using System.Drawing;

namespace System.Windows.Forms.Design
{
	// Token: 0x02000338 RID: 824
	internal class StatusCommandUI
	{
		// Token: 0x0600207B RID: 8315 RVA: 0x000C5769 File Offset: 0x000C3969
		public StatusCommandUI(IServiceProvider provider)
		{
			this.serviceProvider = provider;
		}

		// Token: 0x170006E4 RID: 1764
		// (get) Token: 0x0600207C RID: 8316 RVA: 0x000C5778 File Offset: 0x000C3978
		private IMenuCommandService MenuService
		{
			get
			{
				if (this.menuService == null)
				{
					this.menuService = (IMenuCommandService)this.serviceProvider.GetService(typeof(IMenuCommandService));
				}
				return this.menuService;
			}
		}

		// Token: 0x170006E5 RID: 1765
		// (get) Token: 0x0600207D RID: 8317 RVA: 0x000C57A8 File Offset: 0x000C39A8
		private MenuCommand StatusRectCommand
		{
			get
			{
				if (this.statusRectCommand == null && this.MenuService != null)
				{
					this.statusRectCommand = this.MenuService.FindCommand(MenuCommands.SetStatusRectangle);
				}
				return this.statusRectCommand;
			}
		}

		// Token: 0x0600207E RID: 8318 RVA: 0x000C57D8 File Offset: 0x000C39D8
		public void SetStatusInformation(Component selectedComponent, Point location)
		{
			if (selectedComponent == null)
			{
				return;
			}
			Rectangle rectangle = Rectangle.Empty;
			Control control = selectedComponent as Control;
			if (control != null)
			{
				rectangle = control.Bounds;
			}
			else
			{
				PropertyDescriptor propertyDescriptor = TypeDescriptor.GetProperties(selectedComponent)["Bounds"];
				if (propertyDescriptor != null && typeof(Rectangle).IsAssignableFrom(propertyDescriptor.PropertyType))
				{
					rectangle = (Rectangle)propertyDescriptor.GetValue(selectedComponent);
				}
			}
			if (location != Point.Empty)
			{
				rectangle.X = location.X;
				rectangle.Y = location.Y;
			}
			if (this.StatusRectCommand != null)
			{
				this.StatusRectCommand.Invoke(rectangle);
			}
		}

		// Token: 0x0600207F RID: 8319 RVA: 0x000C587C File Offset: 0x000C3A7C
		public void SetStatusInformation(Component selectedComponent)
		{
			if (selectedComponent == null)
			{
				return;
			}
			Rectangle rectangle = Rectangle.Empty;
			Control control = selectedComponent as Control;
			if (control != null)
			{
				rectangle = control.Bounds;
			}
			else
			{
				PropertyDescriptor propertyDescriptor = TypeDescriptor.GetProperties(selectedComponent)["Bounds"];
				if (propertyDescriptor != null && typeof(Rectangle).IsAssignableFrom(propertyDescriptor.PropertyType))
				{
					rectangle = (Rectangle)propertyDescriptor.GetValue(selectedComponent);
				}
			}
			if (this.StatusRectCommand != null)
			{
				this.StatusRectCommand.Invoke(rectangle);
			}
		}

		// Token: 0x06002080 RID: 8320 RVA: 0x000C58F7 File Offset: 0x000C3AF7
		public void SetStatusInformation(Rectangle bounds)
		{
			if (this.StatusRectCommand != null)
			{
				this.StatusRectCommand.Invoke(bounds);
			}
		}

		// Token: 0x040018EF RID: 6383
		private MenuCommand statusRectCommand;

		// Token: 0x040018F0 RID: 6384
		private IMenuCommandService menuService;

		// Token: 0x040018F1 RID: 6385
		private IServiceProvider serviceProvider;
	}
}
