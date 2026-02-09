using System;
using System.IO;
using System.Web;
using CKFinder.Settings;

namespace CKFinder.Connector
{
	// Token: 0x0200002E RID: 46
	public class FolderHandler
	{
		// Token: 0x060000D1 RID: 209 RVA: 0x00007EF4 File Offset: 0x00006EF4
		public FolderHandler(string resourceTypeName, string clientFolderPath)
		{
			this._ResourceTypeName = resourceTypeName;
			this._ClientPath = clientFolderPath;
			if (!this._ClientPath.EndsWith("/"))
			{
				this._ClientPath += "/";
			}
			if (!this._ClientPath.StartsWith("/"))
			{
				this._ClientPath = "/" + this._ClientPath;
			}
			this._AclMask = -1;
		}

		// Token: 0x060000D2 RID: 210 RVA: 0x00007F74 File Offset: 0x00006F74
		public static FolderHandler GetCurrent()
		{
			HttpRequest request = HttpContext.Current.Request;
			string text = request.QueryString["type"];
			if (text == null)
			{
				text = "";
			}
			string text2 = request.QueryString["currentFolder"];
			if (text2 == null)
			{
				text2 = "/";
			}
			return new FolderHandler(text, text2);
		}

		// Token: 0x17000028 RID: 40
		// (get) Token: 0x060000D3 RID: 211 RVA: 0x00007FE0 File Offset: 0x00006FE0
		public ResourceType ResourceTypeInfo
		{
			get
			{
				if (this._ResourceTypeInfo == null)
				{
					this._ResourceTypeInfo = Config.Current.GetResourceTypeConfig(this.ResourceTypeName);
					if (this._ResourceTypeInfo == null)
					{
						ConnectorException.Throw(12);
					}
				}
				return this._ResourceTypeInfo;
			}
		}

		// Token: 0x17000029 RID: 41
		// (get) Token: 0x060000D4 RID: 212 RVA: 0x00008038 File Offset: 0x00007038
		public string ResourceTypeName
		{
			get
			{
				return this._ResourceTypeName;
			}
		}

		// Token: 0x1700002A RID: 42
		// (get) Token: 0x060000D5 RID: 213 RVA: 0x00008050 File Offset: 0x00007050
		public string ClientPath
		{
			get
			{
				return this._ClientPath;
			}
		}

		// Token: 0x1700002B RID: 43
		// (get) Token: 0x060000D6 RID: 214 RVA: 0x00008068 File Offset: 0x00007068
		public string Url
		{
			get
			{
				if (this._Url == null)
				{
					this._Url = this.ResourceTypeInfo.Url + this.ClientPath.TrimStart(new char[]
					{
						'/'
					});
				}
				return this._Url;
			}
		}

		// Token: 0x1700002C RID: 44
		// (get) Token: 0x060000D7 RID: 215 RVA: 0x000080C0 File Offset: 0x000070C0
		public string ServerPath
		{
			get
			{
				if (this._ServerPath == null)
				{
					this._ServerPath = Path.Combine(this.ResourceTypeInfo.GetTargetDirectory(), this.ClientPath.TrimStart(new char[]
					{
						'/'
					}));
				}
				return this._ServerPath;
			}
		}

		// Token: 0x1700002D RID: 45
		// (get) Token: 0x060000D8 RID: 216 RVA: 0x00008118 File Offset: 0x00007118
		public string ThumbsServerPath
		{
			get
			{
				if (this._ThumbsServerPath == null)
				{
					this._ThumbsServerPath = Path.Combine(Config.Current.Thumbnails.GetTargetDirectory(), this.ResourceTypeInfo.Name);
					this._ThumbsServerPath = Path.Combine(this._ThumbsServerPath, this.ClientPath.TrimStart(new char[]
					{
						'/'
					}));
					Directory.CreateDirectory(this._ThumbsServerPath);
				}
				return this._ThumbsServerPath;
			}
		}

		// Token: 0x1700002E RID: 46
		// (get) Token: 0x060000D9 RID: 217 RVA: 0x0000819C File Offset: 0x0000719C
		public DirectoryInfo FolderInfo
		{
			get
			{
				if (this._FolderInfo == null)
				{
					this._FolderInfo = new DirectoryInfo(this.ServerPath);
				}
				return this._FolderInfo;
			}
		}

		// Token: 0x1700002F RID: 47
		// (get) Token: 0x060000DA RID: 218 RVA: 0x000081D8 File Offset: 0x000071D8
		public DirectoryInfo ThumbsFolderInfo
		{
			get
			{
				if (this._ThumbsFolderInfo == null)
				{
					this._ThumbsFolderInfo = new DirectoryInfo(this.ThumbsServerPath);
				}
				return this._ThumbsFolderInfo;
			}
		}

		// Token: 0x17000030 RID: 48
		// (get) Token: 0x060000DB RID: 219 RVA: 0x00008214 File Offset: 0x00007214
		public int AclMask
		{
			get
			{
				if (this._AclMask == -1)
				{
					this._AclMask = Config.Current.AccessControl.GetComputedMask(this.ResourceTypeName, this.ClientPath);
				}
				return this._AclMask;
			}
		}

		// Token: 0x060000DC RID: 220 RVA: 0x00008260 File Offset: 0x00007260
		public bool CheckAcl(int aclToCheck)
		{
			return (this.AclMask & aclToCheck) == aclToCheck;
		}

		// Token: 0x060000DD RID: 221 RVA: 0x00008280 File Offset: 0x00007280
		public bool CheckAcl(AccessControlRules aclToCheck)
		{
			return this.CheckAcl((int)aclToCheck);
		}

		// Token: 0x0400008E RID: 142
		private ResourceType _ResourceTypeInfo;

		// Token: 0x0400008F RID: 143
		private string _ResourceTypeName;

		// Token: 0x04000090 RID: 144
		private string _ClientPath;

		// Token: 0x04000091 RID: 145
		private string _Url;

		// Token: 0x04000092 RID: 146
		private string _ServerPath;

		// Token: 0x04000093 RID: 147
		private string _ThumbsServerPath;

		// Token: 0x04000094 RID: 148
		private int _AclMask;

		// Token: 0x04000095 RID: 149
		private DirectoryInfo _FolderInfo;

		// Token: 0x04000096 RID: 150
		private DirectoryInfo _ThumbsFolderInfo;
	}
}
