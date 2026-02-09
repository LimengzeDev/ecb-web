using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using System.Web.UI;
using CKFinder.Connector.CommandHandlers;
using CKFinder.Settings;

namespace CKFinder.Connector
{
	// Token: 0x02000005 RID: 5
	public class Connector : Page
	{
		// Token: 0x17000002 RID: 2
		// (get) Token: 0x06000008 RID: 8 RVA: 0x00002398 File Offset: 0x00001398
		// (set) Token: 0x06000009 RID: 9 RVA: 0x000023AB File Offset: 0x000013AB
		public override bool EnableTheming
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		// Token: 0x17000003 RID: 3
		// (get) Token: 0x0600000A RID: 10 RVA: 0x000023B0 File Offset: 0x000013B0
		// (set) Token: 0x0600000B RID: 11 RVA: 0x000023C3 File Offset: 0x000013C3
		public override string MasterPageFile
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		// Token: 0x17000004 RID: 4
		// (get) Token: 0x0600000C RID: 12 RVA: 0x000023C8 File Offset: 0x000013C8
		// (set) Token: 0x0600000D RID: 13 RVA: 0x000023DF File Offset: 0x000013DF
		public override string Theme
		{
			get
			{
				return "";
			}
			set
			{
			}
		}

		// Token: 0x17000005 RID: 5
		// (get) Token: 0x0600000E RID: 14 RVA: 0x000023E4 File Offset: 0x000013E4
		// (set) Token: 0x0600000F RID: 15 RVA: 0x000023FB File Offset: 0x000013FB
		public override string StyleSheetTheme
		{
			get
			{
				return "";
			}
			set
			{
			}
		}

		// Token: 0x06000010 RID: 16 RVA: 0x00002400 File Offset: 0x00001400
		protected void LoadPlugins()
		{
			Config config = Config.Current;
			if (config.Plugins != null && config.Plugins.Length != 0)
			{
				this.Plugins = new CKFinderPlugin[config.Plugins.Length];
				this.JavascriptPlugins = new List<string>();
				for (int i = 0; i < config.Plugins.Length; i++)
				{
					int num = 0;
					if (config.Plugins[i].IndexOf(",") != -1)
					{
						this.Plugins[num] = (CKFinderPlugin)Activator.CreateInstance(Type.GetType(config.Plugins[i]));
						this.Plugins[num].Init(this.CKFinderEvent);
						if (this.Plugins[num].JavascriptPlugins.Length > 0)
						{
							this.JavascriptPlugins.Add(this.Plugins[num].JavascriptPlugins);
						}
						num++;
					}
					else
					{
						this.JavascriptPlugins.Add(config.Plugins[i]);
					}
				}
			}
		}

		// Token: 0x06000011 RID: 17 RVA: 0x00002518 File Offset: 0x00001518
		protected override void OnLoad(EventArgs e)
		{
			this.ConfigFile.SetCurrent();
			this.ConfigFile.SetConfig();
			this.LoadPlugins();
			CommandHandlerBase commandHandlerBase = null;
			try
			{
				string text = base.Request.QueryString["command"];
				if (text == null)
				{
					ConnectorException.Throw(10);
				}
				else
				{
					this.CKFinderEvent.ActivateEvent(CKFinderEvent.Hooks.BeforeExecuteCommand, new object[]
					{
						text,
						base.Response
					});
					string text2 = text;
					switch (text2)
					{
					case "Init":
						commandHandlerBase = new InitCommandHandler();
						goto IL_219;
					case "GetFolders":
						commandHandlerBase = new GetFoldersCommandHandler();
						goto IL_219;
					case "GetFiles":
						commandHandlerBase = new GetFilesCommandHandler();
						goto IL_219;
					case "Thumbnail":
						commandHandlerBase = new ThumbnailCommandHandler();
						goto IL_219;
					case "CreateFolder":
						commandHandlerBase = new CreateFolderCommandHandler();
						goto IL_219;
					case "RenameFolder":
						commandHandlerBase = new RenameFolderCommandHandler();
						goto IL_219;
					case "DeleteFolder":
						commandHandlerBase = new DeleteFolderCommandHandler();
						goto IL_219;
					case "FileUpload":
						commandHandlerBase = new FileUploadCommandHandler();
						goto IL_219;
					case "QuickUpload":
						commandHandlerBase = new QuickUploadCommandHandler();
						goto IL_219;
					case "DownloadFile":
						commandHandlerBase = new DownloadFileCommandHandler();
						goto IL_219;
					case "RenameFile":
						commandHandlerBase = new RenameFileCommandHandler();
						goto IL_219;
					case "DeleteFile":
						commandHandlerBase = new DeleteFileCommandHandler();
						goto IL_219;
					case "CopyFiles":
						commandHandlerBase = new CopyFilesCommandHandler();
						goto IL_219;
					case "MoveFiles":
						commandHandlerBase = new MoveFilesCommandHandler();
						goto IL_219;
					}
					ConnectorException.Throw(10);
					IL_219:;
				}
				if (commandHandlerBase != null)
				{
					commandHandlerBase.SendResponse(base.Response);
				}
			}
			catch (ConnectorException ex)
			{
				throw ex;
			}
		}

		// Token: 0x06000012 RID: 18 RVA: 0x00002778 File Offset: 0x00001778
		public static bool CheckFileName(string fileName)
		{
			return fileName != null && fileName.Length != 0 && !fileName.StartsWith(".") && !fileName.EndsWith(".") && !fileName.Contains("..") && !Regex.IsMatch(fileName, "[/\\\\:\\*\\?\"\\<\\>\\|\\p{C}]");
		}

		// Token: 0x04000029 RID: 41
		public ConfigFile ConfigFile;

		// Token: 0x0400002A RID: 42
		public CKFinderPlugin[] Plugins;

		// Token: 0x0400002B RID: 43
		public List<string> JavascriptPlugins;

		// Token: 0x0400002C RID: 44
		public CKFinderEvent CKFinderEvent = new CKFinderEvent();
	}
}
