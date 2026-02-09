using System;
using System.ComponentModel;

namespace System.Web.UI.WebControls
{
	// Token: 0x020003EE RID: 1006
	public class EditCommandColumn : DataGridColumn
	{
		// Token: 0x17000E06 RID: 3590
		// (get) Token: 0x0600309A RID: 12442 RVA: 0x0009E7EC File Offset: 0x0009C9EC
		// (set) Token: 0x0600309B RID: 12443 RVA: 0x000880D1 File Offset: 0x000862D1
		[DefaultValue(ButtonColumnType.LinkButton)]
		public virtual ButtonColumnType ButtonType
		{
			get
			{
				object obj = base.ViewState["ButtonType"];
				if (obj != null)
				{
					return (ButtonColumnType)obj;
				}
				return ButtonColumnType.LinkButton;
			}
			set
			{
				if (value < ButtonColumnType.LinkButton || value > ButtonColumnType.PushButton)
				{
					throw new ArgumentOutOfRangeException("value");
				}
				base.ViewState["ButtonType"] = value;
				this.OnColumnChanged();
			}
		}

		// Token: 0x17000E07 RID: 3591
		// (get) Token: 0x0600309C RID: 12444 RVA: 0x0009E818 File Offset: 0x0009CA18
		// (set) Token: 0x0600309D RID: 12445 RVA: 0x0009E845 File Offset: 0x0009CA45
		[Localizable(true)]
		[DefaultValue("")]
		public virtual string CancelText
		{
			get
			{
				object obj = base.ViewState["CancelText"];
				if (obj != null)
				{
					return (string)obj;
				}
				return string.Empty;
			}
			set
			{
				base.ViewState["CancelText"] = value;
				this.OnColumnChanged();
			}
		}

		// Token: 0x17000E08 RID: 3592
		// (get) Token: 0x0600309E RID: 12446 RVA: 0x0009E860 File Offset: 0x0009CA60
		// (set) Token: 0x0600309F RID: 12447 RVA: 0x0008812D File Offset: 0x0008632D
		[DefaultValue(true)]
		public virtual bool CausesValidation
		{
			get
			{
				object obj = base.ViewState["CausesValidation"];
				return obj == null || (bool)obj;
			}
			set
			{
				base.ViewState["CausesValidation"] = value;
				this.OnColumnChanged();
			}
		}

		// Token: 0x17000E09 RID: 3593
		// (get) Token: 0x060030A0 RID: 12448 RVA: 0x0009E88C File Offset: 0x0009CA8C
		// (set) Token: 0x060030A1 RID: 12449 RVA: 0x0009E8B9 File Offset: 0x0009CAB9
		[Localizable(true)]
		[DefaultValue("")]
		public virtual string EditText
		{
			get
			{
				object obj = base.ViewState["EditText"];
				if (obj != null)
				{
					return (string)obj;
				}
				return string.Empty;
			}
			set
			{
				base.ViewState["EditText"] = value;
				this.OnColumnChanged();
			}
		}

		// Token: 0x17000E0A RID: 3594
		// (get) Token: 0x060030A2 RID: 12450 RVA: 0x0009E8D4 File Offset: 0x0009CAD4
		// (set) Token: 0x060030A3 RID: 12451 RVA: 0x0009E901 File Offset: 0x0009CB01
		[Localizable(true)]
		[DefaultValue("")]
		public virtual string UpdateText
		{
			get
			{
				object obj = base.ViewState["UpdateText"];
				if (obj != null)
				{
					return (string)obj;
				}
				return string.Empty;
			}
			set
			{
				base.ViewState["UpdateText"] = value;
				this.OnColumnChanged();
			}
		}

		// Token: 0x17000E0B RID: 3595
		// (get) Token: 0x060030A4 RID: 12452 RVA: 0x0009E91C File Offset: 0x0009CB1C
		// (set) Token: 0x060030A5 RID: 12453 RVA: 0x00088299 File Offset: 0x00086499
		[DefaultValue("")]
		public virtual string ValidationGroup
		{
			get
			{
				object obj = base.ViewState["ValidationGroup"];
				if (obj != null)
				{
					return (string)obj;
				}
				return string.Empty;
			}
			set
			{
				base.ViewState["ValidationGroup"] = value;
				this.OnColumnChanged();
			}
		}

		// Token: 0x060030A6 RID: 12454 RVA: 0x0009E94C File Offset: 0x0009CB4C
		private void AddButtonToCell(TableCell cell, string commandName, string buttonText, bool causesValidation, string validationGroup)
		{
			ControlCollection controls = cell.Controls;
			WebControl child;
			if (this.ButtonType == ButtonColumnType.LinkButton)
			{
				LinkButton linkButton = new DataGridLinkButton();
				child = linkButton;
				linkButton.CommandName = commandName;
				linkButton.Text = buttonText;
				linkButton.CausesValidation = causesValidation;
				linkButton.ValidationGroup = validationGroup;
			}
			else
			{
				Button button = new Button();
				child = button;
				button.CommandName = commandName;
				button.Text = buttonText;
				button.CausesValidation = causesValidation;
				button.ValidationGroup = validationGroup;
			}
			controls.Add(child);
		}

		// Token: 0x060030A7 RID: 12455 RVA: 0x0009E9C8 File Offset: 0x0009CBC8
		public override void InitializeCell(TableCell cell, int columnIndex, ListItemType itemType)
		{
			base.InitializeCell(cell, columnIndex, itemType);
			bool causesValidation = this.CausesValidation;
			if (itemType != ListItemType.Header && itemType != ListItemType.Footer)
			{
				if (itemType == ListItemType.EditItem)
				{
					ControlCollection controls = cell.Controls;
					this.AddButtonToCell(cell, "Update", this.UpdateText, causesValidation, this.ValidationGroup);
					LiteralControl child = new LiteralControl("&nbsp;");
					controls.Add(child);
					this.AddButtonToCell(cell, "Cancel", this.CancelText, false, string.Empty);
					return;
				}
				this.AddButtonToCell(cell, "Edit", this.EditText, false, string.Empty);
			}
		}
	}
}
