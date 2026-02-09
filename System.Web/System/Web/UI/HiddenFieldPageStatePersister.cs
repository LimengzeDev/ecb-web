using System;
using System.Web.Security.Cryptography;

namespace System.Web.UI
{
	// Token: 0x0200028C RID: 652
	public class HiddenFieldPageStatePersister : PageStatePersister
	{
		// Token: 0x06001EC0 RID: 7872 RVA: 0x00062459 File Offset: 0x00060659
		public HiddenFieldPageStatePersister(Page page) : base(page)
		{
		}

		// Token: 0x06001EC1 RID: 7873 RVA: 0x00062464 File Offset: 0x00060664
		public override void Load()
		{
			if (base.Page.RequestValueCollection == null)
			{
				return;
			}
			string text = null;
			try
			{
				text = base.Page.RequestViewStateString;
				if (!string.IsNullOrEmpty(text) || !string.IsNullOrEmpty(base.Page.ViewStateUserKey))
				{
					Pair pair = (Pair)Util.DeserializeWithAssert(base.StateFormatter2, text, Purpose.WebForms_HiddenFieldPageStatePersister_ClientState);
					base.ViewState = pair.First;
					base.ControlState = pair.Second;
				}
			}
			catch (Exception ex)
			{
				if (ex.InnerException is ViewStateException)
				{
					throw;
				}
				ViewStateException.ThrowViewStateError(ex, text);
			}
		}

		// Token: 0x06001EC2 RID: 7874 RVA: 0x00062504 File Offset: 0x00060704
		public override void Save()
		{
			if (base.ViewState != null || base.ControlState != null)
			{
				base.Page.ClientState = Util.SerializeWithAssert(base.StateFormatter2, new Pair(base.ViewState, base.ControlState), Purpose.WebForms_HiddenFieldPageStatePersister_ClientState);
			}
		}
	}
}
