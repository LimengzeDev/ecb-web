using System;
using System.Security;
using System.Text.RegularExpressions;
using System.Web;

namespace CKFinder.Connector.CommandHandlers
{
	// Token: 0x0200000B RID: 11
	public abstract class CommandHandlerBase
	{
		// Token: 0x0600004B RID: 75 RVA: 0x0000367D File Offset: 0x0000267D
		public CommandHandlerBase()
		{
			this._CurrentFolder = FolderHandler.GetCurrent();
			this._Request = HttpContext.Current.Request;
		}

		// Token: 0x1700001A RID: 26
		// (get) Token: 0x0600004C RID: 76 RVA: 0x000036A4 File Offset: 0x000026A4
		protected HttpRequest Request
		{
			get
			{
				return this._Request;
			}
		}

		// Token: 0x1700001B RID: 27
		// (get) Token: 0x0600004D RID: 77 RVA: 0x000036BC File Offset: 0x000026BC
		protected Connector Connector
		{
			get
			{
				if (this._Connector == null)
				{
					this._Connector = (Connector)HttpContext.Current.Handler;
				}
				return this._Connector;
			}
		}

		// Token: 0x1700001C RID: 28
		// (get) Token: 0x0600004E RID: 78 RVA: 0x000036FC File Offset: 0x000026FC
		public FolderHandler CurrentFolder
		{
			get
			{
				if (this._CurrentFolder == null)
				{
					this._CurrentFolder = FolderHandler.GetCurrent();
				}
				return this._CurrentFolder;
			}
		}

		// Token: 0x0600004F RID: 79 RVA: 0x00003730 File Offset: 0x00002730
		protected void CheckConnector()
		{
			if (!Config.Current.CheckAuthentication())
			{
				ConnectorException.Throw(500);
			}
		}

		// Token: 0x06000050 RID: 80 RVA: 0x00003758 File Offset: 0x00002758
		protected void CheckRequest()
		{
			if (Regex.IsMatch(this.CurrentFolder.ClientPath, "(/\\.)|(\\.\\.)|(//)|([\\\\:\\*\\?\"\\<\\>\\|])"))
			{
				ConnectorException.Throw(102);
			}
			string[] array = this.CurrentFolder.ClientPath.Split(new char[]
			{
				'/'
			});
			foreach (string folderName in array)
			{
				if (Config.Current.CheckIsHiddenFolder(folderName))
				{
					ConnectorException.Throw(109);
				}
			}
			if (this.CurrentFolder.ResourceTypeInfo == null)
			{
				ConnectorException.Throw(12);
			}
			if (!this.CurrentFolder.FolderInfo.Exists)
			{
				if (this.CurrentFolder.ClientPath == "/")
				{
					try
					{
						this.CurrentFolder.FolderInfo.Create();
					}
					catch (UnauthorizedAccessException)
					{
						throw;
					}
					catch (SecurityException)
					{
						throw;
					}
					catch
					{
						throw;
					}
				}
				else
				{
					ConnectorException.Throw(116);
				}
			}
		}

		// Token: 0x06000051 RID: 81
		public abstract void SendResponse(HttpResponse response);

		// Token: 0x04000046 RID: 70
		private Connector _Connector;

		// Token: 0x04000047 RID: 71
		private FolderHandler _CurrentFolder;

		// Token: 0x04000048 RID: 72
		private HttpRequest _Request;
	}
}
