using System;
using System.ComponentModel;
using System.Security.Permissions;

namespace System.Windows.Forms.Design
{
	// Token: 0x0200049E RID: 1182
	[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
	public abstract class WindowsFormsComponentEditor : ComponentEditor
	{
		// Token: 0x06005034 RID: 20532 RVA: 0x0014C93D File Offset: 0x0014AB3D
		public override bool EditComponent(ITypeDescriptorContext context, object component)
		{
			return this.EditComponent(context, component, null);
		}

		// Token: 0x06005035 RID: 20533 RVA: 0x0014C948 File Offset: 0x0014AB48
		public bool EditComponent(object component, IWin32Window owner)
		{
			return this.EditComponent(null, component, owner);
		}

		// Token: 0x06005036 RID: 20534 RVA: 0x0014C954 File Offset: 0x0014AB54
		public virtual bool EditComponent(ITypeDescriptorContext context, object component, IWin32Window owner)
		{
			bool result = false;
			Type[] componentEditorPages = this.GetComponentEditorPages();
			if (componentEditorPages != null && componentEditorPages.Length != 0)
			{
				ComponentEditorForm componentEditorForm = new ComponentEditorForm(component, componentEditorPages);
				if (componentEditorForm.ShowForm(owner, this.GetInitialComponentEditorPageIndex()) == DialogResult.OK)
				{
					result = true;
				}
			}
			return result;
		}

		// Token: 0x06005037 RID: 20535 RVA: 0x0000DE8C File Offset: 0x0000C08C
		protected virtual Type[] GetComponentEditorPages()
		{
			return null;
		}

		// Token: 0x06005038 RID: 20536 RVA: 0x0000E0D4 File Offset: 0x0000C2D4
		protected virtual int GetInitialComponentEditorPageIndex()
		{
			return 0;
		}
	}
}
