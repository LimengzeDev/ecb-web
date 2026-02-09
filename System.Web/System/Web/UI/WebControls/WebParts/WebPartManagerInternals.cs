using System;

namespace System.Web.UI.WebControls.WebParts
{
	// Token: 0x020005A4 RID: 1444
	public sealed class WebPartManagerInternals
	{
		// Token: 0x06004918 RID: 18712 RVA: 0x000F2F05 File Offset: 0x000F1105
		internal WebPartManagerInternals(WebPartManager manager)
		{
			this._manager = manager;
		}

		// Token: 0x06004919 RID: 18713 RVA: 0x000F2F14 File Offset: 0x000F1114
		public void AddWebPart(WebPart webPart)
		{
			this._manager.AddWebPart(webPart);
		}

		// Token: 0x0600491A RID: 18714 RVA: 0x000F2F22 File Offset: 0x000F1122
		public void CallOnClosing(WebPart webPart)
		{
			webPart.OnClosing(EventArgs.Empty);
		}

		// Token: 0x0600491B RID: 18715 RVA: 0x000F2F2F File Offset: 0x000F112F
		public void CallOnConnectModeChanged(WebPart webPart)
		{
			webPart.OnConnectModeChanged(EventArgs.Empty);
		}

		// Token: 0x0600491C RID: 18716 RVA: 0x000F2F3C File Offset: 0x000F113C
		public void CallOnDeleting(WebPart webPart)
		{
			webPart.OnDeleting(EventArgs.Empty);
		}

		// Token: 0x0600491D RID: 18717 RVA: 0x000F2F49 File Offset: 0x000F1149
		public void CallOnEditModeChanged(WebPart webPart)
		{
			webPart.OnEditModeChanged(EventArgs.Empty);
		}

		// Token: 0x0600491E RID: 18718 RVA: 0x000F2F56 File Offset: 0x000F1156
		public object CreateObjectFromType(Type type)
		{
			return WebPartUtil.CreateObjectFromType(type);
		}

		// Token: 0x0600491F RID: 18719 RVA: 0x000F2F5E File Offset: 0x000F115E
		public bool ConnectionDeleted(WebPartConnection connection)
		{
			return connection.Deleted;
		}

		// Token: 0x06004920 RID: 18720 RVA: 0x000F2F66 File Offset: 0x000F1166
		public void DeleteConnection(WebPartConnection connection)
		{
			connection.Deleted = true;
		}

		// Token: 0x06004921 RID: 18721 RVA: 0x000F2F6F File Offset: 0x000F116F
		public string GetZoneID(WebPart webPart)
		{
			return webPart.ZoneID;
		}

		// Token: 0x06004922 RID: 18722 RVA: 0x000F2F77 File Offset: 0x000F1177
		public void LoadConfigurationState(WebPartTransformer transformer, object savedState)
		{
			transformer.LoadConfigurationState(savedState);
		}

		// Token: 0x06004923 RID: 18723 RVA: 0x000F2F80 File Offset: 0x000F1180
		public void RemoveWebPart(WebPart webPart)
		{
			this._manager.RemoveWebPart(webPart);
		}

		// Token: 0x06004924 RID: 18724 RVA: 0x000F2F8E File Offset: 0x000F118E
		public object SaveConfigurationState(WebPartTransformer transformer)
		{
			return transformer.SaveConfigurationState();
		}

		// Token: 0x06004925 RID: 18725 RVA: 0x000F2F96 File Offset: 0x000F1196
		public void SetConnectErrorMessage(WebPart webPart, string connectErrorMessage)
		{
			webPart.SetConnectErrorMessage(connectErrorMessage);
		}

		// Token: 0x06004926 RID: 18726 RVA: 0x000F2F9F File Offset: 0x000F119F
		public void SetHasUserData(WebPart webPart, bool hasUserData)
		{
			webPart.SetHasUserData(hasUserData);
		}

		// Token: 0x06004927 RID: 18727 RVA: 0x000F2FA8 File Offset: 0x000F11A8
		public void SetHasSharedData(WebPart webPart, bool hasSharedData)
		{
			webPart.SetHasSharedData(hasSharedData);
		}

		// Token: 0x06004928 RID: 18728 RVA: 0x000F2FB1 File Offset: 0x000F11B1
		public void SetIsClosed(WebPart webPart, bool isClosed)
		{
			webPart.SetIsClosed(isClosed);
		}

		// Token: 0x06004929 RID: 18729 RVA: 0x000F2FBA File Offset: 0x000F11BA
		public void SetIsShared(WebPartConnection connection, bool isShared)
		{
			connection.SetIsShared(isShared);
		}

		// Token: 0x0600492A RID: 18730 RVA: 0x000F2FC3 File Offset: 0x000F11C3
		public void SetIsShared(WebPart webPart, bool isShared)
		{
			webPart.SetIsShared(isShared);
		}

		// Token: 0x0600492B RID: 18731 RVA: 0x000F2FCC File Offset: 0x000F11CC
		public void SetIsStandalone(WebPart webPart, bool isStandalone)
		{
			webPart.SetIsStandalone(isStandalone);
		}

		// Token: 0x0600492C RID: 18732 RVA: 0x000F2FD5 File Offset: 0x000F11D5
		public void SetIsStatic(WebPartConnection connection, bool isStatic)
		{
			connection.SetIsStatic(isStatic);
		}

		// Token: 0x0600492D RID: 18733 RVA: 0x000F2FDE File Offset: 0x000F11DE
		public void SetIsStatic(WebPart webPart, bool isStatic)
		{
			webPart.SetIsStatic(isStatic);
		}

		// Token: 0x0600492E RID: 18734 RVA: 0x000F2FE7 File Offset: 0x000F11E7
		public void SetTransformer(WebPartConnection connection, WebPartTransformer transformer)
		{
			connection.SetTransformer(transformer);
		}

		// Token: 0x0600492F RID: 18735 RVA: 0x000F2FF0 File Offset: 0x000F11F0
		public void SetZoneID(WebPart webPart, string zoneID)
		{
			webPart.ZoneID = zoneID;
		}

		// Token: 0x06004930 RID: 18736 RVA: 0x000F2FF9 File Offset: 0x000F11F9
		public void SetZoneIndex(WebPart webPart, int zoneIndex)
		{
			webPart.SetZoneIndex(zoneIndex);
		}

		// Token: 0x04002792 RID: 10130
		private WebPartManager _manager;
	}
}
