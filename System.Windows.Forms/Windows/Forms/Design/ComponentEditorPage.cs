using System;
using System.ComponentModel;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Security.Permissions;

namespace System.Windows.Forms.Design
{
	// Token: 0x02000497 RID: 1175
	[ComVisible(true)]
	[ClassInterface(ClassInterfaceType.AutoDispatch)]
	[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
	public abstract class ComponentEditorPage : Panel
	{
		// Token: 0x06004FDE RID: 20446 RVA: 0x0014C396 File Offset: 0x0014A596
		public ComponentEditorPage()
		{
			this.commitOnDeactivate = false;
			this.firstActivate = true;
			this.loadRequired = false;
			this.loading = 0;
			base.Visible = false;
		}

		// Token: 0x170013BE RID: 5054
		// (get) Token: 0x06004FDF RID: 20447 RVA: 0x000F77D9 File Offset: 0x000F59D9
		// (set) Token: 0x06004FE0 RID: 20448 RVA: 0x000F77E1 File Offset: 0x000F59E1
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public override bool AutoSize
		{
			get
			{
				return base.AutoSize;
			}
			set
			{
				base.AutoSize = value;
			}
		}

		// Token: 0x14000408 RID: 1032
		// (add) Token: 0x06004FE1 RID: 20449 RVA: 0x000F77EA File Offset: 0x000F59EA
		// (remove) Token: 0x06004FE2 RID: 20450 RVA: 0x000F77F3 File Offset: 0x000F59F3
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public new event EventHandler AutoSizeChanged
		{
			add
			{
				base.AutoSizeChanged += value;
			}
			remove
			{
				base.AutoSizeChanged -= value;
			}
		}

		// Token: 0x170013BF RID: 5055
		// (get) Token: 0x06004FE3 RID: 20451 RVA: 0x0014C3C1 File Offset: 0x0014A5C1
		// (set) Token: 0x06004FE4 RID: 20452 RVA: 0x0014C3C9 File Offset: 0x0014A5C9
		protected IComponentEditorPageSite PageSite
		{
			get
			{
				return this.pageSite;
			}
			set
			{
				this.pageSite = value;
			}
		}

		// Token: 0x170013C0 RID: 5056
		// (get) Token: 0x06004FE5 RID: 20453 RVA: 0x0014C3D2 File Offset: 0x0014A5D2
		// (set) Token: 0x06004FE6 RID: 20454 RVA: 0x0014C3DA File Offset: 0x0014A5DA
		protected IComponent Component
		{
			get
			{
				return this.component;
			}
			set
			{
				this.component = value;
			}
		}

		// Token: 0x170013C1 RID: 5057
		// (get) Token: 0x06004FE7 RID: 20455 RVA: 0x0014C3E3 File Offset: 0x0014A5E3
		// (set) Token: 0x06004FE8 RID: 20456 RVA: 0x0014C3EB File Offset: 0x0014A5EB
		protected bool FirstActivate
		{
			get
			{
				return this.firstActivate;
			}
			set
			{
				this.firstActivate = value;
			}
		}

		// Token: 0x170013C2 RID: 5058
		// (get) Token: 0x06004FE9 RID: 20457 RVA: 0x0014C3F4 File Offset: 0x0014A5F4
		// (set) Token: 0x06004FEA RID: 20458 RVA: 0x0014C3FC File Offset: 0x0014A5FC
		protected bool LoadRequired
		{
			get
			{
				return this.loadRequired;
			}
			set
			{
				this.loadRequired = value;
			}
		}

		// Token: 0x170013C3 RID: 5059
		// (get) Token: 0x06004FEB RID: 20459 RVA: 0x0014C405 File Offset: 0x0014A605
		// (set) Token: 0x06004FEC RID: 20460 RVA: 0x0014C40D File Offset: 0x0014A60D
		protected int Loading
		{
			get
			{
				return this.loading;
			}
			set
			{
				this.loading = value;
			}
		}

		// Token: 0x170013C4 RID: 5060
		// (get) Token: 0x06004FED RID: 20461 RVA: 0x0014C416 File Offset: 0x0014A616
		// (set) Token: 0x06004FEE RID: 20462 RVA: 0x0014C41E File Offset: 0x0014A61E
		public bool CommitOnDeactivate
		{
			get
			{
				return this.commitOnDeactivate;
			}
			set
			{
				this.commitOnDeactivate = value;
			}
		}

		// Token: 0x170013C5 RID: 5061
		// (get) Token: 0x06004FEF RID: 20463 RVA: 0x0014C428 File Offset: 0x0014A628
		protected override CreateParams CreateParams
		{
			[SecurityPermission(SecurityAction.LinkDemand, Flags = SecurityPermissionFlag.UnmanagedCode)]
			get
			{
				CreateParams createParams = base.CreateParams;
				createParams.Style &= -12582913;
				return createParams;
			}
		}

		// Token: 0x170013C6 RID: 5062
		// (get) Token: 0x06004FF0 RID: 20464 RVA: 0x0014C44F File Offset: 0x0014A64F
		// (set) Token: 0x06004FF1 RID: 20465 RVA: 0x0014C479 File Offset: 0x0014A679
		public Icon Icon
		{
			get
			{
				if (this.icon == null)
				{
					this.icon = new Icon(typeof(ComponentEditorPage), "ComponentEditorPage.ico");
				}
				return this.icon;
			}
			set
			{
				this.icon = value;
			}
		}

		// Token: 0x170013C7 RID: 5063
		// (get) Token: 0x06004FF2 RID: 20466 RVA: 0x000FED2C File Offset: 0x000FCF2C
		public virtual string Title
		{
			get
			{
				return base.Text;
			}
		}

		// Token: 0x06004FF3 RID: 20467 RVA: 0x0014C482 File Offset: 0x0014A682
		public virtual void Activate()
		{
			if (this.loadRequired)
			{
				this.EnterLoadingMode();
				this.LoadComponent();
				this.ExitLoadingMode();
				this.loadRequired = false;
			}
			base.Visible = true;
			this.firstActivate = false;
		}

		// Token: 0x06004FF4 RID: 20468 RVA: 0x0014C4B3 File Offset: 0x0014A6B3
		public virtual void ApplyChanges()
		{
			this.SaveComponent();
		}

		// Token: 0x06004FF5 RID: 20469 RVA: 0x0002C58D File Offset: 0x0002A78D
		public virtual void Deactivate()
		{
			base.Visible = false;
		}

		// Token: 0x06004FF6 RID: 20470 RVA: 0x0014C4BB File Offset: 0x0014A6BB
		protected void EnterLoadingMode()
		{
			this.loading++;
		}

		// Token: 0x06004FF7 RID: 20471 RVA: 0x0014C4CB File Offset: 0x0014A6CB
		protected void ExitLoadingMode()
		{
			this.loading--;
		}

		// Token: 0x06004FF8 RID: 20472 RVA: 0x000069ED File Offset: 0x00004BED
		public virtual Control GetControl()
		{
			return this;
		}

		// Token: 0x06004FF9 RID: 20473 RVA: 0x0014C3D2 File Offset: 0x0014A5D2
		protected IComponent GetSelectedComponent()
		{
			return this.component;
		}

		// Token: 0x06004FFA RID: 20474 RVA: 0x0014C4DB File Offset: 0x0014A6DB
		public virtual bool IsPageMessage(ref Message msg)
		{
			return this.PreProcessMessage(ref msg);
		}

		// Token: 0x06004FFB RID: 20475 RVA: 0x0014C3E3 File Offset: 0x0014A5E3
		protected bool IsFirstActivate()
		{
			return this.firstActivate;
		}

		// Token: 0x06004FFC RID: 20476 RVA: 0x0014C4E4 File Offset: 0x0014A6E4
		protected bool IsLoading()
		{
			return this.loading != 0;
		}

		// Token: 0x06004FFD RID: 20477
		protected abstract void LoadComponent();

		// Token: 0x06004FFE RID: 20478 RVA: 0x0014C4EF File Offset: 0x0014A6EF
		public virtual void OnApplyComplete()
		{
			this.ReloadComponent();
		}

		// Token: 0x06004FFF RID: 20479 RVA: 0x0014C4F7 File Offset: 0x0014A6F7
		protected virtual void ReloadComponent()
		{
			if (!base.Visible)
			{
				this.loadRequired = true;
			}
		}

		// Token: 0x06005000 RID: 20480
		protected abstract void SaveComponent();

		// Token: 0x06005001 RID: 20481 RVA: 0x0014C508 File Offset: 0x0014A708
		protected virtual void SetDirty()
		{
			if (!this.IsLoading())
			{
				this.pageSite.SetDirty();
			}
		}

		// Token: 0x06005002 RID: 20482 RVA: 0x0014C51D File Offset: 0x0014A71D
		public virtual void SetComponent(IComponent component)
		{
			this.component = component;
			this.loadRequired = true;
		}

		// Token: 0x06005003 RID: 20483 RVA: 0x0014C52D File Offset: 0x0014A72D
		public virtual void SetSite(IComponentEditorPageSite site)
		{
			this.pageSite = site;
			this.pageSite.GetControl().Controls.Add(this);
		}

		// Token: 0x06005004 RID: 20484 RVA: 0x0000704A File Offset: 0x0000524A
		public virtual void ShowHelp()
		{
		}

		// Token: 0x06005005 RID: 20485 RVA: 0x0000E0D4 File Offset: 0x0000C2D4
		public virtual bool SupportsHelp()
		{
			return false;
		}

		// Token: 0x040033F4 RID: 13300
		private IComponentEditorPageSite pageSite;

		// Token: 0x040033F5 RID: 13301
		private IComponent component;

		// Token: 0x040033F6 RID: 13302
		private bool firstActivate;

		// Token: 0x040033F7 RID: 13303
		private bool loadRequired;

		// Token: 0x040033F8 RID: 13304
		private int loading;

		// Token: 0x040033F9 RID: 13305
		private Icon icon;

		// Token: 0x040033FA RID: 13306
		private bool commitOnDeactivate;
	}
}
