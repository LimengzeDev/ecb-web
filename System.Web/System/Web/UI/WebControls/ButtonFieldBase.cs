using System;
using System.ComponentModel;

namespace System.Web.UI.WebControls
{
	// Token: 0x0200038A RID: 906
	public abstract class ButtonFieldBase : DataControlField
	{
		// Token: 0x17000BBC RID: 3004
		// (get) Token: 0x06002A35 RID: 10805 RVA: 0x00088968 File Offset: 0x00086B68
		// (set) Token: 0x06002A36 RID: 10806 RVA: 0x00088994 File Offset: 0x00086B94
		[WebCategory("Appearance")]
		[DefaultValue(ButtonType.Link)]
		[WebSysDescription("ButtonFieldBase_ButtonType")]
		public virtual ButtonType ButtonType
		{
			get
			{
				object obj = base.ViewState["ButtonType"];
				if (obj != null)
				{
					return (ButtonType)obj;
				}
				return ButtonType.Link;
			}
			set
			{
				if (value < ButtonType.Button || value > ButtonType.Link)
				{
					throw new ArgumentOutOfRangeException("value");
				}
				object obj = base.ViewState["ButtonType"];
				if (obj == null || (ButtonType)obj != value)
				{
					base.ViewState["ButtonType"] = value;
					this.OnFieldChanged();
				}
			}
		}

		// Token: 0x17000BBD RID: 3005
		// (get) Token: 0x06002A37 RID: 10807 RVA: 0x000889F0 File Offset: 0x00086BF0
		// (set) Token: 0x06002A38 RID: 10808 RVA: 0x00088A1C File Offset: 0x00086C1C
		[WebCategory("Behavior")]
		[DefaultValue(false)]
		[WebSysDescription("ButtonFieldBase_CausesValidation")]
		public virtual bool CausesValidation
		{
			get
			{
				object obj = base.ViewState["CausesValidation"];
				return obj != null && (bool)obj;
			}
			set
			{
				object obj = base.ViewState["CausesValidation"];
				if (obj == null || (bool)obj != value)
				{
					base.ViewState["CausesValidation"] = value;
					this.OnFieldChanged();
				}
			}
		}

		// Token: 0x17000BBE RID: 3006
		// (get) Token: 0x06002A39 RID: 10809 RVA: 0x00088A64 File Offset: 0x00086C64
		// (set) Token: 0x06002A3A RID: 10810 RVA: 0x00088A90 File Offset: 0x00086C90
		[WebCategory("Behavior")]
		[DefaultValue(false)]
		[WebSysDescription("DataControlField_ShowHeader")]
		public override bool ShowHeader
		{
			get
			{
				object obj = base.ViewState["ShowHeader"];
				return obj != null && (bool)obj;
			}
			set
			{
				object obj = base.ViewState["ShowHeader"];
				if (obj == null || (bool)obj != value)
				{
					base.ViewState["ShowHeader"] = value;
					this.OnFieldChanged();
				}
			}
		}

		// Token: 0x17000BBF RID: 3007
		// (get) Token: 0x06002A3B RID: 10811 RVA: 0x00088AD8 File Offset: 0x00086CD8
		// (set) Token: 0x06002A3C RID: 10812 RVA: 0x00088B05 File Offset: 0x00086D05
		[WebCategory("Behavior")]
		[DefaultValue("")]
		[WebSysDescription("ButtonFieldBase_ValidationGroup")]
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
				if (!object.Equals(value, base.ViewState["ValidationGroup"]))
				{
					base.ViewState["ValidationGroup"] = value;
					this.OnFieldChanged();
				}
			}
		}

		// Token: 0x06002A3D RID: 10813 RVA: 0x00088B36 File Offset: 0x00086D36
		protected override void CopyProperties(DataControlField newField)
		{
			((ButtonFieldBase)newField).ButtonType = this.ButtonType;
			((ButtonFieldBase)newField).CausesValidation = this.CausesValidation;
			((ButtonFieldBase)newField).ValidationGroup = this.ValidationGroup;
			base.CopyProperties(newField);
		}
	}
}
