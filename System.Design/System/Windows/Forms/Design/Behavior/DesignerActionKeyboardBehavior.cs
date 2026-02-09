using System;
using System.ComponentModel.Design;

namespace System.Windows.Forms.Design.Behavior
{
	// Token: 0x0200037C RID: 892
	internal sealed class DesignerActionKeyboardBehavior : Behavior
	{
		// Token: 0x060024B6 RID: 9398 RVA: 0x000E2994 File Offset: 0x000E0B94
		public DesignerActionKeyboardBehavior(DesignerActionPanel panel, IServiceProvider serviceProvider, BehaviorService behaviorService) : base(true, behaviorService)
		{
			this.panel = panel;
			if (serviceProvider != null)
			{
				this.menuService = (serviceProvider.GetService(typeof(IMenuCommandService)) as IMenuCommandService);
				this.daUISvc = (serviceProvider.GetService(typeof(DesignerActionUIService)) as DesignerActionUIService);
			}
		}

		// Token: 0x060024B7 RID: 9399 RVA: 0x000E29EC File Offset: 0x000E0BEC
		public override MenuCommand FindCommand(CommandID commandId)
		{
			if (this.panel != null && this.menuService != null)
			{
				foreach (CommandID obj in this.panel.FilteredCommandIDs)
				{
					if (commandId.Equals(obj))
					{
						return new MenuCommand(delegate(object <p0>, EventArgs <p1>)
						{
						}, commandId)
						{
							Enabled = false
						};
					}
				}
				if (this.daUISvc != null && commandId.Guid == DesignerActionKeyboardBehavior.VSStandardCommandSet97 && commandId.ID == 1124)
				{
					this.daUISvc.HideUI(null);
				}
			}
			return base.FindCommand(commandId);
		}

		// Token: 0x04001A87 RID: 6791
		private DesignerActionPanel panel;

		// Token: 0x04001A88 RID: 6792
		private IMenuCommandService menuService;

		// Token: 0x04001A89 RID: 6793
		private DesignerActionUIService daUISvc;

		// Token: 0x04001A8A RID: 6794
		private static readonly Guid VSStandardCommandSet97 = new Guid("{5efc7975-14bc-11cf-9b2b-00aa00573819}");
	}
}
