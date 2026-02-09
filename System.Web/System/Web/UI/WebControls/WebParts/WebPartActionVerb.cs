using System;
using System.ComponentModel;

namespace System.Web.UI.WebControls.WebParts
{
	// Token: 0x02000577 RID: 1399
	internal abstract class WebPartActionVerb : WebPartVerb
	{
		// Token: 0x170014FB RID: 5371
		// (get) Token: 0x0600472D RID: 18221 RVA: 0x0000782E File Offset: 0x00005A2E
		// (set) Token: 0x0600472E RID: 18222 RVA: 0x000EA619 File Offset: 0x000E8819
		[Bindable(false)]
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public override bool Checked
		{
			get
			{
				return false;
			}
			set
			{
				throw new NotSupportedException(SR.GetString("WebPartActionVerb_CantSetChecked"));
			}
		}
	}
}
